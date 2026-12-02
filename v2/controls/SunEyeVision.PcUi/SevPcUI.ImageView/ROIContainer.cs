using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.Data;

namespace SunEyeVision.PcUi.ImageView;

public class ROIContainer : Canvas, INotifyPropertyChanged, IRoiOwner
{
	public bool IsDrawOne = false;

	private SevImageView _parentView;

	private Hashtable roiList = new Hashtable();

	public static readonly DependencyProperty RoiListProperty = DependencyProperty.Register("RoiList", typeof(ObservableCollection<object>), typeof(ROIContainer), new PropertyMetadata(null, OnRoiListChanged));

	private ROITypeUIEnum _ROITypeUI = ROITypeUIEnum.Cover;

	private RoiUIType _PrepareRoiType = RoiUIType.Default;

	private SelectionService selectionService;

	public SevImageView.GetExtendROIParam OnGetExtendROIParam { get; set; }

	private SevImageView ParentView
	{
		get
		{
			if (_parentView == null)
			{
				_parentView = CommonLibExtensions.GetParentObject<SevImageView>(this);
			}
			return _parentView;
		}
	}

	public ObservableCollection<object> RoiList
	{
		get
		{
			return (ObservableCollection<object>)GetValue(RoiListProperty);
		}
		set
		{
			SetValue(RoiListProperty, value);
		}
	}

	public ROITypeUIEnum ROITypeUI
	{
		get
		{
			return _ROITypeUI;
		}
		set
		{
			if (_ROITypeUI != value)
			{
				_ROITypeUI = value;
				NotifyPropertyChanged("ROITypeUI");
			}
		}
	}

	public RoiUIType PrepareRoiType
	{
		get
		{
			return _PrepareRoiType;
		}
		set
		{
			_PrepareRoiType = value;
		}
	}

	public SelectionService SelectionService
	{
		get
		{
			if (selectionService == null)
			{
				selectionService = new SelectionService(this);
			}
			return selectionService;
		}
	}

