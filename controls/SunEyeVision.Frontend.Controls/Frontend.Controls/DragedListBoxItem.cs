using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CustomTabControl;

namespace SunEyeVision.Frontend.Controls;

public class DragedListBoxItem : ListBoxItem
{
	private const int AnimationSpeed = 150;

	private static bool ItemIsDragging;

	private bool _isWaiting;

	private Point _dragPoint;

	private int _mouseDownIndex;

	private double _mouseDownOffset;

	private Point _mouseDownPoint;

	private double _maxMoveRightOrBottom;

	private double _maxMoveLeftOrTop;

	private const double WaitLength = 20.0;

	private bool _isDragging;

	private bool _isDragged;

	private int _currentIndex;

	private TabPanel _tabPanel;

	public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent("Closing", RoutingStrategy.Bubble, typeof(EventHandler), typeof(TabItem));

	public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent("Closed", RoutingStrategy.Bubble, typeof(EventHandler), typeof(TabItem));

	public double ItemSize { get; internal set; }

	internal double TargetOffset { get; set; }

	internal TabPanel TabPanel
	{
		get
		{
			if (_tabPanel == null && TabControlParent != null)
			{
				_tabPanel = TabControlParent.HeaderPanel;
			}
			return _tabPanel;
		}
		set
		{
			_tabPanel = value;
		}
	}

	internal int CurrentIndex
	{
		get
		{
			return _currentIndex;
		}
		set
		{
			if (_currentIndex != value && value >= 0)
			{
				int currentIndex = _currentIndex;
				_currentIndex = value;
				UpdateItemOffset(currentIndex);
			}
		}
	}

	private DragedListBox TabControlParent => ItemsControl.ItemsControlFromItemContainer(this) as DragedListBox;

	public event EventHandler Closing
	{
		add
		{
			AddHandler(ClosingEvent, value);
		}
		remove
		{
			RemoveHandler(ClosingEvent, value);
		}
	}

	public event EventHandler Closed
	{
		add
		{
			AddHandler(ClosedEvent, value);
		}
		remove
		{
			RemoveHandler(ClosedEvent, value);
		}
	}

