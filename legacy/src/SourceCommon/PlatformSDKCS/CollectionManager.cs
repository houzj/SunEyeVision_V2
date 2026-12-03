using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceCommon.Shell.Shell;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 集合类导入导出管理（流程、Group）
/// </summary>
public class CollectionManager
{
	/// <summary>
	/// 保存通知标志
	/// </summary>
	private bool mWaitSaveCollectionFlag;

	private int mErrorCode;

	public CollectionManager()
	{
		CVmObjectBase.OnProcessExportEndCallBack += CVmObjectBase_OnProcessExportEndCallBack;
	}

	private void CVmObjectBase_OnProcessExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		mErrorCode = processExportEndInfo.nErrorCode;
		mWaitSaveCollectionFlag = true;
	}

	public void ExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportProcess(CVmObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public void SyncExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		mWaitSaveCollectionFlag = false;
		num = ServerSDKAPI.IMVS_ExportProcess(CVmObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitSaveCollectionFlag);
		if (mErrorCode != 0)
		{
			VmException ex2 = new VmException(mErrorCode);
			mErrorCode = 0;
			throw ex2;
		}
	}

	public void ImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportProcess(CVmObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO? SyncImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		ImvsSdkDefine.IMVS_PROCESS_INFO stProcessInfo = default;
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncImportProcess(CVmObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay, ref stProcessInfo);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return stProcessInfo;
	}

	public void ExportGroup(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public void SyncExportGroupModule(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public void ImportGroup(uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportGroupModule(CVmObjectBase.mhandle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO ImportIndependentGroup(uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_ImportIndependentGroup(CVmObjectBase.mhandle, nProcessID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return pstModuleInfo;
	}

	public string OpenExportDialog(string fileDes, string filter, string initPath = null)
	{
		string text = initPath;
		if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
		{
			return null;
		}
		using (SaveFileDialog saveFileDialog = new SaveFileDialog())
		{
			string text2 = AppLocalizationService.GetLang("导出");
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				text2 += " ";
			}
			text2 += AppLocalizationService.GetLang(fileDes);
			saveFileDialog.Title = text2;
			saveFileDialog.Filter = AppLocalizationService.GetLang(fileDes) + filter;
			if (text != null && Directory.Exists(text))
			{
				saveFileDialog.InitialDirectory = text;
			}
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return null;
			}
			try
			{
				text = saveFileDialog.FileName;
			}
			catch (Exception ex)
			{
				LogHelper.Error("Export error: " + ex.Message);
				return null;
			}
		}
		return text;
	}

	public string OpenExportDialog(string fileDes, string filter, out bool exportFlag, string initPath = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_008c: Expected Obj, but got Unknown
		//IL_0092: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		string text = initPath;
		exportFlag = false;
		if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
		{
			return null;
		}
		FileSaveDialog val = new FileSaveDialog();
		try
		{
			string text2 = AppLocalizationService.GetLang("导出");
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				text2 += " ";
			}
			text2 += AppLocalizationService.GetLang(fileDes);
			((FileDialogBase)val).Title = text2;
			FileTypeFilterCollection val2 = new FileTypeFilterCollection();
			((Collection<FileTypeFilter>)val2).Add(new FileTypeFilter(AppLocalizationService.GetLang(fileDes), filter));
			((FileSaveDialogBase)val).FileTypeFilters = val2;
			((FileSaveDialogBase)val).DefaultFileExtension = filter;
			if (text != null && Directory.Exists(text))
			{
				((FileDialogBase)val).InitialFolder = new ShellFolder(ShellItem.FromParsingName(text));
			}
			FileDialogCheckBox val3 = new FileDialogCheckBox("11", "导出模块文件", false);
			((Collection<FileDialogControl>)(object)((FileDialogBase)val).Controls).Add((FileDialogControl)(object)val3);
			if ((int)val.Show() != 1)
			{
				return null;
			}
			try
			{
				text = val.ShellFile.Path;
				exportFlag = val3.IsChecked;
			}
			catch (Exception ex)
			{
				LogHelper.Error("Export error: " + ex.Message);
				return null;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return text;
	}

	public string OpenExportDialogNotifyError(string fileDes, string filter, string initPath = null)
	{
		string text = initPath;
		if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
		{
			return null;
		}
		using (SaveFileDialog saveFileDialog = new SaveFileDialog())
		{
			string text2 = AppLocalizationService.GetLang("导出");
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				text2 += " ";
			}
			text2 += AppLocalizationService.GetLang(fileDes);
			saveFileDialog.Title = text2;
			saveFileDialog.Filter = AppLocalizationService.GetLang(fileDes) + filter;
			if (text != null && Directory.Exists(text))
			{
				saveFileDialog.InitialDirectory = text;
			}
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return null;
			}
			try
			{
				text = saveFileDialog.FileName;
			}
			catch (Exception ex)
			{
				LogHelper.Error("Export error: " + ex.Message);
				throw ex;
			}
		}
		return text;
	}

	public string OpenImportDialog(string fileDes, string filter, string initPath = null)
	{
		string text = initPath;
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.CheckFileExists = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.Multiselect = false;
			if (text != null && Directory.Exists(text))
			{
				openFileDialog.InitialDirectory = text;
			}
			string text2 = AppLocalizationService.GetLang("导入");
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				text2 += " ";
			}
			text2 += AppLocalizationService.GetLang(fileDes);
			openFileDialog.Title = text2;
			openFileDialog.Filter = AppLocalizationService.GetLang(fileDes) + filter;
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return null;
			}
			try
			{
				text = openFileDialog.FileName;
			}
			catch (Exception ex)
			{
				LogHelper.Error("Import error: " + ex.Message);
				return null;
			}
		}
		return text;
	}
}
