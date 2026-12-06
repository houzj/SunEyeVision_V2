// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicRunParamConfigControl.xaml.cs:1-48
//   运行参数页控件：编辑按钮打开配置窗，并把窗口作为加载进度宿主交给配置数据。
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.BaseData;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicRunParamConfigControl : Control, INotifyPropertyChanged
{
	public DialogHandler EditRunParamMethod => EditRunParam;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public DynamicRunParamConfigControl()
	{
		InitializeComponent();
	}

	private bool? EditRunParam(object dataSource)
	{
		DynamicRunParamConfigWin dynamicRunParamConfigWin = new DynamicRunParamConfigWin
		{
			Owner = Window.GetWindow(this)
		};
		dynamicRunParamConfigWin.DataContext = dataSource;
		if (dataSource is GroupRunParamConfigData groupRunParamConfigData)
		{
			groupRunParamConfigData.RelateControl = dynamicRunParamConfigWin;
			groupRunParamConfigData.AsyncLoadParams();
		}
		return dynamicRunParamConfigWin.ShowDialog();
	}
}
