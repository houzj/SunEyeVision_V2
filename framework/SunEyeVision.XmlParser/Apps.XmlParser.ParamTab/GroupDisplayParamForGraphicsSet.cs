using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser;
using DisplayObject = SunEyeVision.XmlParser.Object;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图形收集参数页的一个图形行（原厂 DisplayObjectForGraphicsSetDecorate 的界面部分）。
/// 一行 = 一个叠加显示的图形：名称（可改）+ 类型（固定）+ 关联关系（区域订阅）+ 目标状态订阅。
/// </summary>
public class GraphicsSetDisplayItem : NotifyPropertyChangedBase
{
	private string _name;

	private string _editName;

	private string _relateText;

	internal GraphicsSetDisplayItem()
	{
		RenameCommand = new DelegateCommand(RenameCommandExecute);
		DeleteCommand = new DelegateCommand(() =>
		{
			Owner?.DeleteItem(this);
		});
	}

	public GroupDisplayParamForGraphicsSet Owner { get; internal set; }

	/// <summary>图形名（端口名后缀、显示对象名的基线）。</summary>
	public string Name
	{
		get
		{
			return _name;
		}
		internal set
		{
			if (!string.Equals(_name, value, StringComparison.Ordinal))
			{
				_name = value;
				_editName = value;
				OnPropertyChanged("Name");
				OnPropertyChanged("EditName");
			}
		}
	}

	/// <summary>编辑框里的临时名，失焦时经 <see cref="RenameCommand"/> 生效。</summary>
	public string EditName
	{
		get
		{
			return _editName;
		}
		set
		{
			if (!string.Equals(_editName, value, StringComparison.Ordinal))
			{
				_editName = value;
				OnPropertyChanged("EditName");
			}
		}
	}

	/// <summary>图形类型（point/line/rect/annularsector/text/ellipse），显示用。</summary>
	public string ValueType { get; internal set; }

	/// <summary>关联关系（区域订阅）：选中上游组合端口后整组映射到本图形的输出组合。</summary>
	public ButtonSelecter SourceSelecter { get; internal set; }

	/// <summary>目标状态订阅：可选；为空时模块输出 1。</summary>
	public ButtonSelecter StatusSelecter { get; internal set; }

	/// <summary>
	/// 文本图形的逐特征订阅（原厂 TEXT 的每个特征都是独立输出端口，按参数订阅）。
	/// 非文本图形为空，走 <see cref="SourceSelecter"/> 的整组区域订阅。
	/// </summary>
	public ObservableCollection<ButtonSelecter> FeatureSelecters { get; } = new ObservableCollection<ButtonSelecter>();

	/// <summary>关联关系显示文本（订阅路径）。</summary>
	public string RelateText
	{
		get
		{
			return _relateText;
		}
		set
		{
			if (!string.Equals(_relateText, value, StringComparison.Ordinal))
			{
				_relateText = value;
				OnPropertyChanged("RelateText");
			}
		}
	}

	public bool CanDelete { get; internal set; }

	public ICommand RenameCommand { get; }

	public ICommand DeleteCommand { get; }

	internal DynamicObject DisplayObject { get; set; }

	private void RenameCommandExecute()
	{
		Owner?.RenameItem(this, EditName);
	}
}

/// <summary>
/// 图形收集参数页（原厂 GraphicsSetModuleControl/Apps.XmlParser.ParamTab/GroupDisplayParamForGraphicsSet.cs）。
///
/// 因为原厂基类 GroupDisplayParam 在 DynamicObjectConfigControl 程序集（该程序集引用 XmlParser，
/// 反向引用会成环），这里按同一份取证语义在本程序集内实现：
///   · 显示类型限点/直线/矩形框/扇环形/文本/椭圆（:17-25 AllowType）；
///   · 每加一个图形就按 IoCombination.xml 的对应组合样式建输出端口，
///     端口名 = 模板名 + "_" + 无符号图形名（:157-174 ChangeParamName），
///     并追加 Status_&lt;图形名&gt; 的 int 输出（:80-81）；
///   · 最后把整张端口表写成 UpdateIOData（:86-138 SetIOInfoToModule 同形）。
/// </summary>
public class GroupDisplayParamForGraphicsSet : NameValueItem
{
	/// <summary>原厂允许的图形类型顺序（GroupDisplayParamForGraphicsSet.cs:17-25）。</summary>
	private static readonly ObjectTypeEnum[] AllowType =
	{
		ObjectTypeEnum.point,
		ObjectTypeEnum.line,
		ObjectTypeEnum.rect,
		ObjectTypeEnum.annularsector,
		ObjectTypeEnum.text,
		ObjectTypeEnum.ellipse
	};

