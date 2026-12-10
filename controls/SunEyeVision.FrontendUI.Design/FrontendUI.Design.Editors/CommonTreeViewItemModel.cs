using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class CommonTreeViewItemModel : INotifyPropertyChanged
{
	protected object id;

	protected string caption;

	protected bool isExpanded;

	protected CommonTreeViewItemModel parent;

	protected List<CommonTreeViewItemModel> children = new List<CommonTreeViewItemModel>();

	public object Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public string Caption
	{
		get
		{
			return caption;
		}
		set
		{
			caption = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Caption"));
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			isExpanded = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("IsExpanded"));
			}
		}
	}

	public CommonTreeViewItemModel Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	public List<CommonTreeViewItemModel> Children
	{
		get
		{
			return children;
		}
		set
		{
			children = value;
		}
	}

	public object Tag { get; set; }

	public Type TagType { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;
}
