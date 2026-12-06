// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/IRelateControl.cs:1-10
//   运行参数配置窗与加载进度对话的接缝：显示/关闭进度、设置进度值。
namespace SunEyeVision.DynamicObjectConfigControl;

public interface IRelateControl
{
	void ShowProgressDialog(string msg);

	void CloseProgressDialog();

	void SetProgressValue(int value);
}
