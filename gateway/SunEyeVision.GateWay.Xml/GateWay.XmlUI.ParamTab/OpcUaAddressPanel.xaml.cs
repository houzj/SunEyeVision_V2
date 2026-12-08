using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.GateWay.Localization;
using SunEyeVision.GateWay.Server;

namespace SunEyeVision.GateWay.XmlUI.ParamTab;

/// <summary>
/// OPC UA 调试面板：左侧地址空间浏览树 + 右侧监控列表 + 选中节点 + 状态条。
/// <para>
/// 交互对齐经典 OPC 客户端调试助手：<b>选中左侧节点即刷新右侧列表</b>——
/// 选中的是 Object 就列出其子变量（每个带值/类型/权限/描述），选中的是 Variable 就显示自身一行；
/// Value 可直接编辑并写回服务器。
/// </para>
/// <para>
/// 控件全部为本项目主题样式，不引入 WinForms；这是只读调试视图，
/// 生产配置（数据同步/事件/写入流程）仍走设备页的地址列表。
/// </para>
/// <para>
/// 数据来自 <see cref="GatewaySdkManager"/> 的新增能力：GW_BrowseNodes / GW_ReadNodeInfo /
/// GW_ReadNodeByNodeId / GW_WriteNodeByNodeId（原厂网关无 OPC UA，属新增能力）。
/// </para>
/// </summary>
public partial class OpcUaAddressPanel : UserControl
{
	/// <summary>标准 Objects 节点（i=85），地址空间浏览的根。</summary>
	private const string ObjectsNodeId = "i=85";

	private readonly ObservableCollection<MonitorItem> _items = new ObservableCollection<MonitorItem>();

	/// <summary>当前右侧列表对应的节点，供「刷新值」与写回后回读使用。</summary>
	private string _currentNodeId;

