using System.Collections.ObjectModel;

namespace SunEyeVision.ModuleParamTool;

public class SevModuleTreeNode : NotifyPropertyChanged
{
	private uint moduleID;

	private uint procedureID;

	private string moduleName;

	private string moduleFullName;

	private SevModuleTreeNode parentNode;

	private ObservableCollection<SevModuleTreeNode> childrenNodes;

	public uint ModuleID
	{
		get
		{
			return moduleID;
		}
		set
		{
			moduleID = value;
			OnPropertyChanged("ModuleID");
		}
	}

	public uint ProcedureID
	{
		get
		{
			return procedureID;
		}
		set
		{
			procedureID = value;
			OnPropertyChanged("ProcedureID");
		}
	}

	public string ModuleName
	{
		get
		{
			return moduleName;
		}
		set
		{
			moduleName = value;
			OnPropertyChanged("ModuleName");
		}
	}

	public string ModuleFullName
	{
		get
		{
			return moduleFullName;
		}
		set
		{
			moduleFullName = value;
			OnPropertyChanged("ModuleFullName");
		}
	}

	public SevModuleTreeNode ParentNode
	{
		get
		{
			return parentNode;
		}
		set
		{
			parentNode = value;
			OnPropertyChanged("ParentNode");
		}
	}

	public ObservableCollection<SevModuleTreeNode> ChildrenNodes
	{
		get
		{
			if (childrenNodes == null)
			{
				childrenNodes = new ObservableCollection<SevModuleTreeNode>();
			}
			return childrenNodes;
		}
		set
		{
			childrenNodes = value;
			OnPropertyChanged("ChildrenNodes");
		}
	}
}
