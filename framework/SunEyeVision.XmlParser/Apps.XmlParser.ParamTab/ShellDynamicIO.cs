using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本变量行（原厂 ShellDynamicIO，反编译 ShellModuleControl/PyShellModuleControl 同名文件）。
///
/// 体系迁移：本类继承 <see cref="DynamicIO"/>，每行绑定一个真实 <see cref="Core.SevIO"/> 端口
/// （IoDataSource）。行的增删改、类型选择、上下移、删除命令、名称改写全部复用 DynamicIO /
/// <see cref="ShellModuleDynamicIO"/> 体系，不再由参数项自造端口与行集合。
///
/// 保留的脚本特有语义：DisplayValueTypeA 映射（ANNULUS/POLYGON/RECT 与 [] 后缀）、
/// C#/Py 类型白名单差异（由所属容器的 ValueTypes 提供）、ShellInputVarA/ShellOutputVarA。
/// </summary>
public class ShellDynamicIO : DynamicIO
{
	private string _displayValueType;

	private ObservableCollection<string> _shellInputVar = new ObservableCollection<string>();

	private ObservableCollection<string> _shellOutputVar = new ObservableCollection<string>();

	private DelegateCommand _commitCommand;

	/// <summary>原厂 ShellDynamicIO.IoSelectValueTypes：两种脚本的白名单由所属容器下发。</summary>
	public override List<string> IoSelectValueTypes =>
		(GetParentNode() as ShellModuleDynamicIO)?.ValueTypes?.ToList()
		?? new List<string> { "int", "float", "string", "byte", "IMAGE" };

	/// <summary>所属容器（体系节点），用于回写参数与联动显示对象。</summary>
	private ShellModuleDynamicIO OwnerContainer => GetParentNode() as ShellModuleDynamicIO;

	/// <summary>true = 输入变量；由容器的 IsOutput 反推（原厂行本身不持有方向）。</summary>
	public bool IsInput => OwnerContainer?.IsOutput != true;

	/// <summary>
	/// 显示类型：原厂 ROIANNULUS→ANNULUS、ROIPOLYGON→POLYGON、Rect→RECT 映射，
	/// 带 [] 后缀的显示类型写入端口时截掉后缀（原厂 ShellDynamicIO.cs:27-81）。
	/// </summary>
	public string DisplayValueTypeA
	{
		get
		{
			if (string.IsNullOrEmpty(_displayValueType))
			{
				switch (ValueTypeA)
				{
					case "ROIANNULUS":
						_displayValueType = "ANNULUS";
						break;
					case "ROIPOLYGON":
						_displayValueType = "POLYGON";
						break;
					case "Rect":
						_displayValueType = "RECT";
						break;
					default:
						_displayValueType = ValueTypeA;
						break;
				}
			}
			return _displayValueType;
		}
		set
		{
			if (value == _displayValueType)
			{
				return;
			}
			_displayValueType = value;
			OnPropertyChanged("DisplayValueTypeA");
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			switch (value)
			{
				case "ANNULUS":
					ValueTypeA = "ROIANNULUS";
					return;
				case "POLYGON":
					ValueTypeA = "ROIPOLYGON";
					return;
				case "RECT":
					ValueTypeA = "Rect";
					return;
			}
			ValueTypeA = value.Contains("[]") ? value.Substring(0, value.Length - 2) : value;
		}
	}

	/// <summary>
	/// 端口类型：组合类型切换走容器的 ChangeRemoveIO + AddIO（原厂
	/// ShellDynamicIO.ValueTypeA）；其余交给基类 DynamicIO.ValueTypeA 处理 IMAGE 显示对象与
	/// 全局变量解绑。原厂依赖上层 ShellHelper.ChangeRecordObject 的记录对象刷新无法迁移（见报告）。
	/// </summary>
	public override string ValueTypeA
	{
		get => base.ValueTypeA;
		set
		{
			if (string.IsNullOrEmpty(value) || value == IoDataSource?.TypeName)
			{
				return;
			}
			ShellModuleDynamicIO container = OwnerContainer;
			if (container != null && (CombineType.Contains(value) || CombineType.Contains(IoDataSource.TypeName)))
			{
				int index = container.ItemsA.IndexOf(this) + 1;
				container.ChangeRemoveIO(this);
				container.AddIO(NameA, value, index, _displayValueType);
				return;
			}
			base.ValueTypeA = value;
			_displayValueType = value;
			OnPropertyChanged("DisplayValueTypeA");
			OnPropertyChanged("IsShowDisplayCheckBox");
		}
	}

