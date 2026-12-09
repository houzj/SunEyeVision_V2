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
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.FrontendUI.WPF;

public partial class FrontendRootControl : UserControl, IDisposable, IComponentConnector
{
	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(FrontendRootControl), new PropertyMetadata(true));

	private bool bRender = false;

	private bool bLoad = false;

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

	private void SevSolution_OnSolutionLoadEndCallBack(object sender, EndEventArgs args)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			LoadFrontendSource();
		}));
	}

	public void LoadFrontendSource()
	{
		CloseContent();
		byte[] array = SevSolution.Instance.UserData["DESIGNERBUFFER"];
		if (array == null)
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream(array, 0, array.Length - 1, writable: true, publiclyVisible: true);
		memoryStream?.Seek(0L, SeekOrigin.Begin);
		if (memoryStream == null)
		{
			LogHelper.frontedLog.Info((object)"No Find FrontedData.");
			return;
		}
		object obj = new object();
		using (XmlReader reader = XmlReader.Create(memoryStream))
		{
			obj = XamlReader.Load(reader);
		}
		memoryStream.Dispose();
		memoryStream.Close();
		if (obj is Root root)
		{
			root.SetBinding(Root.IsParamsEditStateProperty, new Binding("IsParamsEditState")
			{
				Source = this
			});
			if (ActualWidth != 0.0 && ActualHeight != 0.0)
			{
				Size size = root.Size;
				Size size2 = new Size(ActualWidth, ActualHeight);
				root.AutoChangeSizeForSDKMode(size, size2);
				root.Size = size2;
			}
			Content = root;
		}
	}

	public void AutoChangeSizeForSDKMode(Root ctrl = null, bool isWhetherToActivelyChangeTheSize = false)
	{
		if (ActualWidth == 0.0 || ActualHeight == 0.0)
		{
			return;
		}
		if (ctrl == null && Content != null)
		{
			ctrl = Content as Root;
		}
		if (ctrl != null)
		{
			Size size = ctrl.Size;
			Size size2 = new Size(ActualWidth, ActualHeight);
			if (isWhetherToActivelyChangeTheSize)
			{
				ctrl.AutoChangeSizeForSDKMode(size, size2);
			}
			else
			{
				ctrl.Size = size2;
			}
			Content = ctrl;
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
		if (Content != null)
		{
			if (Content is IDisposable disposable)
			{
				disposable.Dispose();
			}
			Content = null;
		}
	}

	public void Dispose()
	{
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		CloseContent();
	}
}
