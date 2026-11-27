using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Input.Interaction.ImageView;

namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.Controls;

/// <summary>
/// 结果区图表（原厂显示声明里的 <c>datachart</c> 对象）。
/// <para>
/// 行为逐项对齐原厂图表控件：256×256 画布、按最大值归一化的折线、
/// 绿色选中线 + 可拖动滑块 + 鼠标读数、
/// 多系列类型下拉（<see cref="HistogramTypes"/> 与 <see cref="DataPointsCollection"/> 以系列名索引）。
/// 类型下拉只在系列数大于 1 时显示（<see cref="ComboxVisbileConverter"/>）。
/// 证据（原厂文件与行号）见 <c>docs/collaboration/CURRENT_TASK.md</c>
/// 「2026-11-27 IntensityMeasure 当前结果页」一节。
/// </para>
/// <para>
/// 与原件的唯一差异：两个依赖属性在构造时各自新建集合，避免原件使用
/// 依赖属性默认值实例导致的跨实例共享状态。
/// </para>
/// </summary>
public partial class Histogram : Control, RectangleRoi
{
	public delegate void HistogramTypeSelectionChangedHandler();

	public HistogramTypeSelectionChangedHandler HistogramTypeSelectionChanged = null;

	private int _selectedHistogramTypeIndex = -1;

	private double _startPositionX = 0.0;

	public static readonly DependencyProperty HistogramTypesProperty = DependencyProperty.Register("HistogramTypes", typeof(ObservableCollection<MultiLangItem>), typeof(Histogram), new PropertyMetadata(null));

	public static readonly DependencyProperty DataPointsCollectionProperty = DependencyProperty.Register("DataPointsCollection", typeof(Dictionary<string, PointCollection>), typeof(Histogram), new PropertyMetadata(null));

	public static readonly DependencyProperty DataPointsProperty = DependencyProperty.Register("DataPoints", typeof(PointCollection), typeof(Histogram), new PropertyMetadata(null, OnDataPointsChanged));

	private PathFigure pathFigure;

	private EllipseGeometry pathCircle;

	private TextBlock pointLabel;

	private PolyLineSegment polyLine;

	private SquareArea move;

	private LineGeometry pathLine;

	private Canvas view;

	private Viewbox viewbox;

	private ComboBox typeSelector;

	private double maxX;

	private double maxY;

	private PointCollection InnerData = new PointCollection();

	private double oldSize = 5.0;

	private int curImageX = -1;

	private bool isDragging = false;

	private IArea curControl = null;

	private string curType = "";

	private bool isLeft = false;

	private double leftPosition = 0.0;

	/// <summary>当前图表系列在类型下拉中的序号（原件 <c>SelectedHistogramTypeIndex</c>）。</summary>
	public int SelectedHistogramTypeIndex
	{
		get
		{
			return _selectedHistogramTypeIndex;
		}
		set
		{
			_selectedHistogramTypeIndex = value;
		}
	}

	/// <summary>选中线的初始位置（原件用匹配分数等结果作为初始读数）。</summary>
	public double StartPositionX
	{
		get
		{
			return _startPositionX;
		}
		set
		{
			if (value >= 0.0 && value <= 255.0)
			{
				_startPositionX = value;
			}
			else
			{
				_startPositionX = 0.0;
			}
		}
	}

	public ObservableCollection<MultiLangItem> HistogramTypes
	{
		get
		{
			return (ObservableCollection<MultiLangItem>)GetValue(HistogramTypesProperty);
		}
		set
		{
			SetValue(HistogramTypesProperty, value);
		}
	}

	public Dictionary<string, PointCollection> DataPointsCollection
	{
		get
		{
			return (Dictionary<string, PointCollection>)GetValue(DataPointsCollectionProperty);
		}
		set
		{
			SetValue(DataPointsCollectionProperty, value);
		}
	}

	public PointCollection DataPoints
	{
		get
		{
			return (PointCollection)GetValue(DataPointsProperty);
		}
		set
		{
			SetValue(DataPointsProperty, value);
		}
	}

