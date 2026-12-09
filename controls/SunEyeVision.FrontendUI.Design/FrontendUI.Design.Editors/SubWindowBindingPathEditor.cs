using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shell;
using SunEyeVision.ColorTheme;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class SubWindowBindingPathEditor : CustomEditorBase
{
	public override bool IsOnlyShowBtn => true;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (PropertyItemA?.DataSourceObj is SubWindow subWindow)
		{
			FrontendEdit frontendEdit = new FrontendEdit(subWindow, bSubDesign: true);
			BaseWindow baseWindow = new BaseWindow();
			baseWindow.AllowsTransparency = false;
			baseWindow.ResizeMode = ResizeMode.NoResize;
			baseWindow.ShowInTaskbar = true;
			baseWindow.Height = 800.0;
			baseWindow.Width = 1400.0;
			baseWindow.TitleBar = new TextBlock
			{
				Text = subWindow.Text,
				ToolTip = subWindow.Text,
				TextTrimming = TextTrimming.CharacterEllipsis,
				Margin = new Thickness(10.0, 0.0, 10.0, 0.0),
				FontSize = 13.0,
				FontWeight = FontWeights.Bold,
				FontStyle = FontStyles.Normal,
				FontFamily = new FontFamily("Microsoft YaHei"),
				VerticalAlignment = VerticalAlignment.Center,
				Foreground = (((ResourceDictionary)(object)ColorThemesResourceDictionary.GetInstance())[(object)"Col_SubForm_HeaderBrush_Foreground"] as SolidColorBrush)
			};
			BaseWindow baseWindow2 = baseWindow;
			WindowChrome.SetIsHitTestVisibleInChrome(baseWindow2.TitleBar as FrameworkElement, hitTestVisible: true);
			baseWindow2.Content = frontendEdit;
			int num = 1;
			BaseWindow baseWindow3 = FrontendWindowData.GetParentBaseWindow(subWindow);
			while (baseWindow3 != null && !(baseWindow3 is EditFrontendWindow))
			{
				baseWindow3 = baseWindow3.Owner as BaseWindow;
				num++;
			}
			subWindow.Depth = num;
			FrontendWindowData.Instance.CurSubDesignDepth = num;
			baseWindow2.ShowDialog();
			frontendEdit.UpdateSubRootStr();
			UpdateNewValue(frontendEdit.SubRootStr.String2Base64());
			frontendEdit.Close(isShowCancelBtn: false);
			frontendEdit = null;
			FrontendWindowData.Instance.CurSubDesignDepth--;
		}
		return null;
	}

	private void SubWindowBindingPathEditor_BtnClickEvent(object sender, RoutedEventArgs e)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(sender as FrameworkElement)?.GetDesignContext();
		if (val == null)
		{
			return;
		}
		DesignItem val2 = ModelTools.GetAllDesignItems(val)?.Where((DesignItem w) => w.Component is FrontendTabControl).FirstOrDefault();
		if (val2 != null)
		{
			object service = val.Services.GetService(typeof(IComponentService));
			IComponentService val3 = (IComponentService)((service is IComponentService) ? service : null);
			if (val3 != null)
			{
				FrontendTabItem frontendTabItem = new FrontendTabItem();
				SubRoot subRoot = new SubRoot();
				DesignItem val4 = val3.RegisterComponentForDesigner((object)frontendTabItem);
				((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Add(val4);
				val2.Services.Component.SetDefaultPropertyValues(val4);
				val2.Services.ExtensionManager.ApplyDefaultInitializers(val4);
				val4.Properties[HeaderedContentControl.HeaderProperty].SetValue((object)string.Format("{0}{1}", AppLocalizationService.GetLang("子界面"), ((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Count - 1));
				DesignItem val5 = val3.RegisterComponentForDesigner((object)subRoot);
				val4.ContentProperty.SetValue((object)val5);
				val4.Services.Component.SetDefaultPropertyValues(val5);
				val4.Services.ExtensionManager.ApplyDefaultInitializers(val5);
				val5.Properties[FrameworkElement.WidthProperty].SetValue((object)double.NaN);
				val5.Properties[FrameworkElement.HeightProperty].SetValue((object)double.NaN);
			}
		}
	}
}
