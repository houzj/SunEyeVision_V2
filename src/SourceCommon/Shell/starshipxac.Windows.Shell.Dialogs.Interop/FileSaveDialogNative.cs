using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

[ComImport]
[Guid("84bccd23-5fde-4cdb-aea4-af64b83d78ab")]
[CoClass(typeof(FileSaveDialogCoClass))]
internal interface FileSaveDialogNative : IFileSaveDialog, IFileDialog2, IFileDialog, IModalWindow
{
}
