// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicRunParamConfigPanal.xaml.cs:1-53
//   运行参数配置窗内容面板：把焦点从输入框移出以触发改名；打开「关联模块」多选窗口并接上关闭校验。
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.BaseData;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicRunParamConfigPanal : Control, INotifyPropertyChanged
{
	public DialogHandler EditModulesMethod => EditRelationModules;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public DynamicRunParamConfigPanal()
	{
		InitializeComponent();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		(sender as FrameworkElement).Focus();
	}

	private bool? EditRelationModules(object dataSource)
	{
		DynamicRunParamRelationModulesConfigWin dynamicRunParamRelationModulesConfigWin = new DynamicRunParamRelationModulesConfigWin
		{
			Owner = Window.GetWindow(this)
		};
		dynamicRunParamRelationModulesConfigWin.SetBinding(DynamicRunParamRelationModulesConfigWin.CheckClosingMethodProperty, new Binding("CheckClosing")
		{
			Source = DataContext
		});
		dynamicRunParamRelationModulesConfigWin.DataContext = dataSource;
		return dynamicRunParamRelationModulesConfigWin.ShowDialog();
	}
}