	public OpcUaAddressPanel()
	{
		InitializeComponent();
		monitorGrid.ItemsSource = _items;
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

	#region 浏览树

	private void OnRefreshBrowseClick(object sender, RoutedEventArgs e)
	{
		browseTree.Items.Clear();
		browseElapsed.Text = string.Empty;
		_items.Clear();
		selectedNodeIdBox.Text = string.Empty;
		accessLevelText.Text = string.Empty;
		OnPanelLoaded(sender, e);
	}

	private TreeViewItem CreateNode(string display, string nodeId, string nodeClass)
	{
		TreeViewItem item = new TreeViewItem
		{
			Header = display,
			Tag = nodeId,
			Padding = new Thickness(1, 2, 1, 2)
		};
		// 只有 Object 才可能有子节点，才挂占位并监听展开；
		// Variable 等叶子节点不挂占位，否则界面上会留一个永远展不开的三角。
		if (string.Equals(nodeClass, "Object", StringComparison.OrdinalIgnoreCase))
		{
			item.Items.Add(new TreeViewItem { Header = "…", IsEnabled = false });
			item.Expanded += OnNodeExpanded;
		}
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

	/// <summary>
	/// 选中树节点即刷新右侧列表（对齐调试助手的行为）：
	/// 有子节点就列出子变量，没有子节点就显示自身。
	/// </summary>
	private void OnTreeSelectionChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (!(browseTree.SelectedItem is TreeViewItem item))
		{
			return;
		}
		string nodeId = item.Tag as string;
		if (string.IsNullOrEmpty(nodeId))
		{
			return;
		}
		LoadMonitorForNode(nodeId, item.Header as string);
	}

	private string[] Browse(string nodeId, out string error)
	{
		error = null;
		int moduleId = GetDeviceModuleId(DataContext);
		if (moduleId < 0)
		{
			error = "无设备上下文";
			return null;
		}
		string[] children = null;
		try
		{
			if (GatewaySdkManager.Instance.GW_BrowseNodes((uint)moduleId, nodeId, ref children, ref error) != 0)
			{
				return null;
			}
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return null;
		}
		return children;
	}

	private void LoadChildren(TreeViewItem parent)
	{
		string nodeId = parent.Tag as string;
		if (string.IsNullOrEmpty(nodeId))
		{
			return;
		}
		Stopwatch watch = Stopwatch.StartNew();
		string[] children = Browse(nodeId, out string error);
		watch.Stop();
		browseElapsed.Text = $"{watch.ElapsedMilliseconds} ms";

		if (children == null)
		{
			statusText.Text = "浏览失败";
			statusDetail.Text = DescribeOpcUaError(error, nodeId);
			parent.Items.Add(new TreeViewItem { Header = "…", IsEnabled = false });
			return;
		}

		statusText.Text = "正常";
		statusDetail.Text = $"节点 {nodeId}：{children.Length} 项";

		foreach (string line in children)
		{
			string[] parts = line.Split('\t');
			if (parts.Length < 2)
			{
				continue;
			}
			string nodeClass = parts.Length > 2 ? parts[2] : string.Empty;
			parent.Items.Add(CreateNode(parts[1], parts[0], nodeClass));
		}
	}

	#endregion

	#region 右侧监控列表

	/// <summary>
	/// 选中节点的右侧内容：先尝试取子节点，有子节点则逐行列出（变量行带值/类型/权限/描述）；
	/// 没有子节点说明自身是变量，只显示一行。
	/// </summary>
	private void LoadMonitorForNode(string nodeId, string fallbackName)
	{
		int moduleId = GetDeviceModuleId(DataContext);
		if (moduleId < 0)
		{
			statusText.Text = "无设备上下文";
			return;
		}
		_currentNodeId = nodeId;
		selectedNodeIdBox.Text = nodeId;
		accessLevelText.Text = string.Empty;
		_items.Clear();

		Stopwatch watch = Stopwatch.StartNew();
		string[] children = Browse(nodeId, out string browseError);
		if (children != null && children.Length > 0)
		{
			int added = 0;
			foreach (string line in children)
			{
				string[] parts = line.Split('\t');
				if (parts.Length < 2)
				{
					continue;
				}
				string childNodeId = parts[0];
				string childName = parts[1];
				string nodeClass = parts.Length > 2 ? parts[2] : string.Empty;
				// 只看变量（Object 可能是目录，列进来没有值可看）。
				if (nodeClass.IndexOf("Variable", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				AddRow(moduleId, childNodeId, childName);
				added++;
			}
			watch.Stop();
			if (added > 0)
			{
				browseElapsed.Text = $"{watch.ElapsedMilliseconds} ms";
				statusText.Text = "正常";
				statusDetail.Text = $"节点 {nodeId} 下 {added} 个变量";
				return;
			}
			// 子节点里没有变量：退回显示自身。
			_items.Clear();
		}
		else if (children == null && !string.IsNullOrEmpty(browseError))
		{
			// 浏览失败不阻断：仍尝试按变量显示自身，失败信息在行内体现。
			statusDetail.Text = DescribeOpcUaError(browseError, nodeId);
		}

		AddRow(moduleId, nodeId, fallbackName);
		watch.Stop();
		browseElapsed.Text = $"{watch.ElapsedMilliseconds} ms";
		statusText.Text = "正常";
		statusDetail.Text = $"节点 {nodeId}";
	}

	/// <summary>读一个节点的元数据与当前值，追加为一行。</summary>
	private void AddRow(int moduleId, string nodeId, string fallbackName)
	{
		int valueType = 0;
		int arrayLength = 1;
		string accessLevel = string.Empty;
		string displayName = string.Empty;
		string description = string.Empty;
		string error = null;
		int infoCode = GatewaySdkManager.Instance.GW_ReadNodeInfo((uint)moduleId, nodeId,
			ref valueType, ref arrayLength, ref accessLevel, ref displayName, ref description, ref error);

		string value = string.Empty;
		string readError = null;
		bool readOk = GatewaySdkManager.Instance.GW_ReadNodeByNodeId((uint)moduleId, nodeId, ref value, ref readError) == 0;
		if (!readOk)
		{
			value = string.IsNullOrEmpty(readError) ? "（不可读）" : $"（{DescribeOpcUaError(readError, nodeId)}）";
		}

		_items.Add(new MonitorItem
		{
			NodeId = nodeId,
			Name = string.IsNullOrEmpty(displayName) ? (fallbackName ?? nodeId) : displayName,
			Value = value,
			Type = infoCode == 0 ? DescribeValueType(valueType, arrayLength) : "?",
			AccessLevel = TranslateAccessLevel(accessLevel),
			Description = infoCode == 0 ? description : string.Empty,
			ValueType = valueType,
			ArrayLength = arrayLength,
			Writable = accessLevel.IndexOf("Write", StringComparison.OrdinalIgnoreCase) >= 0
		});
	}

	/// <summary>重新读当前选中节点下的所有行（对应调试助手的 refresh）。</summary>
	private void OnRefreshValuesClick(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(_currentNodeId))
		{
			statusText.Text = "未选中节点";
			statusDetail.Text = "请先在左侧选中一个节点";
			return;
		}
		int moduleId = GetDeviceModuleId(DataContext);
		if (moduleId < 0)
		{
			statusText.Text = "无设备上下文";
			return;
		}
		Stopwatch watch = Stopwatch.StartNew();
		int failed = 0;
		foreach (MonitorItem item in _items)
		{
			string value = string.Empty;
			string error = null;
			if (GatewaySdkManager.Instance.GW_ReadNodeByNodeId((uint)moduleId, item.NodeId, ref value, ref error) == 0)
			{
				item.Value = value;
			}
			else
			{
				item.Value = string.IsNullOrEmpty(error) ? "（不可读）" : $"（{DescribeOpcUaError(error, item.NodeId)}）";
				failed++;
			}
		}
		watch.Stop();
		statusText.Text = failed == 0 ? "正常" : "部分失败";
		statusDetail.Text = $"刷新 {_items.Count} 项，失败 {failed} 项，耗时 {watch.ElapsedMilliseconds} ms";
	}

	/// <summary>
	/// 只读节点（AccessLevel 不含 Write）不允许进入编辑，直接拦下并说明原因，
	/// 避免「编辑完才报错」的体验。
	/// </summary>
	private void OnMonitorBeginningEdit(object sender, DataGridBeginningEditEventArgs e)
	{
		if (e.Row.Item is MonitorItem item && !item.Writable)
		{
			e.Cancel = true;
			statusText.Text = "不可写";
			statusDetail.Text = $"{item.NodeId} 的 AccessLevel={item.AccessLevel}，服务器不允许写";
		}
	}

	/// <summary>Value 单元格编辑提交：按节点数据类型写回服务器，成功后回读确认。</summary>
	private void OnMonitorCellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
	{
		if (e.EditAction != DataGridEditAction.Commit)
		{
			return;
		}
		if (!(e.Row.Item is MonitorItem item) || !(e.EditingElement is TextBox box))
		{
			return;
		}
		if (!item.Writable)
		{
			statusText.Text = "不可写";
			statusDetail.Text = $"{item.NodeId} 的 AccessLevel={item.AccessLevel}，服务器不允许写";
			e.Cancel = true;
			return;
		}
		string newValue = box.Text;
		if (string.Equals(newValue, item.Value, StringComparison.Ordinal))
		{
			return;
		}
		int moduleId = GetDeviceModuleId(DataContext);
		if (moduleId < 0)
		{
			statusText.Text = "无设备上下文";
			return;
		}
		string error = null;
		int code = GatewaySdkManager.Instance.GW_WriteNodeByNodeId((uint)moduleId, item.NodeId,
			newValue, item.ValueType, item.ArrayLength, ref error);
		if (code != 0)
		{
			statusText.Text = "写入失败";
			statusDetail.Text = DescribeOpcUaError(error, item.NodeId);
			// 撤销界面改动，保持与服务器一致。
			e.Cancel = true;
			return;
		}

		// 写成功后回读一次，确认界面值与服务器实际值一致（不假设写入即生效）。
		string actual = string.Empty;
		string readError = null;
		if (GatewaySdkManager.Instance.GW_ReadNodeByNodeId((uint)moduleId, item.NodeId, ref actual, ref readError) == 0)
		{
			item.Value = actual;
			statusText.Text = "写入成功";
			statusDetail.Text = $"{item.NodeId} = {actual}";
		}
		else
		{
			item.Value = newValue;
			statusText.Text = "写入成功（回读失败）";
			statusDetail.Text = readError;
		}
	}

	private void OnMonitorSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (monitorGrid.SelectedItem is MonitorItem item)
		{
			selectedNodeIdBox.Text = item.NodeId;
			accessLevelText.Text = $"{item.Type} · {item.AccessLevel}";
		}
	}

	/// <summary>
	/// 复制当前 NodeId，便于直接粘贴到「新建地址」的节点ID里。
	/// 行内选中时优先复制该行；否则复制左侧选中节点。
	/// </summary>
	private void OnCopyNodeIdClick(object sender, RoutedEventArgs e)
	{
		string nodeId = selectedNodeIdBox.Text;
		if (string.IsNullOrEmpty(nodeId))
		{
			statusText.Text = "无可复制内容";
			statusDetail.Text = "请先在左侧选中节点";
			return;
		}
		try
		{
			Clipboard.SetText(nodeId);
			statusText.Text = "已复制";
			statusDetail.Text = $"{nodeId}（可直接粘贴到新建地址的节点ID）";
		}
		catch (Exception ex)
		{
			statusText.Text = "复制失败";
			statusDetail.Text = ex.Message;
		}
	}

	#endregion

	/// <summary>把 UA 数据类型编号翻成可读名称（含数组标记）。</summary>
	private static string DescribeValueType(int valueType, int arrayLength)
	{
		string name;
		switch (valueType)
		{
			case 1:
				name = "Bool";
				break;
			case 2:
				name = "Int16";
				break;
			case 3:
				name = "UInt16";
				break;
			case 4:
				name = "Int32";
				break;
			case 5:
				name = "UInt32";
				break;
			case 6:
				name = "Float";
				break;
			case 7:
				name = "Double";
				break;
			case 8:
				name = "String";
				break;
			case 9:
				name = "ByteString";
				break;
			default:
				name = "Unknown";
				break;
		}
		// arrayLength：>1 已知元素数；<0 表示数组但长度未知，两者都按数组显示。
		return (arrayLength > 1 || arrayLength < 0) ? name + "[]" : name;
	}

	/// <summary>AccessLevel 原始枚举翻成界面文案（只读/只写/可读可写/无）。</summary>
	private static string TranslateAccessLevel(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return AppLocalizationService.GetLang("RunParam_OpcAccessNone");
		}
		if (string.Equals(raw, "CurrentReadOrWrite", StringComparison.OrdinalIgnoreCase))
		{
			return AppLocalizationService.GetLang("RunParam_OpcAccessReadWrite");
		}
		if (string.Equals(raw, "CurrentRead", StringComparison.OrdinalIgnoreCase))
		{
			return AppLocalizationService.GetLang("RunParam_OpcAccessRead");
		}
		if (string.Equals(raw, "CurrentWrite", StringComparison.OrdinalIgnoreCase))
		{
			return AppLocalizationService.GetLang("RunParam_OpcAccessWrite");
		}
		if (string.Equals(raw, "None", StringComparison.OrdinalIgnoreCase))
		{
			return AppLocalizationService.GetLang("RunParam_OpcAccessNone");
		}
		return raw;
	}