	public bool IsSelectMulRoiEnable { get; set; } = false;

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	private static void OnRoiListChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != null)
		{
			CollectionChangedEventManager.RemoveHandler(e.OldValue as INotifyCollectionChanged, (d as ROIContainer).RoiList_CollectionChanged);
		}
		foreach (object value in (d as ROIContainer).roiList.Values)
		{
			(d as ROIContainer).RemoveROIChild(value as FrameworkElement);
		}
		(d as ROIContainer).roiList.Clear();
		(d as ROIContainer).DrawRoi((d as ROIContainer).RoiList);
		(d as ROIContainer).RoiListRegister();
	}

	public void RoiListRegister()
	{
		if (RoiList != null)
		{
			CollectionChangedEventManager.AddHandler(RoiList, RoiList_CollectionChanged);
		}
	}

	private void RoiList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (ParentView == null)
		{
			return;
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Reset:
			foreach (object value in roiList.Values)
			{
				RemoveROIChild(value as FrameworkElement);
			}
			roiList.Clear();
			break;
		case NotifyCollectionChangedAction.Add:
			DrawRoi(e.NewItems);
			break;
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (object oldItem in e.OldItems)
			{
				if (roiList.ContainsKey(oldItem))
				{
					object obj = roiList[oldItem];
					RemoveROIChild(obj as FrameworkElement);
					roiList.Remove(oldItem);
					ParentView.ChangeRoiDeCount(oldItem);
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	public void RemoveROIChild(FrameworkElement frameworkElement)
	{
		if (Children.Contains(frameworkElement))
		{
			Children.Remove(frameworkElement);
			if (frameworkElement is IDisposable)
			{
				(frameworkElement as IDisposable).Dispose();
			}
		}
	}

	public void DrawRoi(IList proiList)
	{
		if (ParentView == null || proiList == null)
		{
			return;
		}
		foreach (object proi in proiList)
		{
			if (!(proi is RoiParameter roiParameter))
			{
				continue;
			}
			FrameworkElement frameworkElement = null;
			if (roiParameter is SevCoverCircleRoiParameter2)
			{
				frameworkElement = new SevCoverCircle2();
				(frameworkElement as SevCoverCircle2).owner = ParentView;
				(frameworkElement as SevCoverCircle2).Init();
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.ClockWiseProperty, new Binding("ClockWise")
				{
					Mode = BindingMode.TwoWay
				});
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("CenterPoint");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TCenterPointProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("Radius");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TRadiusProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("MinRadius");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TMinRadiusProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("StartAngle");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.StartAngleProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("EndAngle");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.EndAngleProperty, binding);
				SevCoverCircle2 obj = frameworkElement as SevCoverCircle2;
				obj.OnTheSizeChange = (SevCoverCircle2.SizeChange)Delegate.Combine(obj.OnTheSizeChange, new SevCoverCircle2.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				(frameworkElement as SevCoverCircle2).SetROITypeUI(ROITypeUI);
			}
			else if (roiParameter is SevCoverCircleRoiParameter)
			{
				frameworkElement = new SevCoverCircle2
				{
					IsRadiusLimit = true
				};
				(frameworkElement as SevCoverCircle2).owner = ParentView;
				(frameworkElement as SevCoverCircle2).Init();
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("CenterPoint");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TCenterPointProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("Radius");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TRadiusProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("MinRadius");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.TMinRadiusProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("StartAngle");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.StartAngleProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("EndAngle");
				(frameworkElement as SevCoverCircle2).SetBinding(SevCoverCircle2.EndAngleProperty, binding);
				SevCoverCircle2 obj2 = frameworkElement as SevCoverCircle2;
				obj2.OnTheSizeChange = (SevCoverCircle2.SizeChange)Delegate.Combine(obj2.OnTheSizeChange, new SevCoverCircle2.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				(frameworkElement as SevCoverCircle2).SetROITypeUI(ROITypeUI);
			}
			else if (roiParameter is SevCoverRoiParameter)
			{
				frameworkElement = new SevCover();
				(frameworkElement as SevCover).owner = ParentView;
				(frameworkElement as SevCover).ownerCanvas = this;
				(frameworkElement as SevCover).Init();
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("Angle");
				(frameworkElement as SevCover).SetBinding(SevCover.TAngleProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("OriginPoint");
				(frameworkElement as SevCover).SetBinding(SevCover.TOriginPointProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("Width");
				(frameworkElement as SevCover).SetBinding(SevCover.TWidthProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("Height");
				(frameworkElement as SevCover).SetBinding(SevCover.THeightProperty, binding);
				SevCover obj3 = frameworkElement as SevCover;
				obj3.OnTheSizeChange = (SevCover.SizeChange)Delegate.Combine(obj3.OnTheSizeChange, new SevCover.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				(frameworkElement as SevCover).SetROITypeUI(ROITypeUI);
			}
			else if (roiParameter is SevDoubleCoverRoiParameter)
			{
				frameworkElement = new SevDoubleCover();
				SevDoubleCover hikDoubleCover = frameworkElement as SevDoubleCover;
				hikDoubleCover.owner = ParentView;
				hikDoubleCover.Init();
				hikDoubleCover.SetBinding(SevDoubleCover.AngleFirstProperty, new Binding("AngleFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.OriginPointFirstProperty, new Binding("OriginPointFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.WidthFirstProperty, new Binding("WidthFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.HeightFirstProperty, new Binding("HeightFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.AngleSecondProperty, new Binding("AngleSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.OriginPointSecondProperty, new Binding("OriginPointSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.WidthSecondProperty, new Binding("WidthSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.HeightSecondProperty, new Binding("HeightSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.SetBinding(SevDoubleCover.SignProperty, "Sign");
				hikDoubleCover.SetBinding(SevDoubleCover.TIsVisibleProperty, "TIsVisible");
				hikDoubleCover.SetBinding(SevDoubleCover.IsSelectedProperty, new Binding("IsSelected")
				{
					Mode = BindingMode.TwoWay
				});
				hikDoubleCover.OnTheSizeChange = (SevDoubleCover.SizeChange)Delegate.Combine(hikDoubleCover.OnTheSizeChange, new SevDoubleCover.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				hikDoubleCover.SetROITypeUI(ROITypeUI);
				hikDoubleCover.OnFremeMouseLeftButtonDown = (SevDoubleCover.FremeMouseLeftButtonDown)Delegate.Combine(hikDoubleCover.OnFremeMouseLeftButtonDown, new SevDoubleCover.FremeMouseLeftButtonDown(ParentView.hikFrame_OnFremeMouseLeftButtonDown));
			}
			else if (roiParameter is SevQuadraCoverRoiParameter)
			{
				frameworkElement = new SevQuadraCover();
				SevQuadraCover hikQuadraCover = frameworkElement as SevQuadraCover;
				hikQuadraCover.owner = ParentView;
				hikQuadraCover.Init();
				hikQuadraCover.SetBinding(SevQuadraCover.AngleFirstProperty, new Binding("AngleFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.OriginPointFirstProperty, new Binding("OriginPointFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.WidthFirstProperty, new Binding("WidthFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.HeightFirstProperty, new Binding("HeightFirst")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.AngleSecondProperty, new Binding("AngleSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.OriginPointSecondProperty, new Binding("OriginPointSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.WidthSecondProperty, new Binding("WidthSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.HeightSecondProperty, new Binding("HeightSecond")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.AngleThirdProperty, new Binding("AngleThird")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.OriginPointThirdProperty, new Binding("OriginPointThird")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.WidthThirdProperty, new Binding("WidthThird")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.HeightThirdProperty, new Binding("HeightThird")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.AngleFourthProperty, new Binding("AngleFourth")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.OriginPointFourthProperty, new Binding("OriginPointFourth")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.WidthFourthProperty, new Binding("WidthFourth")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.HeightFourthProperty, new Binding("HeightFourth")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.SetBinding(SevQuadraCover.SignProperty, "Sign");
				hikQuadraCover.SetBinding(SevQuadraCover.TIsVisibleProperty, "TIsVisible");
				hikQuadraCover.SetBinding(SevQuadraCover.IsSelectedProperty, new Binding("IsSelected")
				{
					Mode = BindingMode.TwoWay
				});
				hikQuadraCover.OnTheSizeChange = (SevQuadraCover.SizeChange)Delegate.Combine(hikQuadraCover.OnTheSizeChange, new SevQuadraCover.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				hikQuadraCover.SetROITypeUI(ROITypeUI);
				hikQuadraCover.OnFremeMouseLeftButtonDown = (SevQuadraCover.FremeMouseLeftButtonDown)Delegate.Combine(hikQuadraCover.OnFremeMouseLeftButtonDown, new SevQuadraCover.FremeMouseLeftButtonDown(ParentView.hikFrame_OnFremeMouseLeftButtonDown));
			}
			else if (roiParameter is SevPolygonRoiParameter)
			{
				frameworkElement = new SevPolygon();
				(frameworkElement as SevPolygon).owner = ParentView;
				(frameworkElement as SevPolygon).Init();
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("PolygonPoints");
				(frameworkElement as SevPolygon).SetBinding(SevPolygon.PolygonPointsProperty, binding);
				SevPolygon obj4 = frameworkElement as SevPolygon;
				obj4.OnTheSizeChange = (SevPolygon.SizeChange)Delegate.Combine(obj4.OnTheSizeChange, new SevPolygon.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				(frameworkElement as SevPolygon).SetROITypeUI(ROITypeUI);
			}
			else if (roiParameter is SevPolylineRoiParameter)
			{
				frameworkElement = new SevPath();
				(frameworkElement as SevPath).owner = ParentView;
				(frameworkElement as SevPath).Init();
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("PathPoints");
				(frameworkElement as SevPath).SetBinding(SevPath.PathPointsProperty, binding);
				SevPath obj5 = frameworkElement as SevPath;
				obj5.OnTheSizeChange = (SevPath.SizeChange)Delegate.Combine(obj5.OnTheSizeChange, new SevPath.SizeChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
				(frameworkElement as SevPath).SetROITypeUI(ROITypeUI);
			}
			else if (roiParameter is SevPasterParameter)
			{
				frameworkElement = new SevPaster();
				(frameworkElement as SevPaster).owner = ParentView;
				(frameworkElement as SevPaster).Init();
				(frameworkElement as SevPaster).SetBinding(SevPaster.OriginPointProperty, "OriginPoint");
				(frameworkElement as SevPaster).SetBinding(SevPaster.AngleProperty, "Angle");
				(frameworkElement as SevPaster).SetBinding(SevPaster.TSkewAngleXProperty, "SkewAngleX");
				(frameworkElement as SevPaster).SetBinding(SevPaster.TWidthProperty, "Width");
				(frameworkElement as SevPaster).SetBinding(SevPaster.THeightProperty, "Height");
				(frameworkElement as SevPaster).SetBinding(SevPaster.GroupNameProperty, "GroupName");
				(frameworkElement as SevPaster).SetBinding(SevPaster.StateProperty, "State");
				Binding binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("SubContent");
				(frameworkElement as SevPaster).SetBinding(SevPaster.SubContentProperty, binding);
				binding = new Binding();
				binding.Mode = BindingMode.TwoWay;
				binding.Path = new PropertyPath("IsSelected");
				(frameworkElement as SevPaster).SetBinding(SevPaster.IsSelectedProperty, binding);
				SevPaster obj6 = frameworkElement as SevPaster;
				obj6.OnCheckedChange = (SevPaster.CheckedChange)Delegate.Combine(obj6.OnCheckedChange, new SevPaster.CheckedChange(ParentView.hikImageView_OnROIParamChanged));
				frameworkElement.DataContext = roiParameter;
			}
			else
			{
				frameworkElement = new Label();
				(frameworkElement as Label).Content = roiParameter.RoiType;
			}
			if (frameworkElement != null && frameworkElement is SevROIBase)
			{
				(frameworkElement as SevROIBase).SetBinding(SevROIBase.IsSelectedProperty, new Binding("IsSelected")
				{
					Mode = BindingMode.TwoWay
				});
				(frameworkElement as SevROIBase).SetBinding(SevROIBase.SignProperty, "Sign");
				(frameworkElement as SevROIBase).SetBinding(SevROIBase.TIsVisibleProperty, "TIsVisible");
			}
			AddROIChild(frameworkElement);
			if (!roiList.ContainsKey(proi))
			{
				roiList.Add(proi, frameworkElement);
				if (IsDrawOne)
				{
					IsDrawOne = false;
					UnPrepareRawRoi();
				}
				ParentView.ChangeRoiCount(roiParameter);
				if (frameworkElement is RectangleRoi)
				{
					(frameworkElement as RectangleRoi).DoCallBack();
				}
				if (ParentView.viewScal != 0.0 && ParentView.OnScaleChange != null)
				{
					ParentView.OnScaleChange(ParentView.ScaleTransform, ParentView.viewScal);
				}
			}
		}
	}

	internal RoiParameter DoGetExtendROIParam(RoiUIType ROIType)
	{
		if (OnGetExtendROIParam != null)
		{
			return OnGetExtendROIParam(this, ROIType);
		}
		return null;
	}

	public void AddROIChild(FrameworkElement frameworkElement)
	{
		try
		{
			Children.Add(frameworkElement);
		}
		catch
		{
		}
	}

	public void PrepareRawRoi(RoiUIType roiType)
	{
		if (ParentView != null)
		{
			IsHitTestVisible = false;
			PrepareRoiType = roiType;
			ParentView.ContextMenuVisible = false;
		}
	}

	public void PrepareRawRoi(RoiUIType roiType, bool isDrawOne)
	{
		if (ParentView != null)
		{
			IsHitTestVisible = false;
			PrepareRoiType = roiType;
			IsDrawOne = isDrawOne;
			ParentView.ContextMenuVisible = false;
		}
	}

	public void UnPrepareRawRoi()
	{
		if (ParentView != null)
		{
			IsHitTestVisible = true;
			PrepareRoiType = RoiUIType.Default;
			ParentView.ContextMenuVisible = true;
		}
	}

	internal void mouseLBDown(object sender, MouseButtonEventArgs e)
	{
		if (ParentView == null || PrepareRoiType == RoiUIType.Default)
		{
			return;
		}
		ParentView.isDragging = false;
		if (ParentView.OnDrawRoi_MouseDownChange != null)
		{
			ParentView.OnDrawRoi_MouseDownChange(sender, e);
		}
		if (!ParentView._IsDrawRoi)
		{
			switch (PrepareRoiType)
			{
			case RoiUIType.SevCoverRoi:
				ParentView.IsDrawRoi = true;
				SevCover.InitSubstitute(ParentView, this, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevCoverCircleRoi:
				ParentView.IsDrawRoi = true;
				SevCoverCircle.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevCoverCircleRoi2:
				ParentView.IsDrawRoi = true;
				SevCoverCircle2.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevPolygonRoi:
				ParentView.IsDrawRoi = true;
				SevPolygon.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevPath:
				ParentView.IsDrawRoi = true;
				SevPath.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevPointRoi:
				ParentView.IsDrawRoi = true;
				SevPoint.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevLineRoi:
				ParentView.IsDrawRoi = true;
				SevLine.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			case RoiUIType.SevCircleMesRoi:
				ParentView.IsDrawRoi = true;
				SevCircleMeasure.InitSubstitute(ParentView, e.GetPosition(ParentView.SourceImage));
				break;
			}
			(sender as FrameworkElement).CaptureMouse();
		}
	}

	internal void mouseLBUp(object sender, MouseButtonEventArgs e)
	{
		if (ParentView != null && PrepareRoiType != RoiUIType.Default && ParentView.OnDrawRoi_MouseUpChange != null)
		{
			ParentView.OnDrawRoi_MouseUpChange(sender, e);
		}
	}

	internal void viewbox_MouseMove(object sender, MouseEventArgs e)
	{
		if (ParentView != null && PrepareRoiType != RoiUIType.Default && ParentView.OnDrawRoi_MouseMoveChange != null)
		{
			ParentView.OnDrawRoi_MouseMoveChange(sender, e);
		}
	}
}
