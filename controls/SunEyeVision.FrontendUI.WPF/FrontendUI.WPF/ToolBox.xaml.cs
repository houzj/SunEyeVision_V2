using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Controls.Design;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Services;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF;

public partial class ToolBox : UserControl, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	private Assembly[] _assemblies;

	private ToolBoxItemInfo _currentTool;

	private ObservableCollection<ToolBoxItemInfo> _collection;

	private List<IToolService> _toolServices = new List<IToolService>();

	private bool _isInit;

	public ToolBoxItemInfo CurrentTool
	{
		get
		{
			return _currentTool;
		}
		internal set
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected Obj, but got Unknown
			if (_currentTool == value)
			{
				return;
			}
			if (_currentTool != null)
			{
				_currentTool.IsSelected = false;
			}
			if (value != null)
			{
				if (value.Type == typeof(SubWindow))
				{
					FrontTabControl tabControl = FrontendWindowInstanceHelper.GetInstance().GetTabControl();
					FrontTabItem curTabItem = tabControl.CurTabItem;
					if (curTabItem == null || curTabItem.Depth > 2)
					{
						foreach (IToolService toolService in _toolServices)
						{
							toolService.CurrentTool = toolService.PointerTool;
						}
						return;
					}
				}
				value.IsSelected = true;
				foreach (IToolService toolService2 in _toolServices)
				{
					toolService2.CurrentTool = (ITool)new CreateComponentTool(value.Type);
				}
			}
			else
			{
				foreach (IToolService toolService3 in _toolServices)
				{
					toolService3.CurrentTool = toolService3.PointerTool;
				}
			}
			_currentTool = value;
			OnPropertyChange("CurrentTool");
		}
	}

	public ObservableCollection<ToolBoxItemInfo> Collection
	{
		get
		{
			return _collection;
		}
		set
		{
			if (_collection != value)
			{
				_collection = value;
				OnPropertyChange("Collection");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ToolBox()
	{
		InitializeComponent();
		if (!this.IsInDesignMode())
		{
			Task.Run(() =>
			{
				InitToolBox();
			});
		}
	}

	protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseRightButtonUp(e);
		if (CurrentTool != null)
		{
			CurrentTool = null;
		}
	}

	private void OnPropertyChange(string propertyname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
		}
	}

	private void CurrentToolChanged(object sender, EventArgs e)
	{
		if (CurrentTool != null && CurrentTool.IsSelected)
		{
			_currentTool.IsSelected = false;
			_currentTool = null;
		}
	}

	internal void InitToolBox(IToolService toolService = null)
	{
		if (!_isInit)
		{
			List<ToolBoxItemInfo> list = SerializationHelper.DeSerialization<List<ToolBoxItemInfo>>(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\toolboxcontrol2.xml");
			if (list == null)
			{
				return;
			}
			List<string> invalids = new List<string>();
			foreach (ToolBoxItemInfo item in list)
			{
				Assembly assembly = GetAssembly(item.Assembly);
				if (assembly == null)
				{
					if (!invalids.Contains(item.Assembly))
					{
						invalids.Add(item.Assembly);
					}
					continue;
				}
				Type type = assembly.GetType(item.TypeName);
				if (type == null)
				{
					if (!invalids.Contains(item.TypeName))
					{
						invalids.Add(item.TypeName);
					}
				}
				else
				{
					item.Type = type;
				}
			}
			list.RemoveAll((ToolBoxItemInfo p) => invalids.Contains(p.Assembly) || invalids.Contains(p.TypeName));
			Collection = new ObservableCollection<ToolBoxItemInfo>(list);
			_isInit = true;
		}
		if (toolService != null)
		{
			if (_toolServices.Contains(toolService))
			{
				toolService.CurrentToolChanged -= CurrentToolChanged;
			}
			else
			{
				_toolServices.Add(toolService);
			}
			toolService.CurrentToolChanged += CurrentToolChanged;
		}
	}

	internal void RemoveToolService(IToolService toolService)
	{
		if (_toolServices.Contains(toolService))
		{
			toolService.CurrentToolChanged -= CurrentToolChanged;
			_toolServices.Remove(toolService);
		}
	}

	private Assembly GetAssembly(string name)
	{
		_assemblies = _assemblies ?? AppDomain.CurrentDomain.GetAssemblies();
		return (_assemblies == null) ? null : _assemblies.FirstOrDefault((Assembly p) => p.FullName.Equals(name));
	}

	private void Btn_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			ToolBoxItemInfo currentTool = frameworkElement.DataContext as ToolBoxItemInfo;
			CurrentTool = currentTool;
		}
	}
}
