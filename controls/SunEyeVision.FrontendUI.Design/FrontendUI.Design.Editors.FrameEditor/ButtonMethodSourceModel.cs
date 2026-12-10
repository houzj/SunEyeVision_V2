using System.Collections.Generic;
using System.Linq;
using SunEyeVision.DesignerModifyDataSource;
using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public class ButtonMethodSourceModel : SingleItemDataModel
{
	private object enumEntrysA = null;

	private object methodTypeSources = null;

	private DesignContext _dc;

	private string _strParameter;

	public override object EnumEntrysA
	{
		get
		{
			if (enumEntrysA == null && !string.IsNullOrWhiteSpace(CurSelectedMethodType))
			{
				enumEntrysA = new List<ButtonMethodSourceTreeNode>(from p in MethodSourceHelper.GetButtonMethodSource(DC)
					select new ButtonMethodSourceTreeNode
					{
						DisplayNameA = p.DisplayNameA,
						ParentNode = this,
						HolderTarget = p,
						TypeAFullName = p.TypeA?.FullName
					}).Where((ButtonMethodSourceTreeNode w) => w.TypeAFullName == CurSelectedMethodType);
			}
			return enumEntrysA;
		}
	}

	public override object MethodTypeSources
	{
		get
		{
			if (methodTypeSources == null)
			{
				methodTypeSources = MethodSourceHelper.GetButtonMethodSource(DC);
			}
			return methodTypeSources;
		}
	}

	public override string CurSelectedMethodType
	{
		get
		{
			return base.CurSelectedMethodType;
		}
		set
		{
			if (!(base.CurSelectedMethodType != value))
			{
				return;
			}
			bool flag = !string.IsNullOrEmpty(base.CurSelectedMethodType);
			base.CurSelectedMethodType = value;
			if (flag)
			{
				enumEntrysA = null;
				if (!string.IsNullOrEmpty(CurValueA))
				{
					CurValueA = string.Empty;
				}
				if (!string.IsNullOrEmpty(MothedModuleInfo.CurSelectedModuleFullName))
				{
					MothedModuleInfo.CurSelectedModuleFullName = string.Empty;
					MothedModuleInfo.CurSelectedModuleCommand = string.Empty;
				}
				if (!string.IsNullOrWhiteSpace(ParameterA))
				{
					ParameterA = string.Empty;
				}
			}
		}
	}

	public DesignContext DC
	{
		get
		{
			return _dc;
		}
		set
		{
			_dc = value;
		}
	}

	public string ParameterA
	{
		get
		{
			return _strParameter;
		}
		set
		{
			if (!(_strParameter == value))
			{
				_strParameter = value;
				OnPropertyChanged("ParameterA");
			}
		}
	}

	public ButtonMethodSourceModel(DesignContext dc)
	{
		DC = dc;
	}
}
