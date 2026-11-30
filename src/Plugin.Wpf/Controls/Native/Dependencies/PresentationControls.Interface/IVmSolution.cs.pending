using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IVmSolution : IChildren, IZoomIndex
{
	object this[string sub] { get; }

	bool IsRunning { get; }

	bool ContinuousRunEnable { get; }

	bool GloalScriptContinusRunEnable { get; set; }

	bool IsContinuousSelfExecute { get; set; }

	bool IsLoading { get; }

	bool IsSaving { get; }

	bool IsSolutionModified { get; }

	string SolutionPath { get; }

	bool IsTakeOver { get; }

	IntPtr BaseHandle { get; }

	bool IsIgnoreGlobalModule { get; set; }

	object CustomModule { get; set; }

	bool IsClearLastExecuteResult { get; set; }

	bool IsOpenSetValueToDisplay { get; set; }

	bool IsSubscribeInWindow { get; set; }

	event EventHandler OnGlobalCameraModuleRenamedEvent;

	event EventHandler OnModuleAddedEvent;

	event EventHandler ModuleActionEvnetChangedCallBack;

	event EventHandler<EventArgs> OnCameraConnectStatusCallBackEvent;

	event EventHandler<EventArgs> OnCommunicationStatusCallBackEvent;

	object GetObjectByGUIDPath(string sub);

	void Import(string path, string password);

	void SetServerReadyEvent();

	void Import(string path);

	void Export(string path, string password = null, bool bDisplayProgress = true);

	void ExportAs(string path, string password = null, bool bDisplayProgress = true);

	void CreatNewInstance();

	IVmProcedure CreateProcedure();

	List<string> GetAllModulePathList();

	List<IVmModule> GetAllModule();

	void ResetAllModulesCallBackStatus();

	void CloseAllModulesCallBack();

	bool CheckBeforeRun(ref string message);

	void InvokeModuleAddedEvent(IVmModule module);

	void OnModuleActionChanged(string actionName, string moduleName, string newModuleName);

	IVmProcedure LoadProcedure(string strPath, string strPassword = null, object calibData = null);

	void DisplayProgress(string message);

	void CloseProgress();

	bool IsModuleTypeLoaded(string moduleType);

	void InvokeGlobalCameraModuleAddedOrDeleted(IVmModule module, int type, object arsg);
}
