// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupCommunicationParam.cs:1-51
//   流程「通信参数」页的桥接节点：初始化时把桥接对象（ProcedureCommDynamicIO）按引擎参数还原，
//   并把面板内容控件的滚轮事件转发到内容自身，保证页内滚动可用。
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupCommunicationParam : BridgeItemBase
{
	private DelegateCommand<object> _PreviewMouseWheelCommand = null;

	public ICommand PreviewMouseWheelCommand
	{
		get
		{
			if (_PreviewMouseWheelCommand == null)
			{
				_PreviewMouseWheelCommand = new DelegateCommand<object>(PreviewMouseWheelCommandExcute);
			}
			return _PreviewMouseWheelCommand;
		}
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		if (BridgeObjA != null)
		{
			(BridgeObjA as ProcedureCommDynamicIO).InitSource();
		}
	}

	private void PreviewMouseWheelCommandExcute(object obj)
	{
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
		}
	}
}
