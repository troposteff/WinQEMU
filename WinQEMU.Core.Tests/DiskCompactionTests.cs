using System.Diagnostics;
using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;
using WinQEMU.Core.Services;

namespace WinQEMU.Core.Tests;

/// <summary>Compaction on a real qcow2 image with the real qemu-img and qemu-io (failed without them: Prerequisites).</summary>
[Trait("Category", "Integration")]
public sealed class DiskCompactionTests : IAsyncLifetime
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "winqemu-compact-" + Guid.NewGuid().ToString("N"));
    private QemuImgService? _images;
    private string? _qemuIo;

    public Task InitializeAsync()
    {
        Directory.CreateDirectory(_folder);
        return Task.CompletedTask;
    }

    /// <summary>The real qemu-img, and qemu-io when named: missing, the test fails and says why (Prerequisites).</summary>
    [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(_images))]
    private void RequireQemu(params Prerequisite[] also)
    {
        _images = new QemuImgService(Prerequisites.RequireQemu(also));
        if (also.Contains(Prerequisite.QemuIo))
            _qemuIo = Prerequisites.Require(Prerequisite.QemuIo);
    }

    public Task DisposeAsync()
    {
        Directory.Delete(_folder, true);
        return Task.CompletedTask;
    }

    private void Io(string image, string command)
    {
        using var process = Process.Start(new ProcessStartInfo(_qemuIo!) { ArgumentList = { "-c", command, image }, UseShellExecute = false, RedirectStandardOutput = true })!;
        process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.Equal(0, process.ExitCode);
    }

    [RequiresFact(Prerequisite.QemuImg, Prerequisite.QemuIo)]
    public async Task Clusters_written_with_zeros_are_given_back_and_the_data_stays()
    {
        RequireQemu(Prerequisite.QemuIo);
        var image = Path.Combine(_folder, "disk0.qcow2");
        await _images.CreateAsync(image, DiskFormat.Qcow2, 64L << 20, backingFile: null);
        Io(image, "write -P 0x5a 0 8M");
        // What a guest leaves after deleting files and trimming, or zeroing free space: allocated zeros.
        Io(image, "write -P 0 8M 32M");
        var reference = Path.Combine(_folder, "reference.qcow2");
        File.Copy(image, reference);

        var result = await DiskCompaction.CompactAsync(_images, image);

        Assert.True(result.BytesAfter < result.BytesBefore / 3, $"{result.BytesBefore} -> {result.BytesAfter}");
        using var compare = Process.Start(new ProcessStartInfo(Prerequisites.Require(Prerequisite.QemuImg))
            { ArgumentList = { "compare", reference, image }, UseShellExecute = false, RedirectStandardOutput = true })!;
        compare.StandardOutput.ReadToEnd();
        compare.WaitForExit();
        Assert.Equal(0, compare.ExitCode);
        Assert.False(File.Exists(image + ".compact"));
        Assert.False(File.Exists(image + ".precompact"));
    }

    /// <summary>
    /// The disk held by another program (a backup, an antivirus) when the copy is put in place: File.Replace fails before
    /// moving anything (measured: held with or without sharing for reading; held with delete sharing, the replacement
    /// succeeds). The disk must stay as it was, and the copy must not be left beside it.
    /// </summary>
    [RequiresFact(Prerequisite.QemuImg, Prerequisite.QemuIo)]
    public async Task A_disk_held_by_another_program_is_left_as_it_was()
    {
        RequireQemu(Prerequisite.QemuIo);
        var image = Path.Combine(_folder, "disk0.qcow2");
        await _images.CreateAsync(image, DiskFormat.Qcow2, 64L << 20, backingFile: null);
        Io(image, "write -P 0x5a 0 8M");
        Io(image, "write -P 0 8M 32M");
        var before = File.ReadAllBytes(image);

        using (File.Open(image, FileMode.Open, FileAccess.Read, FileShare.Read))
            await Assert.ThrowsAsync<IOException>(() => DiskCompaction.CompactAsync(_images, image));

        Assert.Equal(before, File.ReadAllBytes(image));
        Assert.False(File.Exists(image + ".compact"));
        Assert.False(File.Exists(image + ".precompact"));
    }

    [RequiresFact(Prerequisite.QemuImg)]
    public async Task A_disk_with_snapshots_an_overlay_or_a_linked_clone_is_refused()
    {
        RequireQemu();
        var image = Path.Combine(_folder, "disk0.qcow2");
        await _images.CreateAsync(image, DiskFormat.Qcow2, 64L << 20, backingFile: null);
        var config = new VmConfig { FolderPath = _folder };
        var disk = new DiskConfig { Id = "disk0", FileName = "disk0.qcow2", Format = DiskFormat.Qcow2 };
        config.Disks.Add(disk);

        Assert.Null(DiskCompaction.WhyNot(config, disk, await _images.GetInfoAsync(image), _ => false));
        Assert.Contains("clone lié lit", DiskCompaction.WhyNot(config, disk, await _images.GetInfoAsync(image), _ => true));

        await _images.CreateOfflineSnapshotAsync(image, "Avant");
        Assert.Contains("instantané", DiskCompaction.WhyNot(config, disk, await _images.GetInfoAsync(image), _ => false));

        disk.LinkedBaseFileName = "../Original/disk0.qcow2";
        Assert.Contains("clone lié", DiskCompaction.WhyNot(config, disk, await _images.GetInfoAsync(image), _ => false));
        disk.LinkedBaseFileName = string.Empty;
        disk.Format = DiskFormat.Raw;
        Assert.Contains("qcow2", DiskCompaction.WhyNot(config, disk, await _images.GetInfoAsync(image), _ => false));
    }
}
