using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Apps.Localization;
using FrontendUI.Design.Controls;
using FrontendUI.Design.Extensions;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;
using VM.Controls;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(FrontendTabControl))]
public class FrontendTabControlAddExtension : PermanentAdornerProvider
{
	private Button selectionRect = null;

	private const double xOffSet = -5.0;

	private const double yOffSet = 1.0;

	private Control positionControl = null;

	private Control headerControl = null;

	private const int MaxPage = 20;

	public FrontendTabControlAddExtension()
	{
		selectionRect = new AddButton();
	}

	protected override void OnInitialized()
	{
		((AdornerProvider)this).OnInitialized();
		(((DefaultExtension)this).ExtendedItem.View as FrontendTabControl).InnerControlLoaded += FrontendTabControlAddExtension_AddButtonLoaded;
	}

	protected override void OnRemove()
	{
		((AdornerProvider)this).OnRemove();
		(((DefaultExtension)this).ExtendedItem.View as FrontendTabControl).InnerControlLoaded -= FrontendTabControlAddExtension_AddButtonLoaded;
		headerControl.SizeChanged -= HeaderControl_SizeChanged;
	}

	private void FrontendTabControlAddExtension_AddButtonLoaded(object sender, List<Control> e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		positionControl = e[0];
		headerControl = e[1];
		headerControl.SizeChanged += HeaderControl_SizeChanged;
		(((DefaultExtension)this).ExtendedItem.View as FrontendTabControl).InnerControlLoaded -= FrontendTabControlAddExtension_AddButtonLoaded;
		RelativePlacement val = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		((AdornerProvider)this).AddAdorners((AdornerPlacement)(object)val, new UIElement[1] { selectionRect });
		selectionRect.Click += SelectionRect_Click;
	}

	private void HeaderControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Point point = positionControl.TranslatePoint(default, ((DefaultExtension)this).ExtendedItem.View);
		AdornerPlacement placement = AdornerPanel.GetPlacement((UIElement)selectionRect);
		RelativePlacement val = (RelativePlacement)(object)((placement is RelativePlacement) ? placement : null);
		val.XOffset = point.X + selectionRect.Width + -5.0;
		val.YOffset = point.Y + selectionRect.Height + 1.0;
		((UIElement)VisualTreeHelper.GetParent(selectionRect))?.InvalidateArrange();
	}

	private void SelectionRect_Click(object sender, RoutedEventArgs e)
	{
		if ((((DefaultExtension)this).ExtendedItem.View as ItemsControl).Items.Count >= 20)
		{
			HikMessageBox.Show(string.Format("{0}{1}", AppLocalizationService.GetLang("Lang_NumOutErr"), 20), MessageIcons.Warning);
			return;
		}
		ChangeGroup val = ((DefaultExtension)this).ExtendedItem.OpenGroup("Add Page");
		object service = ((DefaultExtension)this).Services.GetService(typeof(IComponentService));
		IComponentService val2 = (IComponentService)((service is IComponentService) ? service : null);
		FrontendTabItem frontendTabItem = new FrontendTabItem();
		frontendTabItem.IsSelected = true;
		SubRoot subRoot = new SubRoot();
		DesignItem val3 = val2.RegisterComponentForDesigner((object)frontendTabItem);
		((ICollection<DesignItem>)((DefaultExtension)this).ExtendedItem.ContentProperty.CollectionElements).Add(val3);
		((DefaultExtension)this).ExtendedItem.Services.Component.SetDefaultPropertyValues(val3);
		((DefaultExtension)this).ExtendedItem.Services.ExtensionManager.ApplyDefaultInitializers(val3);
		val3.Properties[HeaderedContentControl.HeaderProperty].SetValue((object)string.Format("{0}{1}", AppLocalizationService.GetLang("图像"), ((ICollection<DesignItem>)((DefaultExtension)this).ExtendedItem.ContentProperty.CollectionElements).Count - 1));
		DesignItem val4 = val2.RegisterComponentForDesigner((object)subRoot);
		val3.ContentProperty.SetValue((object)val4);
		val3.Services.Component.SetDefaultPropertyValues(val4);
		val3.Services.ExtensionManager.ApplyDefaultInitializers(val4);
		val4.Properties[FrameworkElement.WidthProperty].SetValue((object)double.NaN);
		val4.Properties[FrameworkElement.HeightProperty].SetValue((object)double.NaN);
		val.Commit();
	}
}
