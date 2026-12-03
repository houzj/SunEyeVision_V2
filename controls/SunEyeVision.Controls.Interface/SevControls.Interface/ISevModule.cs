using System;
using System.Collections;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.Controls.Interface;

public interface ISevModule : ISevFrameBase, IParent, IDisposable
{
	string ModuleTypeName { get; }

	ISevModuleSet Root { get; }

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

	void AutoLinkData(ISevModule source);

	bool SpModuleCheck(object objParam = null);

	bool PasteParam(object copyInfo);

	void OnPropertyChanged(string propertyName = null);

	void RebuildLeafIODictionary();

	void InitDynamicIO();

	bool IsExistName(string name);
}