	/// <summary>把底层状态码翻成可操作提示（调试窗口最常见的是「设备没连」）。</summary>
	private static string DescribeOpcUaError(string error, string nodeId)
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
		if (error.IndexOf("BadTypeMismatch", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "数据类型不匹配：节点类型与地址配置的 ValueType 不一致";
		}
		if (error.IndexOf("BadTimeout", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "读取超时：检查网络或服务器负载后重试";
		}
		if (error.IndexOf("BadUserAccessDenied", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "权限不足：服务器拒绝访问该节点（可能只读）";
		}
		return error;
	}

	/// <summary>从 DataContext（CommunicationDevice，位于 FrameworkData）反射取模块号，避免反向依赖。</summary>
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

	/// <summary>监控列表项（对应调试助手的 Name/Value/Type/AccessLevel/Description）。</summary>
	public sealed class MonitorItem : INotifyPropertyChanged
	{
		private string value;

		public string NodeId { get; set; }

		public string Name { get; set; }

		public string Value
		{
			get
			{
				return value;
			}
			set
			{
				if (value != this.value)
				{
					this.value = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
				}
			}
		}

		public string Type { get; set; }

		public string AccessLevel { get; set; }

		public string Description { get; set; }

		public int ValueType { get; set; }

		public int ArrayLength { get; set; }

		/// <summary>服务器 AccessLevel 是否含 CurrentWrite，决定 Value 是否允许编辑。</summary>
		public bool Writable { get; set; }

		public event PropertyChangedEventHandler PropertyChanged;
	}
}
