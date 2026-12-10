using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design;

public partial class ToolBox : UserControl, INotifyPropertyChanged, IDisposable, IComponentConnector, IStyleConnector
{
	private Assembly[] _assemblies;

	private ToolBoxItemInfo _currentTool;

	private ObservableCollection<ToolBoxItemInfo> _collection;

	private List<IToolService> _toolServices = new List<IToolService>();

	private AdornerLayerHelper _adornerLayerHelper = new AdornerLayerHelper();

	private bool _isInit;

	public AdornerLayerHelper AadornerLayerHelperA
	{
		get
		{
			return _adornerLayerHelper;
		}
		set
		{
			_adornerLayerHelper = value;
		}
	}

	public ToolBoxItemInfo CurrentTool
	{
		get
		{
			return _currentTool;
		}
		internal set
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected Obj, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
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
				if (value.Type == typeof(SubWindow) && FrontendWindowData.Instance.CurSubDesignDepth > 2)
				{
					using (List<IToolService>.Enumerator enumerator = _toolServices.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							IToolService current = enumerator.Current;
							current.CurrentTool = current.PointerTool;
						}
					}
					SevMessageBox.Show(ResourceBinding.FindResoure("超出嵌套层级"), SunEyeVision.Controls.MessageIcons.Warning, SunEyeVision.Controls.MessageButtons.NoButton, 1000u);
					return;
				}
				value.IsSelected = true;
				foreach (IToolService toolService in _toolServices)
				{
					CreateComponentTool val = new CreateComponentTool(value.Type, value.ParamObj);
					val.AfterCreateComponentEvent += CreateComponentTool_AfterCreateComponentEvent;
					toolService.CurrentTool = (ITool)(object)val;
				}
			}
			else
			{
				foreach (IToolService toolService2 in _toolServices)
				{
					toolService2.CurrentTool = toolService2.PointerTool;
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
			_collection = value;
			OnPropertyChange("Collection");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ToolBox()
	{
		InitializeComponent();
	}

	private T GetParentObject<T>(XamlObject obj) where T : FrameworkElement
	{
		if (obj == null)
		{
			return null;
		}
		XamlObject parentObject = obj.ParentObject;
		if (parentObject != null && parentObject.Instance is T)
		{
			return (T)parentObject.Instance;
		}
		return null;
	}

	private void autoDelteAutoStrechItems(DesignItem di)
	{
		DesignItem[] array = (from p in ModelTools.GetGridCellAutoStretchDesignItemsExcept(di)
			where !(p.Component is SubBorder)
			select p).ToArray();
		ModelTools.DeleteComponents((ICollection<DesignItem>)array, true);
	}

	private void deleteSelfIfNessary(DesignItem di)
	{
		if (((di != null) ? di.Component : null) is Root)
		{
			DesignItem parent = di.Parent;
			if (((parent != null) ? parent.Component : null) is Root root && ((root.RowDefinitions.Count == 0 && root.ColumnDefinitions.Count == 0) || (root.RowDefinitions.Count == 1 && root.ColumnDefinitions.Count == 1)))
			{
				di.Context.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new DesignItem[1] { di.Parent });
				ModelTools.DeleteComponents((ICollection<DesignItem>)new DesignItem[1] { di }, true);
			}
		}
	}

	public void CreateComponentTool_AfterCreateComponentEvent(CreateComponentTool cct, DesignItem di)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		object component = di.Component;
		IXamlObjectOwner val = (IXamlObjectOwner)((component is IXamlObjectOwner) ? component : null);
		Grid parentObject = GetParentObject<Grid>(val.XamlObject);
		if (parentObject != null)
		{
			SubRoot.Strech(parentObject, di);
			if (di.View is IAutoName)
			{
				if (di.View is Grid)
				{
					SetPropertyBehavior.AutoName(di, "Grid");
				}
				else
				{
					SetPropertyBehavior.AutoName(di);
				}
			}
			deleteSelfIfNessary(di);
		}
		if (val is Tab tab)
		{
			tab.InitTabItem();
		}
		if (cct != null)
		{
			cct.AfterCreateComponentEvent -= CreateComponentTool_AfterCreateComponentEvent;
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

	public void Dispose()
	{
		Dispatcher.Invoke(() =>
		{
			while (_toolServices.Count > 0)
			{
				RemoveToolService(_toolServices[0]);
			}
			if (Collection != null)
			{
				Collection.Clear();
			}
			Collection = null;
			this.RemoveEvents();
		});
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

	internal void InitToolBox(IToolService toolService)
	{
		if (this.IsInDesignMode())
		{
			return;
		}
		if (!_isInit)
		{
			List<ToolBoxItemInfo> toolBoxItems = SingletonBase<ToolBoxHelper>.Instance.GetToolBoxItems();
			Collection = new ObservableCollection<ToolBoxItemInfo>(toolBoxItems);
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
	}

	private void ToolBoxItem_DragBegin(object sender, MouseEventArgs e)
	{
		if (!(sender is Border itemToDraw))
		{
			return;
		}
		object dataContext = ((Border)sender).DataContext;
		ToolBoxItemInfo currentTool = dataContext as ToolBoxItemInfo;
		CurrentTool = currentTool;
		FrontendEdit parentFrontendWindow = FrontendWindowInstanceHelper.GetParentFrontendWindow(this);
		if (parentFrontendWindow != null)
		{
			_adornerLayerHelper.InitializeAdornerLayer(itemToDraw, parentFrontendWindow.Designer);
			DragDrop.DoDragDrop((DependencyObject)sender, dataContext, DragDropEffects.Copy);
			ServiceContainer services = parentFrontendWindow.GetDesignContext().Services;
			if (services.Tool.CurrentTool is CreateComponentTool)
			{
				services.Tool.CurrentTool = services.Tool.PointerTool;
			}
			_adornerLayerHelper.DestoryAdorner();
		}
	}

	private void ToolBoxItem_DragOver(object sender, DragEventArgs e)
	{
		_adornerLayerHelper.UpdateAdornerLocation();
	}

	private void ToolBoxItem_DragLeave(object sender, DragEventArgs e)
	{
		_adornerLayerHelper.HideAdorner();
	}

	private void ToolBoxItem_DragEnter(object sender, DragEventArgs e)
	{
		_adornerLayerHelper.ShowAdorner();
	}

	public void ShowAdorner()
	{
		_adornerLayerHelper.ShowAdorner();
	}

	public void HideAdorner()
	{
		_adornerLayerHelper.HideAdorner();
	}

	public void UpdateAdornerLocation()
	{
		_adornerLayerHelper.UpdateAdornerLocation();
	}

	public void DestoryAdorner()
	{
		_adornerLayerHelper.DestoryAdorner();
	}
}
