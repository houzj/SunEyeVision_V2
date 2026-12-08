using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.GateWay.Server;

namespace SunEyeVision.GateWay.XmlUI.ParamTab;

/// <summary>
/// OPC UA 地址区：左侧地址空间浏览树 + 右侧地址/值列表 + 耗时/状态条。
/// <para>
/// 布局与信息结构借鉴经典 OPC 客户端调试助手（Server Browser 树、监控列表、耗时与连接状态），
/// 控件全部使用本项目主题样式，不引入 WinForms 控件，也不改动其它协议的地址页。
/// </para>
/// <para>
/// 数据来自 <see cref="GatewaySdkManager.GW_BrowseNodes"/>（新增能力，原厂网关无 OPC UA）。
/// 浏览按需展开：节点首次展开才请求子节点，避免整个地址空间一次拉完。
/// </para>
/// </summary>
public partial class OpcUaAddressPanel : UserControl
{
	/// <summary>标准 Objects 节点（i=85），地址空间浏览的根。</summary>
	private const string ObjectsNodeId = "i=85";

	public OpcUaAddressPanel()
	{
		InitializeComponent();
		Loaded += OnPanelLoaded;
	}

	private void OnPanelLoaded(object sender, RoutedEventArgs e)
	{
		if (browseTree.Items.Count > 0)
		{
			return;
		}
		TreeViewItem root = CreateNode("Objects", ObjectsNodeId, "Object");
		browseTree.Items.Add(root);
		root.IsExpanded = true;
	}

	private void OnRefreshBrowseClick(object sender, RoutedEventArgs e)
	{
		browseTree.Items.Clear();
		browseElapsed.Text = string.Empty;
		OnPanelLoaded(sender, e);
	}

	private TreeViewItem CreateNode(string display, string nodeId, string nodeClass)
	{
		TreeViewItem item = new TreeViewItem
		{
			Header = display,
			Tag = nodeId,
			Padding = new Thickness(1, 2, 1, 2),
			// 先挂占位子项，展开时才知道要不要真正请求；请求后为空则移除占位。
			Items = { new TreeViewItem { Header = "…", IsEnabled = false } }
		};
		item.Expanded += OnNodeExpanded;
		return item;
	}

	private void OnNodeExpanded(object sender, RoutedEventArgs e)
	{
		if (!(sender is TreeViewItem item))
		{
			return;
		}
		// 占位子项的特征：唯一子项且 Tag 为空。
		if (item.Items.Count == 1 && item.Items[0] is TreeViewItem placeholder && placeholder.Tag == null)
		{
			item.Items.Clear();
			LoadChildren(item);
		}
	}

	private void LoadChildren(TreeViewItem parent)
	{
		string nodeId = parent.Tag as string;
		if (string.IsNullOrEmpty(nodeId))
		{
			return;
		}
		int moduleId = GetDeviceModuleId(DataContext);
		if (moduleId < 0)
		{
			statusText.Text = "无设备上下文";
			return;
		}

		Stopwatch watch = Stopwatch.StartNew();
		string error = null;
		string[] children = null;
		int code;
		try
		{
			code = GatewaySdkManager.Instance.GW_BrowseNodes((uint)moduleId, nodeId, ref children, ref error);
		}
		catch (Exception ex)
		{
			code = -1;
			error = ex.Message;
		}
		watch.Stop();
		browseElapsed.Text = $"{watch.ElapsedMilliseconds} ms";

		if (code != 0 || children == null)
		{
			statusText.Text = "浏览失败";
			statusDetail.Text = DescribeBrowseError(error, nodeId);
			// 保留占位，下次展开可重试。
			parent.Items.Add(new TreeViewItem { Header = "…", IsEnabled = false });
			return;
		}

		statusText.Text = "正常";
		statusDetail.Text = $"节点 {nodeId}：{children.Length} 项";

		foreach (string line in children.OrderBy(x => x))
		{
			string[] parts = line.Split('\t');
			if (parts.Length < 2)
			{
				continue;
			}
			string childNodeId = parts[0];
			string browseName = parts[1];
			string nodeClass = parts.Length > 2 ? parts[2] : string.Empty;
			parent.Items.Add(CreateNode(browseName, childNodeId, nodeClass));
		}
	}

	/// <summary>
	/// 把底层状态码翻成可操作的提示：调试窗口最常见的失败是「设备没连」，原始码 BadConnectionClosed
	/// 对用户没有指导意义。
	/// </summary>
	private static string DescribeBrowseError(string error, string nodeId)
	{
		if (string.IsNullOrEmpty(error))
		{
			return $"节点 {nodeId} 无返回";
		}
		if (error.IndexOf("BadConnectionClosed", StringComparison.OrdinalIgnoreCase) >= 0
			|| error.IndexOf("会话未建立", StringComparison.Ordinal) >= 0
			|| error.IndexOf("BadNotConnected", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "设备未连接：请先打开设备的连接开关，再点「刷新」重试";
		}
		if (error.IndexOf("BadNodeIdUnknown", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return $"节点不存在：{nodeId}";
		}
		if (error.IndexOf("BadTimeout", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "读取超时：检查网络或服务器负载后重试";
		}
		if (error.IndexOf("BadUserAccessDenied", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "权限不足：服务器拒绝访问该节点";
		}
		return error;
	}

	/// <summary>
	/// 从 DataContext（CommunicationDevice，位于 FrameworkData 项目）反射取模块号，
	/// 避免参数页项目反向依赖数据层。
	/// </summary>
	private static int GetDeviceModuleId(object device)
	{
		if (device == null)
		{
			return -1;
		}
		Type type = device.GetType();
		PropertyInfo property = type.GetProperty("nNodeID", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		object value = property != null ? property.GetValue(device) : null;
		if (value == null)
		{
			FieldInfo field = type.GetField("nNodeID", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			value = field?.GetValue(device);
		}
		if (value == null)
		{
			return -1;
		}
		try
		{
			return Convert.ToInt32(value);
		}
		catch
		{
			return -1;
		}
	}
}
