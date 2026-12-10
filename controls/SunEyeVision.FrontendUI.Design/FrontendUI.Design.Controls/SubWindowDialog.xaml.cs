using System;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.PcUi.App;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Controls;

public partial class SubWindowDialog : BaseWindow, IComponentConnector
{
	public SubWindowDialog()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (!(DataContext is SubWindow subWindow))
		{
			return;
		}
		object obj = (string.IsNullOrEmpty(subWindow.Document) ? ParseXaml(new MemoryStream(DocumentManager.Instance().DefaultSubBuffer)) : ParseXaml(subWindow.Document.Base64StringToString()));
		if (obj is SubRoot subRoot)
		{
			Content = subRoot;
			if (subRoot != null)
			{
				double height = subRoot.Height;
				double width = subRoot.Width;
				Height = height + 34.0;
				Width = width + 4.0;
			}
			if (subRoot != null && subRoot.HeaderBrush != null)
			{
				Brush topBorderBrush = (HeaderBrush = subRoot.HeaderBrush);
				TopBorderBrush = topBorderBrush;
			}
			subRoot.AutoStrechA = true;
			subRoot.Height = double.NaN;
			subRoot.Width = double.NaN;
			subRoot.HorizontalAlignment = HorizontalAlignment.Stretch;
			subRoot.VerticalAlignment = VerticalAlignment.Stretch;
			WpfScreen screenFrom = WpfScreen.GetScreenFrom(this);
			double left = (screenFrom.WorkingArea.Width - ActualWidth) / 2.0 + screenFrom.WorkingArea.Left;
			double top = (screenFrom.WorkingArea.Height - ActualHeight) / 2.0 + screenFrom.WorkingArea.Top;
			Left = left;
			Top = top;
			FrontendWindowData.Instance.OnInitDesignerSurfaceEndChanged();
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
