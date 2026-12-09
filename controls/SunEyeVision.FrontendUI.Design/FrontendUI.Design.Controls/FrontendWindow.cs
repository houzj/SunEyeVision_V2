using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PcUi.App.Controls;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class FrontendWindow : BaseWindow
{
	[Serializable]
	public class FrontendWindowLocationData
	{
		public double Left { get; set; }

		public double Top { get; set; }
	}

	private HwndSource _hwndSource;

	private IntPtr _hwnd = IntPtr.Zero;

	public const int SWP_NOMOVE = 2;

	public const int SWP_NOSIZE = 1;

	public const int WM_WINDOWPOSCHANGING = 70;

	private const int WM_SYSCOMMAND = 274;

	private const int SC_MOVE = 61458;

	private bool bDisposeMainWindow = true;

	private bool _bExecuteDisposed = false;

	public static readonly DependencyProperty IsShowProgressMaskProperty;

	public static readonly DependencyProperty ProgressProperty;

	public static readonly DependencyProperty MaskMessageProperty;

	private ProgressMask progressMask;

	private AdornerLayer adornerLayer;

	private FrontendWindowAdorner frontendWindowAdorner;

	public static readonly DependencyProperty VersionInfoProperty;

	private DelegateCommand<object> maxBtnCommand = null;

	private System.Windows.Rect normalPosition;

	public static readonly DependencyProperty IsHideTaskBarProperty;

	public static readonly DependencyProperty IsMaxedProperty;

	private string _partialFilePath = "\\myLibs\\SunEyeVision.FrontendUI.WPF\\FrontendWindowData.dat";

	public IntPtr Hwnd => _hwnd;

	public bool BDisposeMainWindow
	{
		get
		{
			return bDisposeMainWindow;
		}
		set
		{
			bDisposeMainWindow = value;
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

	public string VersionInfo
	{
		get
		{
			return (string)GetValue(VersionInfoProperty);
		}
		set
		{
			SetValue(VersionInfoProperty, value);
		}
	}

	public ICommand MaxBtnCommand => (ICommand)(maxBtnCommand ?? (maxBtnCommand = new DelegateCommand<object>((Action<object>)MaxBtnExcute)));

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

	static FrontendWindow()
	{
		IsShowProgressMaskProperty = DependencyProperty.Register("IsShowProgressMask", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false, OnIsShowProgressMaskChanged));
		ProgressProperty = DependencyProperty.Register("Progress", typeof(double), typeof(FrontendWindow), new PropertyMetadata(0.0));
		MaskMessageProperty = DependencyProperty.Register("MaskMessage", typeof(string), typeof(FrontendWindow), new PropertyMetadata(null));
		VersionInfoProperty = DependencyProperty.Register("VersionInfo", typeof(string), typeof(FrontendWindow), new PropertyMetadata("V1.0.0"));
		IsHideTaskBarProperty = DependencyProperty.Register("IsHideTaskBar", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false));
		IsMaxedProperty = DependencyProperty.Register("IsMaxed", typeof(bool), typeof(FrontendWindow), new PropertyMetadata(false));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(FrontendWindow));
	}

	public FrontendWindow()
	{
		if (!Resources.Contains(LocalizationResourceDictionary.Instance))
		{
			Resources.MergedDictionaries.Add((ResourceDictionary)(object)LocalizationResourceDictionary.Instance);
		}
		if (FrontendWindowData.Instance.DisplayMode == DisplayModeEnum.Running)
		{
			FrontendWindowData.UpdateAssemblyInfo();
			RemoveHandlerVM();
			AddHandlerVM();
		}
		Loaded += (object s, RoutedEventArgs e) =>
		{
			if (TitleBar is TitleBar titleBar)
			{
				Topmost = titleBar.TopmostAble;
				MoveAble = titleBar.MoveAble;
				IsHideTaskBar = titleBar.HideTaskBarEnable;
				Title = titleBar.TitleName;
			}
			SetWindowProperty();
			GetFrontendWindowData();
		};
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (msg == 163 || msg == 3 || wParam == (IntPtr)61458)
		{
			handled = true;
			wParam = IntPtr.Zero;
		}
		return IntPtr.Zero;
	}

	private void WsInitialized(object sender, EventArgs e)
	{
		_hwndSource = PresentationSource.FromVisual(this) as HwndSource;
		if (_hwndSource != null)
		{
			_hwnd = _hwndSource.Handle;
			_hwndSource.AddHook(WndProc);
		}
	}

	private void DeInitialized()
	{
		if (_hwndSource != null)
		{
			_hwndSource.RemoveHook(WndProc);
			_hwndSource.Dispose();
			_hwndSource = null;
		}
		if (!(_hwnd == IntPtr.Zero))
		{
			_hwnd = IntPtr.Zero;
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
		if (frontendWindowAdorner != null)
		{
			adornerLayer?.Remove(frontendWindowAdorner);
			frontendWindowAdorner = null;
		}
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
		adornerLayer = AdornerLayer.GetAdornerLayer(Content as DockControl);
		if (adornerLayer != null)
		{
			frontendWindowAdorner = new FrontendWindowAdorner(adornerLayer)
			{
				Child = new Border
				{
					BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0),
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(150, 0, 0, 0)),
					Child = progressMask
				}
			};
			adornerLayer.Add(frontendWindowAdorner);
		}
	}

	private void MaxBtnExcute(object ischeckedObj)
	{
		if (IsHideTaskBar)
		{
			SwitchMaxedShowWindowWithHideTaskBar();
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		CommonMethod.TriggerDataCenterLoad(SevSolution.Instance);
	}

	public override void Close()
	{
		base.Close();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
		if (!e.Cancel)
		{
			BindingOperations.ClearAllBindings(this);
			Dispose();
			SetFrontendWindowData();
		}
	}

	internal void Dispose()
	{
		if (_bExecuteDisposed)
		{
			return;
		}
		_bExecuteDisposed = true;
		Dispatcher.Invoke(() =>
		{
			List<SubRoot> allSubRoot = GetAllSubRoot();
			if (allSubRoot != null)
			{
				int count = allSubRoot.Count;
				for (int i = 0; i < count; i++)
				{
					SubRoot subRoot = allSubRoot[i];
					if (subRoot != null)
					{
						subRoot.DisposeControl();
						subRoot = null;
					}
				}
			}
			allSubRoot.Clear();
			allSubRoot = null;
			if (Content is DockControl dockControl && dockControl != null)
			{
				if (dockControl.Content is FrontendTabControl frontendTabControl && frontendTabControl != null)
				{
					frontendTabControl.Items.Clear();
					FrontendTabControl frontendTabControl2 = null;
				}
				dockControl.Content = null;
				dockControl.LeftBar = null;
				dockControl.RightBar = null;
				dockControl.BottomBar = null;
				DockControl dockControl2 = null;
			}
		});
		if (FrontendWindowData.Instance.DisplayMode == DisplayModeEnum.Running)
		{
			RemoveHandlerVM();
		}
		RemoveMask();
	}

	private List<SubRoot> GetAllSubRoot()
	{
		List<SubRoot> list = new List<SubRoot>();
		if (TitleBar is CustomTitleBar customTitleBar)
		{
			list.AddRange(customTitleBar.Children.OfType<SubRoot>());
		}
		if (Content is DockControl dockControl)
		{
			if (dockControl?.Content is FrontendTabControl frontendTabControl)
			{
				foreach (FrontendTabItem item4 in (IEnumerable)frontendTabControl.Items)
				{
					if (item4.Content is SubRoot item)
					{
						list.Add(item);
					}
				}
			}
			if (dockControl?.LeftBar is SubRoot item2)
			{
				list.Add(item2);
			}
			if (dockControl?.RightBar is SubRoot item3)
			{
				list.Add(item3);
			}
		}
		return list;
	}

	private void AddHandlerVM()
	{
		FrontendWindowData.CreateNewDesignEvent += FrontendWindowData_CreateNewDesign;
		SevSolution.OnSolutionLoadBeginCallBack += SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionLoadEndCallBack += SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnExecuteAfterLoadStart += SevSolution_OnExecuteAfterLoadStart;
		SevSolution.OnExecuteAfterLoadFinally += SevSolution_OnExecuteAfterLoadFinally;
		SevSolution.OnSolutionSaveBeginCallBack += SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveProgressCallBack += SevSolution_OnSolutionSaveProgressCallBack;
		SevSolution.OnSolutionSaveEndCallBack += SevSolution_OnSolutionSaveEndCallBack;
	}

	private void RemoveHandlerVM()
	{
		FrontendWindowData.CreateNewDesignEvent -= FrontendWindowData_CreateNewDesign;
		SevSolution.OnSolutionLoadBeginCallBack -= SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnExecuteAfterLoadStart -= SevSolution_OnExecuteAfterLoadStart;
		SevSolution.OnExecuteAfterLoadFinally -= SevSolution_OnExecuteAfterLoadFinally;
		SevSolution.OnSolutionSaveBeginCallBack -= SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack -= SevSolution_OnSolutionSaveEndCallBack;
		SevSolution.OnSolutionSaveProgressCallBack -= SevSolution_OnSolutionSaveProgressCallBack;
	}

	private void ReLoad()
	{
		Dispose();
		Window window = FrontendWindowData.Instance.InitRunWindowFromDesignData();
		if (window != null)
		{
			window.ShowInTaskbar = true;
			window.Show();
			Ioc.Get<IApplicationOperation>()?.ReplaceMainWindow(window);
			BDisposeMainWindow = false;
			Close();
		}
	}

	private void SetWindowProperty()
	{
		if (FrontendWindowData.Instance.DisplayMode != DisplayModeEnum.Running)
		{
			return;
		}
		try
		{
			string config = ConfigurationHelper.GetConfig("IsMaximizedWhenFrontendIndependently");
			if (bool.TryParse(config, out var result) && result)
			{
				if (IsHideTaskBar)
				{
					OnMaxedShowWindowWithHideTaskBar();
					return;
				}
				OffMaxedShowWindowWithHideTaskBar();
				WindowState = WindowState.Maximized;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void FrontendWindowData_CreateNewDesign(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			ReLoad();
		});
	}

	private void SevSolution_OnSolutionSaveBeginCallBack(object sender, ObjectEventArgs args)
	{
		Dispatcher.Invoke(() =>
		{
			MaskMessage = SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("方案保存中");
			IsShowProgressMask = true;
		});
	}

	private void SevSolution_OnSolutionSaveProgressCallBack(object sender, ObjectEventArgs args)
	{
		uint progress = (uint)args.Param;
		Dispatcher.Invoke(() =>
		{
			Progress = progress;
		});
	}

	private void SevSolution_OnSolutionSaveEndCallBack(object sender, EndEventArgs args)
	{
		Dispatcher.Invoke(() =>
		{
			if (IsShowProgressMask)
			{
				IsShowProgressMask = false;
			}
		});
	}

	private void SevSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
		Dispatcher.Invoke(() =>
		{
			IsShowProgressMask = true;
			MaskMessage = SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("方案加载中");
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

	private void SevSolution_OnSolutionLoadEndCallBack(object sender, EndEventArgs args)
	{
		DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
		Dispatcher.Invoke(() =>
		{
			if (IsShowProgressMask)
			{
				IsShowProgressMask = false;
			}
			if (!CSevObjectBase.GetIsSDKMode())
			{
				ReLoad();
			}
		});
	}

	private void SevSolution_OnExecuteAfterLoadStart(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			IsShowProgressMask = true;
			MaskMessage = SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_CalculatorCInitial");
			Progress = 99.0;
		});
	}

	private void SevSolution_OnExecuteAfterLoadFinally(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			if (IsShowProgressMask)
			{
				IsShowProgressMask = false;
			}
		});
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
		if (TitleBar is TitleBar { MoveAble: not false })
		{
			MoveAble = true;
		}
		IsMaxed = false;
	}

	protected override void Header_DoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (IsHideTaskBar)
		{
			SwitchMaxedShowWindowWithHideTaskBar();
		}
		else
		{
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
		if (FrontendWindowData.Instance.DisplayMode != DisplayModeEnum.Running)
		{
			WindowStartupLocation = WindowStartupLocation.CenterOwner;
		}
		else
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
					FrontendWindowLocationData frontendWindowLocationData = binaryFormatter.Deserialize(fileStream) as FrontendWindowLocationData;
					if (frontendWindowLocationData.Left < SystemParameters.WorkArea.Width && frontendWindowLocationData.Top < SystemParameters.WorkArea.Height && frontendWindowLocationData.Left >= 0.0 && frontendWindowLocationData.Top >= 0.0)
					{
						Left = frontendWindowLocationData.Left;
						Top = frontendWindowLocationData.Top;
					}
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			finally
			{
				fileStream?.Dispose();
			}
		}
	}

	private void SetFrontendWindowData()
	{
		if (FrontendWindowData.Instance.DisplayMode != DisplayModeEnum.Running || (FrontendWindowData.Instance.DisplayMode == DisplayModeEnum.Running && IsHideTaskBar && IsMaxed))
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
			FrontendWindowLocationData graph = new FrontendWindowLocationData
			{
				Left = left,
				Top = top
			};
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(fileStream, graph);
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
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
}
