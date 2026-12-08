using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Nodes;
using WinQEMU.Core.Models;
using WinQEMU.Core.Qemu;

namespace WinQEMU.Core.Tests;

public class OpticalDriveTests
{
    [Fact]
    public void The_drive_is_addressed_through_the_device_query_block_names()
    {
        var answer = JsonNode.Parse("""
            [{"device": "cd1", "qdev": "/machine/peripheral/cd1-dev/cd1-dev.0/legacy[0]"},
             {"device": "cd0", "qdev": "/machine/peripheral/cd0-dev/cd0-dev.0/legacy[0]"},
             {"device": "floppy0"}]
            """);

        Assert.Equal("/machine/peripheral/cd0-dev/cd0-dev.0/legacy[0]", VmSession.DriveHolder(answer, "cd0"));
        Assert.Null(VmSession.DriveHolder(answer, "floppy0"));
        Assert.Null(VmSession.DriveHolder(answer, "cd2"));
        Assert.Null(VmSession.DriveHolder(null, "cd0"));
    }
}

/// <summary>
/// The disc of an ARM machine changed while it runs, against a real qemu-system-aarch64. Skipped when QEMU, or its
/// ARM64 emulator, is not installed.
/// </summary>
[Trait("Category", "Integration")]
public sealed class ArmOpticalDriveTests : IAsyncLifetime
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "winqemu-cd-" + Guid.NewGuid().ToString("N"));
    private string? _emulator;

    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(_folder);
        var installation = (await QemuLocator.DetectAsync()).Installation;
        if (installation?.SupportsArchitecture(GuestArchitecture.Aarch64) == true)
            _emulator = installation.GetSystemBinary(GuestArchitecture.Aarch64);
    }

    public async Task DisposeAsync()
    {
        // The image is still held for a moment after the killed QEMU has exited.
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                Directory.Delete(_folder, true);
                return;
            }
            catch (IOException) when (attempt < 20)
            {
                await Task.Delay(250);
            }
        }
    }

    [Fact]
    public async Task A_disc_in_usb_storage_is_changed_through_the_SCSI_drive_inside_it()
    {
        if (_emulator is null)
            return;
        var first = Path.Combine(_folder, "first.iso");
        var second = Path.Combine(_folder, "second.iso");
        File.WriteAllBytes(first, new byte[2 * 1024 * 1024]);
        File.WriteAllBytes(second, new byte[4 * 1024 * 1024]);

        var listener = new TcpListener(PrivateLoopback.Address, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        // As QemuArgumentBuilder writes an ARM machine's drive: a 'virt' board has no IDE, the disc is usb-storage's.
        var start = new ProcessStartInfo(_emulator)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            ArgumentList =
            {
                "-M", "virt", "-cpu", "cortex-a72", "-display", "none", "-S", "-device", "qemu-xhci",
                "-drive", $"if=none,id={QemuArgumentBuilder.PrimaryCdId},media=cdrom,readonly=on,file={first}",
                "-device", $"usb-storage,drive={QemuArgumentBuilder.PrimaryCdId},id={QemuArgumentBuilder.DeviceIdFor(QemuArgumentBuilder.PrimaryCdId)}",
                "-qmp", $"tcp:{PrivateLoopback.Host}:{port},server=on,wait=off"
            }
        };
        using var qemu = Process.Start(start)!;
        try
        {
            await using var qmp = await QmpClient.ConnectAsync(port, TimeSpan.FromSeconds(20));
            var holder = VmSession.DriveHolder(await qmp.ExecuteAsync("query-block"), QemuArgumentBuilder.PrimaryCdId);

            // The usb-storage device's own id was refused: "Device does not have a block device backend".
            Assert.NotNull(holder);
            Assert.NotEqual(QemuArgumentBuilder.DeviceIdFor(QemuArgumentBuilder.PrimaryCdId), holder);
            await qmp.ExecuteAsync("blockdev-change-medium", new JsonObject { ["id"] = holder, ["filename"] = second, ["format"] = "raw" });

            var blocks = (JsonArray)(await qmp.ExecuteAsync("query-block"))!;
            var drive = blocks.Single(b => (string?)b!["device"] == QemuArgumentBuilder.PrimaryCdId)!;
            Assert.Equal(second, (string?)drive["inserted"]!["file"]);
        }
        finally
        {
            qemu.Kill();
            await qemu.WaitForExitAsync();
        }
    }
}
