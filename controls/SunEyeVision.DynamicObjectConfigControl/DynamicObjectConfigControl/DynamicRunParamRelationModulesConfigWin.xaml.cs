// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DynamicRunParamRelationModulesConfigWin.xaml.cs:1-47
//   关联模块多选窗：确定关闭前按外部给的 CheckClosingMethod 校验勾选数量。
using System;
using System.ComponentModel;
using System.Windows;
using SunEyeVision.PcUi.App.Common;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class DynamicRunParamRelationModulesConfigWin : ConfirmBaseWindow
{
	public static readonly DependencyProperty CheckClosingMethodProperty = DependencyProperty.Register("CheckClosingMethod", typeof(Func<object, bool>), typeof(DynamicRunParamRelationModulesConfigWin), new PropertyMetadata(null));

	public Func<object, bool> CheckClosingMethod
	{
		get
		{
			return (Func<object, bool>)GetValue(CheckClosingMethodProperty);
		}
		set
		{
			SetValue(CheckClosingMethodProperty, value);
		}
	}

	public DynamicRunParamRelationModulesConfigWin()
	{
		InitializeComponent();
		Closing += DynamicRunParamRelationModulesConfigWin_Closing;
	}

	private void DynamicRunParamRelationModulesConfigWin_Closing(object sender, CancelEventArgs e)
	{
		if (DialogResult.HasValue && DialogResult.Value)
		{
			e.Cancel = CheckClosingMethod != null && !CheckClosingMethod(DataContext);
		}
	}
}
