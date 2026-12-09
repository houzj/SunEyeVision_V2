using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.PcUi.Controls;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls;
using SunEyeVision.XmlUi.ModuleControls;
using SunEyeVision.ModuleControl;
// 全屏窗唯一实现在垫层（原厂 VM.ModuleControl.FullScreen）；本文件同时 using 了 PcUi.Controls，
// 那里另有一份同名 FullScreen，故用别名定死到垫层。
using FullScreen = SunEyeVision.ModuleControl.FullScreen;
using SunEyeVision.Utility;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.XmlUi.ModuleControls;

public partial class LocationModelPage : UserControl, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	public byte[] ModelData;

	public List<object> needSkipData = new List<object>();

	public MVBI_BOX_F MatchBox = default;

	private ImageData _Image;

	private System.Windows.Controls.Image tempImage = new System.Windows.Controls.Image();

	private SevCross Cross;

	private bool IsSetCrossByManual = false;

	private bool ClickRoiFlag = true;

	private List<string> history = new List<string>();

	private int historyIndex = -1;

	private Rubber2 rubber;

	private Byte2ImageSource MaskSourceConvertor = new Byte2ImageSource();

	private int _PanRectWidth = 10;

	private FeaturepatMatchDialogData featurepatMatchDialogData;

	private bool _IsInit = false;

	private bool _IsHasCurImage = false;


	public ImageData CurImage
	{
		get
		{
			return _Image;
		}
		set
		{
			_Image = value;
			if (_Image != null)
			{
				ShowImage();
				historyIndex = -1;
				RecordHistory();
				NotifyPropertyChanged("BackEnable");
				NotifyPropertyChanged("ForwardEnable");
			}
		}
	}

	public int PanRectWidth
	{
		get
		{
			return _PanRectWidth;
		}
		set
		{
			if (_PanRectWidth != value)
			{
				if (CurImage != null && (value > CurImage.Width || value > CurImage.Height))
				{
					_PanRectWidth = Convert.ToInt32((CurImage.Width > CurImage.Height) ? CurImage.Height : CurImage.Width);
					NotifyPropertyChanged("PanRectWidth");
				}
				else
				{
					_PanRectWidth = value;
					NotifyPropertyChanged("PanRectWidth");
				}
			}
		}
	}

	public bool IsHasCurImage
	{
		get
		{
			return _IsHasCurImage;
		}
		set
		{
			if (_IsHasCurImage != value)
			{
				_IsHasCurImage = value;
				NotifyPropertyChanged("IsHasCurImage");
			}
		}
	}

	public bool BackEnable => history.Count > historyIndex && historyIndex > 0;

	public bool ForwardEnable => history.Count > historyIndex + 1 && historyIndex > -2;

	public double TextFontSize => TrainDataMgr.Instance.IsEnglish ? 12 : 14;

	public event PropertyChangedEventHandler PropertyChanged;

	public LocationModelPage()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		Loaded += (object s, RoutedEventArgs e) =>
		{
			if (!_IsInit)
			{
				FreshOtherMask();
				SevImageView hikImageView = imageView;
				hikImageView.OnPixelChange = (SevImageView.PixelChange)Delegate.Combine(hikImageView.OnPixelChange, new SevImageView.PixelChange(imageView_OnPixelChange));
				SevImageView hikImageView2 = imageView;
				hikImageView2.OnRoiCountChanged = (SevImageView.RoiCountChanged)Delegate.Combine(hikImageView2.OnRoiCountChanged, new SevImageView.RoiCountChanged(imageView_OnRoiCountChanged));
				SevImageView hikImageView3 = imageView;
				hikImageView3.OnRoiDeCountChanged = (SevImageView.RoiDeCountChanged)Delegate.Combine(hikImageView3.OnRoiDeCountChanged, new SevImageView.RoiDeCountChanged(imageView_OnRoiDeCountChange));
				SevImageView hikImageView4 = imageView;
				hikImageView4.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Combine(hikImageView4.OnRoiParamChange, new SevImageView.RoiParamChange(imageView_OnRoiParamChange));
				imageView.MouseLeftButtonDown += imageView_MouseLeftButtonDown;
				SevImageView hikImageView5 = imageView;
				hikImageView5.OnRoi_Click = (SevImageView.Roi_Click)Delegate.Combine(hikImageView5.OnRoi_Click, new SevImageView.Roi_Click(imageView_OnRoiClick));
				SevImageView hikImageView6 = imageView;
				hikImageView6.OnFreshExtendContent = (SevImageView.FreshExtendContent)Delegate.Combine(hikImageView6.OnFreshExtendContent, new SevImageView.FreshExtendContent(imageView_OnFreshExtendContent));
				tempImage.MouseLeftButtonUp += tempImage_PreviewMouseLeftButtonUp;
				tempImage.PreviewKeyUp += tempImage_PreviewKeyUp;
				tempImage.MouseEnter += tempImage_MouseEnter;
				tempImage.MouseMove += tempImage_MouseMove;
				tempImage.MouseWheel += tempImage_MouseWheel;
				tempImage.IsHitTestVisible = false;
				tempImage.Focusable = true;
				tempImage.SetValue(RenderOptions.BitmapScalingModeProperty, BitmapScalingMode.NearestNeighbor);
				imageView.AddAboveChild(tempImage);
				Panel.SetZIndex(tempImage, 100);
				if (Cross == null)
				{
					Cross = new SevCross();
					Binding binding = new Binding
					{
						Mode = BindingMode.TwoWay,
						Path = new PropertyPath("FixPointX")
					};
					Cross.SetBinding(SevCross.XProperty, binding);
					binding = new Binding
					{
						Mode = BindingMode.TwoWay,
						Path = new PropertyPath("FixPointY")
					};
					Cross.SetBinding(SevCross.YProperty, binding);
				}
				Cross.RegisterRoi(imageView);
				Cross.UnRegisterRoi();
				_IsInit = true;
			}
		};
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			SevImageView hikImageView = imageView;
			hikImageView.OnPixelChange = (SevImageView.PixelChange)Delegate.Remove(hikImageView.OnPixelChange, new SevImageView.PixelChange(imageView_OnPixelChange));
			SevImageView hikImageView2 = imageView;
			hikImageView2.OnRoiCountChanged = (SevImageView.RoiCountChanged)Delegate.Remove(hikImageView2.OnRoiCountChanged, new SevImageView.RoiCountChanged(imageView_OnRoiCountChanged));
			SevImageView hikImageView3 = imageView;
			hikImageView3.OnRoiDeCountChanged = (SevImageView.RoiDeCountChanged)Delegate.Remove(hikImageView3.OnRoiDeCountChanged, new SevImageView.RoiDeCountChanged(imageView_OnRoiDeCountChange));
			SevImageView hikImageView4 = imageView;
			hikImageView4.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Remove(hikImageView4.OnRoiParamChange, new SevImageView.RoiParamChange(imageView_OnRoiParamChange));
			imageView.MouseLeftButtonDown -= imageView_MouseLeftButtonDown;
			SevImageView hikImageView5 = imageView;
			hikImageView5.OnRoi_Click = (SevImageView.Roi_Click)Delegate.Remove(hikImageView5.OnRoi_Click, new SevImageView.Roi_Click(imageView_OnRoiClick));
			SevImageView hikImageView6 = imageView;
			hikImageView6.OnFreshExtendContent = (SevImageView.FreshExtendContent)Delegate.Remove(hikImageView6.OnFreshExtendContent, new SevImageView.FreshExtendContent(imageView_OnFreshExtendContent));
			tempImage.MouseLeftButtonUp -= tempImage_PreviewMouseLeftButtonUp;
			tempImage.PreviewKeyUp -= tempImage_PreviewKeyUp;
			tempImage.MouseEnter -= tempImage_MouseEnter;
			tempImage.MouseMove -= tempImage_MouseMove;
			tempImage.MouseWheel -= tempImage_MouseWheel;
		};
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	private void SelectCurImage_OnClick(object sender, RoutedEventArgs e)
	{
		if (ChangeImageWarning())
		{
			InitData();
			DoClear();
			CurImage = TrainDataMgr.Instance.CurImageData;
			needSkipData.Clear();
		}
	}

	private void SelectOtherImage_OnClick(object sender, RoutedEventArgs e)
	{
		string path = ConfigurationHelper.INIGetDefaultOpenPath(TrainDataMgr.Instance.Module?.ModuleDir);
		ImageData imageData = new ImageData();
		imageData.PixelFormat = PixelFormats.Gray8;
		try
		{
			ImageProcessManager.GetMono8ImageDataByFileDialog(ref imageData.Width, ref imageData.Height, ref imageData.ImageBuffer, ref path);
			if (imageData.ImageBuffer != null)
			{
				if (ChangeImageWarning())
				{
					InitData();
					DoClear();
					CurImage = imageData;
					needSkipData.Clear();
				}
				ConfigurationHelper.INISetDefaultOpenPath(Path.GetDirectoryName(path), TrainDataMgr.Instance.Module?.ModuleDir);
			}
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_OCRDefect_TrainModel"), ex.Message, MessageIcons.Error);
		}
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		switch ((sender as FrameworkElement).Name)
		{
		case "hikFrame":
			imageView.PrepareRawRoi(RoiUIType.SevCoverRoi);
			break;
		case "hikPolygon":
			imageView.PrepareRawRoi(RoiUIType.SevPolygonRoi);
			break;
		case "hikCoverCircle":
			imageView.PrepareRawRoi(RoiUIType.SevCoverCircleRoi);
			break;
		case "hikCross":
			imageView.PrepareRawRoi(RoiUIType.SevTool);
			Cross.RegisterRoi(imageView);
			break;
		default:
			imageView.UnPrepareRawRoi();
			break;
		}
	}

	private void RadioButton_Unchecked(object sender, RoutedEventArgs e)
	{
		if ((sender as FrameworkElement).Name == "hikCross" && Cross != null)
		{
			Cross.UnRegisterRoi();
		}
		imageView.UnPrepareRawRoi();
	}

	public void GenerateModel_OnClick(object sender, RoutedEventArgs e)
	{
		TrainDataMgr.Instance.OnSetWindowShadowEvent(bVisible: true);
		try
		{
			TrainDataMgr.Instance.IsHasModel = false;
			Arrow.IsChecked = true;
			ReFreshMask(((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask);
			FeaturePatCreateByEraser();
			GetBoundRect(ref MatchBox);
			if (!SetFixPoint())
			{
				throw new Exception();
			}
			if (!SetModelData())
			{
				throw new Exception();
			}
			TrainDataMgr.Instance.IsHasModel = true;
		}
		catch (Exception ex)
		{
			LogHelper.moduleLog.Error($"Generate model failed.{Environment.NewLine}{ex.StackTrace}");
		}
		TrainDataMgr.Instance.OnSetWindowShadowEvent(bVisible: false);
	}

	private void Rubber_Checked(object sender, RoutedEventArgs e)
	{
		this.rubber = new Rubber2();
		Rubber2 rubber = this.rubber;
		rubber.OnRubberFinish = (Rubber2.RubberFinish)Delegate.Combine(rubber.OnRubberFinish, new Rubber2.RubberFinish(rubber_OnRubberFinish));
		Rubber2 rubber2 = this.rubber;
		rubber2.OnWipe = (Rubber2.Wipe)Delegate.Combine(rubber2.OnWipe, new Rubber2.Wipe(rubber_OnWipe));
		this.rubber.DataContext = this;
		this.rubber.SetBinding(Rubber2.DWidthProperty, "PanRectWidth");
		this.rubber.SetBinding(Rubber2.DHeightProperty, "PanRectWidth");
		this.rubber.RegisterRoi(imageView);
		tempImage.IsHitTestVisible = true;
	}

	private void Rubber_Unchecked(object sender, RoutedEventArgs e)
	{
		if (rubber != null)
		{
			rubber.UnRegisterRoi(imageView);
		}
		tempImage.IsHitTestVisible = false;
	}

	private void rubber_OnRubberFinish(object sender, object Data)
	{
		RecordHistory();
	}

	private void rubber_OnWipe(int[] indexs, List<System.Windows.Point> bagPoints)
	{
		if (featurepatMatchDialogData == null || CurImage == null)
		{
			return;
		}
		byte[] bytes = BitConverter.GetBytes(1291786778);
		if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask == null)
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask = new byte[CurImage.Width * CurImage.Height];
		}
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = int.MinValue;
		int num4 = int.MinValue;
		foreach (int num5 in indexs)
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask[num5] = 1;
			int num6 = num5 % CurImage.Width;
			int num7 = num5 / CurImage.Width;
			if (num > num6)
			{
				num = num6;
			}
			if (num2 > num7)
			{
				num2 = num7;
			}
			if (num3 < num6)
			{
				num3 = num6;
			}
			if (num4 < num7)
			{
				num4 = num7;
			}
		}
		imageView.Source = ModuleCommonMethodMgr.ImageTool.BuiltImageSource(CurImage.ImageBuffer, CurImage.Width, CurImage.Height, CurImage.PixelFormat);
		DrawMask(new System.Drawing.Point(num, num2), num3 - num + 1, num4 - num2 + 1, isNormal: false);
	}

	public void ThumbMouseLeftButtonDown()
	{
		if (rubber != null)
		{
			rubber.IsDisplayArea = true;
		}
	}

	public void ThumbMouseLeftButtonUp()
	{
		if (rubber != null)
		{
			rubber.IsDisplayArea = false;
		}
	}

	private void clear_Click(object sender, RoutedEventArgs e)
	{
		if (featurepatMatchDialogData != null)
		{
			if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData == null)
			{
				((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData = new ObservableCollection<IROI>();
			}
			DoClear();
			RecordHistory();
		}
	}

	private void BackStep_Click(object sender, RoutedEventArgs e)
	{
		if (history.Count > historyIndex && historyIndex > 0)
		{
			historyIndex--;
			string path = history[historyIndex];
			ChangeHistory(path);
		}
		NotifyPropertyChanged("BackEnable");
		NotifyPropertyChanged("ForwardEnable");
	}

	private void ForwardStep_Click(object sender, RoutedEventArgs e)
	{
		if (history.Count > historyIndex + 1 && historyIndex > -2)
		{
			historyIndex++;
			string path = history[historyIndex];
			ChangeHistory(path);
		}
		NotifyPropertyChanged("BackEnable");
		NotifyPropertyChanged("ForwardEnable");
	}

	private void zoomOrgBtn_Click(object sender, RoutedEventArgs e)
	{
		imageView.Init();
	}

	private void zoomFullBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FullScreen val = new FullScreen();
		viewGrid.Children.Remove(imageView);
		val.SetChild((UIElement)imageView);
		((Window)(object)val).ShowDialog();
		val.RemoveChild();
		viewGrid.Children.Add(imageView);
	}

	private void DeleteRoi_OnClick(object sender, RoutedEventArgs e)
	{
		if ((sender as FrameworkElement)?.Tag is IROI roiItem && ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Contains(roiItem))
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Remove(roiItem);
		}
	}

	private unsafe void imageView_OnPixelChange(int X, int Y)
	{
		string content = "--";
		string content2 = "--";
		if (X >= 0)
		{
			content = X.ToString();
		}
		if (Y >= 0)
		{
			content2 = Y.ToString();
		}
		byte b = 0;
		if (!(imageView.Source is WriteableBitmap { BackBuffer: var backBuffer } writeableBitmap))
		{
			return;
		}
		byte* ptr = (byte*)backBuffer.ToPointer();
		int backBufferStride = writeableBitmap.BackBufferStride;
		int num = 0;
		int num2 = backBufferStride * writeableBitmap.PixelHeight;
		MPixelFormat pixelFormatCode = ImageData.GetPixelFormatCode(writeableBitmap.Format);
		if (pixelFormatCode == MPixelFormat.Gray8)
		{
			num = Y * backBufferStride + X;
			if (num >= 0 && num < num2)
			{
				b = ptr[num];
			}
		}
		if (TrainDataMgr.Instance.Owner != null)
		{
			TrainDataMgr.Instance.Owner.xVal.Content = content;
			TrainDataMgr.Instance.Owner.yVal.Content = content2;
			TrainDataMgr.Instance.Owner.grayVal.Content = b.ToString();
		}
	}

	private void ItemsData_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		AutoSetFixPoint();
	}

	private void imageView_OnRoiCountChanged(object Roi, EventArgs e = null)
	{
		if (hikCross.IsChecked == true)
		{
			IsSetCrossByManual = true;
		}
		Arrow.IsChecked = true;
	}

	private void imageView_OnRoiDeCountChange(object Roi)
	{
		RecordHistory();
	}

	private void imageView_OnRoiParamChange(object Date)
	{
		AutoSetFixPoint();
		if (needSkipData.Contains(Date))
		{
			needSkipData.Remove(Date);
		}
		else
		{
			RecordHistory();
		}
	}

	private void imageView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (Arrow.IsChecked != true)
		{
			return;
		}
		double radio = imageView.Radio;
		System.Windows.Point position = e.GetPosition(imageView.SourceImage);
		position.X = Math.Floor(position.X / radio);
		position.Y = Math.Floor(position.Y / radio);
		if (CurImage == null || position.X < 0.0 || position.X >= (double)CurImage.Width || position.Y < 0.0 || position.Y >= (double)CurImage.Height)
		{
			return;
		}
		int num = (int)(position.Y * (double)CurImage.Width + position.X);
		if (ClickRoiFlag)
		{
			foreach (RoiParameter itemsDatum in ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData)
			{
				itemsDatum.IsSelected = false;
			}
		}
		byte[] otherMask = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask;
		if (otherMask != null)
		{
			byte b = otherMask[num];
			if (b > 0 && b < 10)
			{
				ReFreshMask(otherMask);
				uint color = 2583632410u;
				SetUnicomColor(num, otherMask, color, b);
				DrawMask();
				tempImage.Focus();
				if (!ClickRoiFlag)
				{
					foreach (RoiParameter itemsDatum2 in ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData)
					{
						itemsDatum2.IsSelected = false;
					}
				}
			}
			else if (b == 0)
			{
				ReFreshMask(otherMask);
			}
		}
		ClickRoiFlag = true;
	}

	private void imageView_OnRoiClick(object sender, MouseEventArgs e)
	{
		ClickRoiFlag = false;
	}

	private void imageView_OnFreshExtendContent(object sender, object Tag)
	{
		DrawMask();
	}

	private void tempImage_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		imageView.SourceImage.RaiseEvent(e);
	}

	private void tempImage_MouseMove(object sender, MouseEventArgs e)
	{
		imageView.SourceImage.RaiseEvent(e);
	}

	private void tempImage_MouseEnter(object sender, MouseEventArgs e)
	{
		imageView.SourceImage.RaiseEvent(e);
	}

	private void tempImage_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Delete)
		{
			byte[] otherMask = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask;
			if (otherMask != null)
			{
				ReViewMaskArea(otherMask);
				tempImage.Tag = null;
				RecordHistory();
			}
		}
	}

	private void tempImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		imageView.SourceImage.RaiseEvent(e);
	}

	private void InitData()
	{
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask = null;
		tempImage.Source = null;
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).PointsData.Clear();
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Clear();
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).NotifyPropertyChanged("EditOutlinePointsEnable");
	}

	private void DoClear()
	{
		if (featurepatMatchDialogData != null)
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Clear();
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask = null;
		}
		ClearMaskData();
	}

	private void ClearMaskData()
	{
		tempImage.Source = null;
		MaskSourceConvertor.Clear();
	}

	private void ReFreshMask(byte[] otherMask)
	{
		if (otherMask != null)
		{
			ReFreshMaskData(otherMask);
			DrawMask();
		}
	}

	private void ReFreshMaskData(byte[] otherMask)
	{
		byte[] bytes = BitConverter.GetBytes(1291786778);
		for (int i = 0; i < otherMask.Length; i++)
		{
			if (otherMask[i] > 10)
			{
				otherMask[i] -= 10;
			}
		}
	}

	private void DrawMask()
	{
		if (CurImage != null)
		{
			imageView.Source = ModuleCommonMethodMgr.ImageTool.BuiltImageSource(CurImage.ImageBuffer, CurImage.Width, CurImage.Height, CurImage.PixelFormat);
			DrawMask(new System.Drawing.Point(0, 0), (imageView.Source as WriteableBitmap).PixelWidth, (imageView.Source as WriteableBitmap).PixelHeight);
		}
	}

	private unsafe void DrawMask(System.Drawing.Point point, int sWidth, int sHeight, bool isNormal = true)
	{
		if (imageView.Source == null || ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask == null)
		{
			return;
		}
		System.Windows.Point imageOffset = imageView.ImageOffset;
		double onePixelWidth = imageView.OnePixelWidth;
		int num = 0;
		int num2 = 0;
		int num3 = (int)imageView.ViewWidth;
		int num4 = (int)imageView.ViewHeight;
		if (num3 == 0 || num4 == 0)
		{
			return;
		}
		WriteableBitmap writeableBitmap = MaskSourceConvertor.Init(num3, num4, PixelFormats.Bgra32);
		if (writeableBitmap == null)
		{
			return;
		}
		tempImage.Source = writeableBitmap;
		writeableBitmap.Lock();
		byte* ptr = (byte*)writeableBitmap.BackBuffer.ToPointer();
		int num5 = writeableBitmap.BackBufferStride / 4;
		uint* ptr2 = (uint*)ptr;
		if (isNormal)
		{
			for (int i = 0; i < num4; i++)
			{
				uint* ptr3 = ptr2 + i * num5;
				for (int j = 0; j < num3; j++)
				{
					ptr3[j] = 0u;
				}
			}
		}
		fixed (byte* otherMask = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask)
		{
			uint num6 = 0u;
			int num7 = (int)Math.Ceiling(onePixelWidth);
			int pixelWidth = (imageView.Source as WriteableBitmap).PixelWidth;
			int pixelHeight = (imageView.Source as WriteableBitmap).PixelHeight;
			int num8 = 0;
			int num9 = Math.Max((int)((double)point.X * onePixelWidth + imageOffset.X), 0);
			int num10 = Math.Max((int)((double)point.Y * onePixelWidth + imageOffset.Y), 0);
			int num11 = Math.Min((int)((double)(point.X + sWidth) * onePixelWidth + imageOffset.X) + 1, num3);
			int num12 = Math.Min((int)((double)(point.Y + sHeight) * onePixelWidth + imageOffset.Y) + 1, num4);
			for (int k = num10; k < num12; k++)
			{
				for (int l = num9; l < num11; l++)
				{
					num = (int)(((double)l - imageOffset.X) / onePixelWidth);
					if (num < 0 || num >= pixelWidth)
					{
						continue;
					}
					num2 = (int)(((double)k - imageOffset.Y) / onePixelWidth);
					if (num2 >= 0 && num2 < pixelHeight)
					{
						num8 = num2 * pixelWidth + num;
						if (otherMask[num8] != 0)
						{
							num6 = ((otherMask[num8] <= 10) ? 1291786778u : 2583632410u);
							uint* ptr4 = ptr2 + k * num5 + l;
							*ptr4 = num6;
						}
					}
				}
			}
			if (isNormal)
			{
				writeableBitmap.AddDirtyRect(new Int32Rect(0, 0, writeableBitmap.PixelWidth, writeableBitmap.PixelHeight));
			}
			else
			{
				try
				{
					writeableBitmap.AddDirtyRect(new Int32Rect(num9, num10, num11 - num9, num12 - num10));
				}
				catch
				{
					writeableBitmap.AddDirtyRect(new Int32Rect(0, 0, writeableBitmap.PixelWidth, writeableBitmap.PixelHeight));
				}
			}
			writeableBitmap.Unlock();
		}
	}

	private void FeaturePatCreateByEraser()
	{
		try
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).PointsData.Clear();
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).NotifyPropertyChanged("EditOutlinePointsEnable");
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageData = CurImage;
			featurepatMatchDialogData.CreateModel();
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_OCRDefect_TrainModel"), ex.Message, MessageIcons.Error);
			LogHelper.moduleLog.Error($"FeaturePatCreateByEraser error: {ex.Message}{Environment.NewLine}{ex.StackTrace}");
			throw ex;
		}
	}

	private void RecordHistory()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		try
		{
			FeaturepatMatchDialogData val = new FeaturepatMatchDialogData
			{
				ItemsData = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData,
				otherMask = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask
			};
			string text = Path.GetFullPath("./Temporary") + "\\FeaturepatMatch_" + (historyIndex + 1) + ".xml";
			((BaseNode)(object)val).Save(text);
			historyIndex++;
			history.Insert(historyIndex, text);
			history.RemoveRange(historyIndex + 1, history.Count - (historyIndex + 1));
			NotifyPropertyChanged("BackEnable");
			NotifyPropertyChanged("ForwardEnable");
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	private void ChangeHistory(string path)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FeaturepatMatchDialogData val = new FeaturepatMatchDialogData();
		if (val != null)
		{
			((BaseNode)(object)val).loadXml(path, false);
			if (((FeaturepatMatchDialogDataBase)val).ItemsData != null)
			{
				needSkipData.AddRange(((FeaturepatMatchDialogDataBase)val).ItemsData);
			}
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData = ((FeaturepatMatchDialogDataBase)val).ItemsData;
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask = ((FeaturepatMatchDialogDataBase)val).otherMask;
			FreshOtherMask();
		}
	}

	private void FreshOtherMask()
	{
		if (featurepatMatchDialogData != null)
		{
			if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).otherMask != null)
			{
				DrawMask();
			}
			else
			{
				ClearMaskData();
			}
		}
	}

	private void AutoSetFixPoint()
	{
		if (featurepatMatchDialogData == null)
		{
			return;
		}
		if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Count > 0)
		{
			if (IsSetCrossByManual)
			{
				return;
			}
			PointCollection pointCollection = new PointCollection();
			foreach (RoiParameter itemsDatum in ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData)
			{
				System.Windows.Point value = default;
				if (itemsDatum is SevCoverRoiParameter)
				{
					SevCoverRoiParameter hikCoverRoiParameter = itemsDatum as SevCoverRoiParameter;
					value.X = hikCoverRoiParameter.OriginPoint.X + hikCoverRoiParameter.Width / 2.0;
					value.Y = hikCoverRoiParameter.OriginPoint.Y + hikCoverRoiParameter.Height / 2.0;
				}
				if (itemsDatum is SevPolygonRoiParameter)
				{
					SevPolygonRoiParameter hikPolygonRoiParameter = itemsDatum as SevPolygonRoiParameter;
					double num = hikPolygonRoiParameter.PolygonPoints.Min((PolygonPoint r) => r.x);
					double num2 = hikPolygonRoiParameter.PolygonPoints.Min((PolygonPoint r) => r.y);
					double num3 = hikPolygonRoiParameter.PolygonPoints.Max((PolygonPoint r) => r.x);
					double num4 = hikPolygonRoiParameter.PolygonPoints.Max((PolygonPoint r) => r.y);
					value.X = (num + num3) / 2.0;
					value.Y = (num2 + num4) / 2.0;
				}
				if (itemsDatum is SevCoverCircleRoiParameter)
				{
					SevCoverCircleRoiParameter hikCoverCircleRoiParameter = itemsDatum as SevCoverCircleRoiParameter;
					value.X = hikCoverCircleRoiParameter.CenterPoint.X;
					value.Y = hikCoverCircleRoiParameter.CenterPoint.Y;
				}
				pointCollection.Add(value);
			}
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointX = pointCollection.Sum((System.Windows.Point r) => r.X) / (double)pointCollection.Count;
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointY = pointCollection.Sum((System.Windows.Point r) => r.Y) / (double)pointCollection.Count;
		}
		else
		{
			IsSetCrossByManual = false;
			if (!TrainDataMgr.Instance.IsHasModel)
			{
				((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointX = 0.0;
				((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointY = 0.0;
			}
		}
	}

	private void SetUnicomColor(int index, byte[] otherMask, uint color, byte masknum)
	{
		int[] BorderArray = new int[1];
		if (index > 0 && index < otherMask.Length && IsSamePoint(otherMask[index], masknum))
		{
			SetHighLightColor(index, otherMask, color);
			BorderArray[0] = index;
			int Dindex = 1;
			while (Dindex > 0)
			{
				SetUnicomColor(otherMask, color, masknum, ref BorderArray, ref Dindex);
			}
		}
	}

	private void SetUnicomColor(byte[] otherMask, uint color, byte masknum, ref int[] BorderArray, ref int Dindex)
	{
		int num = 0;
		int[] array = new int[Dindex];
		Buffer.BlockCopy(BorderArray, 0, array, 0, Dindex * 4);
		for (int i = 0; i < Dindex; i++)
		{
			int num2 = array[i];
			int num3 = num2 / CurImage.Width;
			int num4 = num2 % CurImage.Width;
			int num5 = num2 / CurImage.Width * CurImage.Width;
			int num6 = num5 + CurImage.Width - 1;
			if (num3 - 1 >= 0)
			{
				int k = (num3 - 1) * CurImage.Width + num4;
				SetNewBordPoint(otherMask, masknum, k, color, ref BorderArray, ref num);
			}
			if (num3 - 1 >= 0 && num4 + 1 < CurImage.Width)
			{
				int k2 = num4 + 1 + (num3 - 1) * CurImage.Width;
				SetNewBordPoint(otherMask, masknum, k2, color, ref BorderArray, ref num);
			}
			if (num4 + 1 < CurImage.Width)
			{
				int k3 = num5 + num4 + 1;
				SetNewBordPoint(otherMask, masknum, k3, color, ref BorderArray, ref num);
			}
			if (num4 + 1 < CurImage.Width && num3 + 1 < CurImage.Height)
			{
				int k4 = num4 + 1 + (num3 + 1) * CurImage.Width;
				SetNewBordPoint(otherMask, masknum, k4, color, ref BorderArray, ref num);
			}
			if (num3 + 1 < CurImage.Height)
			{
				int k5 = (num3 + 1) * CurImage.Width + num4;
				SetNewBordPoint(otherMask, masknum, k5, color, ref BorderArray, ref num);
			}
			if (num4 - 1 >= 0 && num3 + 1 < CurImage.Height)
			{
				int k6 = (num3 + 1) * CurImage.Width + num4 - 1;
				SetNewBordPoint(otherMask, masknum, k6, color, ref BorderArray, ref num);
			}
			if (num4 - 1 >= 0)
			{
				int k7 = num3 * CurImage.Width + num4 - 1;
				SetNewBordPoint(otherMask, masknum, k7, color, ref BorderArray, ref num);
			}
			if (num4 - 1 >= 0 && num3 - 1 >= 0)
			{
				int k8 = (num3 - 1) * CurImage.Width + num4 - 1;
				SetNewBordPoint(otherMask, masknum, k8, color, ref BorderArray, ref num);
			}
		}
		Dindex = num;
	}

	private void SetNewBordPoint(byte[] otherMask, byte masknum, int k, uint color, ref int[] BorderArray, ref int num)
	{
		if (IsSamePoint(otherMask[k], masknum))
		{
			SetHighLightColor(k, otherMask, color);
			JudgeArray(ref BorderArray, num);
			BorderArray[num] = k;
			num++;
		}
	}

	private void JudgeArray(ref int[] BorderArray, int num)
	{
		if (BorderArray.Length < num + 1)
		{
			int[] src = BorderArray;
			BorderArray = new int[BorderArray.Length + 10000];
			Buffer.BlockCopy(src, 0, BorderArray, 0, num * 4);
		}
	}

	private void SetHighLightColor(int index, byte[] otherMask, uint color)
	{
		otherMask[index] += 10;
	}

	private bool IsSamePoint(byte point, byte cPoint)
	{
		return point > 0 && point < 10 && point == cPoint;
	}

	private void ReViewMaskArea(byte[] otherMask)
	{
		byte[] bytes = BitConverter.GetBytes(0);
		for (int i = 0; i < otherMask.Length; i++)
		{
			if (otherMask[i] > 10)
			{
				otherMask[i] = 0;
			}
		}
		DrawMask();
	}

	private void ShowImage()
	{
		if (CurImage != null)
		{
			try
			{
				imageView.ImageDataSource = CurImage;
			}
			catch
			{
			}
		}
	}

	private bool ChangeImageWarning()
	{
		if (!TrainDataMgr.Instance.IsHasModel)
		{
			return true;
		}
		DialogResult dialogResult = SevMessageBox.Show("Lang_Sure", "Lang_ChangeImageTip", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true);
		if (dialogResult == DialogResult.Yes || dialogResult == DialogResult.SDKModel)
		{
			TrainDataMgr.Instance.OnClearAllModelEvent();
			if (TrainDataMgr.Instance.Owner != null)
			{
				((UIElement)(object)TrainDataMgr.Instance.Owner.gbBatchTrain).IsEnabled = false;
				TrainDataMgr.Instance.Owner.pageTrainRegion.imageView.ImageDataSource = null;
			}
			TrainDataMgr.Instance.Owner?.ClearDataByRoi(isClearRoi: true);
			TrainDataMgr.Instance.IsHasModel = false;
			return true;
		}
		return false;
	}

	private void Dispose()
	{
		imageView.Dispose();
	}

	private bool GetBoundRect(ref MVBI_BOX_F box)
	{
		box.center_x = 0f;
		box.center_y = 0f;
		box.width = 0f;
		box.height = 0f;
		box.angle = 0f;
		if (featurepatMatchDialogData != null && ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Count > 0)
		{
			PointCollection pointCollection = new PointCollection();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			int count = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData.Count;
			foreach (RoiParameter itemsDatum in ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData)
			{
				System.Windows.Point value = default;
				if (itemsDatum is SevCoverRoiParameter)
				{
					SevCoverRoiParameter hikCoverRoiParameter = itemsDatum as SevCoverRoiParameter;
					value.X = hikCoverRoiParameter.OriginPoint.X + hikCoverRoiParameter.Width / 2.0;
					value.Y = hikCoverRoiParameter.OriginPoint.Y + hikCoverRoiParameter.Height / 2.0;
					if (hikCoverRoiParameter.OriginPoint.X + hikCoverRoiParameter.Width > num)
					{
						num = hikCoverRoiParameter.OriginPoint.X + hikCoverRoiParameter.Width;
					}
					if (hikCoverRoiParameter.OriginPoint.Y + hikCoverRoiParameter.Height > num2)
					{
						num2 = hikCoverRoiParameter.OriginPoint.Y + hikCoverRoiParameter.Height;
					}
					if (count == 1)
					{
						box.angle = (float)hikCoverRoiParameter.Angle;
					}
				}
				else if (itemsDatum is SevPolygonRoiParameter)
				{
					SevPolygonRoiParameter hikPolygonRoiParameter = itemsDatum as SevPolygonRoiParameter;
					double num5 = hikPolygonRoiParameter.PolygonPoints.Min((PolygonPoint r) => r.x);
					double num6 = hikPolygonRoiParameter.PolygonPoints.Min((PolygonPoint r) => r.y);
					double num7 = hikPolygonRoiParameter.PolygonPoints.Max((PolygonPoint r) => r.x);
					double num8 = hikPolygonRoiParameter.PolygonPoints.Max((PolygonPoint r) => r.y);
					value.X = (num5 + num7) / 2.0;
					value.Y = (num6 + num8) / 2.0;
					if (num7 > num)
					{
						num = num7;
					}
					if (num8 > num2)
					{
						num2 = num8;
					}
				}
				else if (itemsDatum is SevCoverCircleRoiParameter)
				{
					SevCoverCircleRoiParameter hikCoverCircleRoiParameter = itemsDatum as SevCoverCircleRoiParameter;
					value.X = hikCoverCircleRoiParameter.CenterPoint.X;
					value.Y = hikCoverCircleRoiParameter.CenterPoint.Y;
					if (hikCoverCircleRoiParameter.CenterPoint.X + hikCoverCircleRoiParameter.Radius > num)
					{
						num = hikCoverCircleRoiParameter.CenterPoint.X + hikCoverCircleRoiParameter.Radius;
					}
					if (hikCoverCircleRoiParameter.CenterPoint.Y + hikCoverCircleRoiParameter.Radius > num2)
					{
						num2 = hikCoverCircleRoiParameter.CenterPoint.Y + hikCoverCircleRoiParameter.Radius;
					}
				}
				pointCollection.Add(value);
			}
			num3 = pointCollection.Sum((System.Windows.Point r) => r.X) / (double)pointCollection.Count;
			num4 = pointCollection.Sum((System.Windows.Point r) => r.Y) / (double)pointCollection.Count;
			box.center_x = (float)num3;
			box.center_y = (float)num4;
			box.width = (float)(num - num3) * 2f;
			box.height = (float)(num2 - num4) * 2f;
			return true;
		}
		return false;
	}

	public void Init(ModuleTrainData moduleTrainData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		IsHasCurImage = TrainDataMgr.Instance.CurImageData != null;
		featurepatMatchDialogData = new FeaturepatMatchDialogData();
		featurepatMatchDialogData = (FeaturepatMatchDialogData)moduleTrainData.FeatureMatchData.CopyModel(false);
		CollectionChangedEventManager.AddHandler(((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ItemsData, ItemsData_CollectionChanged);
		DataContext = featurepatMatchDialogData;
		imageView.DataContext = featurepatMatchDialogData;
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).version = FeaturepatMatchDialogDataBase.curVersion;
		if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageData != null)
		{
			CurImage = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageData;
		}
		else
		{
			CurImage = TrainDataMgr.Instance.CurImageData;
		}
		if (moduleTrainData.MatchBox != null)
		{
			MatchBox.width = (float)moduleTrainData.MatchBox.Width;
			MatchBox.height = (float)moduleTrainData.MatchBox.Height;
			MatchBox.center_x = (float)moduleTrainData.MatchBox.CenterX;
			MatchBox.center_y = (float)moduleTrainData.MatchBox.CenterY;
			MatchBox.angle = (float)moduleTrainData.MatchBox.Angle;
		}
	}

	public void DeInit(ModuleTrainData moduleTrainData)
	{
		if (((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageData == null)
		{
			((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageData = CurImage;
		}
		moduleTrainData.FeatureMatchData = featurepatMatchDialogData;
		if (MatchBox.width > 0f && MatchBox.height > 0f)
		{
			moduleTrainData.MatchBox = new SevCoverRoiParameter
			{
				Width = MatchBox.width,
				Height = MatchBox.height,
				CenterX = MatchBox.center_x,
				CenterY = MatchBox.center_y,
				Angle = MatchBox.angle
			};
		}
		Dispose();
		DataContext = null;
		imageView.DataContext = null;
		ModelData = null;
		CurImage = null;
	}

	private bool SetModelData()
	{
		try
		{
			((IUserBytesData)TrainDataMgr.Instance.Param)["AddMatchModelData"] = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).ModelData;
		}
		catch (Exception ex)
		{
			int result = 0;
			string text = (int.TryParse(ex.Message, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out result) ? ErrorCodeInfo.GetErrorInfo(result) : ex.Message);
			string text2 = AppLocalizationService.GetLang("Lang_SetCoarsePositioningFailure") + "\r\n(";
			text2 += AppLocalizationService.GetLang("errInfo:");
			text2 += text;
			text2 += ")";
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_OCRDefect_TrainModel"), text2, MessageIcons.Error);
			return false;
		}
		return true;
	}

	private bool SetFixPoint()
	{
		try
		{
			((IUserBytesData)TrainDataMgr.Instance.Param)["SetFixPoint"] = TrainDataMgr.Instance.GetPointBuffer((float)((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointX, (float)((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).FixPointY);
		}
		catch
		{
			return false;
		}
		return true;
	}
}
