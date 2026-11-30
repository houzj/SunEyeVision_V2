using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IMoudleResultAddition
{
	ICommand CoverLaser3DCommand { get; }

	Visibility TransRange2ProfileVisibility { get; set; }

	bool IsRange2ProfileEnable { get; set; }

	ICommand ValueChangedCommand { get; }

	ICommand ProfileCommand { get; }

	ICommand ImageSettingCommand { get; }

	object SilderRangeRow { get; }

	void ModuleSourceChangedOut(IVmModule module);

	void OnRelatedIOChanged();

	void OnModuleCallBackArrived(int type, object data = null);

	void UpdateShapesWithCallBackData();

	bool CheckUpdateImageView(object data = null);

	void DrawCurModuleUIResult(object displayObj, string shapeType, List<object> shapes);

	bool ActiveUpdateShapes(string type);

	void SelectionChangedOut();

	void BtnImageSettingClick();

	bool UpdateTransRange2ProfileVisibility();

	void SetLaser3DViewDeinit();

	double GetRangeRowInfo(IVmModule module);

	void SetImageDataSource(object image);

	void ShowProfileShape(bool isRestore = true);

	void AddProfileShape(string shapeType, List<object> shapes);
}
