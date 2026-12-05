using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SunEyeVision.BaseData;
using SunEyeVision.Data;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ItemInterface;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.XmlUi.ParamTab;
using SunEyeVision.Util;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Controls.Wpf.DataForUI;

/// <summary>
/// 1.刷新图像下拉列表
/// </summary>
public class ModuleDisplayDecorator : DecoratorBase, IDecorate, IDisposable
{
	public int curTabIndex = 0;

	private ParamRoot moduleParams = new ParamRoot();

	private AlgorithmTabRoot algorithmItems;

	private RenderDataCenter renderDataCenter = new RenderDataCenter();

	private ObservableCollection<ImageViewItem> _imageViewList = new ObservableCollection<ImageViewItem>();

	private bool isDoubleImageMode;

	public ObservableCollection<ImageViewItem> inputImageViewList = new ObservableCollection<ImageViewItem>();

	private ImageViewItem selectedInputImage;

	private ImageViewItem selectedImage;

	private AlgorithmTabRoot imageAlgorithmTabRoot;

	/// <summary>
	/// 是否显示本地图列表
	/// </summary>
	private bool isShowLocalImageList;

	private object imageDataSource;

	private object imageDataSourceIn;

	private ObservableCollection<object> shapeList = new ObservableCollection<object>();

	private string helperContent;

	private bool ignoreRefreshRecordTimerTick = false;

	private List<LogInfo> tempInfoList = new List<LogInfo>();

	private DispatcherTimer RecordTimer = new DispatcherTimer();

	private object _recordlock = new object();

	private const int MaxRecordCount = 500;

	private List<SunEyeVision.XmlParser.Object> dataRecords = new List<SunEyeVision.XmlParser.Object>();

	private uint maxQueryExecuteCount = 0u;

	private uint curCallBackExecuteCount = 0u;

	private NurseScheduleStatisticsModel[] tempResultList = null;

	private int tempResultListOffset = 0;

	private DelegateCommand<object> curResultScrollCommand = null;

	/// <summary>
	/// 渲染控件当前关联的Object列表，用于撤销重做生成新的Object列表后解除与原Object的关联时调用
	/// </summary>
	private IList<object> curRelatedDisplayList = null;

	private List<DynamicObject> groupOfImageDynamicObject = new List<DynamicObject>();

	public bool isNeedRecordCheckImages = true;

	private ObservableCollection<object> resultData = new ObservableCollection<object>();

	private string errorInfo;

	private string selectedItemPath;

	/// <summary>
	/// 选中命令
	/// </summary>
	private DelegateCommand<object> selectedCommand = null;

	/// <summary>
	/// 复制路径命令
	/// </summary>
	private DelegateCommand<object> copyPathCommand = null;

	/// <summary>
	/// 绑定全局变量命令
	/// </summary>
	private DelegateCommand<object> relatedGlobalVarCommand = null;

	/// <summary>
	/// 解绑全局变量命令
	/// </summary>
	private DelegateCommand<object> unRelatedGlobalVarCommand = null;

	/// <summary>
	/// 选中或去选图像处理
	/// </summary>
	private DelegateCommand<object> selectImageCommand = null;

	/// <summary>
	/// 点击图像标识按钮，更换背景图
	/// </summary>
	private DelegateCommand<object> clickImageCommand = null;

	private int corselectindex = 0;

	private object shapeMatrix;

	public IDecoratorAddition MosuleDecoratorAddition { get; set; }

	public ISevModule SevModule => DecorateSource as ISevModule;

	/// <summary>
	/// 模块参数
	/// </summary>
	public ParamRoot ModuleParams
	{
		get
		{
			return moduleParams;
		}
		set
		{
			if (value != moduleParams)
			{
				moduleParams = value;
				OnPropertyChanged("ModuleParams");
			}
		}
	}

	public bool ModuleHasImage
	{
		get
		{
			IEnumerable<object> enumerable = ModuleParams.GetDisplayList()?.Where((object p) => p is SunEyeVision.XmlParser.Object obj && (obj.TypeA == "image" || obj.TypeA == "pixelinfoimage"));
			if (enumerable == null || enumerable.Count() == 0)
			{
				return false;
			}
			return true;
		}
	}

	/// <summary>
	/// 是否为流程模块
	/// </summary>
	public bool IsProcedure => DecorateSource is ISevProcedure;

	/// <summary>
	/// 模块配置参数
	/// </summary>
	public AlgorithmTabRoot AlgorithmItems
	{
		get
		{
			if (algorithmItems == null)
			{
				algorithmItems = GetAlgorithmTabRoot();
			}
			return algorithmItems;
		}
		set
		{
			if (value != algorithmItems)
			{
				algorithmItems = value;
				OnPropertyChanged("AlgorithmItems");
			}
		}
	}

	/// <summary>
	/// 渲染数据处理中心
	/// </summary>
	public RenderDataCenter RenderDataCenter
	{
		get
		{
			return renderDataCenter;
		}
		set
		{
			if (value != renderDataCenter)
			{
				renderDataCenter = value;
				OnPropertyChanged("RenderDataCenter");
			}
		}
	}

	/// <summary>
	/// 图像视图列表
	/// </summary>
	public ObservableCollection<ImageViewItem> ImageViewList
	{
		get
		{
			return _imageViewList;
		}
		set
		{
			if (_imageViewList != value)
			{
				_imageViewList = value;
				OnPropertyChanged("ImageViewList");
			}
		}
	}

	public bool IsDoubleImageMode
	{
		get
		{
			return isDoubleImageMode;
		}
		set
		{
			if (isDoubleImageMode != value)
			{
				isDoubleImageMode = value;
				OnPropertyChanged("IsDoubleImageMode");
			}
		}
	}

	public ObservableCollection<ImageViewItem> InputImageViewList
	{
		get
		{
			return inputImageViewList;
		}
		set
		{
			if (inputImageViewList != value)
			{
				inputImageViewList = value;
				OnPropertyChanged("InputImageViewList");
			}
		}
	}

	/// <summary>
	/// 当前选中图像
	/// </summary>
	public ImageViewItem SelectedInputImage
	{
		get
		{
			return selectedInputImage;
		}
		set
		{
			if (selectedInputImage == value)
			{
				return;
			}
			if (selectedInputImage != null && selectedInputImage.IsCallBackEnable && selectedInputImage.DisplayObject is SunEyeVision.XmlParser.Object obj)
			{
				obj.RemoveOutputFilter();
				if (obj != selectedImage?.DisplayObject)
				{
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				}
				selectedInputImage.IsCallBackEnable = false;
			}
			selectedInputImage = value;
			if (selectedInputImage != null && !selectedInputImage.IsCallBackEnable && selectedInputImage.DisplayObject is SunEyeVision.XmlParser.Object obj2)
			{
				obj2.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				selectedInputImage.IsCallBackEnable = true;
			}
			renderDataCenter.SelectedInputImage = selectedInputImage;
			OnPropertyChanged("SelectedInputImage");
		}
	}

	/// <summary>
	/// 当前选中图像
	/// </summary>
	public ImageViewItem SelectedImage
	{
		get
		{
			return selectedImage;
		}
		set
		{
			if (selectedImage == value)
			{
				return;
			}
			if (selectedImage != null && selectedImage.IsCallBackEnable && selectedImage.DisplayObject is SunEyeVision.XmlParser.Object obj)
			{
				obj.RemoveOutputFilter();
				if (obj != selectedInputImage?.DisplayObject)
				{
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				}
				selectedImage.IsCallBackEnable = false;
			}
			selectedImage = value;
			if (selectedImage != null && !selectedImage.IsCallBackEnable && selectedImage.DisplayObject is SunEyeVision.XmlParser.Object obj2)
			{
				obj2.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				selectedImage.IsCallBackEnable = true;
			}
			isShowLocalImageList = false;
			if (ImageAlgorithmTabRoot != null)
			{
				try
				{
					string text = ((IUserStringData)imageAlgorithmTabRoot.UserStringData)["ImageSourceType"];
					if (text == "1")
					{
						isShowLocalImageList = true;
					}
					// 原件此处是空 catch，读失败只会让本地图片列表静默消失，排查时看不出原因。
					SunEyeVision.Log.LogHelper.Info($"本地图片列表显示判定:ImageSourceType={text},IsShowLocalImageList={isShowLocalImageList}");
				}
				catch (Exception ex)
				{
					SunEyeVision.Log.LogHelper.Error("读取 ImageSourceType 失败，本地图片列表按隐藏处理:" + ex.Message);
				}
			}
			else
			{
				SunEyeVision.Log.LogHelper.Info("本地图片列表显示判定:ImageAlgorithmTabRoot 为空");
			}
			renderDataCenter.SelectedImage = selectedImage;
			OnPropertyChanged("SelectedImage");
			OnPropertyChanged("IsShowLocalImageList");
			OnPropertyChanged("ImageAlgorithmTabRoot");
			ParentUI.Dispatcher.Invoke(() =>
			{
				ParentUI.ImageAlgorithmTabRoot = imageAlgorithmTabRoot;
			});
		}
	}

