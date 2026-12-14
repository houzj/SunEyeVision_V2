// 来源：原厂 DataSetModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_IOVar.cs（逐行照搬，仅机械改名）。
// 原厂反编译 legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSetModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_IOVar.cs
// 本仓此前为空壳（自研），导致数据集合行区鼠标滚轮转发缺失——照原厂补齐。
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

public class ButtonSelecter_IOVar : BridgeItemBase
{
	private DelegateCommand<object> _PreviewMouseWheelCommand;

	private bool hasRegistered;

	public ICommand PreviewMouseWheelCommand
	{
		get
		{
			if (_PreviewMouseWheelCommand == null)
			{
				_PreviewMouseWheelCommand = new DelegateCommand<object>((Action<object>)PreviewMouseWheelCommandExcute);
			}
			return (ICommand)_PreviewMouseWheelCommand;
		}
	}

	private void PreviewMouseWheelCommandExcute(object obj)
	{
		_ = hasRegistered;
		ContentControl contentcontrol = null;
		if (obj is ContentControl)
		{
			contentcontrol = obj as ContentControl;
			contentcontrol.PreviewMouseWheel += (object sender, MouseWheelEventArgs e) =>
			{
				MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
				{
					RoutedEvent = UIElement.MouseWheelEvent,
					Source = sender
				};
				contentcontrol.RaiseEvent(e2);
			};
			hasRegistered = true;
		}
	}
}
