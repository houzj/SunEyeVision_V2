using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class MouseOverExtensionServer : DefaultExtensionServer
{
	private IExtensionItem _lastItem = null;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (Context != null)
		{
			Context.PreviewMouseMove += MouseOverExtensionServer_PreviewMouseMove;
			Context.MouseLeave += Context_MouseLeave;
		}
	}

	private void Context_MouseLeave(object sender, MouseEventArgs e)
	{
		if (_lastItem != null)
		{
			IExtensionItem lastItem = _lastItem;
			_lastItem = null;
			ReapplyExtensions(new IExtensionItem[1] { lastItem });
		}
	}

	private void MouseOverExtensionServer_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		IExtensionItem element = null;
		VisualTreeHelper.HitTest(Context, (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is AdornerLayer)
			{
				return HitTestFilterBehavior.ContinueSkipSelf;
			}
			if (Extension.GetDisableMouseOverExtensions(potentialHitTestTarget))
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (potentialHitTestTarget is IExtensionItem)
			{
				element = potentialHitTestTarget as IExtensionItem;
				return HitTestFilterBehavior.Continue;
			}
			return HitTestFilterBehavior.Continue;
		}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition(Context)));
		IExtensionItem lastItem = _lastItem;
		_lastItem = element;
		if (lastItem != null && lastItem != element)
		{
			ReapplyExtensions(new IExtensionItem[2] { lastItem, element });
		}
		else
		{
			ReapplyExtensions(new IExtensionItem[1] { element });
		}
	}

	public override bool ShouldApplyExtensions(IExtensionItem extendedItem)
	{
		return extendedItem == _lastItem;
	}
}
