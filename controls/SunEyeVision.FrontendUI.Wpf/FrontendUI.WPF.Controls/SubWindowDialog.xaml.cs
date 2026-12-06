using System;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.PcUi.App;
using SunEyeVision.FrontendUI.Wpf.Helper;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public partial class SubWindowDialog : BaseWindow, IComponentConnector
{
	public SubWindowDialog()
	{
		InitializeComponent();
	}

	private void OnSolutionLoadeded(object sender, EventArgs e)
	{
		Close();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (DataContext is SubWindow subWindow)
		{
			object obj = (string.IsNullOrEmpty(subWindow.Document) ? ParseXaml(new MemoryStream(DocumentManager.Instance().DefaultSubBuffer)) : ParseXaml(subWindow.Document.Base64StringToString()));
			RootControl rootControl = (RootControl)(Content = obj as RootControl);
			if (rootControl != null)
			{
				double height = rootControl.Height;
				double width = rootControl.Width;
				Height = height + 34.0;
				Width = width + 4.0;
			}
			if (rootControl != null && rootControl.HeaderBrush != null)
			{
				Brush topBorderBrush = (HeaderBrush = rootControl.HeaderBrush);
				TopBorderBrush = topBorderBrush;
			}
			if (rootControl != null)
			{
				rootControl.Height = double.NaN;
				rootControl.Width = double.NaN;
				rootControl.HorizontalAlignment = HorizontalAlignment.Stretch;
				rootControl.VerticalAlignment = VerticalAlignment.Stretch;
				WpfScreen screenFrom = WpfScreen.GetScreenFrom(this);
				double left = (screenFrom.WorkingArea.Width - ActualWidth) / 2.0 + screenFrom.WorkingArea.Left;
				double top = (screenFrom.WorkingArea.Height - ActualHeight) / 2.0 + screenFrom.WorkingArea.Top;
				Left = left;
				Top = top;
			}
		}
	}

	public static object ParseXaml(string xml)
	{
		try
		{
			return XamlReader.Parse(xml);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static object ParseXaml(Stream ms)
	{
		try
		{
			using (ms)
			{
				return XamlReader.Load(ms);
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		if (DataContext is SubWindow subWindow)
		{
			subWindow._dialog = null;
		}
		if (Content is IDisposable disposable)
		{
			disposable.Dispose();
		}
		Content = null;
		DataContext = null;
	}
}
