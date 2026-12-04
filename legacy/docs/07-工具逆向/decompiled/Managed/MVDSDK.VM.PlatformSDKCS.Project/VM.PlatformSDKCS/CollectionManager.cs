using System;
using System.IO;
using System.Windows.Forms;
using Apps.Localization;
using Apps.Log;
using Hik.Util;

namespace VM.PlatformSDKCS;

public class CollectionManager
{
	private bool mWaitSaveCollectionFlag;

	public CollectionManager()
	{
		CVmObjectBase.OnProcessExportEndCallBack += CVmObjectBase_OnProcessExportEndCallBack;
	}

	private void CVmObjectBase_OnProcessExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		mWaitSaveCollectionFlag = true;
	}

	public void ExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportProcess(CVmObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncExportProcess(uint nProcessId, string strPath, string strPassword)
	{
		int num = -536870657;
		mWaitSaveCollectionFlag = false;
		num = ServerSDKAPI.IMVS_ExportProcess(CVmObjectBase.mhandle, nProcessId, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
		ServerSDKManager.serverSDKManager.mModuleManager.ParamSeted = false;
		SyncWaitor.Wait(ref mWaitSaveCollectionFlag);
	}

	public void ImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportProcess(CVmObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_PROCESS_INFO? SyncImportProcess(string strPath, string strPassword, uint nIsIgnoreGlobal, uint nIdAllocateWay)
	{
		ImvsSdkDefine.IMVS_PROCESS_INFO stProcessInfo = default;
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncImportProcess(CVmObjectBase.mhandle, strPath, strPassword, nIsIgnoreGlobal, nIdAllocateWay, ref stProcessInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stProcessInfo;
	}

	public void ExportGroup(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SyncExportGroupModule(uint nGroupId, uint nGroupLevel, string strPath, string strPassword)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SyncExportGroupModule(CVmObjectBase.mhandle, nGroupId, nGroupLevel, strPath, strPassword);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ImportGroup(uint nProcessID, uint nGroupID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_ImportGroupModule(CVmObjectBase.mhandle, nProcessID, nGroupID, strPath, strPassword, nIdAllocateWay);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO ImportIndependentGroup(uint nProcessID, string strPath, string strPassword, uint nIdAllocateWay)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo = default;
		num = ServerSDKAPI.IMVS_ImportIndependentGroup(CVmObjectBase.mhandle, nProcessID, strPath, strPassword, nIdAllocateWay, ref pstModuleInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return pstModuleInfo;
	}

	public string OpenExportDialog(string fileDes, string filter, string initPath = null)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog();
		string text = AppLocalizationService.GetLang("导出");
		if (AppLocalizationService.GetLang("Language") == "English")
		{
			text += " ";
		}
		text += AppLocalizationService.GetLang(fileDes);
		saveFileDialog.Title = text;
		saveFileDialog.Filter = AppLocalizationService.GetLang(fileDes) + filter;
		if (initPath != null && Directory.Exists(initPath))
		{
			saveFileDialog.InitialDirectory = initPath;
		}
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return null;
		}
		try
		{
			return saveFileDialog.FileName;
		}
		catch (Exception ex)
		{
			LogHelper.Error("Export error: " + ex.Message);
			return null;
		}
	}

	public string OpenImportDialog(string fileDes, string filter, string initPath = null)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.CheckPathExists = true;
		openFileDialog.Multiselect = false;
		if (initPath != null && Directory.Exists(initPath))
		{
			openFileDialog.InitialDirectory = initPath;
		}
		string text = AppLocalizationService.GetLang("导入");
		if (AppLocalizationService.GetLang("Language") == "English")
		{
			text += " ";
		}
		text += AppLocalizationService.GetLang(fileDes);
		openFileDialog.Title = text;
		openFileDialog.Filter = AppLocalizationService.GetLang(fileDes) + filter;
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return null;
		}
		try
		{
			return openFileDialog.FileName;
		}
		catch (Exception ex)
		{
			LogHelper.Error("Import error: " + ex.Message);
			return null;
		}
	}
}
