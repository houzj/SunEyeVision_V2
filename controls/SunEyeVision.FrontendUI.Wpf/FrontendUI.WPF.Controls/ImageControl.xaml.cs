using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.Data;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.FrontendUI.Wpf.Convert;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.PcUi.Controls;
using SunEyeVision.PcUi.ImageView;
using ICSharpCode.WpfDesign.XamlDom;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.BaseControls;
using SunEyeVision.BaseControls.Base.ImageView.Shape;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Wpf.DataForUI;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public partial class ImageControl : BaseControl, IComponentConnector
{
	public const string CValueType = "image";

	private uint executeCount;

	private uint bufferExecuteCount;

	private object needRenderSignal = null;

	private ConcurrentDictionary<string, ImageData> displayImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> displayShapeStore = new ConcurrentDictionary<object, object>();

	private ConcurrentDictionary<string, ImageData> bufferImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> bufferShapeStore = new ConcurrentDictionary<object, object>();

	private ConcurrentDictionary<string, ImageData> spareImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> spareShapeStore = new ConcurrentDictionary<object, object>();

	private uint OwnerProcessID = 0u;

	private bool isRendering = false;

	private uint FixedExcuteCount;

	private bool NeedFixed = false;

	private bool NeedFixedSpare = false;

	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(IVmDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnImageSourceChanged));

	private object imageDataSource;

	private string imageSourceInfo;

	public static readonly DependencyProperty KeepLastResultProperty = DependencyProperty.Register("KeepLastResult", typeof(bool), typeof(ImageControl), new PropertyMetadata(true, OnKeepLastResultChanged));

	private bool _KeepLastResult = true;

	public static readonly DependencyProperty ShowStatusBarProperty = DependencyProperty.Register("ShowStatusBar", typeof(bool), typeof(ImageControl), new PropertyMetadata(true, OnShowToolsBarValueChaned));

	public static readonly DependencyProperty ShowToolsBarProperty = DependencyProperty.Register("ShowToolsBar", typeof(bool), typeof(ImageControl), new PropertyMetadata(true));

	public static readonly DependencyProperty ShowCrossProperty = DependencyProperty.Register("ShowCross", typeof(bool), typeof(ImageControl), new PropertyMetadata(false));

	public static readonly DependencyProperty CrossBrushProperty = DependencyProperty.Register("CrossBrush", typeof(Brush), typeof(ImageControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty CrossThicknessProperty = DependencyProperty.Register("CrossThickness", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.Register("HorizontalOffset", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty VerticalOffsetProperty = DependencyProperty.Register("VerticalOffset", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty DragAndTransformEanbleProperty = DependencyProperty.Register("DragAndTransformEanble", typeof(bool), typeof(ImageControl), new PropertyMetadata(true));

	private ObservableCollection<object> oshapeList = new ObservableCollection<object>();

	public static readonly DependencyProperty ShapeObjectPathSourceProperty = DependencyProperty.Register("ShapeObjectPathSource", typeof(object), typeof(ImageControl), new PropertyMetadata(null, OnShapeObjectPathSourceChanged));

	private string shapeObjectPath;

	private string tempShapeObjectPath;

	private IList shapeList;

	private IList shapeSourceList;

	private DelegateCommand<IList> shapesConfigCommand = null;

	private const int IMAGE_DEFAULT_WIDTH = 920;

	private const int IMAGE_DEFAULT_HEIGHT = 517;

	public static readonly DependencyProperty LayerOverlayInfo1SourceProperty = DependencyProperty.Register("LayerOverlayInfo1Source", typeof(IVmDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo1SourceChanged));

	public static readonly DependencyProperty LayerOverlayInfo2SourceProperty = DependencyProperty.Register("LayerOverlayInfo2Source", typeof(IVmDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo2SourceChanged));

	public static readonly DependencyProperty LayerOverlayInfo3SourceProperty = DependencyProperty.Register("LayerOverlayInfo3Source", typeof(IVmDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo3SourceChanged));

	private string layerOverlayInfo1;

	private string layerOverlayInfo2;

	private string layerOverlayInfo3;

	public ObservableCollection<Image> checkImageList = new ObservableCollection<Image>();

	public ObservableCollection<TransparencyData> imageTransparencyList = new ObservableCollection<TransparencyData>
	{
		new TransparencyData
		{
			ImageTransparency = 191,
			ZIndex = 100,
			IsUsed = false
		},
		new TransparencyData
		{
			ImageTransparency = 127,
			ZIndex = 101,
			IsUsed = false
		},
		new TransparencyData
		{
			ImageTransparency = 63,
			ZIndex = 102,
			IsUsed = false
		}
	};

	private Byte2ImageSource _byte2Image = new Byte2ImageSource();

	public uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			if (executeCount != value)
			{
				executeCount = value;
			}
		}
	}

	public uint BufferExecuteCount
	{
		get
		{
			return bufferExecuteCount;
		}
		set
		{
			if (bufferExecuteCount != value)
			{
				bufferExecuteCount = value;
			}
		}
	}

	public uint SpareExecuteCount { get; set; }

	public IVmDisplayObject ImageSource
	{
		get
		{
			return (IVmDisplayObject)GetValue(ImageSourceProperty);
		}
		set
		{
			SetValue(ImageSourceProperty, value);
		}
	}

	public object ImageDataSource
	{
		get
		{
			return imageDataSource;
		}
		set
		{
			if (imageDataSource != value)
			{
				imageDataSource = value;
				OnPropertyChanged("ImageDataSource");
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string ImageSourceInfo
	{
		get
		{
			return imageSourceInfo;
		}
		set
		{
			if (!(imageSourceInfo != value))
			{
				return;
			}
			if (IsDesignMode)
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					if (!string.IsNullOrWhiteSpace(ShapeObjectPath))
					{
						ShapeObjectPath = string.Empty;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo1))
					{
						LayerOverlayInfo1 = null;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo2))
					{
						LayerOverlayInfo2 = null;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo3))
					{
						LayerOverlayInfo3 = null;
					}
				}
				else
				{
					string value2 = string.Empty;
					int num = value.IndexOf('.');
					if (num > -1)
					{
						value2 = value.Substring(0, num);
					}
					if (!string.IsNullOrWhiteSpace(value2))
					{
						if (!string.IsNullOrWhiteSpace(ShapeObjectPath) && !ShapeObjectPath.StartsWith(value2))
						{
							ShapeObjectPath = string.Empty;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo1) && !LayerOverlayInfo1.StartsWith(value2))
						{
							LayerOverlayInfo1 = null;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo2) && !LayerOverlayInfo2.StartsWith(value2))
						{
							LayerOverlayInfo2 = null;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo3) && !LayerOverlayInfo3.StartsWith(value2))
						{
							LayerOverlayInfo3 = null;
						}
					}
				}
			}
			imageSourceInfo = value;
			if (!string.IsNullOrEmpty(imageSourceInfo))
			{
				try
				{
					ImageSource = VmSolution.Instance?[imageSourceInfo] as SunEyeVision.XmlParser.Object;
					if (ImageSource == null)
					{
						LogHelper.frontedLog.Error((object)("Get ImageSource NG. VmSolution.Instance?[\"" + imageSourceInfo + "\"] == null "));
					}
					else
					{
						LogHelper.frontedLog.Info((object)("Get ImageSource OK. VmSolution.Instance?[\"" + imageSourceInfo + "\"] OK."));
					}
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.ErrorFormat("VmSolution.Instance?[{0}]_NG" + imageSourceInfo, Array.Empty<object>());
					LogHelper.frontedLog.Error((object)ex);
					ImageSource = null;
				}
			}
			else
			{
				ImageSource = null;
			}
			if (IsDesignMode)
			{
				OnPropertyChanged("ImageSourceInfo");
			}
		}
	}

	public bool KeepLastResult
	{
		get
		{
			return (bool)GetValue(KeepLastResultProperty);
		}
		set
		{
			SetValue(KeepLastResultProperty, value);
		}
	}

	public bool ShowStatusBar
	{
		get
		{
			return (bool)GetValue(ShowStatusBarProperty);
		}
		set
		{
			SetValue(ShowStatusBarProperty, value);
		}
	}

	public bool ShowToolsBar
	{
		get
		{
			return (bool)GetValue(ShowToolsBarProperty);
		}
		set
		{
			SetValue(ShowToolsBarProperty, value);
		}
	}

	public bool ShowCross
	{
		get
		{
			return (bool)GetValue(ShowCrossProperty);
		}
		set
		{
			SetValue(ShowCrossProperty, value);
		}
	}

	public Brush CrossBrush
	{
		get
		{
			return (Brush)GetValue(CrossBrushProperty);
		}
		set
		{
			SetValue(CrossBrushProperty, value);
		}
	}

	[TypeConverter(typeof(CrossWidthConverter))]
	public double CrossThickness
	{
		get
		{
			return (double)GetValue(CrossThicknessProperty);
		}
		set
		{
			SetValue(CrossThicknessProperty, value);
		}
	}

	public double HorizontalOffset
	{
		get
		{
			return (double)GetValue(HorizontalOffsetProperty);
		}
		set
		{
			SetValue(HorizontalOffsetProperty, value);
		}
	}

	public double VerticalOffset
	{
		get
		{
			return (double)GetValue(VerticalOffsetProperty);
		}
		set
		{
			SetValue(VerticalOffsetProperty, value);
		}
	}

	public bool DragAndTransformEanble
	{
		get
		{
			return (bool)GetValue(DragAndTransformEanbleProperty);
		}
		set
		{
			SetValue(DragAndTransformEanbleProperty, value);
		}
	}

	public ObservableCollection<object> OShapeList => oshapeList;

	public object ShapeObjectPathSource
	{
		get
		{
			return GetValue(ShapeObjectPathSourceProperty);
		}
		set
		{
			SetValue(ShapeObjectPathSourceProperty, value);
		}
	}

	[Editor(typeof(ShapeBindingPathEditor), typeof(string))]
	public string ShapeObjectPath
	{
		get
		{
			return shapeObjectPath;
		}
		set
		{
			string text = shapeObjectPath;
			if (!(value == text))
			{
				shapeObjectPath = value;
				ShapeObjectPathSource = value;
				SetValueToXaml("ShapeObjectPath", shapeObjectPath);
			}
		}
	}

	[Browsable(false)]
	public IList ShapeList
	{
		get
		{
			try
			{
				bool flag = false;
				if (tempShapeObjectPath != ShapeObjectPath)
				{
					tempShapeObjectPath = ShapeObjectPath;
					flag = true;
				}
				string[] array = ShapeObjectPath?.Split(';');
				if (array == null || array.Count() == 0)
				{
					return new List<object>();
				}
				if (shapeList == null || shapeList.Count == 0 || flag)
				{
					shapeList = array.Select((string p) => VmSolution.Instance[p]).ToList() ?? new List<object>();
				}
				return shapeList;
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				return new List<object>();
			}
		}
	}

	[Browsable(false)]
	public IList ShapeSourceList
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ImageSourceInfo))
			{
				return null;
			}
			string[] array = ImageSourceInfo?.Split('.');
			if (array == null || array.Count() < 3)
			{
				return null;
			}
			string text = "";
			if (array.Length == 3)
			{
				text = array[0];
			}
			else
			{
				int num = array.Length - 3;
				for (int i = 0; i < num; i++)
				{
					text = text + array[i] + ".";
				}
				text = text.TrimEnd('.');
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			IVmModuleSet obj = VmSolution.Instance?[text] as IVmModuleSet;
			shapeSourceList = ((obj != null) ? obj.GetInternalObjectTree((VmModule p) => true, "Output", (SunEyeVision.XmlParser.Object p) => Enum.TryParse<ObjectShapeTypeEnum>(p.TypeA, out var _), isIncludeInside: false, isNeedNull: false, isIncludeSelf: true) : null);
			IList ls = ShapeList;
			if (ls != null && ls.Count > 0)
			{
				GetLeafNode(shapeSourceList)?.Where((Holder p) => ls.Contains(p.HolderTarget)).ToList().ForEach((Holder p) =>
				{
					p.OutputEnabled = true;
				});
			}
			return shapeSourceList;
		}
	}

	[Browsable(false)]
	public IList TextShapeList
	{
		get
		{
			try
			{
				IEnumerable<string> enumerable = ShapeObjectPath?.Split(';').Where((string w) => w.Contains("[Display].Show Text"));
				return ((enumerable != null) ? enumerable.Select((string p) => VmSolution.Instance[p]).ToList() : null) ?? new List<object>();
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				return new List<object>();
			}
		}
	}

	public ICommand ShapesConfigCommand => (ICommand)(shapesConfigCommand ?? (shapesConfigCommand = new DelegateCommand<IList>((Action<IList>)ShapesConfigCommandExecute)));

	public IVmDisplayObject LayerOverlayInfo1Source
	{
		get
		{
			return (IVmDisplayObject)GetValue(LayerOverlayInfo1SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo1SourceProperty, value);
		}
	}

	public IVmDisplayObject LayerOverlayInfo2Source
	{
		get
		{
			return (IVmDisplayObject)GetValue(LayerOverlayInfo2SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo2SourceProperty, value);
		}
	}

	public IVmDisplayObject LayerOverlayInfo3Source
	{
		get
		{
			return (IVmDisplayObject)GetValue(LayerOverlayInfo3SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo3SourceProperty, value);
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo1
	{
		get
		{
			return layerOverlayInfo1;
		}
		set
		{
			if (layerOverlayInfo1 != value && LayerOverlayInfoCheck(value, "LayerOverlayInfo1"))
			{
				layerOverlayInfo1 = value;
				SetValueToXaml("LayerOverlayInfo1", layerOverlayInfo1);
				if (!string.IsNullOrEmpty(layerOverlayInfo1))
				{
					LayerOverlayInfo1Source = VmSolution.Instance?[layerOverlayInfo1] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo1Source = null;
				}
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo2
	{
		get
		{
			return layerOverlayInfo2;
		}
		set
		{
			if (layerOverlayInfo2 != value && LayerOverlayInfoCheck(value, "LayerOverlayInfo2"))
			{
				layerOverlayInfo2 = value;
				SetValueToXaml("LayerOverlayInfo2", layerOverlayInfo2);
				if (!string.IsNullOrEmpty(layerOverlayInfo2))
				{
					LayerOverlayInfo2Source = VmSolution.Instance?[layerOverlayInfo2] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo2Source = null;
				}
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo3
	{
		get
		{
			return layerOverlayInfo3;
		}
		set
		{
			if (layerOverlayInfo3 != value && LayerOverlayInfoCheck(value, "LayerOverlayInfo3"))
			{
				layerOverlayInfo3 = value;
				SetValueToXaml("LayerOverlayInfo3", layerOverlayInfo3);
				if (!string.IsNullOrEmpty(layerOverlayInfo3))
				{
					LayerOverlayInfo3Source = VmSolution.Instance?[layerOverlayInfo3] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo3Source = null;
				}
			}
		}
	}

	public void P_ValueChanged(object sender, EventArgs e)
	{
		if (sender == null || !(e is ValueEventArgs e2))
		{
			return;
		}
		if ((NeedFixed && e2.ExecuteCount != FixedExcuteCount) || e2.ExecuteCount == SpareExecuteCount)
		{
			if (e2.ExecuteCount != SpareExecuteCount)
			{
				SpareExecuteCount = e2.ExecuteCount;
				spareImageStore.Clear();
				spareShapeStore.Clear();
			}
			SetRenderDataToStore(sender, e2, spareImageStore, spareShapeStore);
			return;
		}
		if (e2.ExecuteCount != BufferExecuteCount)
		{
			BufferExecuteCount = e2.ExecuteCount;
			bufferImageStore.Clear();
			bufferShapeStore.Clear();
		}
		if (SpareExecuteCount == BufferExecuteCount)
		{
			LogHelper.Error("错误，同一批数据进了两个不同的缓存.BufferExecuteCount = " + BufferExecuteCount);
		}
		SetRenderDataToStore(sender, e2, bufferImageStore, bufferShapeStore);
	}

	private void SetRenderDataToStore(object sender, ValueEventArgs valueEventArgs, ConcurrentDictionary<string, ImageData> imageStore, ConcurrentDictionary<object, object> shapeStore)
	{
		if (valueEventArgs.ValueType == "image" || valueEventArgs.ValueType == "pixelinfoimage")
		{
			if (sender is SunEyeVision.XmlParser.Object obj)
			{
				SetImageToStore(imageStore, obj, valueEventArgs);
			}
		}
		else if (shapeStore.ContainsKey(sender))
		{
			shapeStore[sender] = valueEventArgs;
		}
		else
		{
			shapeStore.TryAdd(sender, valueEventArgs);
		}
	}

	private void SetImageToStore(ConcurrentDictionary<string, ImageData> store, SunEyeVision.XmlParser.Object obj, ValueEventArgs valueEventArgs)
	{
		if (VmSolution.Instance?[imageSourceInfo] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey("SelectedImage"))
			{
				store["SelectedImage"] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd("SelectedImage", valueEventArgs.Value as ImageData);
			}
		}
		else if (VmSolution.Instance?[LayerOverlayInfo1] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo1))
			{
				store[LayerOverlayInfo1] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo1, valueEventArgs.Value as ImageData);
			}
		}
		else if (VmSolution.Instance?[LayerOverlayInfo2] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo2))
			{
				store[LayerOverlayInfo2] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo2, valueEventArgs.Value as ImageData);
			}
		}
		else if (VmSolution.Instance?[LayerOverlayInfo3] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo3))
			{
				store[LayerOverlayInfo3] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo3, valueEventArgs.Value as ImageData);
			}
		}
	}

	public void OnPreduceResultCallBackArrived(object sender, EventArgs e)
	{
		if (!(e is ValueEventArgs e2))
		{
			return;
		}
		try
		{
			if (!(e2.Value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS iMVS_MODULE_WORK_STAUS))
			{
				return;
			}
			if (iMVS_MODULE_WORK_STAUS.nWorkStatus == 0)
			{
				if ((NeedFixed || NeedFixedSpare || isRendering) && e2.ExecuteCount != FixedExcuteCount)
				{
					needRenderSignal = e2;
					return;
				}
				if (e2.ExecuteCount != ExecuteCount)
				{
					LogHelper.Debug($"不应该进这个分支.args.ExecuteCount = {e2.ExecuteCount}, ExecuteCount = {ExecuteCount}");
					ExecuteCount = e2.ExecuteCount;
				}
				bool isSpare = e2.ExecuteCount == SpareExecuteCount;
				UpdateRender(e2.ExecuteCount, isSpare);
			}
			else if (iMVS_MODULE_WORK_STAUS.nWorkStatus == 1)
			{
				ExecuteCount = iMVS_MODULE_WORK_STAUS.nExecuteCount;
			}
		}
		catch (Exception)
		{
			LogHelper.Debug("Set isReadyToRender True in Exception.");
		}
	}

	private void UpdateRender(uint executeCount, bool isSpare = false)
	{
		if (ImageDataSource == null)
		{
			isRendering = false;
		}
		FixedExcuteCount = executeCount;
		if (isSpare)
		{
			NeedFixedSpare = true;
		}
		else
		{
			NeedFixed = true;
		}
		Task.Run(() =>
		{
			try
			{
				while (SunEyeVision.XmlParser.Object.GetDataSendFinishState(OwnerProcessID, executeCount))
				{
					Thread.Sleep(3);
				}
				ExchangeBuffer(isSpare);
				if (isSpare)
				{
					NeedFixedSpare = false;
				}
				else
				{
					NeedFixed = false;
				}
				if (displayImageStore.TryGetValue("SelectedImage", out var image) && image != ImageDataSource)
				{
					isRendering = true;
					Dispatcher.Invoke(() =>
					{
						ImageDataSource = image;
					}, DispatcherPriority.Background);
				}
				if (!_KeepLastResult && !isRendering && image == null && image == null && image != ImageDataSource)
				{
					isRendering = true;
					Dispatcher.Invoke(() =>
					{
						ImageDataSource = image;
					}, DispatcherPriority.Background);
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)("渲染异常：" + ex.Message + ex.StackTrace));
			}
		});
	}

	private void ExchangeBuffer(bool isSpare = false)
	{
		if (isSpare)
		{
			ConcurrentDictionary<string, ImageData> concurrentDictionary = displayImageStore;
			ConcurrentDictionary<object, object> concurrentDictionary2 = displayShapeStore;
			displayImageStore = spareImageStore;
			displayShapeStore = spareShapeStore;
			spareImageStore = concurrentDictionary;
			spareShapeStore = concurrentDictionary2;
		}
		else
		{
			ConcurrentDictionary<string, ImageData> concurrentDictionary3 = displayImageStore;
			ConcurrentDictionary<object, object> concurrentDictionary4 = displayShapeStore;
			displayImageStore = bufferImageStore;
			displayShapeStore = bufferShapeStore;
			bufferImageStore = concurrentDictionary3;
			bufferShapeStore = concurrentDictionary4;
		}
	}

	private void ImageView_OnSetImageEnd(object sender, string msg)
	{
		try
		{
			UpdateShapesWithCallBackData();
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)("渲染异常：" + ex.Message + ex.StackTrace));
		}
		finally
		{
			displayImageStore.Clear();
			displayShapeStore.Clear();
			isRendering = false;
			if (needRenderSignal is ValueEventArgs e)
			{
				if (e.ExecuteCount == SpareExecuteCount)
				{
					UpdateRender(e.ExecuteCount, isSpare: true);
				}
				else if (e.ExecuteCount == BufferExecuteCount)
				{
					UpdateRender(e.ExecuteCount);
				}
				else if (SunEyeVision.XmlParser.Object.GetDataSendFinishState(OwnerProcessID, executeCount))
				{
					UpdateRender(e.ExecuteCount);
				}
			}
			needRenderSignal = null;
		}
	}

	private void UpdateShapesWithCallBackData(ConcurrentDictionary<object, object> shapeStore = null, ConcurrentDictionary<string, ImageData> imageStore = null)
	{
		ConcurrentDictionary<object, object> store = shapeStore ?? displayShapeStore;
		ImageView.ClearExternShapes();
		OShapeList.Clear();
		bool textUpdated = false;
		DrawShapesByStore(store, ref textUpdated);
		displayShapeStore.Clear();
		store = null;
		if (!textUpdated)
		{
			IList textShapeList = TextShapeList;
			try
			{
				if (textShapeList.Count > 0)
				{
					foreach (SunEyeVision.XmlParser.Object item in textShapeList.OfType<SunEyeVision.XmlParser.Object>())
					{
						if (item != null && item.IsDisplay)
						{
							List<object> shapes = item.GetValue(uint.MaxValue) as List<object>;
							DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView);
							item.ClearValueStore();
							shapes = null;
						}
					}
					textShapeList = null;
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			finally
			{
				textShapeList = null;
			}
		}
		UpdateCheckImages(imageStore);
	}

	public void UpdateCheckImages(ConcurrentDictionary<string, ImageData> imageStore = null)
	{
		ConcurrentDictionary<string, ImageData> concurrentDictionary = imageStore ?? displayImageStore;
		byte transparency = 0;
		int num = (int)ImageView.GetImageViewWidth();
		int num2 = (int)ImageView.GetImageViewHeight();
		if (num == 0)
		{
			num = 920;
		}
		if (num2 == 0)
		{
			num2 = 517;
		}
		foreach (Image checkImage in checkImageList)
		{
			ImageData imageData = null;
			if (LayerOverlayInfo1 == checkImage.Uid)
			{
				if (concurrentDictionary.Keys.Contains(LayerOverlayInfo1))
				{
					imageData = concurrentDictionary[LayerOverlayInfo1];
				}
			}
			else if (LayerOverlayInfo2 == checkImage.Uid)
			{
				if (concurrentDictionary.Keys.Contains(LayerOverlayInfo2))
				{
					imageData = concurrentDictionary[LayerOverlayInfo2];
				}
			}
			else if (LayerOverlayInfo3 == checkImage.Uid && concurrentDictionary.Keys.Contains(LayerOverlayInfo3))
			{
				imageData = concurrentDictionary[LayerOverlayInfo3];
			}
			if (imageData != null)
			{
				TransparencyData transparencyData = imageTransparencyList.FirstOrDefault((TransparencyData p) => p.key == checkImage.Uid);
				if (transparencyData != null)
				{
					transparency = transparencyData.ImageTransparency;
				}
				_byte2Image.Clear();
				checkImage.Source = _byte2Image.BuiltBgraImageSource(imageData, num, num2, transparency);
			}
		}
		concurrentDictionary = null;
	}

	private void DrawShapesByStore(ConcurrentDictionary<object, object> store, ref bool textUpdated)
	{
		List<KeyValuePair<object, object>> list = store.ToList();
		foreach (KeyValuePair<object, object> item in list)
		{
			SunEyeVision.XmlParser.Object obj = item.Key as SunEyeVision.XmlParser.Object;
			if (item.Value is ValueEventArgs e)
			{
				List<object> list2 = e.Value as List<object>;
				if (list2 == null && e.Value is ImageData)
				{
					list2 = new List<object> { e.Value };
				}
				DrawCurModuleUIResult(obj, e.ValueType, list2);
				if (obj.NameA == "Show Text")
				{
					textUpdated = true;
				}
			}
		}
	}

	public void DrawCurModuleUIResult(SunEyeVision.XmlParser.Object displayobj, string shapeType, List<object> shapes)
	{
		try
		{
			if (!OShapeList.Any((object p) => p is IMultiPoint))
			{
				MultiPoint multiPoint = new MultiPoint();
				OShapeList.Add(multiPoint);
				multiPoint.OutlinePoints = new ObservableCollection<IOutlinePoint>();
				multiPoint.MicroPoints = new ObservableCollection<IMicroPoint>();
				multiPoint.Rectangles = new ObservableCollection<IRectangle>();
			}
			if (!(shapeType == "path"))
			{
				if (shapeType == "polygon")
				{
					int num = 0;
					{
						foreach (object shape in shapes)
						{
							SunEyeVision.Data.ShapeDefine.Polygon polygon = shape as SunEyeVision.Data.ShapeDefine.Polygon;
							SunEyeVision.Data.ShapeDefine.Polygon polygon2 = new SunEyeVision.Data.ShapeDefine.Polygon();
							polygon2.Opacity = polygon.Opacity;
							polygon2.Color = polygon.Color;
							polygon2.FillColor = polygon.FillColor;
							polygon2.StrokeThickness = polygon.StrokeThickness;
							polygon2.Tips = polygon.Tips;
							if (polygon.PointNum <= 2 || polygon.PointXArray == null || polygon.PointYArray == null)
							{
								continue;
							}
							for (int num2 = 0; num2 < polygon.PointNum; num2++)
							{
								if (num < polygon.PointXArray.Length && num < polygon.PointYArray.Length)
								{
									double x = double.Parse(polygon.PointXArray.GetValue(num).ToString());
									double y = double.Parse(polygon.PointYArray.GetValue(num).ToString());
									polygon2.PolygonPoints.Add(new System.Windows.Point(x, y));
									num++;
								}
							}
							OShapeList.Add(polygon2);
						}
						return;
					}
				}
				DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView, displayobj.IsLowQuality);
			}
			else
			{
				if (shapes == null || shapes.Count <= 0)
				{
					return;
				}
				ArrowPath arrowPath = Path.GetArrowPath(shapes);
				OShapeList.Add(arrowPath);
				{
					foreach (object shape2 in shapes)
					{
						OShapeList.Add(shape2);
					}
					return;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		IVmDisplayObject vmDisplayObject = e.OldValue as IVmDisplayObject;
		IVmDisplayObject vmDisplayObject2 = e.NewValue as IVmDisplayObject;
		if (vmDisplayObject != null)
		{
			imageControl.RemoveImageSource();
		}
		imageControl.imageSourceInfo = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.imageSourceInfo = (vmDisplayObject2 as IVmFullPath)?.FullPath;
			imageControl.UpdateImageSource();
		}
	}

	private static void OnKeepLastResultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if (e.NewValue != null)
		{
			bool.TryParse(e.NewValue.ToString(), out imageControl._KeepLastResult);
		}
	}

	private static void OnShowToolsBarValueChaned(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if ((bool)e.NewValue)
		{
			imageControl.ImageView.IsDisplayPixelAuto = true;
		}
		else
		{
			imageControl.ImageView.IsDisplayPixelAuto = false;
		}
	}

	private static void OnShapeObjectPathSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			imageControl.RemoveShapeList();
		}
		if (newValue != null)
		{
			imageControl.shapeObjectPath = newValue.ToString();
			imageControl.OnPropertyChanged("ShapeObjectPath");
			imageControl.UpdateShapeList();
		}
		else
		{
			imageControl.shapeObjectPath = null;
		}
	}

	private void ShapesConfigCommandExecute(IList list)
	{
		List<Holder> leafNode = GetLeafNode(list);
		ShapeObjectPath = string.Join(";", (leafNode != null) ? (from p in (from p in leafNode
				where p.OutputEnabled
				select p.HolderTarget).OfType<IVmFullPath>()
			select p.FullPath) : null);
	}

	private List<Holder> GetLeafNode(IList list, List<Holder> holders = null)
	{
		if (holders == null)
		{
			holders = new List<Holder>();
		}
		if (list == null)
		{
			return holders;
		}
		foreach (Holder item in list.OfType<Holder>())
		{
			if (item != null)
			{
				if (item.EnumEntrysA.Count == 0)
				{
					holders.Add(item);
				}
				else
				{
					GetLeafNode(item.EnumEntrysA, holders);
				}
			}
		}
		return holders;
	}

	public ImageControl()
	{
		InitializeComponent();
		ImageViewBox imageView = ImageView;
		imageView.OnSetImageEnd = (ImageViewBox.SetImageEnd)Delegate.Combine(imageView.OnSetImageEnd, new ImageViewBox.SetImageEnd(ImageView_OnSetImageEnd));
		Loaded += (object s, RoutedEventArgs e) =>
		{
			CheckImageLayer();
		};
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveImageSource();
		RemoveShapeList();
		RemoveLayerOverlayImageSource();
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[19]
		{
			"Margin", "ImageSourceInfo", "Size", "Background", "BorderBrush", "GraphicsBinding", "FitSize", "ShowCross", "CrossThickness", "CrossBrush",
			"HorizontalOffset", "VerticalOffset", "ShapeObjectPath", "LayerOverlayInfo1", "LayerOverlayInfo2", "LayerOverlayInfo3", "KeepLastResult", "ShowToolsBar", "ShowStatusBar"
		};
	}

	internal void RemoveShapeList()
	{
		IList list = ShapeList;
		if (list == null)
		{
			return;
		}
		foreach (SunEyeVision.XmlParser.Object item in list.OfType<SunEyeVision.XmlParser.Object>())
		{
			if (item != null)
			{
				item.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
			}
		}
	}

	internal void UpdateShapeList()
	{
		IList list = ShapeList;
		if (list == null)
		{
			return;
		}
		foreach (SunEyeVision.XmlParser.Object item in list.OfType<SunEyeVision.XmlParser.Object>())
		{
			if (item != null)
			{
				item.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item, "ValueChanged", P_ValueChanged);
			}
		}
	}

	public void UpdateImageSource()
	{
		string text = ImageSourceInfo;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split('.');
			if (array == null || array.Length < 3)
			{
				return;
			}
			string sub = array[0];
			if (VmSolution.Instance?[sub] is IVmProcedure vmProcedure)
			{
				OwnerProcessID = (vmProcedure as IVmModule).ID;
				LogHelper.frontedLog.Info((object)$"ImageControl Binding Process [{OwnerProcessID}]");
				WeakEventManager<IVmProcedure, EventArgs>.RemoveHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
				WeakEventManager<IVmProcedure, EventArgs>.AddHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
			}
		}
		if (ImageSource != null)
		{
			(ImageSource as SunEyeVision.XmlParser.Object)?.SetOutputFilter();
			WeakEventManager<IVmDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
			WeakEventManager<IVmDisplayObject, EventArgs>.AddHandler(ImageSource, "ValueChanged", P_ValueChanged);
			LogHelper.frontedLog.Info((object)("Register ImageSource OK. SunEyeVision.XmlParser.Object[" + (ImageSource as SunEyeVision.XmlParser.Object)?.FullName + "]"));
		}
	}

	public void RemoveImageSource()
	{
		string text = ImageSourceInfo;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split('.');
			if (array == null || array.Length < 3)
			{
				return;
			}
			string sub = array[0];
			if (VmSolution.Instance?[sub] is IVmProcedure source)
			{
				WeakEventManager<IVmProcedure, EventArgs>.RemoveHandler(source, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
			}
		}
		if (ImageSource != null)
		{
			(ImageSource as SunEyeVision.XmlParser.Object)?.RemoveOutputFilter();
			WeakEventManager<IVmDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
		}
	}

	private void CheckImageLayer()
	{
		foreach (Image checkImage in checkImageList)
		{
			if (!ImageView.CheckImageLayer(checkImage))
			{
				ImageView.AddImageLayer(checkImage);
			}
		}
	}

	private static void OnLayerOverlayInfo1SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		IVmDisplayObject vmDisplayObject = e.OldValue as IVmDisplayObject;
		IVmDisplayObject vmDisplayObject2 = e.NewValue as IVmDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 0);
			}
		}
		imageControl.layerOverlayInfo1 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo1 = (vmDisplayObject2 as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo1))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo1, 0);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo1);
			}
		}
	}

	private static void OnLayerOverlayInfo2SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		IVmDisplayObject vmDisplayObject = e.OldValue as IVmDisplayObject;
		IVmDisplayObject vmDisplayObject2 = e.NewValue as IVmDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 1);
			}
		}
		imageControl.layerOverlayInfo2 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo2 = (vmDisplayObject2 as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo2))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo2, 1);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo2);
			}
		}
	}

	private static void OnLayerOverlayInfo3SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		IVmDisplayObject vmDisplayObject = e.OldValue as IVmDisplayObject;
		IVmDisplayObject vmDisplayObject2 = e.NewValue as IVmDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 2);
			}
		}
		imageControl.layerOverlayInfo3 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo3 = (vmDisplayObject2 as IVmFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo3))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo3, 2);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo3);
			}
		}
	}

	private bool LayerOverlayInfoCheck(string value, string propertyName)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		if (IsDesignMode)
		{
			if (string.IsNullOrWhiteSpace(ImageSourceInfo) && !string.IsNullOrWhiteSpace(value))
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs(propertyName));
				SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
				return false;
			}
			if (checkImageList.Any((Image a) => a.Uid == value))
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs(propertyName));
				SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
				return false;
			}
			string[] array = ImageSourceInfo?.Split('.');
			string[] array2 = value?.Split('.');
			if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs(propertyName));
				SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
				return false;
			}
		}
		return true;
	}

	public void AddCheckImage(string strCheckImageName, int inputIndex)
	{
		int num = 0;
		byte b = 0;
		int count = checkImageList.Count;
		if (count < 3)
		{
			TransparencyData transparencyData = imageTransparencyList[inputIndex];
			num = transparencyData.ZIndex;
			b = transparencyData.ImageTransparency;
			transparencyData.IsUsed = true;
			transparencyData.key = strCheckImageName;
			Image image = new Image();
			image.Uid = strCheckImageName;
			image.MouseLeftButtonDown += checkImage_PreviewMouseLeftButtonDown;
			image.MouseLeftButtonUp += checkImage_PreviewMouseLeftButtonUp;
			image.MouseEnter += checkImage_MouseEnter;
			image.MouseMove += checkImage_MouseMove;
			image.MouseWheel += checkImage_MouseWheel;
			image.IsHitTestVisible = false;
			image.Focusable = true;
			image.SetValue(RenderOptions.BitmapScalingModeProperty, BitmapScalingMode.NearestNeighbor);
			ImageView.AddImageLayer(image);
			Panel.SetZIndex(image, num);
			checkImageList.Add(image);
		}
	}

	public void RemoveCheckImage(string strCheckImageName, int inputIndex)
	{
		Image image = checkImageList.FirstOrDefault((Image p) => p.Uid == strCheckImageName);
		if (image != null)
		{
			image.MouseLeftButtonDown -= checkImage_PreviewMouseLeftButtonDown;
			image.MouseLeftButtonUp -= checkImage_PreviewMouseLeftButtonUp;
			image.MouseEnter -= checkImage_MouseEnter;
			image.MouseMove -= checkImage_MouseMove;
			image.MouseWheel -= checkImage_MouseWheel;
			checkImageList.Remove(image);
			ImageView.RemoveImageLayer(image);
			TransparencyData transparencyData = imageTransparencyList[inputIndex];
			if (transparencyData != null)
			{
				transparencyData.key = null;
				transparencyData.IsUsed = false;
			}
			image = null;
		}
	}

	public void UpdateCheckImages(string iVmFullPath, ImageData imageData)
	{
		byte transparency = 0;
		int num = (int)ImageView.GetImageViewWidth();
		int num2 = (int)ImageView.GetImageViewHeight();
		if (num == 0 || num2 == 0)
		{
			return;
		}
		Image image = checkImageList.FirstOrDefault((Image f) => f.Uid == iVmFullPath);
		if (image != null && imageData != null)
		{
			TransparencyData transparencyData = imageTransparencyList.FirstOrDefault((TransparencyData p) => p.key == image.Uid);
			if (transparencyData != null)
			{
				transparency = transparencyData.ImageTransparency;
			}
			_byte2Image.Clear();
			image.Source = _byte2Image.BuiltBgraImageSource(imageData, num, num2, transparency);
		}
	}

	public void ClearImageLayer()
	{
		foreach (Image checkImage in checkImageList)
		{
			ImageView.RemoveImageLayer(checkImage);
		}
		checkImageList.Clear();
		foreach (TransparencyData imageTransparency in imageTransparencyList)
		{
			imageTransparency.key = null;
			imageTransparency.IsUsed = false;
		}
	}

	private void UpdateLayerOverlayImageSource()
	{
		UpdateLayerOverlayImageSource(LayerOverlayInfo1);
		UpdateLayerOverlayImageSource(LayerOverlayInfo2);
		UpdateLayerOverlayImageSource(LayerOverlayInfo3);
	}

	private void RemoveLayerOverlayImageSource()
	{
		RemoveLayerOverlayImageSource(LayerOverlayInfo1);
		RemoveLayerOverlayImageSource(LayerOverlayInfo2);
		RemoveLayerOverlayImageSource(LayerOverlayInfo3);
	}

	private void UpdateLayerOverlayImageSource(string Name)
	{
		if (!string.IsNullOrEmpty(Name) && VmSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
		{
			obj.SetOutputFilter();
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj, "ValueChanged", P_ValueChanged);
		}
	}

	private void RemoveLayerOverlayImageSource(string Name)
	{
		if (!string.IsNullOrEmpty(Name) && VmSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
		{
			obj.RemoveOutputFilter();
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
		}
	}

	private void checkImage_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseMove(object sender, MouseEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseEnter(object sender, MouseEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void BtnToolZoomOut_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Enlarge();
	}

	private void BtnToolZoomIn_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Shrink();
	}

	private void BtnToolRegionScale_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Init();
	}

	private void BtnToolFullScreen_Click(object sender, RoutedEventArgs e)
	{
		FullScreen fullScreen = new FullScreen();
		fullScreen.DataContext = imageControlGrid.DataContext;
		imageControlGrid.Children.Remove(ImageView);
		imageControlGrid.Children.Remove(uniformGridTools);
		imageControlGrid.Children.Remove(rectangleVertical);
		imageControlGrid.Children.Remove(rectangleHorizontal);
		fullScreen.SetChild(ImageView);
		fullScreen.SetChild(rectangleVertical);
		fullScreen.SetChild(rectangleHorizontal);
		fullScreen.ShowDialog();
		fullScreen.RemoveChild();
		fullScreen.DataContext = null;
		imageControlGrid.Children.Add(ImageView);
		imageControlGrid.Children.Add(uniformGridTools);
		imageControlGrid.Children.Add(rectangleVertical);
		imageControlGrid.Children.Add(rectangleHorizontal);
	}

	private void BtnToolLock_Click(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton)
		{
			DragAndTransformEanble = toggleButton.IsChecked != true;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
