using WinQEMU.Core.Models;

namespace WinQEMU.ViewModels
{
    /// <summary>
    /// A processor of the wizard's processor list: the system made for it (GuestOsCatalog.ArchitecturesOf), shown by the
    /// processor's name ("ARM64", "x86 (i386)"). Whether it is emulated depends on this PC, and is said under the lists.
    /// </summary>
    public sealed record ArchitectureChoice(GuestOsProfile Profile)
    {
        public string Label => GuestArchitectures.Of(Profile.Architecture).Name;
    }
}
