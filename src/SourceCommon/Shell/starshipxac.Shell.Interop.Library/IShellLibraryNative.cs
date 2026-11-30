using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.Library;

[ComImport]
[Guid("11a66efa-382e-451a-9234-1e0e12ef3085")]
[CoClass(typeof(ShellLibraryCoClass))]
internal interface IShellLibraryNative : IShellLibrary
{
}