	private DelegateCommand _AddCommand;

	private IList<object> _DisplayTypes;

	private ObservableCollection<GraphicsSetDisplayItem> _items;

	private object _selectedType;

	public GroupDisplayParamForGraphicsSet()
	{
		_selectedType = AllowType[0];
	}

	public SevModule Owner
	{
		get
		{
			return (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as SevModule;
		}
	}

	public IList<object> DisplayTypes
	{
		get
		{
			if (_DisplayTypes == null)
			{
				_DisplayTypes = AllowType.Select(p => (object)new Tuple<string, object>(GetDefaultObjectName(p), p)).ToList();
			}
			return _DisplayTypes;
		}
	}

	public object SelectedType
	{
		get
		{
			return _selectedType;
		}
		set
		{
			if (!Equals(_selectedType, value))
			{
				_selectedType = value;
				OnPropertyChanged("SelectedType");
			}
		}
	}

	public ObservableCollection<GraphicsSetDisplayItem> DisplayItemsA
	{
		get
		{
			if (_items == null)
			{
				_items = new ObservableCollection<GraphicsSetDisplayItem>();
				LoadExistingItems();
			}
			return _items;
		}
	}

	public ICommand AddCommand
	{
		get
		{
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand(AddCommandExecute);
			}
			return _AddCommand;
		}
	}

	/// <summary>原厂 GetDefaultObjectName：取枚举成员的 DisplayAttribute.Name。</summary>
	private static string GetDefaultObjectName(ObjectTypeEnum type)
	{
		System.Reflection.FieldInfo field = type.GetType().GetField(type.ToString());
		System.ComponentModel.DataAnnotations.DisplayAttribute attribute =
			field?.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
				.FirstOrDefault() as System.ComponentModel.DataAnnotations.DisplayAttribute;
		string name = attribute?.Name;
		return string.IsNullOrEmpty(name) ? "Shape" : name;
	}

	private void AddCommandExecute()
	{
		SevModule module = Owner;
		if (module == null)
		{
			throw new InvalidOperationException("图形收集参数页不在模块参数树上，无法添加图形");
		}
		if (SelectedType is not ObjectTypeEnum type)
		{
			throw new InvalidOperationException("图形收集未选择图形类型");
		}
		string valueType = type.ToString();
		string combinationStyle = GetCombinationStyle(valueType);
		if (combinationStyle == null)
		{
			throw new NotSupportedException($"图形收集不支持类型 {valueType} 的输出端口（LineAngle/coordinate 不建端口）");
		}

		string baseName = AppLocalizationService.GetLang(GetDefaultObjectName(type));
		string name = GetUniqueName(baseName);
		DynamicObject displayObject = AddDisplayObject(module, type, name);
		List<string> leafNames = AddPorts(module, combinationStyle, valueType, name, out SevIO combinationPort, out SevIO statusPort);

		GraphicsSetDisplayItem item = new GraphicsSetDisplayItem
		{
			Owner = this,
			ValueType = valueType,
			DisplayObject = displayObject,
			StatusSelecter = new ButtonSelecter(this, "int", statusPort.Name),
			CanDelete = true
		};
		if (string.Equals(combinationStyle, "TEXT", StringComparison.Ordinal))
		{
			// 文本：逐特征端口各配一个 float 订阅选择器（原厂按参数方式）。
			foreach (string leafName in leafNames)
			{
				item.FeatureSelecters.Add(new ButtonSelecter(this, "float", leafName));
			}
		}
		else
		{
			item.SourceSelecter = CreateCombinationSelecter(combinationStyle, combinationPort.Name);
		}
		item.Name = name;
		MapFeatures(displayObject, leafNames, statusPort.Name);
		DisplayItemsA.Add(item);
		WriteUpdateIOData();
	}

