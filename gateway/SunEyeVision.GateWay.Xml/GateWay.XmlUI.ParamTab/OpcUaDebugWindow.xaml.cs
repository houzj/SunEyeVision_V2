using System.Windows;
using SunEyeVision.Wpf.Controls;

namespace SunEyeVision.GateWay.XmlUI.ParamTab;

/// <summary>
/// OPC UA 调试窗口（只读浏览与实时值），统一走项目基础对话框 <see cref="BaseWindow"/>。
/// </summary>
public partial class OpcUaDebugWindow : BaseWindow
{
	public OpcUaDebugWindow()
	{
		InitializeComponent();
	}

	/// <summary>调试面板，供调用方注入设备上下文。</summary>
	public OpcUaAddressPanel Panel => panel;
}
