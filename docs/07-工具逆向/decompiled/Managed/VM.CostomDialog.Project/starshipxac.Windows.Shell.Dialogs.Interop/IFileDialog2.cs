using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using starshipxac.Shell.Interop;
using starshipxac.Windows.Shell.Interop;

namespace starshipxac.Windows.Shell.Dialogs.Interop;

[ComImport]
[Guid("61744fc7-85b5-4791-a9b0-272276309b13")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IFileDialog2 : IFileDialog, IModalWindow
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetCancelButtonLabel([In][MarshalAs(UnmanagedType.LPWStr)] string pszLabel);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetNavigationRoot([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi);
}
