using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.XmlParser.UIData;

namespace SunEyeVision.XmlUi.ParamTabControl.ParamTabUI.SubUI.ExportAlgorithm;

public class EaSevModuleTreeNode : SevModuleTreeNode
{
	private bool isEnableSetInputROI = true;

	private bool isEnableExport;

	private int moduleType;

	private EaSevModuleTreeNode parentNode;

	private ObservableCollection<EaSevModuleTreeNode> childrenNodes;

	public new EaSevModuleTreeNode ParentNode
	{
		get
		{
			return parentNode;
		}
		set
		{
			SetProperty(ref parentNode, value, "ParentNode");
		}
	}

	public new ObservableCollection<EaSevModuleTreeNode> ChildrenNodes
	{
		get
		{
			return childrenNodes;
		}
		set
		{
			SetProperty(ref childrenNodes, value, "ChildrenNodes");
		}
	}

	public int ModuleType
	{
		get
		{
			return moduleType;
		}
		set
		{
			SetProperty(ref moduleType, value, "ModuleType");
		}
	}

	public bool IsEnableSetInputROI
	{
		get
		{
			return isEnableSetInputROI;
		}
		set
		{
			SetProperty(ref isEnableSetInputROI, value, "IsEnableSetInputROI");
		}
	}

	public bool IsEnableExport
	{
		get
		{
			return isEnableExport;
		}
		set
		{
			SetProperty(ref isEnableExport, value, "IsEnableExport");
		}
	}

	protected override void SetIsChecked(bool? value, bool checkedChildren, bool checkedParent)
	{
		if (isSelected == value)
		{
			return;
		}
		isSelected = value;
		if (checkedChildren && value.HasValue && childrenNodes != null)
		{
			foreach (EaSevModuleTreeNode childrenNode in childrenNodes)
			{
				if (childrenNode.IsEnableBySevModule())
				{
					childrenNode.SetIsChecked(value, checkedChildren: true, checkedParent: false);
				}
			}
		}
		if (checkedParent && ParentNode != null)
		{
			bool? flag = null;
			List<EaSevModuleTreeNode> list = ParentNode.ChildrenNodes.Where((EaSevModuleTreeNode c) => c.IsEnableBySevModule()).ToList();
			for (int num = 0; num < Enumerable.Count(list); num++)
			{
				bool? flag2 = list[num].IsSelected;
				if (num == 0)
				{
					flag = flag2;
				}
				else if (flag != flag2)
				{
					flag = null;
				}
			}
			ParentNode.SetIsChecked(flag, checkedChildren: false, checkedParent: true);
		}
		OnPropertyChanged("IsSelected");
	}
}
