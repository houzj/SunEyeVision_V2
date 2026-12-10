using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.FrontendUI.Design;

public partial class FrontendRootControl : Control, IDisposable, IComponentConnector
{
	private bool bRender = false;

	private bool bLoad = false;

	private FrontendWindow tempFrontendWindow;

	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(FrontendRootControl), new PropertyMetadata(true));

	public ContentControl rootContentControl { get; } = new ContentControl();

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

	public FrontendRootControl()
	{
		InitializeComponent();
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnSolutionLoadEndCallBack += SevSolution_OnSolutionLoadEndCallBack;
		Loaded += (object s, RoutedEventArgs e) =>
		{
			bLoad = true;
			if (bRender && bLoad)
			{
				AutoChangeSizeForSDKMode();
			}
		};
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			bLoad = false;
			bRender = false;
		};
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		base.OnRender(drawingContext);
		bRender = true;
		if (bRender && bLoad)
		{
			AutoChangeSizeForSDKMode();
		}
	}

	public void LoadFrontendSource()
	{
		CloseContent();
		LoadData();
	}

	private void LoadData()
	{
		try
		{
			byte[] array = SevSolution.Instance.UserData["DESIGNERBUFFER"];
			if (array == null)
			{
				return;
			}
			using MemoryStream memoryStream = new MemoryStream(array, 0, array.Length - 1, writable: true, publiclyVisible: true);
			memoryStream?.Seek(0L, SeekOrigin.Begin);
			if (memoryStream == null)
			{
				LogHelper.frontedLog.Info("No Find FrontedData.");
				return;
			}
			object obj = new object();
			using (XmlReader reader = XmlReader.Create(memoryStream))
			{
				obj = XamlReader.Load(reader);
			}
			memoryStream.Dispose();
			memoryStream.Close();
			if (obj == null)
			{
				return;
			}
			tempFrontendWindow = obj as FrontendWindow;
			if (tempFrontendWindow != null && tempFrontendWindow.Content is DockControl dockControl)
			{
				FrontendWindowData.Instance.OnInitDesignerSurfaceEndChanged();
				dockControl.SetBinding(DockControl.IsParamsEditStateProperty, new Binding("IsParamsEditState")
				{
					Source = this
				});
				if (rootContentControl != null)
				{
					rootContentControl.Content = dockControl;
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public void AutoChangeSizeForSDKMode(Root ctrl = null, bool isWhetherToActivelyChangeTheSize = false)
	{
		if (ActualWidth == 0.0 || ActualHeight == 0.0)
		{
			return;
		}
		if (ctrl == null && rootContentControl != null && rootContentControl.Content != null)
		{
			ctrl = rootContentControl.Content as Root;
		}
		if (ctrl != null)
		{
			Size size = ctrl.Size;
			Size size2 = new Size(ActualWidth, ActualHeight);
			if (!isWhetherToActivelyChangeTheSize)
			{
				ctrl.Size = size2;
			}
			if (rootContentControl != null)
			{
				rootContentControl.Content = ctrl;
			}
		}
	}

	public long GetBaseHandle()
	{
		return (long)SevSolution.Instance.BaseHandle;
	}

	public void LoadSol(string strPath, string strPassword)
	{
		try
		{
			SevSolution.Load(strPath, strPassword);
		}
		catch (SevCoreException ex)
		{
			MessageBox.Show(ex.errorMessage);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message + ex2.StackTrace);
		}
	}

	private void CloseContent()
	{
		try
		{
			if (rootContentControl == null || rootContentControl.Content == null)
			{
				return;
			}
			if (rootContentControl.Content is IDisposable disposable)
			{
				disposable.Dispose();
			}
			rootContentControl.Content = null;
			if (tempFrontendWindow != null)
			{
				tempFrontendWindow.Close();
				tempFrontendWindow = null;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		GC.Collect();
	}

	public void Dispose()
	{
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		CloseContent();
	}

	private void SevSolution_OnSolutionLoadEndCallBack(object sender, EndEventArgs args)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			LoadFrontendSource();
		}));
	}
}
