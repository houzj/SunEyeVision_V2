using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Controls;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class DefaultErrorService : IErrorService
{
	private sealed class AttachedErrorBalloon : ErrorBalloon
	{
		private FrameworkElement attachTo;

		public AttachedErrorBalloon(FrameworkElement attachTo, UIElement errorElement)
		{
			this.attachTo = attachTo;
			Content = errorElement;
		}

		internal void AttachEvents()
		{
			attachTo.Unloaded += OnCloseEvent;
			attachTo.PreviewKeyDown += OnCloseEvent;
			attachTo.PreviewMouseDown += OnCloseEvent;
			attachTo.LostFocus += OnCloseEvent;
		}

		private void OnCloseEvent(object sender, EventArgs e)
		{
			Close();
		}

		protected override void OnClosing(CancelEventArgs e)
		{
			attachTo.Unloaded -= OnCloseEvent;
			attachTo.PreviewKeyDown -= OnCloseEvent;
			attachTo.PreviewMouseDown -= OnCloseEvent;
			attachTo.LostFocus -= OnCloseEvent;
			base.OnClosing(e);
		}

		protected override void OnMouseDown(MouseButtonEventArgs e)
		{
			base.OnMouseDown(e);
			Close();
		}
	}

	private ServiceContainer services;

	public DefaultErrorService(DesignContext context)
	{
		services = context.Services;
	}

	public void ShowErrorTooltip(FrameworkElement attachTo, UIElement errorElement)
	{
		if (attachTo == null)
		{
			throw new ArgumentNullException("attachTo");
		}
		if (errorElement == null)
		{
			throw new ArgumentNullException("errorElement");
		}
		AttachedErrorBalloon attachedErrorBalloon = new AttachedErrorBalloon(attachTo, errorElement);
		Point point = attachTo.PointToScreen(new Point(0.0, attachTo.ActualHeight));
		attachedErrorBalloon.Left = point.X;
		attachedErrorBalloon.Top = point.Y - 8.0;
		attachedErrorBalloon.Focusable = false;
		ITopLevelWindow topLevelWindow = services.GetService<ITopLevelWindowService>()?.GetTopLevelWindow(attachTo);
		topLevelWindow?.SetOwner(attachedErrorBalloon);
		attachedErrorBalloon.Show();
		topLevelWindow?.Activate();
		attachedErrorBalloon.AttachEvents();
	}
}
