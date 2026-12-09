using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.ShowActiveArea;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Designer.ShowActiveArea;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.UIVersionControlManager;
using SunEyeVision.Controls;
using SunEyeVision.BaseControls.Base.ImageView.Shape;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class SubRoot : Root, ISubPanelRoot, IShowActiveArea, ITemplateSelectable
{
	private GridBlockRender gridBlockRender;

	private GridCellLineRender gridCellLineRender;

	public static readonly DependencyProperty SubRootTemplateTypeProperty = DependencyProperty.Register("SubRootTemplateType", typeof(string), typeof(SubRoot), new PropertyMetadata("Default"));

	public static readonly DependencyProperty IsShowCellLineProperty = DependencyProperty.Register("IsShowCellLine", typeof(bool), typeof(SubRoot), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsArrange));

	public static readonly DependencyProperty CellLineColorProperty = DependencyProperty.Register("CellLineColor", typeof(Brush), typeof(SubRoot), new FrameworkPropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF1E1E1E")), FrameworkPropertyMetadataOptions.AffectsArrange));

	private List<GridBlockInfo> gridBlockInfos = new List<GridBlockInfo>();

	private const char SpilteChar = ';';

	internal const char InfoSpilteChar = ',';

	public static readonly DependencyProperty BlockInfosProperty = DependencyProperty.Register("BlockInfos", typeof(string), typeof(SubRoot), new FrameworkPropertyMetadata(null, OnBlockInfosChanged));

	private bool isDoBlockInfosChanged = true;

	private Brush tempBrush = null;

	private IEnumerable<SubBorder> SubBorders => Children.OfType<SubBorder>();

	[CustomEditor(typeof(GridSplitEditor))]
	[ShowInPropertyGrid("分割", "Lang_baseLayout", false, false, "Layout", 99, 99, true, CategorySortNumberA = 1)]
	public object SplitEditor { get; set; }

	[CustomEditor(typeof(SubRootTemplateEditor))]
	[ShowInPropertyGrid("分割模板", "Split_Temp", false, false, "Layout", 99, 99, true)]
	public string SubRootTemplateType
	{
		get
		{
			return (string)GetValue(SubRootTemplateTypeProperty);
		}
		set
		{
			SetValue(SubRootTemplateTypeProperty, value);
		}
	}

	[ShowInPropertyGrid("Lang_IsShowCellLine", "Lang_Appearance", false, true, null, 99, 99, true)]
	public bool IsShowCellLine
	{
		get
		{
			return (bool)GetValue(IsShowCellLineProperty);
		}
		set
		{
			SetValue(IsShowCellLineProperty, value);
		}
	}

	[ShowInPropertyGrid("Lang_CellLineColor", "Lang_Appearance", false, true, null, 99, 99, true)]
	public Brush CellLineColor
	{
		get
		{
			return (Brush)GetValue(CellLineColorProperty);
		}
		set
		{
			SetValue(CellLineColorProperty, value);
		}
	}

	private List<GridBlockInfo> GridBlockInfos
	{
		get
		{
			if (gridBlockInfos == null)
			{
				gridBlockInfos = new List<GridBlockInfo>();
				UpdateBlockListInfos();
			}
			return gridBlockInfos;
		}
	}

	public string BlockInfos
	{
		get
		{
			return (string)GetValue(BlockInfosProperty);
		}
		set
		{
			SetValue(BlockInfosProperty, value);
		}
	}

	protected override int VisualChildrenCount => base.VisualChildrenCount + 2;

	public event EventHandler<SubBorder> CombinRangeChanged;

	public SubRoot()
	{
		Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
		gridBlockRender = new GridBlockRender(this);
		gridCellLineRender = new GridCellLineRender(this);
		AddVisualChild(gridBlockRender);
		AddVisualChild(gridCellLineRender);
		ClipToBounds = true;
	}

	internal bool JudgePointInCombin2(Point point)
	{
		foreach (SubBorder subBorder in SubBorders)
		{
			Rect rect = new Rect(Grid.GetColumn(subBorder), Grid.GetRow(subBorder), Grid.GetColumnSpan(subBorder), Grid.GetRowSpan(subBorder));
			if (rect.X + rect.Width > (double)((ColumnDefinitions.Count == 0) ? 1 : ColumnDefinitions.Count) || rect.Y + rect.Height > (double)((RowDefinitions.Count == 0) ? 1 : RowDefinitions.Count))
			{
				return false;
			}
			rect.Inflate(-0.01, -0.01);
			if (rect.Contains(point))
			{
				return true;
			}
		}
		return false;
	}

	internal bool JudgePointInCombin(Point point)
	{
		Border border;
		return JudgePointInCombin(point, out border);
	}

	internal bool JudgePointInCombin(Point point, out Border border)
	{
		border = null;
		foreach (SubBorder subBorder in SubBorders)
		{
			Rect rect = new Rect(Grid.GetColumn(subBorder), Grid.GetRow(subBorder), Grid.GetColumnSpan(subBorder), Grid.GetRowSpan(subBorder));
			if (rect.X + rect.Width > (double)((ColumnDefinitions.Count == 0) ? 1 : ColumnDefinitions.Count) || rect.Y + rect.Height > (double)((RowDefinitions.Count == 0) ? 1 : RowDefinitions.Count))
			{
				return false;
			}
			double colOffset = RootGridSelectedExtension.GetColOffset(this, (int)rect.X);
			double rowOffset = RootGridSelectedExtension.GetRowOffset(this, (int)rect.Y);
			double cellWidth = RootGridSelectedExtension.GetCellWidth(this, (int)rect.X, (int)rect.Width);
			double cellHeight = RootGridSelectedExtension.GetCellHeight(this, (int)rect.Y, (int)rect.Height);
			if (!(cellWidth <= 0.0) && !(cellHeight <= 0.0))
			{
				Rect rect2 = new Rect(colOffset, rowOffset, cellWidth, cellHeight);
				rect2.Inflate(-0.01, -0.01);
				if (rect2.Contains(point))
				{
					border = subBorder;
					return true;
				}
			}
		}
		return false;
	}

	internal bool JudgePointInCombinE(Point point, out Border border)
	{
		border = null;
		foreach (SubBorder subBorder in SubBorders)
		{
			Rect rect = new Rect(Grid.GetColumn(subBorder), Grid.GetRow(subBorder), Grid.GetColumnSpan(subBorder), Grid.GetRowSpan(subBorder));
			rect.Offset(-0.01, -0.01);
			if (rect.Contains(point))
			{
				border = subBorder;
				return true;
			}
		}
		return false;
	}

	protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
	{
		base.OnVisualChildrenChanged(visualAdded, visualRemoved);
		if (visualAdded is SubBorder e)
		{
			CombinRangeChanged?.Invoke(this, e);
		}
		if (visualRemoved is SubBorder e2)
		{
			CombinRangeChanged?.Invoke(this, e2);
		}
	}

	ShowActiveAreaBase IShowActiveArea.GetShowActiveArea()
	{
		return (ShowActiveAreaBase)(object)new SubRootShowActiveArea();
	}

	internal void AutoStretch(DesignItem at)
	{
		Point point = new Point(Grid.GetColumn(at.View as FrameworkElement), Grid.GetRow(at.View as FrameworkElement));
		if (JudgePointInCombinE(point, out var border))
		{
			at.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)Grid.GetRow(border));
			at.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)Grid.GetColumn(border));
			at.Properties.GetAttachedProperty(Grid.RowSpanProperty).SetValue((object)Grid.GetRowSpan(border));
			at.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).SetValue((object)Grid.GetColumnSpan(border));
		}
	}

	internal static void Strech(FrameworkElement root, DesignItem di)
	{
		if (di == null)
		{
			return;
		}
		bool flag = false;
		UIElement view = di.View;
		IAutoStretchBehavior val;
		if ((val = (IAutoStretchBehavior)(object)((view is IAutoStretchBehavior) ? view : null)) != null)
		{
			flag = val.AutoStrechA;
			if (flag)
			{
				val.AutoStrech(1, 1);
			}
		}
		if (flag && root is SubRoot subRoot)
		{
			subRoot.AutoStretch(di);
		}
	}

	protected override void CustomInitPropertyFilters()
	{
		NormalInitPropertyFilters();
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty && (bool)e.NewValue)
		{
			string text = string.Format("{0};{1};{2}", "ResizeThumbExtension", "TopLeftContainerDragHandle", "SelectedElementRectangleExtension");
			if (UIVersionControlManagerCS.IsDongleLowerThanConfig(UIVersionControlManagerCS.ProLevel))
			{
				HidePropertyLstA.Add(new FilterProperty("SubRootTemplateType", "", ""));
				HidePropertyLstA.Add(new FilterProperty("SplitEditor", "", ""));
				text = string.Format("{0};{1}", text, "ShowSplitterTipsExtension");
			}
			SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, text);
		}
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		Size result = base.ArrangeOverride(arrangeSize);
		UpdateCellBackGround(arrangeSize);
		return result;
	}

	private static void OnBlockInfosChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubRoot subRoot = d as SubRoot;
		subRoot.DoBlockInfosChanged();
	}

	private void DoBlockInfosChanged()
	{
		if (isDoBlockInfosChanged)
		{
			try
			{
				UpdateBlockListInfos();
			}
			catch (Exception ex)
			{
				string text = string.Format("{0}:{1}{2}", AppLocalizationService.GetLang("数据错误"), BlockInfos, Environment.NewLine) + string.Format("{0}:{1}", AppLocalizationService.GetLang("ErrorInfo"), ex.Message);
				SevMessageBox.Show(text, MessageIcons.Error);
				LogHelper.Error(text);
				return;
			}
		}
		InvalidateArrange();
	}

	private void UpdateBlockListInfos()
	{
		if (BlockInfos == null)
		{
			gridBlockInfos.Clear();
			return;
		}
		gridBlockInfos = (from p in BlockInfos.Split(';')
			select p.Split(',') into p
			select new GridBlockInfo
			{
				col = int.Parse(p[0]),
				row = int.Parse(p[1]),
				color = DrawShapeHelper.GetBrushByString(p[2])
			}).ToList();
	}

	private void UpdateBlockInfos()
	{
		string text = string.Join(";", GridBlockInfos.Select((GridBlockInfo p) => p.ToString()).ToArray());
		if (text == "")
		{
			text = null;
		}
		if (IsDesignMode)
		{
			DesignItemA.Properties.GetProperty(BlockInfosProperty).SetValue((object)text);
			if (text == null)
			{
				ReflectionHelper.SetPropertyValue(this, "BlockInfos", null);
			}
		}
		else
		{
			BlockInfos = text;
		}
	}

	internal Brush GetCellColor(int curCol, int curRow)
	{
		return GridBlockInfos.FirstOrDefault((GridBlockInfo p) => p.col == curCol && p.row == curRow)?.color;
	}

	public void SetCellColor(int col, int row, Brush color)
	{
		if (col == 0 && row == 0 && ColumnDefinitions.Count == 0 && RowDefinitions.Count == 0)
		{
			if (IsDesignMode)
			{
				if (color == null)
				{
					color = Brushes.Transparent;
				}
				DesignItemA.Properties.GetProperty(Panel.BackgroundProperty).SetValue((object)color);
			}
			return;
		}
		GridBlockInfo gridBlockInfo;
		if ((gridBlockInfo = GridBlockInfos.FirstOrDefault((GridBlockInfo p) => p.col == col && p.row == row)) != null)
		{
			if (object.Equals(color, gridBlockInfo.color))
			{
				return;
			}
			if (color == null || (color as SolidColorBrush).Color.A == 0)
			{
				GridBlockInfos.Remove(gridBlockInfo);
			}
			else
			{
				gridBlockInfo.color = color;
			}
		}
		else if (color != null)
		{
			GridBlockInfo gridBlockInfo2 = new GridBlockInfo();
			gridBlockInfo2.col = col;
			gridBlockInfo2.row = row;
			gridBlockInfo2.color = color;
			GridBlockInfos.Add(gridBlockInfo2);
		}
		isDoBlockInfosChanged = false;
		UpdateBlockInfos();
		isDoBlockInfosChanged = true;
	}

	private void UpdateCellBackGround(Size arrangeSize)
	{
		gridBlockRender.UpdateRenderBounds(arrangeSize, GridBlockInfos);
		if (IsShowCellLine)
		{
			gridCellLineRender.UpdateRenderBounds(arrangeSize, SubBorders.Select((SubBorder p) => RootGridSelectedExtension.GetRectByUI(p)).ToArray(), CellLineColor);
		}
		else
		{
			gridCellLineRender.Clear();
		}
	}

	public override void UpdateColsAndRows(int nCols, int nRows)
	{
		if (!string.IsNullOrEmpty(BlockInfos))
		{
			gridBlockInfos = GridBlockInfos.Where((GridBlockInfo p) => p.col < nCols && p.row < nRows).ToList();
			isDoBlockInfosChanged = false;
			UpdateBlockInfos();
			isDoBlockInfosChanged = true;
		}
		base.UpdateColsAndRows(nCols, nRows);
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index == 0)
		{
			return gridBlockRender;
		}
		if (index == VisualChildrenCount - 1)
		{
			return gridCellLineRender;
		}
		return base.GetVisualChild(index - 1);
	}

	public void AddBlock(Rect rect, Brush brush)
	{
		int col = (int)rect.X;
		int row = (int)rect.Y;
		int width = (int)rect.Width;
		int height = (int)rect.Height;
		if (col == 0 && row == 0 && ColumnDefinitions.Count == 0 && RowDefinitions.Count == 0)
		{
			if (IsDesignMode && brush != null)
			{
				DesignItemA.Properties.GetProperty(Panel.BackgroundProperty).SetValue((object)brush);
			}
			return;
		}
		List<GridBlockInfo> list = GridBlockInfos.Where((GridBlockInfo p) => p.col >= col && p.col < col + width && p.row >= row && p.row < row + height).ToList();
		bool flag = false;
		if (brush == null || (brush as SolidColorBrush).Color.A == 0)
		{
			foreach (GridBlockInfo item in list)
			{
				GridBlockInfos.Remove(item);
				flag = true;
			}
		}
		else
		{
			bool[,] array = new bool[width, height];
			foreach (GridBlockInfo item2 in list)
			{
				array[item2.col - col, item2.row - row] = true;
				if (!object.Equals(item2.color, brush))
				{
					item2.color = brush;
					flag = true;
				}
			}
			for (int num = 0; num < height; num++)
			{
				for (int num2 = 0; num2 < width; num2++)
				{
					if (!array[num2, num])
					{
						GridBlockInfo gridBlockInfo = new GridBlockInfo();
						gridBlockInfo.col = num2 + col;
						gridBlockInfo.row = num + row;
						gridBlockInfo.color = brush;
						GridBlockInfos.Add(gridBlockInfo);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			isDoBlockInfosChanged = false;
			UpdateBlockInfos();
			isDoBlockInfosChanged = true;
		}
	}

	private void MoveBlock(Rect move_rect, FocusNavigationDirection flowDirection, int step)
	{
		switch (flowDirection)
		{
		case FocusNavigationDirection.Left:
			DoMoveBlock(move_rect, -step, 0);
			break;
		case FocusNavigationDirection.Right:
			DoMoveBlock(move_rect, step, 0);
			break;
		case FocusNavigationDirection.Up:
			DoMoveBlock(move_rect, 0, -step);
			break;
		case FocusNavigationDirection.Down:
			DoMoveBlock(move_rect, 0, step);
			break;
		}
	}

	private void DoMoveBlock(Rect rect, int h1, int v2)
	{
		int col = (int)rect.X;
		int row = (int)rect.Y;
		int width = (int)rect.Width;
		int height = (int)rect.Height;
		foreach (GridBlockInfo item in GridBlockInfos.Where((GridBlockInfo p) => p.col >= col && p.col < col + width && p.row >= row && p.row < row + height))
		{
			item.col += h1;
			item.row += v2;
		}
		UpdateBlockInfos();
	}

	public override void InsertOneColOrRow(int nIndex, bool bRow, bool isRight, int num = 1)
	{
		if (isRight)
		{
			if (bRow)
			{
				Rect move_rect = new Rect(0.0, nIndex + 1, ColumnDefinitions.Count, RowDefinitions.Count - nIndex);
				MoveBlock(move_rect, FocusNavigationDirection.Down, num);
			}
			else
			{
				Rect move_rect2 = new Rect(nIndex + 1, 0.0, ColumnDefinitions.Count - nIndex, RowDefinitions.Count);
				MoveBlock(move_rect2, FocusNavigationDirection.Right, num);
			}
		}
		else if (bRow)
		{
			Rect move_rect3 = new Rect(0.0, nIndex, ColumnDefinitions.Count, RowDefinitions.Count - nIndex);
			MoveBlock(move_rect3, FocusNavigationDirection.Down, num);
		}
		else
		{
			Rect move_rect4 = new Rect(nIndex, 0.0, ColumnDefinitions.Count - nIndex, RowDefinitions.Count);
			MoveBlock(move_rect4, FocusNavigationDirection.Right, num);
		}
		base.InsertOneColOrRow(nIndex, bRow, isRight, num);
	}

	protected override void DoDeleteColsOrRows(int nIndex, bool bRow, int num, bool isDeleteElement)
	{
		if (bRow)
		{
			int num2 = Math.Max(1, ColumnDefinitions.Count);
			Rect rect = new Rect(0.0, nIndex, num2, num);
			AddBlock(rect, null);
			Rect move_rect = new Rect(0.0, nIndex + 1, num2, RowDefinitions.Count - num);
			MoveBlock(move_rect, FocusNavigationDirection.Up, num);
		}
		else
		{
			int num3 = Math.Max(1, RowDefinitions.Count);
			Rect rect2 = new Rect(nIndex, 0.0, num, num3);
			AddBlock(rect2, null);
			Rect move_rect2 = new Rect(nIndex + 1, 0.0, ColumnDefinitions.Count - num, num3);
			MoveBlock(move_rect2, FocusNavigationDirection.Left, num);
		}
		base.DoDeleteColsOrRows(nIndex, bRow, num, isDeleteElement);
	}

	protected override void AfterAddChildSpan(DesignItem child)
	{
		if (child.View is SubBorder curborder)
		{
			Rect rectByUI = RootGridSelectedExtension.GetRectByUI(curborder);
			AddBlock(rectByUI, tempBrush);
		}
	}

	protected override void BeforAddChildSpan(DesignItem child)
	{
		if (child.View is SubBorder curborder)
		{
			Rect rectByUI = RootGridSelectedExtension.GetRectByUI(curborder);
			tempBrush = GetCellColor((int)rectByUI.X, (int)rectByUI.Y);
		}
	}
}