	/// <summary>名称改写：先做脚本标识符校验（原厂 ShellHepler.IsValidIdentifier），再写端口并联动显示对象。</summary>
	public override string NameA
	{
		get => base.NameA;
		set
		{
			if (!ShellScriptParamItemBase.IsValidVariableName(value))
			{
				OnPropertyChanged("NameA");
				return;
			}
			string oldName = base.NameA;
			base.NameA = value;
			if (oldName != base.NameA && IsInput == false)
			{
				OwnerContainer?.UpdateDisplayObjectName(IoDataSource, oldName, base.NameA);
			}
		}
	}

	/// <summary>
	/// 是否显示「显示到图像」勾选框。原厂用 DynamicObjectManager.OutputDisplayDic 的键集合；
	/// 该类型位于上层 controls 程序集（反向引用 XmlParser），XmlParser 无法引用，沿用本仓既有白名单。
	/// </summary>
	public bool IsShowDisplayCheckBox => ShellScriptParamItemBase.DisplayTypeWhitelist.Contains(ValueTypeA);

	/// <summary>
	/// 是否已挂到 [Display] 显示根。原厂用 DynamicObjectManager.AddDisplayObject/RemoveDisplayObject；
	/// 本仓用基类 DynamicIO.AddImageObject/RemoveImageObject（同一套 DynamicObject/Feature 映射），
	/// 并通知所属参数项刷新显示项缓存。
	/// </summary>
	public bool IsDisplayForImage
	{
		get
		{
			if (IoDataSource == null || IoDataSource.Root == null)
			{
				return false;
			}
			ParamRoot root = IoDataSource.Root["[Display]"] as ParamRoot;
			return root?.GetDisplayList()?.OfType<DynamicObject>()
				.Any(item => item.RelateIO == IoDataSource) ?? false;
		}
		set
		{
			if (IoDataSource == null || IsDisplayForImage == value)
			{
				return;
			}
			if (value)
			{
				AddImageObject();
			}
			else
			{
				RemoveImageObject(IoDataSource);
			}
			OwnerContainer?.OwnerParamItem?.RefreshDisplayItems();
			OnPropertyChanged("IsDisplayForImage");
		}
	}

	/// <summary>原厂 ShellDynamicIO.ShellInputVarA：运行期由执行链回填。</summary>
	public ObservableCollection<string> ShellInputVarA
	{
		get
		{
			if (_shellInputVar.Count == 0)
			{
				_shellInputVar.Add(AppLocalizationService.GetLang("Lang_RstEpt"));
			}
			return _shellInputVar;
		}
		set
		{
			if (_shellInputVar != value)
			{
				_shellInputVar = value;
				OnPropertyChanged("ShellInputVarA");
			}
		}
	}

	/// <summary>原厂 ShellDynamicIO.ShellOutputVarA：运行期由执行链回填。</summary>
	public ObservableCollection<string> ShellOutputVarA
	{
		get
		{
			if (_shellOutputVar.Count == 0)
			{
				_shellOutputVar.Add(AppLocalizationService.GetLang("Lang_RstEpt"));
			}
			return _shellOutputVar;
		}
		set
		{
			if (_shellOutputVar != value)
			{
				_shellOutputVar = value;
				OnPropertyChanged("ShellOutputVarA");
			}
		}
	}

	/// <summary>新控件编辑框失焦回写入口（原厂 DynamicIO.TextChangedCommand 已提供，这里补整表落库命令）。</summary>
	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	private void Commit()
	{
		SetParamUnit();
	}

	/// <summary>
	/// 行变化后由容器把 ItemsA 整表回写到 AddInputParam / AddOutputParam
	/// （对应原厂 AndDynamicIO/DataSortField 的 SetParamUnit 模式；脚本格式由容器 WriteIoParams 提供）。
	/// </summary>
	public override int SetParamUnit()
	{
		OwnerContainer?.WriteIoParams();
		return 0;
	}

	/// <summary>
	/// 从已落库的参数文本恢复显示类型：只回填显示串、不触发 ValueTypeA 的端口重建
	/// （端口已由容器 AddIO 按端口类型建好）。原厂加载走 IO 工厂，不经 DisplayValueTypeA 的编辑校验。
	/// </summary>
	internal void AssignDisplayTypeFromStorage(string displayType)
	{
		_displayValueType = displayType ?? string.Empty;
		OnPropertyChanged("DisplayValueTypeA");
	}

	/// <summary>兼容保留的 DisplayIndexA（原 ShellScriptVarItem 行模型字段）。</summary>
	public string DisplayIndexA => IndexA;
}
