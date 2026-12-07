using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.Log;
using SunEyeVision.PcUi.App;
using SunEyeVision.PcUi.Controls;
using SunEyeVision.UIHelper.Extern;
using Frontend.Base;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.UpgradeCore;
using SunEyeVision.FrontendUI.WPF.Coding;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Controls.Design;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.FrontendUI.WPF.Localized;
using SevPcUI.Commom;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.Designer.Xaml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.User;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF;

public partial class FrontendWindow : BaseWindow, IComponentConnector
{
	private class MulitBoolOrConvert : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values == null)
			{
				return false;
			}
			if (values.Length == 2)
			{
				bool flag = false;
				if (values[0] == null || !(values[0] is bool) || values[1] == null || !(values[1] is bool))
				{
					return flag;
				}
				if ((bool)values[0] || (bool)values[1])
				{
					flag = true;
				}
				return flag;
			}
			return false;
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	[Serializable]
	public class FrontendWindowData
	{
		public double Left { get; set; }

		public double Top { get; set; }
	}

	private readonly INotifyPropertyChanged _codemanager;

	private readonly IProject _projectEventChanged;

	private DelegateCommand _logoutcommand;

	private readonly Func<int> _getlogincode;

	private readonly Action _doClose;

	private readonly Func<List<SolutionFileInfo>> _getRecentSolution;

	private readonly object[] _solutionActions;

	private string _username;

	private readonly Action _hideMain;

	private readonly Func<string, int> _saveAction;

	private readonly Func<string, int> _saveRemoteAction;

	private readonly Func<string, int> _saveLocalAction;

	private readonly Action _showMain;

	private readonly Func<bool?> _userLogin;

	private DisplayModeEnum _displaymode = DisplayModeEnum.Editing;

	private bool _loadnew;

	private bool _isCodeCreating;

	private readonly bool _showInpreview;

	private readonly Action _solutionManager;

	private readonly DesignSurface _mainDesignSurface;

	private DelegateCommand _command;

	private System.Windows.Size _eidtSize;

	private readonly Thickness _defaultthick;

	private readonly string _defaultheader;

	private readonly System.Windows.Media.Brush _defaulttitlebarcolor;

	private readonly System.Windows.Media.Brush _backgroundColor;

	private readonly System.Windows.Media.Brush _defaultHColor;

	private readonly System.Windows.Media.Brush _defaultborderbursh;

	private bool _isOpenMainWindow;

	public static readonly DependencyProperty IsBusyProperty = DependencyProperty.Register("IsBusy", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty UserTypeProperty = DependencyProperty.Register("UserType", typeof(int), typeof(FrontendWindow), new PropertyMetadata(0));

	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(true));

	public static readonly DependencyProperty SolutionProperty = DependencyProperty.Register("Solution", typeof(ISevSolution), typeof(FrontendWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty IsShowProgressMaskProperty = DependencyProperty.Register("IsShowProgressMask", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false, OnIsShowProgressMaskChanged));

	public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register("Progress", typeof(double), typeof(FrontendWindow), new PropertyMetadata(0.0));

	public static readonly DependencyProperty MaskMessageProperty = DependencyProperty.Register("MaskMessage", typeof(string), typeof(FrontendWindow), new PropertyMetadata(null));

	private ProgressMask progressMask;

	private System.Windows.Rect normalPosition;

	public static readonly DependencyProperty IsHideTaskBarProperty = DependencyProperty.Register("IsHideTaskBar", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty IsMaxedProperty = DependencyProperty.Register("IsMaxed", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false));

	private string _partialFilePath = "\\myLibs\\SunEyeVision.FrontendUI.WPF\\FrontendWindowData.dat";

	private string CFGPath = ConfigurationHelper.GetConfig("ApplicationName") + ".cfg";

	internal PropertyGridView propertyGrid;

	public bool IsBusy
	{
		get
		{
			return (bool)GetValue(IsBusyProperty);
		}
		set
		{
			SetValue(IsBusyProperty, value);
		}
	}

	public int UserType
	{
		get
		{
			return (int)GetValue(UserTypeProperty);
		}
		set
		{
			SetValue(UserTypeProperty, value);
		}
	}

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public DisplayModeEnum DisplayMode
	{
		get
		{
			return _displaymode;
		}
		set
		{
			if (_displaymode != value && CloseHost(dosave: true))
			{
				if (_displaymode == DisplayModeEnum.Editing && WindowState == WindowState.Normal)
				{
					_eidtSize = new System.Windows.Size(Width, Height);
				}
				_displaymode = value;
				if (IsLoaded)
				{
					Dispatcher.Invoke(ReLoad);
				}
				OnPropertyChanged("DisplayMode");
				if (IsVisible && DisplayMode == DisplayModeEnum.Editing && _mainDesignSurface.DesignContext.RootItem != null && _mainDesignSurface.DesignContext.RootItem.Component is Grid { Width: var width } grid)
				{
					grid.Width = width - 1.0;
					grid.UpdateLayout();
					grid.Width = width;
				}
			}
		}
	}

	public ISevSolution Solution
	{
		get
		{
			return (ISevSolution)GetValue(SolutionProperty);
		}
		set
		{
			SetValue(SolutionProperty, value);
		}
	}

	public bool IsShowProgressMask
	{
		get
		{
			return (bool)GetValue(IsShowProgressMaskProperty);
		}
		set
		{
			SetValue(IsShowProgressMaskProperty, value);
		}
	}

	public double Progress
	{
		get
		{
			return (double)GetValue(ProgressProperty);
		}
		set
		{
			SetValue(ProgressProperty, value);
		}
	}

	public string MaskMessage
	{
		get
		{
			return (string)GetValue(MaskMessageProperty);
		}
		set
		{
			SetValue(MaskMessageProperty, value);
		}
	}

	public bool StartWithSolution { get; set; }

	public bool ShowInPreview => _showInpreview;

	public string UserName
	{
		get
		{
			return _username;
		}
		set
		{
			if (!(_username == value))
			{
				_username = value;
				OnPropertyChanged("UserName");
			}
		}
	}

	public bool IsRemoteMode => RemoteOperate.IsRemoteMode;

	public bool IsCodeCreating
	{
		get
		{
			return _isCodeCreating;
		}
		set
		{
			if (_isCodeCreating != value)
			{
				_isCodeCreating = value;
				OnPropertyChanged("IsCodeCreating");
			}
		}
	}

	public DelegateCommand LogoutCommand
	{
		get
		{
			return _logoutcommand;
		}
		set
		{
			if (_logoutcommand == null || _logoutcommand != value)
			{
				_logoutcommand = value;
				OnPropertyChanged("LogoutCommand");
			}
		}
	}

	public bool IsHideTaskBar
	{
		get
		{
			return (bool)GetValue(IsHideTaskBarProperty);
		}
		set
		{
			SetValue(IsHideTaskBarProperty, value);
		}
	}

	public bool IsMaxed
	{
		get
		{
			return (bool)GetValue(IsMaxedProperty);
		}
		set
		{
			SetValue(IsMaxedProperty, value);
		}
	}

	private static void OnIsShowProgressMaskChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrontendWindow frontendWindow = (FrontendWindow)d;
		if ((bool)e.NewValue)
		{
			if (frontendWindow.progressMask != null)
			{
				frontendWindow.RemoveMask();
			}
			frontendWindow.AddMask();
		}
		else
		{
			frontendWindow.RemoveMask();
		}
	}

	private void RemoveMask()
	{
		MyView.Children.Remove(progressMask);
		progressMask = null;
	}

	private void AddMask()
	{
		progressMask = new ProgressMask();
		progressMask.SetBinding(ProgressMask.MessageProperty, new System.Windows.Data.Binding("MaskMessage")
		{
			Source = this
		});
		progressMask.SetBinding(ProgressMask.ValueProperty, new System.Windows.Data.Binding("Progress")
		{
			Source = this
		});
		progressMask.SetValue(Grid.ColumnSpanProperty, 2);
		progressMask.SetValue(Grid.RowSpanProperty, 2);
		MyView.Children.Add(progressMask);
	}

	public FrontendWindow(bool showInpreview = false)
	{
		CurrentUIHelper.Instance.Dispatcher.Invoke(() =>
		{
		});
		DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
		_showInpreview = showInpreview;
		if (!ShowInPreview)
		{
			if (FrontendWindowInstanceHelper.Existing)
			{
				Close();
				return;
			}
			FrontendWindowInstanceHelper.AddWindow(this);
		}
		LocalizedHelper.Reset();
		InitializeComponent();
		IsParamsEditState = CodeManager.Instance.IsAdmin;
		SevSolution.InstanceChanged += SevSolution_InstanceChanged;
		SevSolution.OnSolutionLoadBeginCallBack += SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionLoadEndCallBack += SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnSolutionSaveBeginCallBack += SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack += SevSolution_OnSolutionSaveEndCallBack;
		SevSolution.OnSolutionSaveProgressCallBack += SevSolution_OnSolutionSaveProgressCallBack;
		_mainDesignSurface = designHost.MainDesignSurface;
		if (_mainDesignSurface != null)
		{
			_mainDesignSurface.DesignerLoaded += DesignerLoaded;
			_mainDesignSurface.DesignerUnLoading += DesignerUnLoaded;
			_mainDesignSurface.ComponentsDeleting += OnComponentsDeleting;
		}
		designHost.SelectionChanged += DesignSurfaceChanged;
		InitPropertyGrid();
		_defaultHColor = HeaderBrush;
		_backgroundColor = MyView.Background;
		_defaulttitlebarcolor = TitleBar.Background;
		_defaultborderbursh = BorderBrush;
		_defaultthick = BorderThickness;
		_defaultheader = Title;
		ToolFunctionSourceModle[] toolFunctionSources = ServerManager.Instance.GetToolFunctionSources();
		if (toolFunctionSources.Length != 0)
		{
			ToolFunctionSourceModle toolFunctionSourceModle = toolFunctionSources.Single((ToolFunctionSourceModle p) => p.strPubAddress == "tool");
			LogoutCommand = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "usermanagercommand").Value as DelegateCommand;
			_userLogin = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "userlogincommand").Value as Func<bool?>;
			_codemanager = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "codemanager").Value as INotifyPropertyChanged;
			_doClose = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "doclose").Value as Action;
			_getRecentSolution = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "getrecentlysolution").Value as Func<List<SolutionFileInfo>>;
			_solutionActions = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "solutionActions").Value as object[];
			_solutionManager = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "solutionManager").Value as Action;
			_getlogincode = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "getloginuser").Value as Func<int>;
			_hideMain = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "hidewindow").Value as Action;
			_showMain = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "showwindow").Value as Action;
			_saveAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "savesolution").Value as Func<string, int>;
			_saveRemoteAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "saveremotesolution").Value as Func<string, int>;
			_saveLocalAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "savelocalsolution").Value as Func<string, int>;
			FrontendWindowInstanceHelper._showGlobalCommunicationSetAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "showGlobalCommunicationSet").Value as Action;
			FrontendWindowInstanceHelper._showGlobalCameraManagerAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "showGlobalCameraManager").Value as Action;
			FrontendWindowInstanceHelper._showGlobalLightSourceManagementAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "showGlobalLightSourceManagement").Value as Action;
			FrontendWindowInstanceHelper._showGlobalVariableManagementAction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "showGlobalVariableManagement").Value as Action;
			FrontendWindowInstanceHelper._globalvariableselectdlgFunction = toolFunctionSourceModle.FunctionInfos.First((FunctionInfo p) => p.FilterName == "globalvariableselectdlg").Value as Func<string, string>;
		}
		if (_codemanager != null)
		{
			_codemanager.PropertyChanged += OnLoinUserChanged;
		}
		Loaded += (object s, RoutedEventArgs e) =>
		{
			OnPropertyChanged("ShowInPreview");
			if (DisplayMode == DisplayModeEnum.Editing)
			{
				_eidtSize = new System.Windows.Size(Width, Height);
			}
			ChangeUser();
			LoadTempDesignerBufferFromVM();
			ReLoad();
			MultiBinding multiBinding = new MultiBinding();
			System.Windows.Data.Binding item = new System.Windows.Data.Binding
			{
				Source = SevSolution.Instance,
				Path = new PropertyPath("IsRunning"),
				Mode = BindingMode.OneWay
			};
			System.Windows.Data.Binding item2 = new System.Windows.Data.Binding
			{
				Source = SevSolution.Instance,
				Path = new PropertyPath("ContinuousRunEnable"),
				Mode = BindingMode.OneWay
			};
			multiBinding.Bindings.Add(item);
			multiBinding.Bindings.Add(item2);
			multiBinding.Converter = new MulitBoolOrConvert();
			multiBinding.Mode = BindingMode.OneWay;
			SetBinding(IsBusyProperty, multiBinding);
			GetFrontendWindowData();
		};
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		SetHeaderIsHitTestVisibleInChrome(status: true);
	}

	private void Selection_SelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		DesignSurface currentDesignSurface = designHost.CurrentDesignSurface;
		if (currentDesignSurface != null && currentDesignSurface.DesignContext != null && currentDesignSurface.DesignContext.Services.Selection != null && currentDesignSurface.DesignContext.Services.Selection.PrimarySelection != null && currentDesignSurface.DesignContext.Services.Selection.PrimarySelection.Component != null && currentDesignSurface.DesignContext.Services.Selection.SelectionCount != 1)
		{
		}
	}

	private void SevSolution_InstanceChanged(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			Solution = SevSolution.Instance;
		});
	}

	private void SevSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
		Dispatcher.Invoke(() =>
		{
			CloseHost(dosave: false);
			IsShowProgressMask = true;
			MaskMessage = ResourceBinding.FindResoure("方案加载中");
		});
	}

	private void SevSolution_OnSolutionLoadProgressCallBack(object sender, ObjectEventArgs args)
	{
		uint progress = (uint)args.Param;
		Dispatcher.Invoke(() =>
		{
			Progress = progress;
		});
	}

	private void SevSolution_OnSolutionLoadEndCallBack(object sender, EventArgs e)
	{
		DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
		Dispatcher.Invoke(() =>
		{
			if (StartWithSolution)
			{
				Show();
				StartWithSolution = false;
			}
			_loadnew = true;
			if (CloseHost(dosave: true))
			{
				ResetBuffer();
				ReLoad();
				GC.Collect();
			}
			if (IsShowProgressMask)
			{
				IsShowProgressMask = false;
			}
		});
	}

	private void SevSolution_OnSolutionSaveBeginCallBack(object sender, ObjectEventArgs args)
	{
		if (!IsCodeCreating)
		{
			Dispatcher.Invoke(() =>
			{
				MaskMessage = ResourceBinding.FindResoure("方案保存中");
				IsShowProgressMask = true;
			});
		}
	}

	private void SevSolution_OnSolutionSaveProgressCallBack(object sender, ObjectEventArgs args)
	{
		if (!IsCodeCreating)
		{
			uint progress = (uint)args.Param;
			Dispatcher.Invoke(() =>
			{
				Progress = progress;
			});
		}
	}

	private void SevSolution_OnSolutionSaveEndCallBack(object sender, EndEventArgs args)
	{
		if (IsCodeCreating)
		{
			return;
		}
		Dispatcher.Invoke(() =>
		{
			if (IsShowProgressMask)
			{
				IsShowProgressMask = false;
			}
		});
	}

	private void OnComponentsDeleting(object sender, ComponentsDeletingArgs e)
	{
		DesignSurface val = (DesignSurface)((sender is DesignSurface) ? sender : null);
		if (val == null)
		{
			return;
		}
		if (e.Direct && e.Items.Any((DesignItem p) => p.ComponentType == typeof(SubWindow)) && SevMessageBox.Show("Lang_Notice", "Lang_FrontendDeleteSubWindow", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) != SunEyeVision.Controls.DialogResult.Yes)
		{
			((CancelEventArgs)(object)e).Cancel = true;
			return;
		}
		foreach (DesignItem item in e.Items)
		{
			designHost.Remove(item.Component, e.Direct);
		}
	}

	private void DesignerUnLoaded(object sender, EventArgs e)
	{
		toolBox.RemoveToolService(_mainDesignSurface.DesignContext.Services.Tool);
	}

	private void DesignerLoaded(object sender, EventArgs e)
	{
		toolBox.InitToolBox(_mainDesignSurface.DesignContext.Services.Tool);
	}

	public void ReLoad()
	{
		if (!LoadSolution())
		{
			ResetBuffer();
			LoadSolution();
		}
	}

	private void ResetBuffer()
	{
		DocumentManager.Instance().TempDesignerBuffer = null;
		DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
	}

	private bool InitDesignerSurface()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		XamlLoadSettings val = new XamlLoadSettings();
		val.DesignerAssemblies.Add(GetType().Assembly);
		bool flag = DocumentManager.Instance().TempDesignerBuffer == null;
		XmlParser xmlParser = new XmlParser();
		if (xmlParser.Obsolete(flag ? DocumentManager.Instance().SolutionDesignerBuffer : DocumentManager.Instance().TempDesignerBuffer))
		{
			XDocument xDocument = xmlParser.UpgradeToXAML(flag ? DocumentManager.Instance().SolutionDesignerBuffer : DocumentManager.Instance().TempDesignerBuffer, out var info);
			if (xDocument != null && string.IsNullOrEmpty(info))
			{
				using MemoryStream memoryStream = new MemoryStream();
				xDocument.Save(memoryStream);
				byte[] array = memoryStream.ToArray();
				if (flag)
				{
					DocumentManager.Instance().SolutionDesignerBuffer = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
				}
				else
				{
					DocumentManager.Instance().TempDesignerBuffer = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
				}
			}
		}
		MemoryStream input = DocumentManager.Instance().TempDesignerBuffer ?? DocumentManager.Instance().SolutionDesignerBuffer;
		using (XmlReader xmlReader = XmlReader.Create(input))
		{
			_mainDesignSurface.LoadDesigner(xmlReader, val);
		}
		if (_mainDesignSurface.DesignContext != null)
		{
			_mainDesignSurface.AddService(typeof(PropertyGridView), (object)propertyGrid);
		}
		bool errorsMessage = _mainDesignSurface.GetErrorsMessage(!flag);
		if (!errorsMessage || !flag)
		{
			return !errorsMessage;
		}
		if (SevMessageBox.Show("界面设计不兼容", "显示异常:界面设计版本不兼容!是否将界面初始化?", MessageButtons.YesOrNo, MessageIcons.Error, isTranslate: true) == SunEyeVision.Controls.DialogResult.Yes)
		{
			DocumentManager.Instance().Init();
		}
		return false;
	}

	public bool LoadSolution()
	{
		return Dispatcher.Invoke(() =>
		{
			switch (DisplayMode)
			{
			case DisplayModeEnum.Editing:
			{
				Border titleBar3 = TitleBar;
				System.Windows.Controls.Menu menu = Menu;
				System.Windows.Controls.Button exitBtn = ExitBtn;
				System.Windows.Controls.Button preViewBtn = PreViewBtn;
				Visibility visibility4 = (Designer.Visibility = Visibility.Visible);
				Visibility visibility6 = (preViewBtn.Visibility = visibility4);
				Visibility visibility8 = (exitBtn.Visibility = visibility6);
				Visibility visibility = (menu.Visibility = visibility8);
				titleBar3.Visibility = visibility;
				if (!InitDesignerSurface())
				{
					return false;
				}
				Height = _eidtSize.Height;
				Width = _eidtSize.Width;
				SizeAble = true;
				BorderThickness = _defaultthick;
				Title = _defaultheader;
				TitleBar.Background = _defaulttitlebarcolor;
				MyView.Background = _backgroundColor;
				HeaderBrush = _defaultHColor;
				object component = _mainDesignSurface.DesignContext.RootItem.Component;
				if (component is FrameworkElement frameworkElement)
				{
					frameworkElement.DataContext = Solution;
				}
				DesignItem rootItem;
				if ((rootItem = _mainDesignSurface.DesignContext.RootItem) != null)
				{
					propertyGrid.SelectedItems = new List<DesignItem> { rootItem };
				}
				BorderThickness = new Thickness(_defaultthick.Left, _defaultthick.Top, _defaultthick.Right, _defaultthick.Bottom);
				BorderBrush = _defaultborderbursh;
				TitleBar.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
				break;
			}
			case DisplayModeEnum.Running:
			{
				Border titleBar2 = TitleBar;
				Visibility visibility = (Designer.Visibility = Visibility.Collapsed);
				titleBar2.Visibility = visibility;
				ContentControl.Visibility = Visibility.Visible;
				object obj2 = ParseXaml();
				if (!(obj2 is Root root2))
				{
					return false;
				}
				root2.SetBinding(Root.IsParamsEditStateProperty, new System.Windows.Data.Binding("IsParamsEditState")
				{
					Source = this
				});
				ContentControl.Content = root2;
				if (root2 != null && WindowState != WindowState.Normal)
				{
					WindowState = WindowState.Normal;
				}
				double height2 = root2.Height;
				double width2 = root2.Width;
				Height = ((height2 + 34.0 <= System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Height)) ? (height2 + 34.0) : System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Height));
				Width = ((width2 + 4.0 <= System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Width)) ? (width2 + 4.0) : System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Width));
				SizeAble = false;
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 33, 33));
				if (root2.HeaderBrush != null)
				{
					HeaderBrush = root2.HeaderBrush;
					BorderThickness = new Thickness(_defaultthick.Left, 0.0, _defaultthick.Right, _defaultthick.Bottom);
				}
				else
				{
					HeaderBrush = _defaultHColor;
				}
				Title = (string.IsNullOrEmpty(root2.Title) ? string.Empty : root2.Title);
				root2.Height = double.NaN;
				root2.Width = double.NaN;
				root2.VerticalAlignment = VerticalAlignment.Stretch;
				topWindowBtn.IsChecked = root2.FrontendTopmostAble;
				windowMoveBtn.IsChecked = root2.FrontendWindowMoveAble;
				IsHideTaskBar = root2.HideTaskBarEnable;
				MaxButtonVisibility = (root2.HideTaskBarEnable ? Visibility.Collapsed : Visibility.Visible);
				MinButtonVisibility = (root2.HideTaskBarEnable ? Visibility.Collapsed : Visibility.Visible);
				break;
			}
			case DisplayModeEnum.Preview:
			{
				Border titleBar = TitleBar;
				Visibility visibility = (Designer.Visibility = Visibility.Collapsed);
				titleBar.Visibility = visibility;
				ContentControl.Visibility = Visibility.Visible;
				WindowState = WindowState.Normal;
				object obj = ParseXaml();
				Root root = obj as Root;
				if (root != null && WindowState != WindowState.Normal)
				{
					WindowState = WindowState.Normal;
				}
				ContentControl.Content = root;
				ContentControl.DataContext = Solution;
				if (root == null)
				{
					return false;
				}
				root.SetBinding(Root.IsParamsEditStateProperty, new System.Windows.Data.Binding("IsParamsEditState")
				{
					Source = this
				});
				double height = root.Height;
				double width = root.Width;
				Height = ((height + 34.0 + TitleBar.ActualHeight + 2.0 <= System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Height)) ? (height + 34.0 + TitleBar.ActualHeight + 2.0) : System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Height));
				Width = ((width + 4.0 <= System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Width)) ? (width + 4.0) : System.Convert.ToDouble(Screen.PrimaryScreen.Bounds.Width));
				SizeAble = false;
				if (root.HeaderBrush != null)
				{
					HeaderBrush = root.HeaderBrush;
					BorderThickness = new Thickness(_defaultthick.Left, 0.0, _defaultthick.Right, _defaultthick.Bottom);
				}
				else
				{
					HeaderBrush = _defaultHColor;
				}
				TitleBar.Background = root.Background;
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 33, 33));
				Title = (string.IsNullOrEmpty(root.Title) ? string.Empty : root.Title);
				root.Height = double.NaN;
				root.Width = double.NaN;
				root.VerticalAlignment = VerticalAlignment.Stretch;
				TitleBar.BorderThickness = new Thickness(0.0);
				topWindowBtn.IsChecked = root.FrontendTopmostAble;
				windowMoveBtn.IsChecked = root.FrontendWindowMoveAble;
				IsHideTaskBar = root.HideTaskBarEnable;
				MaxButtonVisibility = (root.HideTaskBarEnable ? Visibility.Collapsed : Visibility.Visible);
				MinButtonVisibility = (root.HideTaskBarEnable ? Visibility.Collapsed : Visibility.Visible);
				break;
			}
			}
			if (IsLoaded)
			{
				Dispatcher.DoEvents();
				if (DisplayMode == DisplayModeEnum.Running)
				{
					try
					{
						if (bool.Parse(ConfigurationHelper.GetConfig("IsMaximizedWhenFrontendIndependently")))
						{
							if (IsHideTaskBar)
							{
								OnMaxedShowWindowWithHideTaskBar();
							}
							else
							{
								OffMaxedShowWindowWithHideTaskBar();
								WindowState = WindowState.Maximized;
							}
						}
					}
					catch (Exception ex)
					{
						LogHelper.frontedLog.Error((object)ex);
					}
				}
			}
			InvalidateVisual();
			return true;
		});
	}

	public static object ParseXaml()
	{
		bool flag = DocumentManager.Instance().TempDesignerBuffer == null;
		try
		{
			bool flag2 = DocumentManager.Instance().TempDesignerBuffer == null;
			XmlParser xmlParser = new XmlParser();
			if (xmlParser.Obsolete(flag2 ? DocumentManager.Instance().SolutionDesignerBuffer : DocumentManager.Instance().TempDesignerBuffer))
			{
				XDocument xDocument = xmlParser.UpgradeToXAML(flag2 ? DocumentManager.Instance().SolutionDesignerBuffer : DocumentManager.Instance().TempDesignerBuffer, out var info);
				if (xDocument != null && string.IsNullOrEmpty(info))
				{
					using MemoryStream memoryStream = new MemoryStream();
					xDocument.Save(memoryStream);
					byte[] array = memoryStream.ToArray();
					if (flag2)
					{
						DocumentManager.Instance().SolutionDesignerBuffer = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
					}
					else
					{
						DocumentManager.Instance().TempDesignerBuffer = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
					}
				}
			}
			MemoryStream input = (flag2 ? DocumentManager.Instance().SolutionDesignerBuffer : DocumentManager.Instance().TempDesignerBuffer);
			using XmlReader reader = XmlReader.Create(input);
			return XamlReader.Load(reader);
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
			if (flag && SevMessageBox.Show("界面设计不兼容", "显示异常:界面设计版本不兼容!是否将界面初始化?", MessageButtons.YesOrNo, MessageIcons.Error, isTranslate: true) == SunEyeVision.Controls.DialogResult.Yes)
			{
				DocumentManager.Instance().Init();
			}
			return null;
		}
	}

	private void LoadTempDesignerBufferFromVM()
	{
		if (SolutionFileHelper.GetInstance().IsConvertFromVMDoing)
		{
			SevMessageBox.Show(ResourceBinding.FindResoure("正在加载数据"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
		}
		lock (SolutionFileHelper.GetInstance()._Lock)
		{
		}
		if (SolutionFileHelper.GetInstance().IsModifyFromSev && SevMessageBox.Show("Lang_LogTips", "检测到修改:是否同步主界面修改?", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true) == SunEyeVision.Controls.DialogResult.Yes)
		{
			SolutionFileHelper.GetInstance().SaveDesingerBuffer();
			DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
		}
	}

	internal FrontTabControl GetTabControl()
	{
		return designHost;
	}

	internal PropertyGridView GetPropertyGrid()
	{
		return propertyGrid;
	}

	protected override void OnContentRendered(EventArgs e)
	{
		base.OnContentRendered(e);
	}

	public void Save(bool save2Solution, string path = null, bool isExcuteAction = true, bool save2Design = false)
	{
		try
		{
			if (_mainDesignSurface == null || _mainDesignSurface.DesignContext == null)
			{
				return;
			}
			IEnumerable<FrontTabItem> enumerable = from p in designHost.Items.OfType<FrontTabItem>()
				where p.Depth == 1
				select p;
			foreach (FrontTabItem item in enumerable)
			{
				item.Save(savechild: true);
			}
			string s = _mainDesignSurface.SaveDesignerToXamlCode();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			MemoryStream memoryStream = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
			DocumentManager.Instance().TempDesignerBuffer = memoryStream;
			if (save2Design)
			{
				DocumentManager.Instance().DesignerBuffer = memoryStream;
			}
			if (save2Solution)
			{
				byte[] buffer = DocumentManager.Instance().TempDesignerBuffer.GetBuffer();
				long length = DocumentManager.Instance().TempDesignerBuffer.Length;
				DocumentManager.Instance().SolutionDesignerBuffer = new MemoryStream(buffer, 0, (int)length, writable: true, publiclyVisible: true);
				DocumentManager.Instance().TempDesignerBuffer = null;
				if (_saveAction != null && isExcuteAction)
				{
					_saveAction(path);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
			SevMessageBox.Show(ResourceBinding.FindResoure("Lang_DsgnErr"), string.Format("{0}! {1}", ResourceBinding.FindResoure("Lang_FileSaveFail"), ex.Message), MessageIcons.Error);
		}
	}

	private bool CloseHost(bool dosave)
	{
		if (dosave && IsVisible && DoSave() == SunEyeVision.Controls.DialogResult.Cancel)
		{
			return false;
		}
		if (DisplayMode == DisplayModeEnum.Editing)
		{
			CloseDesigner();
		}
		else
		{
			CloseContent();
		}
		return true;
	}

	private void CloseDesigner()
	{
		DesignContext designContext = _mainDesignSurface.DesignContext;
		if (((designContext != null) ? designContext.RootItem.Component : null) is IDisposable disposable)
		{
			disposable.Dispose();
		}
		while (designHost != null && designHost.Items.Count > 1)
		{
			FrontTabItem[] array = (from p in designHost.Items.OfType<FrontTabItem>()
				where p.Depth > 0
				orderby p.Depth descending
				select p).ToArray();
			FrontTabItem[] array2 = array;
			foreach (FrontTabItem frontTabItem in array2)
			{
				frontTabItem.RemoveSelf(direct: true);
			}
		}
		if (_mainDesignSurface != null)
		{
			_mainDesignSurface.UnloadDesigner();
		}
	}

	private void CloseContent()
	{
		if (ContentControl != null && ContentControl.Content != null)
		{
			if (ContentControl.Content is IDisposable disposable)
			{
				disposable.Dispose();
			}
			ContentControl.Content = null;
			Dispatcher.DoEvents();
		}
	}

	private void Login(bool needClose = true)
	{
		if (_userLogin == null || (UserType != 0 && _userLogin() != true))
		{
			return;
		}
		int userType = UserType;
		if ((uint)userType > 2u)
		{
			return;
		}
		_isOpenMainWindow = true;
		_showMain();
		if (!needClose)
		{
			return;
		}
		Task.Run(() =>
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				Visibility = Visibility.Hidden;
				Close();
				_isOpenMainWindow = false;
			}));
		});
	}

	private void ChangeUser()
	{
		if (_getlogincode != null)
		{
			int num = (UserType = _getlogincode());
			OnPropertyChanged("UserType");
			NotifyPropertyChanged("IsOperatorEnabled");
			switch (num)
			{
			case 0:
				UserName = string.Empty;
				break;
			case 1:
				UserName = ResourceBinding.FindResoure("Lang_Role_Admin");
				break;
			case 2:
				UserName = ResourceBinding.FindResoure("Lang_Role_Tech");
				break;
			case 3:
				UserName = ResourceBinding.FindResoure("Lang_Role_Operator");
				DisplayMode = DisplayModeEnum.Running;
				_hideMain();
				break;
			}
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (ContentControl.Content == null || !(ContentControl.Content is Root) || (ContentControl.Content as Root)?.Children == null)
		{
			return;
		}
		List<object> list = new List<object>();
		list = (ContentControl.Content as Root)?.GetAllUIElementList();
		foreach (object item in list)
		{
			if (item is BaseControl baseControl)
			{
				baseControl.OnPropertyChanged(propertyName);
			}
			else if (item is Tab tab)
			{
				tab.OnPropertyChanged(propertyName);
			}
		}
		list = null;
	}

	private SunEyeVision.Controls.DialogResult DoSave(bool isShowCancelBtn = true)
	{
		if (DisplayMode != DisplayModeEnum.Editing)
		{
			return SunEyeVision.Controls.DialogResult.Yes;
		}
		Save(save2Solution: false);
		if (!DocumentManager.Instance().NeedSave())
		{
			return SunEyeVision.Controls.DialogResult.Yes;
		}
		SunEyeVision.Controls.DialogResult dialogResult = SevMessageBox.Show("Lang_Notice", (!_loadnew) ? "Lang_IfDesignSave" : "当前设计与新方案不一致，是否将当前设计文档替换到新方案中？", (!isShowCancelBtn) ? MessageButtons.YesOrNo : MessageButtons.YesOrNoOrCancel, MessageIcons.Warning, isTranslate: true);
		_loadnew = false;
		switch (dialogResult)
		{
		case SunEyeVision.Controls.DialogResult.Yes:
			Save(save2Solution: true, null, isExcuteAction: false);
			SolutionFileHelper.GetInstance().IsSolutionDesignerModified = true;
			return SunEyeVision.Controls.DialogResult.Yes;
		case SunEyeVision.Controls.DialogResult.No:
			ResetBuffer();
			return SunEyeVision.Controls.DialogResult.No;
		default:
			return SunEyeVision.Controls.DialogResult.Cancel;
		}
	}

	private SunEyeVision.Controls.DialogResult DoSave2Design()
	{
		if (DisplayMode != DisplayModeEnum.Editing)
		{
			return SunEyeVision.Controls.DialogResult.Yes;
		}
		Save(save2Solution: false);
		if (!DocumentManager.Instance().NeedSaveForDesigner())
		{
			return SunEyeVision.Controls.DialogResult.Yes;
		}
		switch (SevMessageBox.Show("Lang_Notice", "Lang_IfDesignSave2DesignBuffer", MessageButtons.YesOrNoOrCancel, MessageIcons.Warning, isTranslate: true))
		{
		case SunEyeVision.Controls.DialogResult.Yes:
			Save(save2Solution: false, null, isExcuteAction: true, save2Design: true);
			return SunEyeVision.Controls.DialogResult.Yes;
		case SunEyeVision.Controls.DialogResult.No:
			return SunEyeVision.Controls.DialogResult.No;
		default:
			return SunEyeVision.Controls.DialogResult.Cancel;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		if (DisplayMode == DisplayModeEnum.Running && !ShowInPreview && !_isOpenMainWindow)
		{
			if (_doClose != null)
			{
				_doClose();
			}
			Environment.Exit(0);
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (DisplayMode == DisplayModeEnum.Running && !_isOpenMainWindow && !_showInpreview)
		{
			string strMsg = ResourceBinding.FindResoure("是否") + ResourceBinding.FindResoure("Open") + ResourceBinding.FindResoure("Lang_MainWindow") + "?";
			MessageButtons messageButtons = MessageButtons.YesOrNoOrCancel;
			if (UserType == 3)
			{
				strMsg = ResourceBinding.FindResoure("Lang_Sure") + ResourceBinding.FindResoure("Off") + "?";
				messageButtons = MessageButtons.OkOrCancel;
			}
			switch (SevMessageBox.Show(strMsg, messageButtons, MessageIcons.Question))
			{
			case SunEyeVision.Controls.DialogResult.Yes:
				Login(needClose: false);
				break;
			default:
				e.Cancel = true;
				return;
			case SunEyeVision.Controls.DialogResult.No:
			case SunEyeVision.Controls.DialogResult.Ok:
				break;
			}
		}
		base.OnClosing(e);
		if (DisplayMode == DisplayModeEnum.Editing)
		{
			DoSave(isShowCancelBtn: false);
			DesignSurface mainDesignSurface = _mainDesignSurface;
			object obj;
			if (mainDesignSurface == null)
			{
				obj = null;
			}
			else
			{
				DesignContext designContext = mainDesignSurface.DesignContext;
				obj = ((designContext != null) ? designContext.RootItem.Component : null);
			}
			if (obj is FrameworkElement { DataContext: not null } frameworkElement)
			{
				frameworkElement.DataContext = null;
			}
		}
		if (designHost != null)
		{
			designHost.SelectionChanged -= DesignSurfaceChanged;
		}
		if (_mainDesignSurface != null)
		{
			_mainDesignSurface.DesignerLoaded -= DesignerLoaded;
			_mainDesignSurface.DesignerUnLoading -= DesignerUnLoaded;
			_mainDesignSurface.ComponentsDeleting -= OnComponentsDeleting;
		}
		SevSolution.OnSolutionLoadBeginCallBack -= SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnSolutionSaveBeginCallBack -= SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack -= SevSolution_OnSolutionSaveEndCallBack;
		SevSolution.OnSolutionSaveProgressCallBack -= SevSolution_OnSolutionSaveProgressCallBack;
		SevSolution.InstanceChanged -= SevSolution_InstanceChanged;
		if (_codemanager != null)
		{
			_codemanager.PropertyChanged -= OnLoinUserChanged;
		}
		if (DisplayMode == DisplayModeEnum.Editing)
		{
			CloseDesigner();
		}
		else
		{
			CloseContent();
		}
		Window window = FrontendWindowInstanceHelper.GetWindow();
		if (window != null && object.Equals(window, this))
		{
			FrontendWindowInstanceHelper.Clear();
			DocumentManager.Instance().TempDesignerBuffer = null;
		}
		BindingOperations.ClearBinding(this, IsBusyProperty);
		SetFrontendWindowData();
	}

	private void CreateCodeAsBtn_Click(object sender, RoutedEventArgs e)
	{
		DoSave(isShowCancelBtn: false);
		CodeCreateBuilder codeCreateBuilder = new CodeCreateBuilder
		{
			Solution = Solution
		};
		SetBinding(IsShowProgressMaskProperty, new System.Windows.Data.Binding("IsShowProgressMask")
		{
			Source = codeCreateBuilder
		});
		SetBinding(MaskMessageProperty, new System.Windows.Data.Binding("ProgressMessage")
		{
			Source = codeCreateBuilder
		});
		codeCreateBuilder.FrontCreateCode(this);
	}

	private void PreViewBtn_OnClick(object sender, RoutedEventArgs e)
	{
		Save(save2Solution: false);
		FrontendWindow frontendWindow = new FrontendWindow(showInpreview: true)
		{
			Owner = this,
			DisplayMode = DisplayModeEnum.Preview,
			ShowInTaskbar = true
		};
		frontendWindow.ShowDialog();
	}

	private void EditBtn_OnClick(object sender, RoutedEventArgs e)
	{
		DisplayMode = DisplayModeEnum.Editing;
	}

	private void ExitBtn_OnClick(object sender, RoutedEventArgs e)
	{
		ExitEditMode();
	}

	public bool ExitEditMode()
	{
		if (!DoSaveAction())
		{
			return false;
		}
		Close();
		return true;
	}

	public bool DoSaveAction()
	{
		if (IsVisible && DoSave() == SunEyeVision.Controls.DialogResult.Cancel)
		{
			return false;
		}
		return true;
	}

	private void DesignSurfaceChanged(object sender, RoutedEventArgs e)
	{
		DesignSurface currentDesignSurface = designHost.CurrentDesignSurface;
		if (currentDesignSurface == null || currentDesignSurface.DesignContext == null || currentDesignSurface.DesignContext.Services.Selection == null || currentDesignSurface.DesignContext.Services.Selection.PrimarySelection == null || currentDesignSurface.DesignContext.Services.Selection.PrimarySelection.Component == null)
		{
			propertyGrid.SelectedItems = null;
			return;
		}
		propertyGrid.SelectedItems = ((currentDesignSurface.DesignContext.Services.Selection.SelectionCount != 1) ? null : new List<DesignItem> { currentDesignSurface.DesignContext.Services.Selection.PrimarySelection });
	}

	private void OnLoinUserChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName != "LoginUser") && _getlogincode != null)
		{
			ChangeUser();
		}
	}

	protected void WindowMaxBtn_Click(object sender, RoutedEventArgs e)
	{
		if (IsHideTaskBar)
		{
			SwitchMaxedShowWindowWithHideTaskBar();
		}
	}

	private void SwitchMaxedShowWindowWithHideTaskBar()
	{
		if (IsMaxed)
		{
			OffMaxedShowWindowWithHideTaskBar();
		}
		else
		{
			OnMaxedShowWindowWithHideTaskBar();
		}
	}

	private void OnMaxedShowWindowWithHideTaskBar()
	{
		normalPosition = new System.Windows.Rect(Left, Top, Width, Height);
		Left = 0.0;
		Top = 0.0;
		Width = SystemParameters.PrimaryScreenWidth;
		Height = SystemParameters.PrimaryScreenHeight;
		MoveAble = false;
		IsMaxed = true;
	}

	private void OffMaxedShowWindowWithHideTaskBar()
	{
		_ = normalPosition;
		if (normalPosition.Width > 0.0 && normalPosition.Height > 0.0)
		{
			Left = normalPosition.Left;
			Top = normalPosition.Top;
			Width = normalPosition.Width;
			Height = normalPosition.Height;
		}
		if (windowMoveBtn.IsChecked == false)
		{
			MoveAble = true;
		}
		IsMaxed = false;
	}

	private void WindowMinBtn_Click(object sender, RoutedEventArgs e)
	{
		if (IsHideTaskBar)
		{
			WindowState = WindowState.Minimized;
		}
	}

	protected override void Header_DoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (IsHideTaskBar)
		{
			SwitchMaxedShowWindowWithHideTaskBar();
		}
		else
		{
			if (MaxButtonVisibility != Visibility.Visible)
			{
				return;
			}
			switch (WindowState)
			{
			case WindowState.Maximized:
				WindowState = WindowState.Normal;
				break;
			case WindowState.Normal:
				WindowState = WindowState.Maximized;
				break;
			}
		}
		e.Handled = true;
	}

	private void GetFrontendWindowData()
	{
		if (IsHideTaskBar && IsMaxed)
		{
			return;
		}
		WindowStartupLocation = WindowStartupLocation.Manual;
		string path = System.Windows.Forms.Application.StartupPath + _partialFilePath;
		FileStream fileStream = null;
		try
		{
			if (!File.Exists(path))
			{
				float num = 96f;
				float num2 = 96f;
				using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
				{
					num = graphics.DpiX;
					num2 = graphics.DpiY;
				}
				WpfScreen screenFrom = WpfScreen.GetScreenFrom(this);
				double left = (screenFrom.WorkingArea.Width * 96.0 / (double)num - ActualWidth) / 2.0 + screenFrom.WorkingArea.Left;
				double top = (screenFrom.WorkingArea.Height * 96.0 / (double)num2 - ActualHeight) / 2.0 + screenFrom.WorkingArea.Top;
				Left = left;
				Top = top;
			}
			else
			{
				fileStream = new FileStream(path, FileMode.Open);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FrontendWindowData frontendWindowData = binaryFormatter.Deserialize(fileStream) as FrontendWindowData;
				if (frontendWindowData.Left < SystemParameters.WorkArea.Width && frontendWindowData.Top < SystemParameters.WorkArea.Height && frontendWindowData.Left >= 0.0 && frontendWindowData.Top >= 0.0)
				{
					Left = frontendWindowData.Left;
					Top = frontendWindowData.Top;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		finally
		{
			fileStream?.Dispose();
		}
	}

	private void SetFrontendWindowData()
	{
		if (DisplayMode == DisplayModeEnum.Running && IsHideTaskBar && IsMaxed)
		{
			return;
		}
		double left = Left;
		double top = Top;
		string path = System.Windows.Forms.Application.StartupPath + _partialFilePath;
		FileStream fileStream = null;
		try
		{
			fileStream = new FileStream(path, FileMode.Create);
			FrontendWindowData graph = new FrontendWindowData
			{
				Left = left,
				Top = top
			};
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(fileStream, graph);
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		finally
		{
			if (fileStream != null)
			{
				fileStream.Close();
				fileStream.Dispose();
			}
		}
	}

	private void TopWindowBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void TopWindowBtn_Checked(object sender, RoutedEventArgs e)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Topmost = true;
		}));
	}

	private void TopWindowBtn_Unchecked(object sender, RoutedEventArgs e)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			Topmost = false;
		}));
	}

	private string GetInitPath(string strkey)
	{
		string text = null;
		try
		{
			XDocument xDocument = XDocument.Load(CFGPath);
			if (xDocument == null)
			{
				return null;
			}
			XElement xElement = xDocument.Root.Elements().SingleOrDefault((XElement p) => p.Name == "OpenDialogPath");
			if (xElement == null)
			{
				return null;
			}
			xElement = xElement.Elements().SingleOrDefault((XElement p) => p.Name == strkey);
			if (xElement == null)
			{
				return null;
			}
			text = xElement.Value;
			if (!Directory.Exists(text))
			{
				return null;
			}
			return text;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
			return null;
		}
	}

	private void SaveInitPath(string strkey, string path)
	{
		if (string.IsNullOrEmpty(strkey) || string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (directoryName == null)
			{
				return;
			}
			XDocument xDocument = XDocument.Load(CFGPath);
			if (xDocument == null)
			{
				return;
			}
			XElement xElement = xDocument.Root.Elements().SingleOrDefault((XElement p) => p.Name == "OpenDialogPath");
			if (xElement != null)
			{
				xElement = xElement.Elements().SingleOrDefault((XElement p) => p.Name == strkey);
				if (xElement != null)
				{
					xElement.Value = directoryName;
					ConfigurationHelper.SaveConfig(xDocument);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	public ToolBox GeToolBox()
	{
		return toolBox;
	}

	private void InitPropertyGrid()
	{
		propertyGrid.PropertyValidateTipTrans -= PropertyGrid_PropertyValidateTipTrans;
		propertyGrid.PropertyValidateTipTrans += PropertyGrid_PropertyValidateTipTrans;
	}

	private void PropertyGrid_PropertyValidateTipTrans(object sender, EventArgs e)
	{
		SevMessageBox.Show("Lang_ParamErr", "Lang_FrontFmtError", MessageIcons.Warning, isTranslate: true);
	}

	private void PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
	{
		if (e.ChangedItem.PropertyDescriptor == null || designHost.CurrentDesignSurface.DesignContext.Services.Selection.PrimarySelection == null)
		{
			return;
		}
		DesignSurface currentDesignSurface = designHost.CurrentDesignSurface;
		DesignItemProperty val = ((currentDesignSurface != null) ? currentDesignSurface.DesignContext.Services.Selection.PrimarySelection.Properties.GetProperty(e.ChangedItem.PropertyDescriptor.Name) : null);
		if (val != null)
		{
			object value = e.ChangedItem.Value;
			if (e.OldValue != null && val.TextValue == null)
			{
				val.CreatePropertyValue(e.OldValue);
			}
			val.SetValue(value);
		}
	}

	public void PerformAction(ICommand command)
	{
		designHost.FocusDesigner();
		command?.Execute(null);
	}

	private void WindowMoveBtn_Checked(object sender, RoutedEventArgs e)
	{
		MoveAble = false;
	}

	private void WindowMoveBtn_Unchecked(object sender, RoutedEventArgs e)
	{
		MoveAble = true;
	}

	private void TitleMenu_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		Keyboard.ClearFocus();
	}

	private void IconMenuItem_SubmenuOpened(object sender, RoutedEventArgs e)
	{
		if (_getRecentSolution == null)
		{
			return;
		}
		IconMenuItem iconMenuItem = subSol;
		if (iconMenuItem == null)
		{
			return;
		}
		List<SolutionFileInfo> list = _getRecentSolution().ToList();
		while (iconMenuItem.Items.Count > 0)
		{
			if (iconMenuItem.Items[0] is IconMenuItem iconMenuItem2)
			{
				iconMenuItem2.Click -= item_OnClick;
			}
			iconMenuItem.Items.RemoveAt(0);
		}
		foreach (SolutionFileInfo item in list)
		{
			IconMenuItem iconMenuItem3 = new IconMenuItem
			{
				Tag = item.FilePath,
				ToolTip = item.FilePath,
				Header = ShortString(item.FileName)
			};
			iconMenuItem3.Click += item_OnClick;
			iconMenuItem.Items.Add(iconMenuItem3);
		}
	}

	private string ShortString(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		MeasureText measureText = new MeasureText(input, 16.0, "Microsoft YaHei");
		int num = input.Length;
		while (measureText.Width > 156.0)
		{
			num--;
			string text = input.Substring(0, num) + "...";
			measureText = new MeasureText(text, 16.0, "Microsoft YaHei");
		}
		return (num == input.Length) ? input : (input.Substring(0, num) + "...");
	}

	private void item_OnClick(object sender, RoutedEventArgs e)
	{
		if (_solutionActions != null && _solutionActions.Count() >= 3 && sender is IconMenuItem iconMenuItem && _solutionActions[1] is Func<string, bool> func && !func(iconMenuItem.Tag.ToString()))
		{
		}
	}

	private void User_Click(object sender, RoutedEventArgs e)
	{
		if (Topmost)
		{
			topWindowBtn.IsChecked = false;
		}
	}

	private void Login_OnClick(object sender, RoutedEventArgs e)
	{
		Login();
	}

	private void OpenSol_OnClick(object sender, RoutedEventArgs e)
	{
		if (_solutionActions != null)
		{
			((Action)_solutionActions[0])();
		}
	}

	private void OpenSolRemote_OnClick(object sender, RoutedEventArgs e)
	{
		if (_solutionActions != null && _solutionActions.Count() == 6)
		{
			((Action)_solutionActions[4])();
		}
	}

	private void OpenSolLocal_OnClick(object sender, RoutedEventArgs e)
	{
		if (_solutionActions != null && _solutionActions.Count() == 6)
		{
			((Action)_solutionActions[5])();
		}
	}

	private void SaveSolution_Click(object sender, RoutedEventArgs e)
	{
		if (_saveAction != null)
		{
			_saveAction(null);
		}
	}

	private void SaveSolutionRemote_Click(object sender, RoutedEventArgs e)
	{
		if (_saveRemoteAction != null)
		{
			_saveRemoteAction(null);
		}
	}

	private void SaveSolutionLocal_Click(object sender, RoutedEventArgs e)
	{
		if (_saveLocalAction != null)
		{
			_saveLocalAction(null);
		}
	}

	private void Solset_OnClick(object sender, RoutedEventArgs e)
	{
		if (_solutionManager != null)
		{
			if (Topmost)
			{
				topWindowBtn.IsChecked = false;
			}
			_solutionManager();
		}
	}

	private void Close_OnClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OpenBtn_OnClick(object sender, RoutedEventArgs e)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = ResourceBinding.FindResoure("打开设计");
		openFileDialog.Filter = string.Format("{0}.vmd|*.vmd", ResourceBinding.FindResoure("设计文件"));
		string initPath = GetInitPath("OpenSol");
		if (initPath != null)
		{
			openFileDialog.InitialDirectory = initPath;
		}
		if (openFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		if (!File.Exists(fileName))
		{
			SevMessageBox.Show("Lang_OpenFileErr", "Lang_FileNotEixt", MessageIcons.Error, isTranslate: true);
			return;
		}
		SaveInitPath("OpenSol", fileName);
		if (DoSave2Design() != SunEyeVision.Controls.DialogResult.Cancel)
		{
			string s = File.ReadAllText(fileName);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			DocumentManager.Instance().TempDesignerBuffer = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
			CloseHost(dosave: false);
			ReLoad();
		}
	}

	private void SaveAsBtn_Click(object sender, RoutedEventArgs e)
	{
		FileStream fileStream = null;
		try
		{
			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = ResourceBinding.FindResoure("Lang_DesignSave");
				saveFileDialog.OverwritePrompt = true;
				saveFileDialog.Filter = string.Format("{0}.vmd|*.vmd", ResourceBinding.FindResoure("设计文件"));
				string initPath = GetInitPath("OpenSol");
				if (initPath != null)
				{
					saveFileDialog.InitialDirectory = initPath;
				}
				if (saveFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK || string.IsNullOrEmpty(saveFileDialog.FileName) || saveFileDialog.FileName.Length > 260)
				{
					return;
				}
				SaveInitPath("OpenSol", saveFileDialog.FileName);
				using (fileStream = new FileStream(saveFileDialog.FileName, FileMode.OpenOrCreate))
				{
					fileStream.SetLength(0L);
					Save(save2Solution: false, null, isExcuteAction: true, save2Design: true);
					long length = DocumentManager.Instance().TempDesignerBuffer.Length;
					byte[] buffer = DocumentManager.Instance().TempDesignerBuffer.GetBuffer();
					fileStream.Write(buffer, 0, (int)length);
					fileStream.Flush(flushToDisk: true);
					fileStream.Seek(0L, SeekOrigin.Begin);
				}
				fileStream = null;
			}
			SevMessageBox.Show("Lang_DesignSave", "Lang_DesignSaveOK", MessageIcons.Ok, isTranslate: true);
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
			SevMessageBox.Show(ResourceBinding.FindResoure("Lang_DesignSave"), string.Format("{0} {1}", ResourceBinding.FindResoure("Savefailed"), ex.Message), MessageIcons.Error);
		}
		finally
		{
			fileStream?.Dispose();
		}
	}

	private void SetTopBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.BringToFrontCommand);
	}

	private void SetFrontBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.ForwardCommand);
	}

	private void SetBottomBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.SendToBackCommand);
	}

	private void SetBackBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.BackwardCommand);
	}

	private void AlignLeftBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignLeftCommand);
	}

	private void AlignCentertBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignCenterCommand);
	}

	private void AlignRightBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignRightCommand);
	}

	private void AlignUptBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignTopCommand);
	}

	private void AlignVCentertBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignMiddleCommand);
	}

	private void AlignDowntBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.AlignBottomCommand);
	}

	private void HCenter_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.HorizSpaceMakeEqual);
	}

	private void VCenter_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(Commands.VertSpaceMakeEqual);
	}

	private void UndoBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(ApplicationCommands.Undo);
	}

	private void RedoBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(ApplicationCommands.Redo);
	}

	private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
	{
		PerformAction(ApplicationCommands.Delete);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