	private void UpdateItemOffset(int oldIndex)
	{
		if (TabPanel != null && _isDragging && CurrentIndex < TabPanel.ItemDic.Count)
		{
			DragedListBoxItem dragedListBoxItem = TabPanel.ItemDic[CurrentIndex];
			dragedListBoxItem.CurrentIndex -= CurrentIndex - oldIndex;
			double targetOffset = dragedListBoxItem.TargetOffset;
			double result = targetOffset + (double)(oldIndex - CurrentIndex) * ItemSize;
			TabPanel.ItemDic[CurrentIndex] = this;
			TabPanel.ItemDic[dragedListBoxItem.CurrentIndex] = dragedListBoxItem;
			dragedListBoxItem.CreateAnimation(targetOffset, result, TabControlParent.Orientation);
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (VisualTreeHelper.HitTest(this, e.GetPosition(this)) != null)
		{
			DragedListBox tabControlParent = TabControlParent;
			if (tabControlParent != null && !ItemIsDragging && !_isDragging)
			{
				_mouseDownOffset = ((tabControlParent.Orientation == Orientation.Horizontal) ? RenderTransform.Value.OffsetX : RenderTransform.Value.OffsetY);
				double dPos = ((tabControlParent.Orientation == Orientation.Horizontal) ? TranslatePoint(default, tabControlParent).X : TranslatePoint(default, tabControlParent).Y);
				_mouseDownIndex = CalLocationIndex(dPos);
				int mouseDownIndex = _mouseDownIndex;
				_maxMoveLeftOrTop = (double)(-mouseDownIndex) * ItemSize;
				_maxMoveRightOrBottom = ((tabControlParent.Orientation == Orientation.Horizontal) ? (tabControlParent.ActualWidth - ActualWidth + _maxMoveLeftOrTop) : (tabControlParent.ActualHeight - ActualHeight + _maxMoveLeftOrTop));
				_isDragging = true;
				ItemIsDragging = true;
				_isWaiting = true;
				_dragPoint = e.GetPosition(tabControlParent);
				_dragPoint = new Point(_dragPoint.X, _dragPoint.Y);
				_mouseDownPoint = _dragPoint;
				CaptureMouse();
			}
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (!ItemIsDragging || !_isDragging)
		{
			return;
		}
		DragedListBox tabControlParent = TabControlParent;
		if (tabControlParent == null)
		{
			return;
		}
		double dPos = ((tabControlParent.Orientation == Orientation.Horizontal) ? TranslatePoint(default, tabControlParent).X : TranslatePoint(default, tabControlParent).Y);
		CurrentIndex = CalLocationIndex(dPos);
		Point position = e.GetPosition(tabControlParent);
		position = new Point(position.X, position.Y);
		double num = ((tabControlParent.Orientation == Orientation.Horizontal) ? (position.X - _dragPoint.X) : (position.Y - _dragPoint.Y));
		double num2 = ((tabControlParent.Orientation == Orientation.Horizontal) ? (position.X - _mouseDownPoint.X) : (position.Y - _mouseDownPoint.Y));
		if (!(Math.Abs(num) <= 20.0) || !_isWaiting)
		{
			_isWaiting = false;
			_isDragged = true;
			double num3 = num + ((tabControlParent.Orientation == Orientation.Horizontal) ? RenderTransform.Value.OffsetX : RenderTransform.Value.OffsetY);
			if (num2 < _maxMoveLeftOrTop)
			{
				num3 = _maxMoveLeftOrTop + _mouseDownOffset;
			}
			else if (num2 > _maxMoveRightOrBottom)
			{
				num3 = _maxMoveRightOrBottom + _mouseDownOffset;
			}
			TranslateTransform renderTransform = ((tabControlParent.Orientation == Orientation.Horizontal) ? new TranslateTransform(num3, 0.0) : new TranslateTransform(0.0, num3));
			RenderTransform = renderTransform;
			_dragPoint = position;
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		ReleaseMouseCapture();
		if (_isDragged)
		{
			DragedListBox tabControlParent = TabControlParent;
			if (tabControlParent == null)
			{
				return;
			}
			if (TabControlParent.Orientation == Orientation.Horizontal)
			{
				double x = TranslatePoint(default, tabControlParent).X;
				int num = CalLocationIndex(x);
				double num2 = (double)num * ItemSize;
				double offsetX = RenderTransform.Value.OffsetX;
				CreateAnimation(offsetX, offsetX - x + num2, TabControlParent.Orientation, num);
				TabControlParent.OnDragEnd(_mouseDownIndex, num);
			}
			else
			{
				double y = TranslatePoint(default, tabControlParent).Y;
				int num3 = CalLocationIndex(y);
				double num4 = (double)num3 * ItemSize;
				double offsetY = RenderTransform.Value.OffsetY;
				CreateAnimation(offsetY, offsetY - y + num4, TabControlParent.Orientation, num3);
				TabControlParent.OnDragEnd(_mouseDownIndex, num3);
			}
		}
		_isDragging = false;
		ItemIsDragging = false;
		_isDragged = false;
	}

	internal void CreateAnimation(double offset, double result, Orientation orientation, int index = -1)
	{
		DragedListBox parent = TabControlParent;
		TargetOffset = result;
		if (!parent.IsAnimationEnabled)
		{
			AnimationCompleted();
			return;
		}
		DoubleAnimation doubleAnimation = AnimationHelper.CreateAnimation(result, 150.0);
		doubleAnimation.FillBehavior = FillBehavior.Stop;
		doubleAnimation.Completed += (object s1, EventArgs e1) =>
		{
			AnimationCompleted();
		};
		TranslateTransform translateTransform = (TranslateTransform)(RenderTransform = ((orientation == Orientation.Horizontal) ? new TranslateTransform(offset, 0.0) : new TranslateTransform(0.0, offset)));
		if (orientation == Orientation.Horizontal)
		{
			translateTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimation, HandoffBehavior.Compose);
		}
		else
		{
			translateTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimation, HandoffBehavior.Compose);
		}
		void AnimationCompleted()
		{
			RenderTransform = ((orientation == Orientation.Horizontal) ? new TranslateTransform(result, 0.0) : new TranslateTransform(0.0, result));
			if (index != -1)
			{
				IList actualList = parent.GetActualList();
				if (actualList != null)
				{
					object obj = parent.ItemContainerGenerator.ItemFromContainer(this);
					if (obj != null)
					{
						if (TabPanel != null)
						{
							TabPanel.CanUpdate = false;
						}
						parent.IsInternalAction = true;
						actualList.Remove(obj);
						parent.IsInternalAction = true;
						actualList.Insert(index, obj);
						if (TabPanel != null)
						{
							TabPanel.CanUpdate = true;
							TabPanel.ForceUpdate = true;
							TabPanel.Measure(new Size(TabPanel.DesiredSize.Width, ActualHeight));
							TabPanel.ForceUpdate = false;
						}
						Focus();
						IsSelected = true;
						if (!IsMouseCaptured)
						{
							parent.SetCurrentValue(Selector.SelectedIndexProperty, _currentIndex);
						}
					}
				}
			}
		}
	}

	private int CalLocationIndex(double dPos)
	{
		if (_isWaiting)
		{
			return CurrentIndex;
		}
		int num = TabControlParent.Items.Count - 1;
		int num2 = (int)(dPos / ItemSize);
		double num3 = dPos % ItemSize;
		int num4 = ((num3 / ItemSize > 0.5) ? (num2 + 1) : num2);
		return (num4 > num) ? num : num4;
	}
}