	/// <summary>
	/// 当前选中图像所属模块的参数列表
	/// </summary>
	public AlgorithmTabRoot ImageAlgorithmTabRoot
	{
		get
		{
			if (SelectedImage != null)
			{
				ISevModule sevModule = (SelectedImage.DisplayObject as SunEyeVision.XmlParser.Object)?.Owner as ISevModule;
				bool isSourceNode = (sevModule is ISubjectModel subjectModel) ? (subjectModel.DepositModule is IImageSourceNode) : (sevModule is IImageSourceNode);
				if (!isSourceNode)
				{
					sevModule = sevModule?.GetRelatedImageSourceModule();
				}
				bool sameParent = sevModule != null && SevModule != null && sevModule.Parent == SevModule.Parent;
				// 原厂按引用相等判定（VmModule == vmModule）；本方实测同一节点会出现两个实例，
				// 引用比较恒 false 导致本地图片列表永不显示。按模块身份（ID + 类型名）比较，
				// 语义仍是"同一个模块"，实例分裂本身另行告警暴露。
				bool sameModule = sameParent
					&& SevModule.ID == sevModule.ID
					&& string.Equals(SevModule.ModuleTypeName, sevModule.ModuleTypeName, StringComparison.Ordinal);
				bool inScope = sameParent && (sameModule || (SevModule.FrontModules?.Contains(sevModule) ?? false));
				if (sameParent && !sameModule)
				{
					SunEyeVision.Log.LogHelper.Error($"[图像源列表] 模块实例不一致：当前 id={SevModule.ID} 关联 id={sevModule.ID} 类型={sevModule.ModuleTypeName}");
				}
				SunEyeVision.Log.LogHelper.Info($"[图像源列表] display={SelectedImage.DisplayObject?.GetType().Name ?? "null"} owner={((SelectedImage.DisplayObject as SunEyeVision.XmlParser.Object)?.Owner?.GetType().Name ?? "null")} 关联模块={sevModule?.GetType().Name ?? "null"} 源节点={isSourceNode} 同父={sameParent} 同模块={sameModule} 在范围={inScope} 当前模块={SevModule?.GetType().Name ?? "null"} 图像项={ImageViewList?.Count ?? -1}");
				if (inScope)
				{
					if (sevModule != imageAlgorithmTabRoot?.Owner)
					{
						imageAlgorithmTabRoot = (sevModule.Params as ModuleParam)?.GetParamRoot();
						imageAlgorithmTabRoot?.GetItemsValueUnit();
					}
				}
				else
				{
					imageAlgorithmTabRoot = null;
				}
			}
			else
			{
				SunEyeVision.Log.LogHelper.Info($"[图像源列表] 选中图像为空 当前模块={SevModule?.GetType().Name ?? "null"} 图像项={ImageViewList?.Count ?? -1} 装饰源={DecorateSource?.GetType().Name ?? "null"}");
				imageAlgorithmTabRoot = null;
			}
			return imageAlgorithmTabRoot;
		}
	}

	public bool IsShowLocalImageList
	{
		get
		{
			return isShowLocalImageList;
		}
		set
		{
			if (isShowLocalImageList != value)
			{
				isShowLocalImageList = value;
				OnPropertyChanged("IsShowLocalImageList");
			}
		}
	}

	/// <summary>
	/// 是否显示图像名称
	/// </summary>
	public bool IsShowImageName => (imageAlgorithmTabRoot?.FindBaseNodeByName("ShowImageName") as SunEyeVision.XmlParser.ParamTab.Boolean)?.CurValueA ?? false;

	public string ImageFilePath
	{
		get
		{
			string result = "";
			if (imageAlgorithmTabRoot?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList)
			{
				result = buttonSelecter_ImageList.CurValueA;
			}
			return result;
		}
	}

	/// <summary>
	/// 是否可以绘制ROI
	/// </summary>
	public bool IsCanDrawROI
	{
		get
		{
			ImageViewItem imageViewItem = (IsDoubleImageMode ? SelectedInputImage : SelectedImage);
			if (imageViewItem == null)
			{
				LogRoiDiag("selected-null");
				return false;
			}
			if ((SevModule.Params as IData).Data is AlgorithmTabRoot algorithmTabRoot)
			{
				bool flag = CheckStatus(algorithmTabRoot);
				if (!flag)
				{
					LogRoiDiag("check-status-false");
					return flag;
				}
				if (algorithmTabRoot.GetItem((NameValueItem p) => p is AddList_EdgeInspGroup)?.FirstOrDefault() is AddList_EdgeInspGroup { CurItem: not null } addList_EdgeInspGroup)
				{
					flag = CheckStatus(addList_EdgeInspGroup.CurItem.info.AlgorithmRoot);
					if (!flag)
					{
						LogRoiDiag("check-status-group-false");
						return flag;
					}
				}
			}
			SevIO sevIO = imageViewItem.DisplayValue as SevIO;
			bool returnVal = false;
			IDecoratorAddition mosuleDecoratorAddition = MosuleDecoratorAddition;
			if (mosuleDecoratorAddition != null && mosuleDecoratorAddition.IsCanDrawROIOut(sevIO, sevIO.Root, ImageInputs, out returnVal))
			{
				LogRoiDiag("addition=" + returnVal);
				return returnVal;
			}
			bool contained = ImageInputs.Contains(sevIO.FullName);
			LogRoiDiag("contains=" + contained);
			return contained;
		}
	}