	private static void OnDataPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as Histogram).RefreshPlot();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		pathFigure = Template.FindName("pathFigure", this) as PathFigure;
		pathCircle = Template.FindName("pathCircle", this) as EllipseGeometry;
		pointLabel = Template.FindName("pointLabel", this) as TextBlock;
		polyLine = Template.FindName("polyLine", this) as PolyLineSegment;
		move = Template.FindName("move", this) as SquareArea;
		pathLine = Template.FindName("pathLine", this) as LineGeometry;
		view = Template.FindName("view", this) as Canvas;
		viewbox = Template.FindName("viewbox", this) as Viewbox;
		typeSelector = Template.FindName("cmbHistogramTypes", this) as ComboBox;
		move.Container = this;
		oldSize = pointLabel.FontSize;
		move.Name = "move";
		OnTypeSelectionChanged();
		// 模板应用前设置的系列在模板应用前无法绘制；此处按当前系列重绘一次，
		// 避免同一 PointCollection 实例不再触发依赖属性变更而保持空白。
		RefreshPlot();
	}

	private void RefreshPlot()
	{
		if (pathFigure == null)
		{
			return;
		}
		maxX = 0.0;
		maxY = 0.0;
		if (DataPoints != null && DataPoints.Count > 1)
		{
			maxX = DataPoints.Max((Point r) => r.X);
			maxY = DataPoints.Max((Point r) => r.Y);
			InnerData.Clear();
			for (int num = 0; num < DataPoints.Count; num++)
			{
				InnerData.Add(new Point(DataPoints[num].X * 256.0 / maxX, DataPoints[num].Y * 256.0 / maxY));
			}
			pathFigure.StartPoint = InnerData[0];
			pathCircle.Center = InnerData[0];
			pointLabel.Text = DataPoints[0].ToString();
			pointLabel.SetValue(Canvas.TopProperty, InnerData[0].Y + 5.0);
			pointLabel.SetValue(Canvas.LeftProperty, InnerData[0].X + 5.0);
			polyLine.Points = InnerData;
			if (maxX > 0.0)
			{
				SetPosition(StartPositionX);
				StartPositionX = 0.0;
			}
		}
		else
		{
			Point point = new Point(0.0, 0.0);
			pathFigure.StartPoint = point;
			pathCircle.Center = point;
			pointLabel.Text = point.ToString();
			pointLabel.SetValue(Canvas.TopProperty, point.Y);
			pointLabel.SetValue(Canvas.LeftProperty, point.X);
			polyLine.Points = null;
			move.X = 0.0;
			pathLine.StartPoint = point;
			pathLine.EndPoint = new Point(0.0, 265.0);
		}
	}

	private void SetPosition(double left)
	{
		double num = maxX / 256.0;
		double num2 = Math.Floor((left + 1.0) * num);
		if (DataPoints == null || InnerData.Count <= 0 || !(pointLabel.ActualHeight > 0.0) || !(num2 >= 0.0) || !(num2 <= maxX))
		{
			return;
		}
		curImageX = (int)num2;
		if (curImageX < InnerData.Count && curImageX < DataPoints.Count)
		{
			move.X = (double)curImageX / num;
			pathLine.StartPoint = new Point((double)curImageX / num, 0.0);
			pathLine.EndPoint = new Point((double)curImageX / num, 255.0);
			pathCircle.Center = InnerData[curImageX];
			pointLabel.Text = DataPoints[curImageX].ToString();
			int num3 = (from x in view.Children.OfType<UIElement>()
				where x != pointLabel
				select Panel.GetZIndex(x)).Max();
			Panel.SetZIndex(pointLabel, num3 + 1);
			leftPosition = InnerData[curImageX].X;
			pointLabel.SetValue(Canvas.LeftProperty, InnerData[curImageX].X + 5.0);
			isLeft = false;
			if (InnerData[curImageX].Y + pointLabel.ActualHeight > 250.0)
			{
				pointLabel.SetValue(Canvas.TopProperty, InnerData[curImageX].Y - pointLabel.ActualHeight - 5.0);
			}
			else
			{
				pointLabel.SetValue(Canvas.TopProperty, InnerData[curImageX].Y + 5.0);
			}
		}
	}

	public Histogram()
	{
		InitializeComponent();
		// 每个图表实例持有自己的系列集合（原件使用依赖属性默认值实例，会被所有实例共享）。
		HistogramTypes = new ObservableCollection<MultiLangItem>();
		DataPointsCollection = new Dictionary<string, PointCollection>();
		HistogramTypeSelectionChanged = (HistogramTypeSelectionChangedHandler)Delegate.Combine(HistogramTypeSelectionChanged, new HistogramTypeSelectionChangedHandler(OnTypeSelectionChanged));
	}

	private void ViewboxSizeChanged(object sender, SizeChangedEventArgs e)
	{
		double ratio = viewbox.ActualWidth / view.Width;
		if (ratio <= 0.0 || double.IsInfinity(ratio))
		{
			return;
		}
		double num = 1.0 / ratio;
		double fontSize = oldSize * num;
		pointLabel.FontSize = fontSize;
		move.Margin = new Thickness(1.0 / num, 0.0, 0.0, 0.0);
	}

	public void Doth(FrameworkElement rectangleArea, MouseEventArgs e)
	{
		isDragging = true;
		curType = rectangleArea.Name;
		curControl = rectangleArea as IArea;
		CaptureMouse();
	}

	private void userControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (isDragging)
		{
			isDragging = false;
			ReleaseMouseCapture();
		}
	}

	private void userControl_MouseMove(object sender, MouseEventArgs e)
	{
		if (!isDragging)
		{
			return;
		}
		Point position = e.GetPosition(view);
		double num = 0.0;
		string text = curType;
		if (text == "move")
		{
			num = position.X - move.CurPoint.X + move.Width / 2.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num > 255.0)
			{
				num = 255.0;
			}
			if (DataPoints != null && DataPoints.Count > 1 && maxX > 0.0)
			{
				SetPosition(num);
			}
		}
	}

	private void TypeSelectorSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		string text = string.Empty;
		if (typeSelector.SelectedIndex >= 0)
		{
			SelectedHistogramTypeIndex = typeSelector.SelectedIndex;
			text = typeSelector.SelectedValue.ToString();
		}
		if (DataPointsCollection.Count > 0 && !string.IsNullOrWhiteSpace(text))
		{
			DataPoints = DataPointsCollection[text];
		}
	}

	private void OnTypeSelectionChanged()
	{
		string text = string.Empty;
		if (SelectedHistogramTypeIndex > 0 && SelectedHistogramTypeIndex >= HistogramTypes.Count)
		{
			SelectedHistogramTypeIndex = HistogramTypes.Count - 1;
		}
		if (SelectedHistogramTypeIndex >= 0 && SelectedHistogramTypeIndex < HistogramTypes.Count)
		{
			text = HistogramTypes[SelectedHistogramTypeIndex].Key;
			if (typeSelector != null)
			{
				typeSelector.Text = HistogramTypes[SelectedHistogramTypeIndex].DisplayValue;
			}
		}
		if (DataPointsCollection.Count > 0 && !string.IsNullOrWhiteSpace(text))
		{
			DataPoints = DataPointsCollection[text];
		}
	}

	private void PointLabelSizeChanged(object sender, SizeChangedEventArgs e)
	{
		SetPosition(StartPositionX);
		pointLabel.SizeChanged -= PointLabelSizeChanged;
	}

	public void DoCallBack()
	{
	}

	/// <summary>原件在展开前重建系列名，使多语言显示值按当前语言重新解析。</summary>
	private void RefreshHistogramTypes()
	{
		ObservableCollection<MultiLangItem> observableCollection = new ObservableCollection<MultiLangItem>();
		foreach (MultiLangItem item in HistogramTypes)
		{
			observableCollection.Add(new MultiLangItem(item.Key));
		}
		HistogramTypes = observableCollection;
	}

	private void TypeSelectorDropDownOpened(object sender, EventArgs e)
	{
		RefreshHistogramTypes();
		if (sender is ComboBox comboBox)
		{
			comboBox.SelectedIndex = SelectedHistogramTypeIndex;
		}
	}
}