	internal void DeleteItem(GraphicsSetDisplayItem item)
	{
		SevModule module = Owner;
		if (module == null || item == null)
		{
			return;
		}
		List<string> removed = new List<string>();
		foreach (SevIO port in module.Outputs.Where(p => p != null && p.Name.EndsWith("_" + item.Name, StringComparison.Ordinal)).ToList())
		{
			removed.Add(port.Name);
			module.Outputs.Remove(port);
		}
		if (module.Outputs["Status_" + item.Name] is SevIO status)
		{
			module.Outputs.Remove(status);
		}
		ParamRoot displayRoot = module["[Display]"] as ParamRoot;
		if (displayRoot != null && item.DisplayObject != null)
		{
			displayRoot.GetDisplayList().Remove(item.DisplayObject);
		}
		DisplayItemsA.Remove(item);
		WriteUpdateIOData();
		LogHelper.Info("图形收集删除图形:" + item.Name + "，端口:" + string.Join(",", removed));
	}

	internal void RenameItem(GraphicsSetDisplayItem item, string newName)
	{
		if (item == null || string.IsNullOrWhiteSpace(newName) || string.Equals(newName, item.Name, StringComparison.Ordinal))
		{
			return;
		}
		SevModule module = Owner;
		if (module == null)
		{
			return;
		}
		string oldName = item.Name;
		if (DisplayItemsA.Any(p => p != item && string.Equals(p.Name, newName, StringComparison.Ordinal)))
		{
			// 重名会让端口/映射串在一起，直接拒绝（原厂参数页也按名称唯一）。
			item.EditName = oldName;
			SevMessageBox.Show(AppLocalizationService.GetLang("名称已存在") + ":" + newName, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		try
		{
			foreach (SevIO port in module.Outputs.Where(p => p != null).ToList())
			{
				RenamePort(port, oldName, newName);
			}
			if (item.DisplayObject != null)
			{
				item.DisplayObject.Name = newName;
				MapFeatures(item.DisplayObject, GetLeafNames(module, item.ValueType, newName), "Status_" + newName);
			}
		}
		catch (Exception ex)
		{
			// 端口名有非法字符时 SevIO.Name 会拒绝：改回旧名，避免界面名与端口名不一致。
			foreach (SevIO port in module.Outputs.Where(p => p != null).ToList())
			{
				RenamePort(port, newName, oldName);
			}
			item.EditName = oldName;
			LogHelper.Error("图形收集重命名失败:" + ex.Message);
			SevMessageBox.Show(ex.Message, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		item.Name = newName;
		WriteUpdateIOData();
	}

	private static void RenamePort(SevIO io, string oldName, string newName)
	{
		foreach (SevIO child in io.Children)
		{
			RenamePort(child, oldName, newName);
		}
		io.Name = io.Name.Replace("_" + oldName, "_" + newName).Replace("Status_" + oldName, "Status_" + newName);
	}

	private string GetUniqueName(string baseName)
	{
		string name = baseName;
		int index = 0;
		while (DisplayItemsA.Any(p => string.Equals(p.Name, name, StringComparison.Ordinal)))
		{
			index++;
			name = baseName + index.ToString(CultureInfo.InvariantCulture);
		}
		return name;
	}

	/// <summary>按 IoCombination.xml 的组合样式建端口（组合）或建扁平筛选器端口（TEXT）。</summary>
	private List<string> AddPorts(SevModule module, string combinationStyle, string valueType, string name, out SevIO combinationPort, out SevIO statusPort)
	{
		Combination template = LoadCombinationTemplate(module, combinationStyle);
		Combination clone = template.Clone<Combination>();
		ChangeParamName(clone, name);
		List<string> leafNames;
		if (string.Equals(combinationStyle, "TEXT", StringComparison.Ordinal))
		{
			// 文本：原厂把组合里的每个 Filter 直接加到 Outputs（GroupDisplayParamForGraphicsSet.cs:69-75）。
			foreach (object filter in clone.Filters)
			{
				module.AddIO(filter, module, module.Outputs);
			}
			leafNames = clone.Filters.OfType<Filter>().Select(p => p.Name).ToList();
			combinationPort = null;
		}
		else
		{
			combinationPort = module.AddIO(clone, module, module.Outputs);
			if (combinationPort == null)
			{
				throw new InvalidOperationException($"图形收集建端口失败：组合样式 {combinationStyle}");
			}
			leafNames = combinationPort.GetAllLeafIO().Select(p => p.Name).ToList();
		}
		statusPort = module.Outputs["Status_" + name];
		if (statusPort == null)
		{
			DynamicSevIO statusIo = new DynamicSevIO
			{
				Name = "Status_" + name,
				Root = module,
				Parent = module,
				TypeName = "int"
			};
			module.Outputs.Add(statusIo);
			statusPort = statusIo;
		}
		if (statusPort == null)
		{
			throw new InvalidOperationException("图形收集建状态端口失败:" + name);
		}
		return leafNames;
	}

	private List<string> GetLeafNames(SevModule module, string valueType, string name)
	{
		string style = GetCombinationStyle(valueType);
		if (string.Equals(style, "TEXT", StringComparison.Ordinal))
		{
			return module.Outputs.Where(p => p != null && p.IsLeafNode && p.Name.EndsWith("_" + name, StringComparison.Ordinal)).Select(p => p.Name).ToList();
		}
		SevIO port = module.Outputs.FirstOrDefault(p => p != null && !p.IsLeafNode && p.Name.EndsWith("_" + name, StringComparison.Ordinal));
		return port == null ? new List<string>() : port.GetAllLeafIO().Select(p => p.Name).ToList();
	}

	private static Combination LoadCombinationTemplate(SevModule module, string style)
	{
		string path = Path.Combine(((ISevModule)module).ModuleDir ?? string.Empty, "IoCombination.xml");
		if (!File.Exists(path))
		{
			throw new FileNotFoundException("图形收集缺少组合模板 IoCombination.xml:" + path);
		}
		CombinRoot root = BaseNode.LoadXml(File.ReadAllText(path, Encoding.UTF8)) as CombinRoot;
		Combination template = root?.Items.OfType<Combination>().FirstOrDefault(p => string.Equals(p.Style, style, StringComparison.Ordinal));
		if (template == null)
		{
			throw new InvalidOperationException($"图形收集组合模板缺少样式 {style}（IoCombination.xml）");
		}
		return template;
	}

	/// <summary>端口名加后缀（GroupDisplayParamForGraphicsSet.cs:157-174 同义，递归处理组合与筛选器）。</summary>
	private static void ChangeParamName(object obj, string name)
	{
		if (obj is Combination combination)
		{
			combination.Name = combination.Name + "_" + name;
			foreach (object filter in combination.Filters)
			{
				ChangeParamName(filter, name);
			}
			return;
		}
		if (obj is Filter filter2)
		{
			filter2.Name = filter2.Name + "_" + name;
		}
	}

	/// <summary>
	/// 建显示对象：从 DisplayRoot 复制同类型图形模板的颜色/形状特征，加入模块 [Display] 列表。
	/// 证据：GroupDisplayParam.AddDynamicObject（原厂 :224-260）。
	/// </summary>
	private static DynamicObject AddDisplayObject(SevModule module, ObjectTypeEnum type, string name)
	{
		ParamRoot displayRoot = module["[Display]"] as ParamRoot;
		if (displayRoot == null || displayRoot.CategorysA.Count == 0)
		{
			throw new InvalidOperationException("图形收集模块缺少显示参数根 [Display]（DynamicDisplayParam 未加载）");
		}
		DisplayObject template = DisplayRoot.GetInstance().Items.OfType<DisplayObject>()
			.FirstOrDefault(p => string.Equals(p.TypeA, type.ToString(), StringComparison.Ordinal));
		if (template == null)
		{
			throw new InvalidOperationException("显示模板缺少图形类型:" + type);
		}
		DynamicObject displayObject = new DynamicObject();
		displayObject.SetParentNode(displayRoot.CategorysA.First());
		displayObject.Name = name;
		displayObject.TypeA = type.ToString();
		displayObject.IsDisplayA = true;
		displayObject.okcolorA = template.okcolor;
		displayObject.ngcolorA = template.ngcolor;
		displayObject.hotcolor = template.hotcolor;
		displayObject.opacityA = template.opacity;
		displayObject.linetype = template.linetype;
		displayObject.linewidth = template.linewidth;
		displayObject.Features = new ObservableCollection<FeatureBase>();
		foreach (FeatureBase feature in template.FeaturesB)
		{
			Feature copy = feature.Clone<Feature>();
			copy.SetParentNode(displayObject);
			displayObject.Features.Add(copy);
		}
		displayRoot.GetDisplayList().Add(displayObject);
		return displayObject;
	}

	/// <summary>
	/// 建立特征到端口名的映射（GroupDisplayParamForGraphicsSet.cs:298-315 ChangeMapping 同义）：
	/// 特征名包含在端口叶子名里即取该端口；Status 特征固定取 Status_&lt;图形名&gt;。
	/// </summary>
	private void MapFeatures(DynamicObject displayObject, List<string> leafNames, string statusName)
	{
		if (displayObject == null)
		{
			return;
		}
		foreach (FeatureBase feature in displayObject.Features)
		{
			if (string.Equals(feature.NameA, "Status", StringComparison.OrdinalIgnoreCase))
			{
				feature.MappingA = statusName;
				continue;
			}
			string match = leafNames.FirstOrDefault(p => p.IndexOf(feature.NameA, StringComparison.OrdinalIgnoreCase) >= 0);
			if (!string.IsNullOrEmpty(match))
			{
				feature.MappingA = match;
			}
		}
		displayObject.InitSevIOs();
	}

	/// <summary>
	/// 组合订阅选择器：下拉枚举用上游组合树，选中后整组关联到本图形的输出组合端口。
	/// 证据：Relate.xml 的「按区域」分支（RadioSelecter RelateWay=0 → Region 用组合订阅）。
	/// </summary>
	private ButtonSelecter CreateCombinationSelecter(string style, string portName)
	{
		ButtonSelecter selecter = new ButtonSelecter
		{
			Name = portName,
			AccessModeA = "O"
		};
		selecter.SetParentNode(this);
		selecter.DropOpenSetterA = new Setter
		{
			TargetNameA = "EnumEntrys",
			OperationNameA = "GetFrontCombinationTreeOperation",
			OperationParamsA = style
		};
		selecter.DropOpenSetterA.SetParentNode(selecter);
		Setter setter = new Setter
		{
			OperationNameA = "SetCombinationSourceOperation",
			OperationParamsA = portName
		};
		setter.SetParentNode(selecter);
		Trigger trigger = new Trigger
		{
			Property = "CurValue",
			SettersA = new ObservableCollection<object> { setter }
		};
		trigger.SetParentNode(selecter);
		selecter.TriggersA = new ObservableCollection<object> { trigger };
		Setter initer = new Setter
		{
			TargetNameA = "CurValue",
			OperationNameA = "GetSelectedCombinationOperation",
			OperationParamsA = portName
		};
		initer.SetParentNode(selecter);
		selecter.InitersA = new ObservableCollection<object> { initer };
		return selecter;
	}

	/// <summary>显示类型 -> 组合样式（GroupDisplayParamForGraphicsSet.cs:140-155）。</summary>
	private static string GetCombinationStyle(string valueType)
	{
		switch (valueType)
		{
			case "rect":
				return "ROIBOX";
			case "line":
				return "LINE";
			case "text":
				return "TEXT";
			case "point":
				return "POINT";
			case "circle":
				return "CIRCLE";
			case "annularsector":
				return "ROIANNULUS";
			case "ellipse":
				return "ELLIPSE";
			case "LineAngle":
			case "coordinate":
				return null;
			default:
				throw new InvalidOperationException($"图形收集不支持的图形类型 \"{valueType}\"");
		}
	}

	/// <summary>整表写回 UpdateIOData（格式同工具侧 GraphicsSetLogic.Serialize，两处必须一致）。</summary>
	internal void WriteUpdateIOData()
	{
		SevModule module = Owner;
		if (module == null)
		{
			return;
		}
		List<string> rows = new List<string>();
		foreach (GraphicsSetDisplayItem item in DisplayItemsA)
		{
			string portType = GetCombinationStyle(item.ValueType) ?? string.Empty;
			List<string> leaves = GetLeafNames(module, item.ValueType, item.Name);
			if (leaves.Count == 0)
			{
				continue;
			}
			string type = string.Equals(portType, "TEXT", StringComparison.Ordinal) ? "TEXT" : FindPortType(module, leaves);
			StringBuilder builder = new StringBuilder(type);
			foreach (string leaf in leaves)
			{
				builder.Append(',').Append(leaf).Append('/').Append(FindLeafType(module, leaf));
			}
			builder.Append(",Status_").Append(item.Name).Append("/int");
			rows.Add(builder.ToString());
		}
		string text = rows.Count == 0 ? "Clear" : string.Join(";", rows);
		module.Params["UpdateIOData"] = text;
	}

	private static string FindPortType(SevModule module, List<string> leaves)
	{
		foreach (SevIO port in module.Outputs)
		{
			if (port == null || port.IsLeafNode || port.Children.Count != leaves.Count)
			{
				continue;
			}
			bool match = true;
			for (int i = 0; i < leaves.Count; i++)
			{
				if (!string.Equals(port.Children[i].Name, leaves[i], StringComparison.Ordinal))
				{
					match = false;
					break;
				}
			}
			if (match)
			{
				return port.TypeName;
			}
		}
		throw new InvalidOperationException("图形收集找不到图形输出组合端口:" + string.Join(",", leaves));
	}

	private static string FindLeafType(SevModule module, string leafName)
	{
		foreach (SevIO port in module.Outputs)
		{
			if (port == null)
			{
				continue;
			}
			foreach (SevIO leaf in port.GetAllLeafIO())
			{
				if (string.Equals(leaf.Name, leafName, StringComparison.Ordinal))
				{
					return leaf.TypeName;
				}
			}
		}
		return "float";
	}

	/// <summary>从已有 UpdateIOData 恢复行（方案重开时端口已不存在，只恢复可编辑的行模型）。</summary>
	private void LoadExistingItems()
	{
		SevModule module = Owner;
		if (module == null || !TryGetModuleParam("UpdateIOData", out string raw) || string.IsNullOrWhiteSpace(raw) || raw == "Clear")
		{
			return;
		}
		foreach (string row in raw.Split(';'))
		{
			string[] tokens = row.Split(',');
			if (tokens.Length < 3)
			{
				LogHelper.Error("图形收集 UpdateIOData 行格式非法:" + row);
				continue;
			}
			string status = tokens[tokens.Length - 1];
			if (!status.StartsWith("Status_", StringComparison.Ordinal))
			{
				continue;
			}
			string name = status.Substring("Status_".Length, status.IndexOf('/') - "Status_".Length);
			string valueType = tokens[0] == "TEXT" ? "text" : StyleToValueType(tokens[0]);
			ParamRoot displayRoot = module["[Display]"] as ParamRoot;
			DynamicObject displayObject = displayRoot?.GetDisplayList().OfType<DynamicObject>()
				.FirstOrDefault(p => string.Equals(p.NameA, name, StringComparison.Ordinal));
			GraphicsSetDisplayItem item = new GraphicsSetDisplayItem
			{
				Owner = this,
				ValueType = valueType,
				DisplayObject = displayObject,
				CanDelete = true,
				StatusSelecter = new ButtonSelecter(this, "int", "Status_" + name)
			};
			if (string.Equals(tokens[0], "TEXT", StringComparison.Ordinal))
			{
				for (int t = 1; t < tokens.Length - 1; t++)
				{
					item.FeatureSelecters.Add(new ButtonSelecter(this, "float", tokens[t].Split('/')[0]));
				}
			}
			else if (module.Outputs[tokens[1].Split('/')[0]] is SevIO combinationPort)
			{
				item.SourceSelecter = CreateCombinationSelecter(tokens[0], combinationPort.Name);
			}
			else
			{
				// 方案重开时动态端口不在（引擎侧不持久化动态端口），只恢复行模型，订阅需重配。
				LogHelper.Info("图形收集恢复行时未找到端口:" + tokens[1]);
			}
			item.Name = name;
			_items.Add(item);
		}
	}

	private bool TryGetModuleParam(string key, out string value)
	{
		value = null;
		SevModule module = Owner;
		if (module == null)
		{
			return false;
		}
		IParamsConfig config = GetModuleTagInfo();
		if (config == null)
		{
			return false;
		}
		value = ((IUserStringData)config)[key];
		return value != null;
	}

	private static string StyleToValueType(string style)
	{
		switch (style)
		{
			case "ROIBOX":
				return "rect";
			case "LINE":
				return "line";
			case "POINT":
				return "point";
			case "CIRCLE":
				return "circle";
			case "ROIANNULUS":
				return "annularsector";
			case "ELLIPSE":
				return "ellipse";
			default:
				return "point";
		}
	}
}