	// 【ROI诊断·临时】定位 B-001，取证后删除（不改判定逻辑）
	private void LogRoiDiag(string reason)
	{
		try
		{
			ImageViewItem selected = SelectedImage;
			ImageViewItem selectedIn = SelectedInputImage;
			string selectedName = (selected?.DisplayValue as SevIO)?.FullName ?? (selected?.DisplayValue == null ? "null" : selected.DisplayValue.GetType().Name);
			string selectedInName = (selectedIn?.DisplayValue as SevIO)?.FullName ?? (selectedIn?.DisplayValue == null ? "null" : selectedIn.DisplayValue.GetType().Name);
			LogHelper.Info($"【ROI诊断】reason={reason}; double={IsDoubleImageMode}; selected={selectedName}; selectedIn={selectedInName}; inputs=[{string.Join("|", ImageInputs)}]");
		}
		catch (Exception ex)
		{
			LogHelper.Error("【ROI诊断】记录失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 模块输入图片的订阅集合
	/// </summary>
	private List<string> ImageInputs
	{
		get
		{
			List<SevIO> list = (SevModule.GetSevIOByType("Inputs", "IMAGE", "PIXELIMAGE", "STEREOIMAGE", "POINTCLOUD") as List<SevIO>)?.Select((SevIO p) => p.RelateIO)?.Where((SevIO p) => p != null)?.ToList();
			if (list != null && list.Count > 0)
			{
				for (int num = 0; num < list.Count; num++)
				{
					if (list[num].Parent is SevIO { TypeName: "PIXELIMAGE" } sevIO)
					{
						list[num] = sevIO;
					}
				}
				foreach (ImageViewItem imageView in ImageViewList)
				{
					object displayValue = imageView.DisplayValue;
					IEnumerable<object> source = InputImageViewList.Select((ImageViewItem p) => p.DisplayValue);
					if (list.Contains(displayValue) && !source.Contains(displayValue))
					{
						InputImageViewList.Add(imageView.Clone());
					}
				}
			}
			return InputImageViewList.Select((ImageViewItem p) => (p.DisplayValue as SevIO)?.FullName).ToList();
		}
	}

	public IList<ObservableRangeCollection<IROI>> ROIList => AlgorithmItems?.ROISelecters.Select((IROISelecter p) => p.ROIList).ToList();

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

	public object ImageDataSourceIn
	{
		get
		{
			return imageDataSourceIn;
		}
		set
		{
			if (imageDataSourceIn != value)
			{
				imageDataSourceIn = value;
				OnPropertyChanged("ImageDataSourceIn");
			}
		}
	}

	public ObservableCollection<object> ShapeList => shapeList;

	/// <summary>
	/// 暂用属性
	/// </summary>
	public ModuleResultView ParentUI { get; internal set; }

	/// <summary>
	/// 帮助内容
	/// </summary>
	public string HelperContent
	{
		get
		{
			if (!(SevModule is ISevProcedure) && helperContent == null)
			{
				string text = SevModule.ModuleTypeName + "_HELP";
				text = text.Replace("\"\\r\\n\"", "");
				text = text.TrimStart('\n');
				text = text.TrimEnd();
				helperContent = text;
			}
			return helperContent;
		}
	}

	/// <summary>
	/// 历史结果
	/// </summary>
	public ObservableRangeCollection<LogInfo> ModuleDisplayInfoList { get; set; } = new ObservableRangeCollection<LogInfo>();

	internal bool IsInLoop
	{
		get
		{
			if (SevModule != null)
			{
				return (SevModule.Parent as IMVSGroup)?.IsEnableLoop ?? false;
			}
			return false;
		}
	}

	/// <summary>
	/// 当前结果
	/// </summary>
	public ObservableRangeCollection<NurseScheduleStatisticsModel> ModuleCurrentResultList { get; set; } = new ObservableRangeCollection<NurseScheduleStatisticsModel>();

	/// <summary>
	/// 当前结果纵向滚动事件触发的命令
	/// </summary>
	public ICommand CurResultScrollCommand
	{
		get
		{
			if (curResultScrollCommand == null)
			{
				curResultScrollCommand = new DelegateCommand<object>((Action<object>)CurResultScrollCommandExcute);
			}
			return (ICommand)curResultScrollCommand;
		}
	}

	/// <summary>
	/// 模块结果树
	/// </summary>
	public ObservableCollection<object> ResultData
	{
		get
		{
			return resultData;
		}
		set
		{
			if (resultData != value)
			{
				resultData = value;
				OnPropertyChanged("ResultData");
			}
		}
	}

	/// <summary>
	/// 错误信息
	/// </summary>
	public string ErrorInfo
	{
		get
		{
			return errorInfo;
		}
		set
		{
			if (errorInfo != value)
			{
				errorInfo = value;
				OnPropertyChanged("ErrorInfo");
			}
		}
	}

	/// <summary>
	/// 选中项路径
	/// </summary>
	public string SelectedItemPath
	{
		get
		{
			return selectedItemPath;
		}
		set
		{
			if (selectedItemPath != value)
			{
				selectedItemPath = value;
				OnPropertyChanged("SelectedItemPath");
			}
		}
	}

	public ICommand SelectedCommand => (ICommand)(selectedCommand ?? (selectedCommand = new DelegateCommand<object>((Action<object>)SelectedCommandExecute)));

	public ICommand CopyPathCommand => (ICommand)(copyPathCommand ?? (copyPathCommand = new DelegateCommand<object>((Action<object>)CopyPathCommandExecute)));

	public ICommand RelatedGlobalVarCommand => (ICommand)(relatedGlobalVarCommand ?? (relatedGlobalVarCommand = new DelegateCommand<object>((Action<object>)RelatedGlobalVarCommandExecute)));

	public ICommand UnRelatedGlobalVarCommand => (ICommand)(unRelatedGlobalVarCommand ?? (unRelatedGlobalVarCommand = new DelegateCommand<object>((Action<object>)UnRelatedGlobalVarCommandExecute)));

	public ICommand SelectImageCommand => (ICommand)(selectImageCommand ?? (selectImageCommand = new DelegateCommand<object>((Action<object>)SelectImageCommandExecute)));

	public ICommand ClickImageCommand => (ICommand)(clickImageCommand ?? (clickImageCommand = new DelegateCommand<object>((Action<object>)ClickImageCommandExecute)));

	/// <summary>
	/// 坐标系显示 | 0-像素坐标；1-校正坐标；2-同时显示
	/// </summary>
	public int CorSelectIndex
	{
		get
		{
			return corselectindex;
		}
		set
		{
			if (corselectindex != value)
			{
				corselectindex = value;
				OnPropertyChanged("CorSelectIndex");
			}
		}
	}

	/// <summary>
	/// 是否显示坐标系按钮(特定测量模块选中时显示)
	/// </summary>
	public bool IsShowCoordinate { get; set; }

	/// <summary>
	/// 图形转换坐标系
	/// </summary>
	public object ShapeMatrix
	{
		get
		{
			return shapeMatrix;
		}
		set
		{
			if (shapeMatrix != value)
			{
				shapeMatrix = value;
				OnPropertyChanged("ShapeMatrix");
			}
		}
	}

	public ModuleDisplayDecorator()
	{
		MosuleDecoratorAddition = Ioc.HotGet<IAdditionService>()?.GetDisplaDecoratorAddition(this);
	}

	private bool CheckStatus(AlgorithmTabRoot root)
	{
		if (root.GetItem((NameValueItem p) => p.Name == "ROIAreaType")?.FirstOrDefault() is RadioSelecter radioSelecter && radioSelecter.CurValueA != radioSelecter.DefaultValueA)
		{
			return false;
		}
		return true;
	}

	private AlgorithmTabRoot GetAlgorithmTabRoot()
	{
		AlgorithmTabRoot algorithmTabRoot = null;
		if (SevModule.Params is ModuleParam param)
		{
			algorithmTabRoot = param.GetParamRoot();
		}
		else
		{
			algorithmTabRoot = new AlgorithmTabRoot(SevModule.Params);
			algorithmTabRoot.Owner = SevModule;
		}
		return algorithmTabRoot;
	}

	/// <summary>
	/// 添加历史记录并返回本次执行是否失败
	/// </summary>
	/// <param name="result"></param>
	/// <returns>本次执行是否失败</returns>
	internal int AddRecord(object result, bool isChangeErrorInfo = true, bool isCallBack = false)
	{
		int num = 0;
		string text = null;
		if (result is ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result2)
		{
			if (isCallBack)
			{
				curCallBackExecuteCount = result2.nExecuteCount;
				if (result2.bIsSelfExecute != 1 && curCallBackExecuteCount <= maxQueryExecuteCount)
				{
					return 0;
				}
			}
			else
			{
				if (maxQueryExecuteCount < result2.nExecuteCount)
				{
					maxQueryExecuteCount = result2.nExecuteCount;
				}
				if (maxQueryExecuteCount <= curCallBackExecuteCount)
				{
					return 0;
				}
			}
			IList<object> displayList = ModuleParams.GetDisplayList();
			foreach (SunEyeVision.XmlParser.Object dataRecord in dataRecords)
			{
				object recordContent = dataRecord.GetRecordContent(result2);
				if (recordContent is Array)
				{
					for (int i = 0; i < (recordContent as Array).Length; i++)
					{
						LogInfo logInfo = new LogInfo();
						logInfo.RowIndex = result2.nExecuteCount;
						logInfo.AddTime = result2.dtEndTime.ToString("yyyy-MM-dd HH:mm:ss:fff");
						logInfo.Content = (recordContent as Array).GetValue(i).ToString();
						LogInfo logInfo2 = logInfo;
						if (!string.IsNullOrEmpty(logInfo2.Content))
						{
							lock (_recordlock)
							{
								tempInfoList.Add(logInfo2);
								num++;
							}
						}
						if (num >= 500)
						{
							break;
						}
					}
					continue;
				}
				LogInfo item = new LogInfo
				{
					RowIndex = result2.nExecuteCount,
					AddTime = result2.dtEndTime.ToString("yyyy-MM-dd HH:mm:ss:fff"),
					Content = recordContent?.ToString()
				};
				lock (_recordlock)
				{
					tempInfoList.Add(item);
					num++;
				}
				text = recordContent?.ToString();
				break;
			}
		}
		if (isChangeErrorInfo)
		{
			ErrorInfo = text;
		}
		return num;
	}

	private void RefreshRecordTimerTick(object sender, EventArgs e)
	{
		if (ignoreRefreshRecordTimerTick)
		{
			return;
		}
		if (tempInfoList.Count > 0)
		{
			List<LogInfo> items = null;
			lock (_recordlock)
			{
				items = tempInfoList;
				tempInfoList = new List<LogInfo>();
			}
			ModuleDisplayInfoList.InsertRange(0, items);
		}
		int count = ModuleDisplayInfoList.Count;
		if (count > 500)
		{
			ModuleDisplayInfoList.RemoveRange(500, count - 500);
		}
	}

	/// <summary>
	/// 更新历史结果
	/// </summary>
	internal void RefreshRecordResult()
	{
		IntPtr pstModuleResBuff = IntPtr.Zero;
		try
		{
			ModuleDisplayInfoList.Clear();
			ignoreRefreshRecordTimerTick = true;
			if (SevModule == null)
			{
				return;
			}
			int index = 0;
			int totalNum = 0;
			ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST? resultList = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleHistoryResult(SevModule.ID, 0, 1u, ref pstModuleResBuff);
			if (!resultList.HasValue)
			{
				// 原厂语义：查询无结果（0xE0000315）直接返回，历史表数据只来自结果缓存。
				return;
			}
			int num = AnalyzeResultList(resultList, isChangeErrorInfo: true, ref index, ref totalNum);
			int num2 = num;
			if (IntPtr.Zero != pstModuleResBuff)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.ReleaseModuleHistoryResult(ref pstModuleResBuff);
			}
			while (num2 < 500 && totalNum > index)
			{
				uint num3 = Math.Max(1u, (uint)Math.Ceiling((double)(500 - num2) / (double)num));
				if (index + num3 > totalNum)
				{
					num3 = (uint)(totalNum - index);
				}
				resultList = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleHistoryResult(SevModule.ID, index, num3, ref pstModuleResBuff);
				if (!resultList.HasValue)
				{
					break;
				}
				num2 += AnalyzeResultList(resultList, isChangeErrorInfo: false, ref index, ref totalNum);
				if (IntPtr.Zero != pstModuleResBuff)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.ReleaseModuleHistoryResult(ref pstModuleResBuff);
				}
			}
		}
		catch (SevCoreException ex)
		{
			LogHelper.Error($"ErrorCode:{ex.errorCode}, ErrorMessage:{ex.errorMessage}");
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message + ", " + ex2.StackTrace);
		}
		finally
		{
			if (IntPtr.Zero != pstModuleResBuff)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.ReleaseModuleHistoryResult(ref pstModuleResBuff);
			}
			ignoreRefreshRecordTimerTick = false;
		}
	}

	private int AnalyzeResultList(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST? resultList, bool isChangeErrorInfo, ref int index, ref int totalNum)	{
		int num = 0;
		if (resultList.HasValue)
		{
			List<LogInfo> list = null;
			lock (_recordlock)
			{
				list = tempInfoList;
				tempInfoList = new List<LogInfo>();
			}
			index += resultList.Value.nNum;
			totalNum = resultList.Value.nTotalNum;
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX[] array = resultList.Value.pastModuResultList();
			for (int num2 = resultList.Value.nNum - 1; num2 >= 0; num2--)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(array[num2], isFilter: true);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.dtEndTime.Year == DateTime.Now.Year)
				{
					num += AddRecord(iMVS_MODULE_RESULT_INFO_LIST_EX_Data, isChangeErrorInfo);
				}
			}
			if (list != null)
			{
				lock (_recordlock)
				{
					tempInfoList.AddRange(list);
				}
			}
		}
		return num;
	}

	/// <summary>
	/// 添加当前结果
	/// </summary>
	internal void RefreshCurrentResultList(List<object> curDatas, string[] columeArr, int[] curMaxLens)
	{
		tempResultList = null;
		if (curDatas == null)
		{
			ModuleCurrentResultList.Clear();
			return;
		}
		int count = ModuleCurrentResultList.Count;
		int count2 = curDatas.Count;
		if (count > count2)
		{
			ModuleCurrentResultList.RemoveRange(count2, count - count2);
		}
		int num = 0;
		if (count < count2)
		{
			num = count2 - count;
			tempResultList = new NurseScheduleStatisticsModel[num];
		}
		for (int i = 0; i < count2; i++)
		{
			NurseScheduleStatisticsModel nurseScheduleStatisticsModel = ((i < ModuleCurrentResultList.Count) ? ModuleCurrentResultList[i] : new NurseScheduleStatisticsModel());
			if (nurseScheduleStatisticsModel == null)
			{
				nurseScheduleStatisticsModel = new NurseScheduleStatisticsModel();
			}
			nurseScheduleStatisticsModel.SetPropertyValue("序号", i);
			object[] colume = (curDatas[i] as DataList).Colume;
			for (int j = 0; j < columeArr.Length; j++)
			{
				string text = colume[j]?.ToString();
				int num2 = text?.Length ?? 0;
				if (num2 > curMaxLens[j])
				{
					curMaxLens[j] = num2;
				}
				nurseScheduleStatisticsModel.SetPropertyValue(columeArr[j], text);
			}
			if (i >= count && tempResultList != null)
			{
				tempResultList[num - 1 - (i - count)] = nurseScheduleStatisticsModel;
			}
		}
		if (num > 0)
		{
			UpdatePartialCurrentResultList();
		}
	}

	private void UpdatePartialCurrentResultList()
	{
		if (tempResultList != null)
		{
			int count = ModuleCurrentResultList.Count;
			if (tempResultList.Length <= 500)
			{
				ModuleCurrentResultList.InsertRange(count, tempResultList);
				tempResultList = null;
				tempResultListOffset = 0;
			}
			else
			{
				int count2 = tempResultList.Length - 500;
				ModuleCurrentResultList.InsertRange(count, tempResultList.Skip(count2));
				tempResultList = tempResultList.Take(count2).ToArray();
				tempResultListOffset += 500;
			}
		}
	}

	private void CurResultScrollCommandExcute(object param)
	{
		if (tempResultList != null && param is double num && num > (double)(tempResultListOffset - 100))
		{
			UpdatePartialCurrentResultList();
		}
	}

	internal void ClearCurrentResultList()
	{
		ModuleCurrentResultList.Clear();
		tempResultList = null;
		tempResultListOffset = 0;
	}

	public void Dispose()
	{
		DeInit();
		ModuleDisplayInfoList.Clear();
		AlgorithmItems = null;
		ModuleParams = null;
		DecorateSource = null;
		LogHelper.Info("模块装饰器数据清空结束");
	}

	internal void DeInit()
	{
		LogHelper.Info("模块" + SevModule?.Name + "装饰器数据清空开始");
		WeakEventManager<ISevModule, EventArgs>.RemoveHandler(SevModule, "AsyncModuleResultCallBackArrived", ParentUI.OnModuleCallBackArrived);
		if (ModuleParams != null)
		{
			WeakEventManager<ParamRoot, EventArgs>.RemoveHandler(ModuleParams, "ParamRootReloadEnd", OnParamRootReloadEnd);
		}
		ISevModule sevModule = SevModule;
		while (!(sevModule is ISevProcedure))
		{
			sevModule = sevModule.Parent as ISevModule;
			if (sevModule == null)
			{
				break;
			}
		}
		if (sevModule is ISevProcedure)
		{
			WeakEventManager<ISevProcedure, EventArgs>.RemoveHandler(sevModule as ISevProcedure, "AsyncWorkStatusCallBack", ParentUI.OnPreduceResultCallBackArrived);
		}
		WeakEventManager<ObservableCollection<SevModule>, NotifyCollectionChangedEventArgs>.RemoveHandler(SevModule.PreModules as ObservableCollection<SevModule>, "CollectionChanged", OnPreModulesChanged);
		UnRefreshShapeList();
		groupOfImageDynamicObject.ForEach((DynamicObject p) =>
		{
			WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
		});
		if (ModuleParams != null)
		{
			IList<object> displayList = ModuleParams.GetDisplayList();
			if (displayList != null)
			{
				foreach (SunEyeVision.XmlParser.Object item in displayList)
				{
					if (item.Type != "image" && item.Type != "pixelinfoimage")
					{
						item.RemoveOutputFilter();
						WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", ParentUI.P_ValueChanged);
					}
				}
				WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.RemoveHandler(displayList as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
			}
		}
		curRelatedDisplayList = null;
		if (SevModule?.Inputs != null)
		{
			foreach (object input in SevModule.Inputs)
			{
				if (input is ISevIO { TypeName: "IMAGE" } sevIO)
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(sevIO, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
				}
			}
			if (SevModule is ISevModuleSet)
			{
				WeakEventManager<SevIOCollection, NotifyCollectionChangedEventArgs>.RemoveHandler(SevModule.Inputs as SevIOCollection, "CollectionChanged", DynamicInputs_CollectionChanged);
			}
		}
		ParentUI.Dispatcher.Invoke(() =>
		{
			ParentUI.ClearModuleView();
		});
		dataRecords.Clear();
		ShapeList.Clear();
		MosuleDecoratorAddition?.DeInit();
		ResultData.Clear();
		DeInitImageList();
		ErrorInfo = null;
		SelectedItemPath = null;
		RecordTimer.Tick -= RefreshRecordTimerTick;
		RecordTimer.Stop();
		RecordTimer = null;
		renderDataCenter.DeInit();
		IsShowCoordinate = false;
	}

	internal void Init()
	{
		if (!(DecorateSource is ISevModule sevModule))
		{
			return;
		}
		LogHelper.Info("模块" + sevModule.Name + "装饰器数据初始化开始");
		renderDataCenter.Init();
		ModuleParams = SevSolution.Instance[(sevModule as ISevFullPath).FullPath + ".[Display]"] as ParamRoot;
		WeakEventManager<ObservableCollection<SevModule>, NotifyCollectionChangedEventArgs>.RemoveHandler(sevModule.PreModules as ObservableCollection<SevModule>, "CollectionChanged", OnPreModulesChanged);
		WeakEventManager<ObservableCollection<SevModule>, NotifyCollectionChangedEventArgs>.AddHandler(sevModule.PreModules as ObservableCollection<SevModule>, "CollectionChanged", OnPreModulesChanged);
		if ((sevModule is ISevModuleSet || sevModule.IsDynamicModu) && ModuleParams != null)
		{
			WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.RemoveHandler(ModuleParams.GetDisplayList() as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
			WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.AddHandler(ModuleParams.GetDisplayList() as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
		}
		if (ModuleParams != null)
		{
			IList<object> displayList = ModuleParams.GetDisplayList();
			if (displayList != null)
			{
				foreach (SunEyeVision.XmlParser.Object item in displayList)
				{
					if (item.Type != "image" && item.Type != "pixelinfoimage" && item.Type != "PointCloud3DImage")
					{
						item.SetOutputFilter();
						WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item, "ValueChanged", ParentUI.P_ValueChanged);
					}
					if (item.Type == "datarecord")
					{
						dataRecords.Add(item);
					}
					if (item.Type == "shepematrix")
					{
						IsShowCoordinate = true;
						OnPropertyChanged("IsShowCoordinate");
					}
				}
			}
			curRelatedDisplayList = displayList;
		}
		ParentUI.Dispatcher.Invoke(() =>
		{
			ParentUI.SetCommonModuleView();
			IsDoubleImageMode = ParentUI.IsShowDoubleImage;
			RefreshImageList();
		});
		if (ModuleParams != null)
		{
			RefreshShapeList();
		}
		if (SevModule?.Inputs != null)
		{
			foreach (object input in SevModule.Inputs)
			{
				if (input is ISevIO sevIO && (sevIO.TypeName == "IMAGE" || sevIO.TypeName == "STEREOIMAGE" || sevIO.TypeName == "POINTCLOUD") && sevIO.Name != "InputMask")
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(sevIO, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(sevIO, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
				}
			}
			if (SevModule is ISevModuleSet)
			{
				WeakEventManager<SevIOCollection, NotifyCollectionChangedEventArgs>.RemoveHandler(SevModule.Inputs as SevIOCollection, "CollectionChanged", DynamicInputs_CollectionChanged);
				WeakEventManager<SevIOCollection, NotifyCollectionChangedEventArgs>.AddHandler(SevModule.Inputs as SevIOCollection, "CollectionChanged", DynamicInputs_CollectionChanged);
			}
		}
		if (SevModule?.Outputs != null)
		{
			RefreshGlobalBindingRelation(SevModule);
		}
		ResultData.Add(sevModule);
		if (SevModule != null)
		{
			WeakEventManager<ISevModule, EventArgs>.RemoveHandler(SevModule, "AsyncModuleResultCallBackArrived", ParentUI.OnModuleCallBackArrived);
			WeakEventManager<ISevModule, EventArgs>.AddHandler(SevModule, "AsyncModuleResultCallBackArrived", ParentUI.OnModuleCallBackArrived);
		}
		if (ModuleParams != null)
		{
			WeakEventManager<ParamRoot, EventArgs>.RemoveHandler(ModuleParams, "ParamRootReloadEnd", OnParamRootReloadEnd);
			WeakEventManager<ParamRoot, EventArgs>.AddHandler(ModuleParams, "ParamRootReloadEnd", OnParamRootReloadEnd);
		}
		RecordTimer.Tick += RefreshRecordTimerTick;
		RecordTimer.Interval = TimeSpan.FromMilliseconds(300.0);
		RecordTimer.Start();
		LogHelper.Info("模块装饰器数据初始化结束");
	}

	/// <summary>
	/// 撤销重做后，需要重新关联Object
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	private void OnParamRootReloadEnd(object sender, EventArgs e)
	{
		UnRefreshShapeList(curRelatedDisplayList);
		groupOfImageDynamicObject.ForEach((DynamicObject p) =>
		{
			WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
		});
		if (curRelatedDisplayList != null)
		{
			IList<object> list = curRelatedDisplayList;
			if (list != null)
			{
				foreach (SunEyeVision.XmlParser.Object item in list)
				{
					if (item.Type != "image" && item.Type != "pixelinfoimage")
					{
						item.RemoveOutputFilter();
						WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", ParentUI.P_ValueChanged);
					}
				}
				WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.RemoveHandler(list as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
			}
		}
		if (ModuleParams != null)
		{
			IList<object> displayList = ModuleParams.GetDisplayList();
			if (displayList != null)
			{
				foreach (SunEyeVision.XmlParser.Object item2 in displayList)
				{
					if (item2.Type != "image" && item2.Type != "pixelinfoimage")
					{
						item2.SetOutputFilter();
						WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item2, "ValueChanged", ParentUI.P_ValueChanged);
					}
				}
				WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.RemoveHandler(displayList as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
				WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.AddHandler(displayList as INotifyCollectionChanged, "CollectionChanged", OnPreModulesChanged);
			}
		}
		ParentUI.Dispatcher.Invoke(() =>
		{
			RefreshImageList();
		});
		RefreshShapeList();
	}

	/// <summary>
	/// 初始化图形列表
	/// </summary>
	private void RefreshShapeList()
	{
		IList<object> displayList = ModuleParams.GetDisplayList();
		WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.AddHandler(displayList as INotifyCollectionChanged, "CollectionChanged", shapes_CollectionChanged);
		IEnumerable<DynamicObject> source = from p in displayList.OfType<DynamicObject>()
			where p.TypeA != "image"
			select p;
		source.ToList().ForEach((DynamicObject p) =>
		{
			WeakEventManager<DynamicObject, EventArgs>.AddHandler(p, "MappingChanged", Shape_MappingChanged);
		});
	}

	private void shapes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (DynamicObject item in e.NewItems.OfType<DynamicObject>())
			{
				WeakEventManager<DynamicObject, EventArgs>.AddHandler(item, "MappingChanged", Shape_MappingChanged);
				if (item.Type != "image" && item.Type != "pixelinfoimage")
				{
					item.SetOutputFilter();
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item, "ValueChanged", ParentUI.P_ValueChanged);
				}
			}
			return;
		}
		if (e.Action != NotifyCollectionChangedAction.Remove)
		{
			return;
		}
		foreach (DynamicObject item2 in e.OldItems.OfType<DynamicObject>())
		{
			WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(item2, "MappingChanged", Shape_MappingChanged);
			if (item2.Type != "image" && item2.Type != "pixelinfoimage")
			{
				item2.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item2, "ValueChanged", ParentUI.P_ValueChanged);
			}
		}
	}

	private void Shape_MappingChanged(object sender, EventArgs e)
	{
		DynamicObject source = sender as DynamicObject;
		WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(source, "ValueChanged", ParentUI.P_ValueChanged);
		WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(source, "ValueChanged", ParentUI.P_ValueChanged);
	}

	/// <summary>
	/// 释放图形列表
	/// </summary>
	private void UnRefreshShapeList(IList<object> list = null)
	{
		IList<object> list2 = list ?? ModuleParams?.GetDisplayList();
		if (list2 != null)
		{
			WeakEventManager<INotifyCollectionChanged, NotifyCollectionChangedEventArgs>.RemoveHandler(list2 as INotifyCollectionChanged, "CollectionChanged", shapes_CollectionChanged);
			IEnumerable<DynamicObject> source = from p in list2.OfType<DynamicObject>()
				where p.TypeA != "image"
				select p;
			source.ToList().ForEach((DynamicObject p) =>
			{
				WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", Shape_MappingChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(p, "ValueChanged", ParentUI.P_ValueChanged);
			});
		}
	}

	/// <summary>
	/// 刷新图像下拉列表
	/// </summary>
	internal void RefreshImageList()
	{
		DeInitImageList();
		ParentUI.ClearImageLayer();
		IEnumerable<ISevModule> enumerable;
		if (!(SevModule is ISevProcedure))
		{
			enumerable = from p in SevModule.FrontModules.OfType<ISevModule>()
				where p.IsLoadFailed != true
				select p;
		}
		else
		{
			IEnumerable<ISevModule> enumerable2 = new List<ISevModule>();
			enumerable = enumerable2;
		}
		IEnumerable<ISevModule> first = enumerable;
		first = first.Concat(new ISevModule[1] { SevModule }).ToList();
		(first as List<ISevModule>).Sort((ISevModule p1, ISevModule p2) => string.Compare(p1.Name, p2.Name));
		IEnumerable<ParamRoot> source = first.Select((ISevModule p) => SevSolution.Instance[(p as ISevFullPath).FullPath + ".[Display]"]).OfType<ParamRoot>();
		IEnumerable<SunEyeVision.XmlParser.Object> source2 = from p in source.Select((ParamRoot p) => p.GetDisplayList()).SelectMany((IList<object> p) => p).OfType<SunEyeVision.XmlParser.Object>()
			where p.TypeA == "image" || p.Type == "pixelinfoimage" || p.Type == "PointCloud3DImage"
			select p;
		groupOfImageDynamicObject.ForEach((DynamicObject p) =>
		{
			WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
		});
		groupOfImageDynamicObject.Clear();
		if ((SevModule is ISevModuleSet) | SevModule.IsDynamicModu)
		{
			groupOfImageDynamicObject = source2.OfType<DynamicObject>().ToList();
			groupOfImageDynamicObject.ForEach((DynamicObject p) =>
			{
				WeakEventManager<DynamicObject, EventArgs>.AddHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
			});
		}
		List<SunEyeVision.XmlParser.Object> source3 = source2.Where((SunEyeVision.XmlParser.Object p) => (SevModule.Parent != p.Owner && (p.Owner as ISevModule).GetSevIOByType("Outputs", "IMAGE", "PIXELIMAGE", "POINTCLOUD").Contains(p.GetDirectMappingIO())) || (SevModule.Parent == p.Owner && (p.Owner as ISevModule).GetSevIOByType("Inputs", "IMAGE", "PIXELIMAGE", "POINTCLOUD").Contains(p.GetDirectMappingIO())) || (SevModule == p.Owner && SevModule is ISevModuleSet && SevModule.GetSevIOByType("Inputs", "IMAGE", "PIXELIMAGE", "POINTCLOUD").Contains(p.GetDirectMappingIO()))).ToList();
		source3 = source3.Where((SunEyeVision.XmlParser.Object p) => p.Name != "OutputMask").Concat(source3.Where((SunEyeVision.XmlParser.Object p) => p.Name == "OutputMask")).ToList();
		source3.ForEach((SunEyeVision.XmlParser.Object p) =>
		{
			ImageViewItem item = new ImageViewItem
			{
				DisplayName = (p.Owner as ISevModule).Name + "." + AppLocalizationService.GetLang(p.Name),
				DisplayValue = p.GetDirectMappingIO(),
				DisplayObject = p,
				IsEnable = true
			};
			ImageViewList.Add(item);
		});
		if (ImageViewList.Count > 0)
		{
			try
			{
				isNeedRecordCheckImages = false;
				RecoveryCheckedImages();
			}
			catch
			{
			}
			finally
			{
				isNeedRecordCheckImages = true;
			}
		}
		RefreshInputImageList(null);
	}

	private void ModuleDisplayDecorator_MappingChanged(object sender, EventArgs e)
	{
		ParentUI.Dispatcher.Invoke(() =>
		{
			RefreshImageList();
		});
	}

	private void DeInitImageList()
	{
		foreach (ImageViewItem imageView in ImageViewList)
		{
			if (imageView.IsCallBackEnable && imageView.DisplayObject is SunEyeVision.XmlParser.Object obj)
			{
				obj.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				imageView.IsCallBackEnable = false;
			}
		}
		ImageViewList.Clear();
		DeInitInputImageList();
	}

	internal void RefreshInputImageList(object selectedIO)
	{
		DeInitInputImageList();
		List<SevIO> list = (SevModule.GetSevIOByType("Inputs", "IMAGE", "PIXELIMAGE") as List<SevIO>)?.Select((SevIO p) => p.RelateIO)?.Where((SevIO p) => p != null)?.ToList();
		if (list != null && list.Count > 0)
		{
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].Parent is SevIO { TypeName: "PIXELIMAGE" } sevIO)
				{
					list[num] = sevIO;
				}
			}
			foreach (ImageViewItem imageView in ImageViewList)
			{
				if (list.Contains(imageView.DisplayValue))
				{
					InputImageViewList.Add(imageView.Clone());
				}
			}
		}
		if (IsDoubleImageMode)
		{
			if (selectedIO != null && list != null && list.Contains(selectedIO))
			{
				SelectedInputImage = InputImageViewList.FirstOrDefault((ImageViewItem p) => p.DisplayValue == selectedIO);
			}
			else if (InputImageViewList.Count > 0)
			{
				SelectedInputImage = InputImageViewList[0];
			}
		}
		else
		{
			SelectedInputImage = null;
		}
	}

	private void DeInitInputImageList()
	{
		foreach (ImageViewItem inputImageView in InputImageViewList)
		{
			if (inputImageView.IsCallBackEnable && inputImageView.DisplayObject is SunEyeVision.XmlParser.Object obj)
			{
				obj.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				inputImageView.IsCallBackEnable = false;
			}
		}
		InputImageViewList.Clear();
	}

	private void DynamicInputs_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (SevModule.IsOnDispose)
		{
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			IList newItems = e.NewItems;
			if (newItems == null || newItems.Count <= 0)
			{
				return;
			}
			{
				foreach (object item in newItems)
				{
					if (item is ISevIO { TypeName: "IMAGE" } sevIO && sevIO.Name != "InputMask")
					{
						WeakEventManager<ISevIO, EventArgs>.RemoveHandler(sevIO, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
						WeakEventManager<ISevIO, EventArgs>.AddHandler(sevIO, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
					}
				}
				return;
			}
		}
		if (e.Action != NotifyCollectionChangedAction.Remove)
		{
			return;
		}
		IList oldItems = e.OldItems;
		if (oldItems == null || oldItems.Count <= 0)
		{
			return;
		}
		foreach (object item2 in oldItems)
		{
			if (item2 is ISevIO { TypeName: "IMAGE" } sevIO2 && sevIO2.Name != "InputMask")
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(sevIO2, "RelatedIOChanged", ParentUI.OnRelatedIOChanged);
			}
		}
	}

	/// <summary>
	/// 获取所有子模块(排除组合模块)
	/// </summary>
	/// <param name="vmModuleSet"></param>
	/// <returns></returns>
	private IEnumerable<ISevModule> GetDeepChildren(ISevModuleSet sevModuleSet)
	{
		return (from p in sevModuleSet.Children.OfType<ISevModule>()
			where !(p is ISevModuleSet)
			select p).Concat(sevModuleSet.Children.OfType<ISevModuleSet>().SelectMany((ISevModuleSet p) => GetDeepChildren(p)));
	}

	private void OnPreModulesChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (!SevModule.IsOnDispose && (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove))
		{
			ParentUI.Dispatcher.Invoke(() =>
			{
				RefreshImageList();
			});
		}
	}

	/// <summary>
	/// 恢复图像选项
	/// </summary>
	internal void RecoveryCheckedImages()
	{
		byte[] array = null;
		bool flag = false;
		try
		{
			array = SevModule.UserData["CheckedImages"];
			flag = SevSolution.Instance.IsSolModifyInfo();
		}
		catch (Exception)
		{
		}
		ImageViewItem imageViewItem = null;
		if (array != null)
		{
			string text = ByteUtil.GetStringFromByte(array) ?? "";
			string[] strImages = text.Split(';');
			if (strImages.Length != 0)
			{
				imageViewItem = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName == strImages[0]);
				int num = 0;
				int index;
				for (index = 1; index < strImages.Length; index++)
				{
					if (strImages[index].Contains("BackgroundImage"))
					{
						ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName == strImages[index].Split(':')[1]);
						if (imageViewItem2 != null)
						{
							imageViewItem2.IsBackgroundImage = true;
							imageViewItem2.IsCheck = true;
						}
					}
					else if (strImages[index].Contains("CheckedImage"))
					{
						ImageViewItem imageViewItem3 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName == strImages[index].Split(':')[1]);
						if (imageViewItem3 != null)
						{
							imageViewItem3.IsCheck = true;
							if (!imageViewItem3.IsCallBackEnable && imageViewItem3.DisplayObject is SunEyeVision.XmlParser.Object obj)
							{
								obj.SetOutputFilter();
								WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
								WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
								imageViewItem3.IsCallBackEnable = true;
								ImageData imageData = obj.GetValue(ParentUI.ExecuteCount) as ImageData;
								ParentUI.AddCheckImage(imageData, imageViewItem3.DisplayName);
							}
						}
					}
					num++;
					if (num > 4)
					{
						break;
					}
				}
				if ((imageViewItem == null) & flag)
				{
					imageViewItem = ImageViewList.FirstOrDefault((ImageViewItem p) => p.DisplayName == strImages[0]);
					if (imageViewItem != null)
					{
						try
						{
							string text2 = (imageViewItem.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName + text.Remove(0, strImages[0].Length);
							if (text2 != text)
							{
								byte[] bytes = ByteUtil.GetBytes(text2);
								SevModule.UserData["CheckedImages"] = bytes;
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}
		if (imageViewItem != null)
		{
			SelectedImage = imageViewItem;
			return;
		}
		ImageViewItem imageViewItem4 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.XmlParser.Object)?.Owner == SevModule && (p.DisplayObject as SunEyeVision.XmlParser.Object)?.NameA != "OutputMask");
		if (imageViewItem4 != null)
		{
			SelectedImage = imageViewItem4;
			return;
		}
		SevIO relateIO = ((SevModule?.GetSevIOByType("Inputs", "IMAGE", "POINTCLOUD") as List<SevIO>)?.FirstOrDefault())?.RelateIO;
		ImageViewItem imageViewItem5 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.DisplayValue == relateIO);
		if (imageViewItem5 != null)
		{
			SelectedImage = imageViewItem5;
		}
		else
		{
			SelectedImage = ImageViewList[0];
		}
	}

	/// <summary>
	/// 记录图像选项
	/// </summary>
	internal void RecordCheckedImages()
	{
		if (!isNeedRecordCheckImages)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder((SelectedImage.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName);
			ImageViewItem imageViewItem = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem != null)
			{
				stringBuilder.Append(";BackgroundImage:").Append((imageViewItem.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName);
			}
			foreach (ImageViewItem imageView in ImageViewList)
			{
				if (imageView.IsCheck && imageView != SelectedImage && imageView != imageViewItem)
				{
					stringBuilder.Append(";CheckedImage:").Append((imageView.DisplayObject as SunEyeVision.XmlParser.Object)?.FullName);
				}
			}
			byte[] array = SevModule.UserData["CheckedImages"];
			string text = ((array != null) ? ByteUtil.GetStringFromByte(array) : "NULL");
			string[] array2 = text.Split(';');
			string text2 = stringBuilder.ToString();
			string[] array3 = text2.Split(';');
			bool flag = text != stringBuilder.ToString();
			if (flag && array2.Length != 0 && array3.Length == array2.Length)
			{
				bool flag2 = SevSolution.Instance.IsSolModifyInfo();
				string text3 = array2[0];
				string text4 = text.Remove(0, text3.Length);
				string text5 = array3[0];
				string text6 = text2.Remove(0, text5.Length);
				if (text4 == text6 && text3 != text5 && text3 == SelectedImage.DisplayName && !flag2)
				{
					flag = false;
				}
			}
			if (flag)
			{
				byte[] bytes = ByteUtil.GetBytes(stringBuilder.ToString());
				SevModule.UserData["CheckedImages"] = bytes;
			}
		}
		catch (Exception)
		{
		}
	}

	public void AttachToSource()
	{
	}

	private void SelectedCommandExecute(object param)
	{
		if (param is ISevFrameBase { FullName: var text })
		{
			while (text.Contains("%"))
			{
				text = text.Remove(text.IndexOf('%'), 1);
			}
			SelectedItemPath = text;
		}
	}

	private void CopyPathCommandExecute(object param)
	{
		if (!(param is string text))
		{
			return;
		}
		IDataObject dataObject = System.Windows.Clipboard.GetDataObject();
		if (dataObject.GetDataPresent(DataFormats.Text))
		{
			string text2 = (string)dataObject.GetData(DataFormats.Text);
			if (text2 == text)
			{
				return;
			}
		}
		System.Windows.Clipboard.SetText(text);
		SevMessageBox msgBox = SevMessageBox.CreateMessageBox(AppLocalizationService.GetLang("Lang_CopySuccess"), MessageIcons.Ok, MessageButtons.NoButton);
		Task.Run(() =>
		{
			ParentUI.Dispatcher.Invoke(() =>
			{
				msgBox.Show();
			});
			Thread.Sleep(1500);
			ParentUI.Dispatcher.Invoke(() =>
			{
				msgBox.Close();
				msgBox = null;
			});
		});
	}

	private void RelatedGlobalVarCommandExecute(object param)
	{
		if (SevSolution.Instance.IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
			return;
		}
		LogHelper.Info("Begin RelatedGlobalVarCommandExecute");
		if (!(param is ISevIO sevIO))
		{
			return;
		}
		GlobalVariableSelectDlg globalVariableSelectDlg = new GlobalVariableSelectDlg(isAllowRepeatedSelection: true);
		ISevModule localVarModule = sevIO.Owner.GetLocalVarModule(isInput: true);
		globalVariableSelectDlg.Type = new string[1] { sevIO.TypeName };
		globalVariableSelectDlg.DecorateSource = localVarModule;
		globalVariableSelectDlg.ShowDialog();
		if (!globalVariableSelectDlg.IsConfirm || !(globalVariableSelectDlg.SelectedVarItem is VarItem { Name: var name } varItem) || !(name != (sevIO.Tag as IVariable)?.Name))
		{
			return;
		}
		try
		{
			sevIO.BindingGlobalVariable(varItem.Name, varItem.Owner);
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("绑定失败"), ex.Message, MessageIcons.Error);
		}
	}

	private void UnRelatedGlobalVarCommandExecute(object param)
	{
		if (SevSolution.Instance.IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
			return;
		}
		LogHelper.Info("Begin UnRelatedGlobalVarCommandExecute");
		if (!(param is ISevIO sevIO))
		{
			return;
		}
		try
		{
			sevIO.UnBindingGlobalVariable();
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("解除绑定失败"), ex.Message, MessageIcons.Error);
		}
	}

	/// <summary>
	/// 刷新模块输出与全局变量的绑定关系
	/// </summary>
	private void RefreshGlobalBindingRelation(ISevModule SevModule)
	{
		RefreshVarBindingRelation(SevModuleExtern.GetGlobalVarModule());
		ISevModule localVarModule = SevModule.GetLocalVarModule(isInput: true);
		RefreshVarBindingRelation(localVarModule as SevModule);
	}

	/// <summary>
	/// 获取绑定
	/// </summary>
	private bool GetCombinBind(ref SevIO combinIO, ref SevIO varIO)
	{
		if (varIO == null || combinIO == null)
		{
			return false;
		}
		while (varIO.CombinRoot != null)
		{
			varIO = varIO.CombinRoot;
		}
		if (varIO.TypeName == combinIO.TypeName)
		{
			return true;
		}
		while (combinIO.CombinRoot != null)
		{
			combinIO = combinIO.CombinRoot;
			if (varIO.TypeName == combinIO.TypeName)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshVarBindingRelation(SevModule module)
	{
		if (module == null)
		{
			return;
		}
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[] bindGlobalVarParam = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GetBindGlobalVarParam(module.ID);
		for (int i = 0; i < bindGlobalVarParam.Length; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO stModuleParam = bindGlobalVarParam[i].stBindValue.stVariableValue.stModuleParam;
			if (SevModule.ID != stModuleParam.nModuleId || !((SevModule as SevFrameTreeBase)?[SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(stModuleParam.byParamName)] is SevIO { CombinRoot: var combinIO } sevIO))
			{
				continue;
			}
			SevIO varIO = module?[SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(bindGlobalVarParam[i].strParamName)] as SevIO;
			if (varIO == null)
			{
				continue;
			}
			if (combinIO == null || (sevIO?.TypeName == varIO?.TypeName && varIO?.CombinRoot == null))
			{
				sevIO.Tag = new VarItem
				{
					Owner = module,
					Name = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(bindGlobalVarParam[i].strParamName)
				};
			}
			else if (GetCombinBind(ref combinIO, ref varIO))
			{
				if (combinIO != null && varIO != null)
				{
					combinIO.Tag = new VarItem
					{
						Name = varIO.Name,
						Owner = module
					};
				}
			}
			else
			{
				sevIO.Tag = new VarItem
				{
					Owner = module,
					Name = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(bindGlobalVarParam[i].strParamName)
				};
			}
		}
	}

	private void SelectImageCommandExecute(object param)
	{
		int num = ImageViewList.Count((ImageViewItem p) => p.IsCheck);
		if (!(param is ImageViewItem imageViewItem))
		{
			return;
		}
		ISevProcedure sevProcedure = (SevModule as ISevProcedure) ?? (SevModule.Root as ISevProcedure);
		if ((sevProcedure as ISevRun).IsRunning)
		{
			imageViewItem.IsCheck = !imageViewItem.IsCheck;
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Warning);
			return;
		}
		if (num > 4)
		{
			imageViewItem.IsCheck = false;
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_OverlyingImageLimitTip") + " : " + 4, MessageIcons.Warning);
			return;
		}
		if (ImageDataSource == null && num >= 2 && imageViewItem.IsCheck)
		{
			imageViewItem.IsCheck = false;
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_BackgroundImageEmptyTip"), MessageIcons.Warning);
			return;
		}
		if (num > 1 && ImageViewList.Count((ImageViewItem p) => p.IsBackgroundImage) == 0 && SelectedImage != null)
		{
			SelectedImage.IsBackgroundImage = true;
			SelectedImage.IsEnable = true;
		}
		if (imageViewItem.IsCheck)
		{
			if (!imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.XmlParser.Object obj)
			{
				obj.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				imageViewItem.IsCallBackEnable = true;
			}
			ImageData imageData = null;
			if (imageViewItem.DisplayObject != null)
			{
				imageData = (imageViewItem.DisplayObject as SunEyeVision.XmlParser.Object).GetValue(ParentUI.ExecuteCount) as ImageData;
			}
			if (imageData == null)
			{
				imageViewItem.IsCheck = false;
				if (imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.XmlParser.Object obj2)
				{
					obj2.RemoveOutputFilter();
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
					imageViewItem.IsCallBackEnable = false;
				}
				if (num == 2 && SelectedImage != null)
				{
					SelectedImage.IsBackgroundImage = false;
					SelectedImage.IsEnable = false;
				}
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_CheckImageEmptyTip"), MessageIcons.Warning);
				return;
			}
			ParentUI.AddCheckImage(imageData, imageViewItem.DisplayName);
		}
		else
		{
			if (imageViewItem.IsBackgroundImage)
			{
				ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsCheck);
				if (imageViewItem2 != null)
				{
					ParentUI.RemoveCheckImage(imageViewItem2.DisplayName);
					if (num > 1)
					{
						imageViewItem.IsBackgroundImage = false;
						imageViewItem2.IsBackgroundImage = true;
						if (imageViewItem2 != SelectedImage)
						{
							SelectedImage = imageViewItem2;
						}
						else
						{
							foreach (Image checkImage in ParentUI.checkImageList)
							{
								checkImage.Visibility = Visibility.Visible;
							}
						}
					}
					else if (SelectedImage == imageViewItem)
					{
						imageViewItem2.IsEnable = false;
						SelectedImage = imageViewItem2;
					}
					else
					{
						imageViewItem2.IsCheck = false;
					}
				}
			}
			else
			{
				ParentUI.RemoveCheckImage(imageViewItem.DisplayName);
			}
			if (imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.XmlParser.Object obj3)
			{
				obj3.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj3, "ValueChanged", ParentUI.P_ValueChanged);
				imageViewItem.IsCallBackEnable = false;
			}
		}
		if (num == 1)
		{
			ImageViewItem imageViewItem3 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem3 != null)
			{
				imageViewItem3.IsBackgroundImage = false;
				if (imageViewItem3 != SelectedImage)
				{
					imageViewItem3.IsCheck = false;
					imageViewItem3.IsEnable = true;
				}
				if (SelectedImage != null)
				{
					SelectedImage.IsCheck = true;
					SelectedImage.IsEnable = false;
				}
			}
		}
		RecordCheckedImages();
	}

	private void ClickImageCommandExecute(object param)
	{
		if (param == null)
		{
			return;
		}
		ISevProcedure sevProcedure = (SevModule as ISevProcedure) ?? (SevModule.Root as ISevProcedure);
		if ((sevProcedure as ISevRun).IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Warning);
		}
		else
		{
			if (!(param is ImageViewItem imageViewItem) || ImageViewList.Count((ImageViewItem p) => p.IsBackgroundImage) == 0 || !imageViewItem.IsCheck || imageViewItem.IsBackgroundImage)
			{
				return;
			}
			DialogResult dialogResult = SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ChangeBackgroundImageTip"), MessageButtons.YesOrNo, MessageIcons.Question);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem2 != null)
			{
				ParentUI.RemoveCheckImage(imageViewItem.DisplayName);
				imageViewItem2.IsBackgroundImage = false;
				imageViewItem.IsBackgroundImage = true;
				if (imageViewItem != SelectedImage)
				{
					SelectedImage = imageViewItem;
				}
				else
				{
					foreach (Image checkImage in ParentUI.checkImageList)
					{
						checkImage.Visibility = Visibility.Visible;
					}
				}
				ImageData imageData = null;
				imageData = ((imageViewItem2.DisplayObject == null) ? ((imageViewItem2.DisplayValue as ISevIO).GetCombinationValueByType(ParentUI.ExecuteCount) as ImageData) : ((imageViewItem2.DisplayObject as SunEyeVision.XmlParser.Object).GetValue(ParentUI.ExecuteCount) as ImageData));
				ParentUI.AddCheckImage(imageData, imageViewItem2.DisplayName);
			}
			RecordCheckedImages();
		}
	}
}
