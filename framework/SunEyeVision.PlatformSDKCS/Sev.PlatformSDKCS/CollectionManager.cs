using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;

namespace SunEyeVision.PlatformSDKCS;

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
		CSevObjectBase.OnProcessExportEndCallBack += CSevObjectBase_OnProcessExportEndCallBack;
	}

	private void CSevObjectBase_OnProcessExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		mErrorCode = processExportEndInfo.nErrorCode;
		mWaitSaveCollectionFlag = true;
	}

	public void ExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportProcess(CSevObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SyncExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		mWaitSaveCollectionFlag = false;
		num = ServerSDKAPI.IMVS_ExportProcess(CSevObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitSaveCollectionFlag);
		if (mErrorCode != 0)
		{
			SevCoreException ex2 = new SevCoreException(mErrorCode);
			mErrorCode = 0;
			throw ex2;
		}
	}

	public void ImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportProcess(CSevObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO? SyncImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		ImvsSdkDefine.IMVS_PROCESS_INFO stProcessInfo = default;
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncImportProcess(CSevObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay, ref stProcessInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return stProcessInfo;
	}

	public void ExportGroup(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportGroupModule(CSevObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SyncExportGroupModule(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncExportGroupModule(CSevObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ImportGroup(uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportGroupModule(CSevObjectBase.mhandle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO ImportIndependentGroup(uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_ImportIndependentGroup(CSevObjectBase.mhandle, nProcessID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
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

	/// <summary>
	/// 带"导出模块文件"复选框的导出对话框。
	/// 原厂 VM.PlatformSDKCS/CollectionManager.cs:177-239 依赖 starshipxac.Shell
	/// （FileSaveDialog / FileTypeFilterCollection / FileDialogCheckBox / ShellFolder）实现；
	/// 本仓无该库等价件，且此重载无调用方（现有调用均走上面的 3 参 OpenExportDialog）。
	/// 产品形态不需要该交互：保留签名并显式抛异常，不自造简化对话框。
	/// </summary>
	public string OpenExportDialog(string fileDes, string filter, out bool exportFlag, string initPath = null)
	{
		exportFlag = false;
		throw new NotImplementedException("带复选框的导出对话框尚未实现（原件依赖未发布的 starshipxac.Shell 库）");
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
