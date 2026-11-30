using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IVmProcedure : IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable
{
	bool IsBootMode { get; set; }

	object CalibrationData { get; set; }

	new bool IsForbidden { get; set; }

	bool IsEnabled { get; set; }

	bool NeedGetAllModulesCallBack { get; set; }

	bool CanModuleSelfExecute { get; }

	bool IsVirtual { get; }

	event EventHandler OnWorkBeginStatusCallBack;

	event EventHandler OnWorkEndStatusCallBack;

	event EventHandler AsyncWorkStatusCallBack;

	void SetInnerModuleIsSelfRuning(bool state);

	void SetIoParams();

	void SaveCalibData();

	void DeleteSelf();

	void DeleteRefrence();
}
