using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

public partial class SubRootRightContextMenu : ContextMenu, IComponentConnector
{
	private static Brush _CurrentColor = Brushes.Gray;

	private DesignItem curExtendedItem;

	private ContextMenu curContextMenu;

	public static SubRootRightContextMenu Instance { get; } = new SubRootRightContextMenu(null);

	public Brush CurrentColor
	{
		get
		{
			return _CurrentColor;
		}
		set
		{
			if (_CurrentColor != value)
			{
				_CurrentColor = value;
			}
		}
	}

	public SubRootRightContextMenu(DesignItem extendedItem)
	{
		InitializeComponent();
		curExtendedItem = extendedItem;
	}

	private void CopyItem_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			curContextMenu = CopyItem.GetParent<ContextMenu>();
			if (curContextMenu != null)
			{
				curContextMenu.Opened += CurContextMenu_Opened;
				CurContextMenu_Opened(null, null);
			}
		}
		else if (curContextMenu != null)
		{
			curContextMenu.Opened -= CurContextMenu_Opened;
		}
	}

	private void CurContextMenu_Opened(object sender, RoutedEventArgs e)
	{
		RootGridSelectedExtension rootGridSelectedExtension = curExtendedItem.Extensions.OfType<RootGridSelectedExtension>().FirstOrDefault();
		if (rootGridSelectedExtension != null)
		{
			if (rootGridSelectedExtension.CanCopy)
			{
				CopyItem.IsEnabled = true;
				CutItem.IsEnabled = true;
			}
			else
			{
				CopyItem.IsEnabled = false;
				CutItem.IsEnabled = false;
			}
			PasteItem.IsEnabled = rootGridSelectedExtension.CanPaste;
			FillColorItem.IsEnabled = rootGridSelectedExtension.CanChangeColor;
		}
	}

	private void FillColorItem_Click(object sender, RoutedEventArgs e)
	{
		curExtendedItem.Extensions.OfType<RootGridSelectedExtension>().FirstOrDefault()?.ChangeCellColor(CurrentColor);
	}

	private void ColorPickerControlView_Closed(object sender, RoutedEventArgs e)
	{
		FillColorItem_Click(null, null);
	}
}
