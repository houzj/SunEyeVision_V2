using System;
using System.Collections.ObjectModel;

namespace SunEyeVision.ModuleParamTool;

public class SevIoTreeNode : NotifyPropertyChanged
{
	private string curValue;

	private object objectValue;

	private string curName;

	private string curShowName;

	private string algorithmParamValue;

	private string paramExpression;

	private string vmModuleClassName;

	private SevIoTreeNode parentNode;

	private ObservableCollection<SevIoTreeNode> childrenNodes;

	public string CurValue
	{
		get
		{
			return curValue;
		}
		set
		{
			curValue = value;
			OnPropertyChanged("CurValue");
		}
	}

	public object ObjectValue
	{
		get
		{
			return objectValue;
		}
		set
		{
			objectValue = value;
			OnPropertyChanged("ObjectValue");
		}
	}

	public string CurName
	{
		get
		{
			return curName;
		}
		set
		{
			curName = value;
			OnPropertyChanged("CurName");
		}
	}

	public string CurShowName
	{
		get
		{
			return curShowName;
		}
		set
		{
			curShowName = value;
			OnPropertyChanged("CurShowName");
		}
	}

	public string AlgorithmParamValue
	{
		get
		{
			return algorithmParamValue;
		}
		set
		{
			algorithmParamValue = value;
			OnPropertyChanged("AlgorithmParamValue");
			OnPropertyChanged("ParamAlgorithmGetExpression");
		}
	}

	public string ParamExpression
	{
		get
		{
			return paramExpression;
		}
		set
		{
			paramExpression = value;
			OnPropertyChanged("ParamExpression");
		}
	}

	public string SevModuleClassName
	{
		get
		{
			return vmModuleClassName;
		}
		set
		{
			vmModuleClassName = value;
			OnPropertyChanged("SevModuleClassName");
		}
	}

	public string ParamAlgorithmGetExpression
	{
		get
		{
			if (string.IsNullOrEmpty(AlgorithmParamValue))
			{
				return "";
			}
			if (!string.IsNullOrEmpty(SevModuleClassName))
			{
				try
				{
					string text = SevModuleClassName.Split('.')[1];
					string text2 = "I" + text.Substring(4, text.Length - 4).Replace("ModuC", "").Replace("ModuG", "")
						.Replace("Modu", "");
					return "(" + text2 + ")AlgorithmTool.GetRunParam(\"" + AlgorithmParamValue + "\", ref paramValue);";
				}
				catch (Exception)
				{
					return "";
				}
			}
			return "";
		}
	}

	public SevIoTreeNode ParentNode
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

	public ObservableCollection<SevIoTreeNode> ChildrenNodes
	{
		get
		{
			if (childrenNodes == null)
			{
				childrenNodes = new ObservableCollection<SevIoTreeNode>();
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
