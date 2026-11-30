using System;
using System.Collections;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.BaseInterface;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IVmModule : IVmFrameBase, IParent, IDisposable
{
	string ModuleTypeName { get; }

	IVmModuleSet Root { get; }

	IUserData UserData { get; }

	IUserData InnerUserData { get; }

	IParamsConfig Params { get; }

	uint ID { get; set; }

	IList PreModules { get; }

	IList NextModules { get; }

	IList FrontModules { get; }

	bool ConfigAvailable { get; }

	bool IsActive { get; set; }

	bool ConfigCheck { get; }

	string ModuleDir { get; }

	IList Inputs { get; }

	IList Outputs { get; }

	bool? IsReady { get; }

	bool IsForbidden { get; set; }

	uint ExecuteCount { get; set; }

	int SubscribeCount { get; set; }

	bool IsGlobalModu { get; }

	bool IsDynamicModu { get; }

	bool NeedConfirm { get; }

	bool IsOnDispose { get; }

	int MaxConnecion { get; }

	IList SourceIndexs { get; }

	IList TargetIndexs { get; }

	object Position { get; set; }

	bool? IsLoadFailed { get; set; }

	uint ModuleType { get; }

	string GUID { get; }

	string FullGUID { get; }

	event EventHandler ModuleResultCallBackArrived;

	event EventHandler AsyncModuleResultCallBackArrived;

	event EventHandler ModuleParamChanged;

	void ModulePaste(object moduMap);

	void AutoLinkData(IVmModule source);

	bool SpModuleCheck(object objParam = null);

	bool PasteParam(object copyInfo);

	void OnPropertyChanged(string propertyName = null);

	void RebuildLeafIODictionary();

	void InitDynamicIO();

	bool IsExistName(string name);
}
