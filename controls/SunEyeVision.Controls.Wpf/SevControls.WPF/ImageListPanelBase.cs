using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DirectoryBrowser;
using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf;

public class ImageListPanelBase : UserControl, INotifyPropertyChanged
{
	private const double ImageItemWidth = 76.0;

	/// <summary>
	/// 模块的 <c>CurImagePath</c> 输出端口。两进程下工作状态 0 早于结果推送，
	/// 那一刻 <see cref="DoRefreshLocalImage"/> 读到的还是上一轮路径，图片名与缩略图选中项会落后一轮；
	/// 订阅端口值变化，在本轮路径真正到达后再按同一份值刷新一次。
	/// </summary>
	private SevIO curImagePathIO;

	private int curScrollOffset = 0;

	private double curActualWidth = 0.0;

	private ScrollViewer scrollViewer = null;

	private const string EXECUTE_TYPE = "ExcuteType";

	private Thread refreshImageThread = null;

	private bool refreshImageThreadAlive = true;

	private object mutexrefreshImageThread = new object();

	private int dataNumForReceiveStore = 0;

	private int dataNumForSendStore = 0;

	private static int maxStoreLen = 1000;

	private int[] forReceiveStore = new int[maxStoreLen];

	private int[] forSendStore = new int[maxStoreLen];

	private string needSelectImagePath = null;

	public static readonly DependencyProperty TargetValueProperty = DependencyProperty.Register("TargetValue", typeof(string), typeof(ImageListPanelBase), new PropertyMetadata(TargetValueChanged));

	public static readonly DependencyProperty CurSelectedModuleProperty = DependencyProperty.Register("CurSelectedModule", typeof(ISevModule), typeof(ImageListPanelBase), new PropertyMetadata(null, CurSelectedModuleChanged));

	public static readonly DependencyProperty CurSelectedIndexProperty = DependencyProperty.Register("CurSelectedIndex", typeof(int), typeof(ImageListPanelBase), new PropertyMetadata(-1));

	public static readonly DependencyProperty DoFreshImageListProperty = DependencyProperty.Register("DoFreshImageList", typeof(int), typeof(ImageListPanelBase), new PropertyMetadata(DoFreshImageListChanged));

	public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(ImageListPanelBase), new PropertyMetadata(true));

	public static readonly DependencyProperty IsSelectModeProperty = DependencyProperty.Register("IsSelectMode", typeof(bool), typeof(ImageListPanelBase), new PropertyMetadata(false));

	private object _IsSubscribeFolderMode;

	private bool needReflashImages = false;

	private DateTime curTime = DateTime.Now;

	public IntPtr ptr = CSevObjectBase.mhandle;

	private const int PATH_MAX = 255;

	private bool isWindowsPicture = false;

	/// <summary>
	///  当前LIST选中项
	/// </summary>
	private int CurImageIndex = -1;

	/// <summary>
	/// 所属模块
	/// </summary>
	private ISevModule OwnerModule = null;

	private AlgorithmTabRoot root = null;

	private bool needSelectionTrigger = true;

	private bool needSetSelectImage = true;

	private bool isReturnFirstForce = false;

	/// <summary>
	/// 列表当前图像依赖属性
	/// </summary>
	public string TargetValue
	{
		get
		{
			return (string)GetValue(TargetValueProperty);
		}
		set
		{
			SetValue(TargetValueProperty, value);
		}
	}

	public ISevModule CurSelectedModule
	{
		get
		{
			return (ISevModule)GetValue(CurSelectedModuleProperty);
		}
		set
		{
			SetValue(CurSelectedModuleProperty, value);
		}
	}

	public int CurSelectedIndex
	{
		get
		{
			return (int)GetValue(CurSelectedIndexProperty);
		}
		set
		{
			SetValue(CurSelectedIndexProperty, value);
		}
	}

	public int DoFreshImageList
	{
		get
		{
			return (int)GetValue(DoFreshImageListProperty);
		}
		set
		{
			SetValue(DoFreshImageListProperty, value);
		}
	}

	public bool IsExpanded
	{
		get
		{
			return (bool)GetValue(IsExpandedProperty);
		}
		set
		{
			SetValue(IsExpandedProperty, value);
		}
	}

	public bool IsSelectMode
	{
		get
		{
			return (bool)GetValue(IsSelectModeProperty);
		}
		set
		{
			SetValue(IsSelectModeProperty, value);
		}
	}

	public bool IsImageSourceModule => (CurSelectedModule is ISubjectModel subjectModel) ? (subjectModel.DepositModule is IImageSourceNode) : (CurSelectedModule is IImageSourceNode);

	/// <summary>
	/// 是否订阅文件夹模式
	/// </summary>
	public object IsSubscribeFolderMode
	{
		get
		{
			if (_IsSubscribeFolderMode == null && GetRoot() != null)
			{
				_IsSubscribeFolderMode = GetRoot().FindBaseNodeByName("IsSubscribeFolderMode");
				if (_IsSubscribeFolderMode is NameValueItem nameValueItem)
				{
					nameValueItem.GetParamUnit();
					nameValueItem.OnCurValueChanged += OnSubscribeFolderModeChanged;
				}
			}
			return _IsSubscribeFolderMode;
		}
	}

	public int ImageCount => ImageList.Count();

	/// <summary>
	/// 图片列表
	/// </summary>
	public ObservableCollection<ImageEntity> ImageList { get; } = new ObservableCollection<ImageEntity>();

	/// <summary>
	/// 是否本地
	/// </summary>
	private bool Islocal => !RemoteOperate.IsRemoteMode;

	/// <summary>
	/// 当前图像序号
	/// </summary>
	public int CurImageIndexT
	{
		get
		{
			return CurImageIndex + 1;
		}
		set
		{
			CurImageIndex = value - 1;
			NotifyPropertyChanged("CurImageIndexT");
		}
	}

	/// <summary>
	/// 是否准备强制回到首张
	/// </summary>
	public bool IsReturnFirstForce
	{
		get
		{
			return isReturnFirstForce;
		}
		set
		{
			if (isReturnFirstForce != value)
			{
				isReturnFirstForce = value;
				NotifyPropertyChanged("IsReturnFirstForce");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	[DllImport("shell32.dll", ExactSpelling = true)]
	private static extern void ILFree(IntPtr pidlList);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern IntPtr ILCreateFromPathW(string pszPath);

	[DllImport("shell32.dll", ExactSpelling = true)]
	private static extern int SHOpenFolderAndSelectItems(IntPtr pidlList, uint cild, IntPtr children, uint dwFlags);

	/// <summary>
	/// 刷新当前图像操作
	/// </summary>
	/// <param name="d"></param>
	/// <param name="e"></param>
	public static void TargetValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageListPanelBase imageListPanelBase = d as ImageListPanelBase;
		string path = e.NewValue as string;
		if (imageListPanelBase == null || !imageListPanelBase.IsTimeRefreshView())
		{
			imageListPanelBase.needSelectImagePath = path;
		}
		else
		{
			imageListPanelBase.GetModuleSel(path);
		}
	}

	private static void CurSelectedModuleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ImageListPanelBase imageListPanelBase)
		{
			imageListPanelBase.NotifyPropertyChanged("IsImageSourceModule");
		}
	}

	private static void DoFreshImageListChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ImageListPanelBase).RefreshImageList();
	}

	public ImageListPanelBase()
	{
		if (!DesignerProperties.GetIsInDesignMode(this))
		{
			Loaded += ImageListPanel_Loaded;
			Unloaded += ImageListPanel_Unloaded;
		}
	}

	private void ImageListPanel_Loaded(object sender, RoutedEventArgs e)
	{
		refreshImageThreadAlive = true;
		LogHelper.Info("设置refreshImageThreadAlive = true");
		if (refreshImageThread == null || !refreshImageThread.IsAlive)
		{
			LogHelper.Info("ImageListPanelBase控件创建缩略图刷新线程");
			refreshImageThread = new Thread(() =>
			{
				try
				{
					while (refreshImageThreadAlive)
					{
						if (dataNumForReceiveStore > 0)
						{
							LogHelper.Info($"mutexrefreshImageThread:dataNumForReceiveStore={dataNumForReceiveStore}");
							int[] array = forSendStore;
							lock (mutexrefreshImageThread)
							{
								forSendStore = forReceiveStore;
								dataNumForSendStore = dataNumForReceiveStore;
								dataNumForReceiveStore = 0;
								forReceiveStore = array;
							}
							for (int i = 0; i < dataNumForSendStore; i++)
							{
								int index = forSendStore[i];
								LoadThumbnailImage(index);
								forSendStore[i] = -1;
							}
							dataNumForSendStore = 0;
						}
						if (needSelectImagePath != null)
						{
							Dispatcher.Invoke(() =>
							{
								GetModuleSel(needSelectImagePath);
							});
						}
						Thread.Sleep(100);
					}
					LogHelper.Info("ImageListPanelBase控件停止刷新缩略图");
				}
				catch (ThreadAbortException)
				{
					LogHelper.Info("ImageListPanelBase控件停止数据读取");
				}
			})
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal
			};
			refreshImageThread.Start();
		}
		PropertyManager.Register("ExcuteType");
		PropertyManager.UpdateDisplayStatus -= OnUpdateExcuteType;
		PropertyManager.UpdateDisplayStatus += OnUpdateExcuteType;
		SevSolution.OnReportModuleData += SevSolution_OnReportModuleData;
	}

	private void ImageListPanel_Unloaded(object sender, RoutedEventArgs e)
	{
		if (refreshImageThread != null)
		{
			refreshImageThreadAlive = false;
			LogHelper.Info("设置refreshImageThreadAlive = false");
		}
		PropertyManager.UpdateDisplayStatus -= OnUpdateExcuteType;
		PropertyManager.UnRegister("ExcuteType");
		SevSolution.OnReportModuleData -= SevSolution_OnReportModuleData;
	}

	/// <summary>
	/// 同步更新是否选中执行
	/// </summary>
	/// <param name="name"></param>
	/// <param name="value"></param>
	private void OnUpdateExcuteType(string name, string value)
	{
		if (name == "ExcuteType" && value != GetHashCode().ToString())
		{
			ButtonSelecter_ImageList imageList = DataContext as ButtonSelecter_ImageList;
			UpdateExcuteType(imageList);
		}
	}

	private void UpdateExcuteType(ButtonSelecter_ImageList imageList)
	{
		if (imageList != null)
		{
			IsSelectMode = imageList.SelectEnable;
			GetModuleSelectMode();
		}
	}

	public void OnExcuteTypeParamChanged()
	{
		PropertyManager.DisplayExecute("ExcuteType", GetHashCode().ToString());
	}

	private void OnSubscribeFolderModeChanged(object sender, EventArgs e)
	{
		if (DataContext is ButtonSelecter_ImageList buttonSelecter_ImageList)
		{
			buttonSelecter_ImageList.SelectEnable = false;
			UpdateExcuteType(buttonSelecter_ImageList);
		}
	}

	/// <summary>
	/// 底层模块上报数据到主界面，用于订阅文件夹时刷新图像
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="args"></param>
	private void SevSolution_OnReportModuleData(object sender, ObjectEventArgs args)
	{
		if (args.Param is ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO iMVS_ALGORITHM_INIT_RESULT_INFO)
		{
			ISevModule vMModule = GetSevModule();
			if (vMModule != null && vMModule.ID == iMVS_ALGORITHM_INIT_RESULT_INFO.nModuleID && iMVS_ALGORITHM_INIT_RESULT_INFO.nType == 268439552)
			{
				needReflashImages = true;
			}
		}
	}

	private bool IsTimeRefreshView(int timeSpan = 50)
	{
		bool flag = (DateTime.Now - curTime).TotalMilliseconds > (double)timeSpan;
		if (flag)
		{
			curTime = DateTime.Now;
		}
		return flag;
	}

	private void RefreshImageList()
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			try
			{
				string value = "";
				if (GetSevModule() != null)
				{
					value = ((IUserStringData)GetSevModule().Params)["ImageNumber"];
				}
				if (!string.IsNullOrEmpty(value))
				{
					int num = Convert.ToInt32(value);
					if (num == 0)
					{
						ImageList.Clear();
					}
					List<string> list = new List<string>();
					foreach (ImageEntity image in ImageList)
					{
						list.Add(image.ImagePath);
					}
					for (int i = 0; i < num; i++)
					{
						string text = "";
						if (GetSevModule() != null)
						{
							text = ((IUserStringData)GetSevModule().Params)["ImagePath" + i];
						}
						AddImageToList(text);
						if (list.Contains(text))
						{
							list.Remove(text);
						}
					}
					if (list.Count() > 0)
					{
						int j;
						for (j = 0; j < list.Count(); j++)
						{
							ImageList.Remove(ImageList.FirstOrDefault((ImageEntity p) => p.ImagePath == list[j]));
						}
					}
				}
				GetModuleSelectMode();
				GetModuleSel();
				UpdateImageListSource();
			}
			catch (Exception ex)
			{
				// 只记 Message 时「Error in the application.」这类 COM/SEH 异常看不出抛点，连堆栈一起记。
				LogHelper.Error("图像列表初始化异常:" + ex);
			}
		}));
	}

	/// <summary>
	/// 根据底层当前图像刷新图像列表Selitem
	/// </summary>
	private void GetModuleSel(string path = null)
	{
		try
		{
			string text = null;
			if (path == null)
			{
				if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList)
				{
					object obj = ((GetSevModule() as SevModule)?["CurImagePath.Value"] as Array)?.GetValue(0);
					if (obj is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)
					{
						text = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)obj).strValue;
					}
				}
			}
			else
			{
				text = path;
			}
			if (text == null)
			{
				return;
			}
			// 完整路径经结果回灌的 native ByValTStr(Ansi) 封送后再按 UTF8 读回，中文目录名会乱码
			// （GBK 字节被当 UTF8），与 ImageList 里的正确中文路径 == 比较必然失败 → 选中项不更新。
			// 文件名是 ASCII 不受影响，优先按文件名匹配；CurImageName 端口本身就是纯文件名。
			string targetName = System.IO.Path.GetFileName(text.ToString());
			foreach (ImageEntity image in ImageList)
			{
				if (image.ImagePath == text.ToString()
					|| string.Equals(System.IO.Path.GetFileName(image.ImagePath), targetName, StringComparison.OrdinalIgnoreCase))
				{
					CurImageIndex = ImageList.IndexOf(image);
					CurImageIndexT = CurImageIndex + 1;
					break;
				}
			}
			if (CurImageIndexT != 0)
			{
				needSelectionTrigger = false;
				CurSelectedIndex = CurImageIndex;
				needSelectionTrigger = true;
			}
			IsReturnFirstForce = false;
			int curSelectedIndex = CurSelectedIndex;
			int num = curSelectedIndex - (int)Math.Floor(curActualWidth / 76.0) + 1;
			if (num < 0)
			{
				num = 0;
			}
			if (curScrollOffset < num || curScrollOffset > curSelectedIndex)
			{
				scrollViewer?.ScrollToHorizontalOffset(num);
			}
			needSelectImagePath = null;
		}
		catch (Exception ex)
		{
			LogHelper.Error("图像刷新错误GetModuleSel():" + ex.Message);
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	/// <summary>
	/// 图像删除按钮响应
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void BtnDelete_Click(object sender, RoutedEventArgs e)
	{
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "ModifyConfig"
		}, AppLocalizationService.GetLang("修改配置") + ": " + GetSevModule().Name);
		byte[] value = new byte[4];
		try
		{
			((IUserBytesData)GetSevModule().Params)["UseModel"] = value;
		}
		catch (Exception)
		{
			return;
		}
		Button button = sender as Button;
		object tag = button.Tag;
		ImageEntity imageEntity = (ImageEntity)tag;
		int num = ImageList.IndexOf(imageEntity);
		if (CurImageIndex == num)
		{
			CurImageIndexT = 0;
		}
		ImageList.Remove((ImageEntity)tag);
		if (GetSevModule() != null)
		{
			try
			{
				((IUserStringData)GetSevModule().Params)["DeleteImage"] = imageEntity.ImagePath;
			}
			catch (Exception)
			{
			}
		}
		if (num < CurImageIndex)
		{
			CurImageIndexT--;
		}
		UpdateImageListSource();
		Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
		(GetRoot()?.FindBaseNodeByName("CurrentImagePath") as ButtonSelecter_ImageList).FreshImageListFlag++;
	}

	/// <summary>
	/// 控制图像列表中图像名grid 鼠标移入时的显示
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		if (IsImageSourceModule)
		{
			NameValueItem nameValueItem = IsSubscribeFolderMode as NameValueItem;
			if (!(nameValueItem.Value == "True"))
			{
				Grid grid = sender as Grid;
				Button button = grid.Tag as Button;
				button.Visibility = Visibility.Visible;
			}
		}
	}

	/// <summary>
	/// 控制图像列表中图像名grid 鼠标移出时的隐藏
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		if (IsImageSourceModule && sender is Grid { Tag: Button tag })
		{
			tag.Visibility = Visibility.Collapsed;
		}
	}

	/// <summary>
	/// 获取模块信息
	/// </summary>
	/// <returns></returns>
	public ISevModule GetSevModule()
	{
		if (OwnerModule == null)
		{
			AlgorithmTabRoot algorithmTabRoot = GetRoot();
			if (algorithmTabRoot == null)
			{
				return null;
			}
			OwnerModule = algorithmTabRoot.Owner as ISevModule;
			return OwnerModule;
		}
		return OwnerModule;
	}

	private AlgorithmTabRoot GetRoot()
	{
		if (root == null)
		{
			Dispatcher.Invoke(() =>
			{
				if (DataContext is ButtonSelecter_ImageList buttonSelecter_ImageList)
				{
					root = buttonSelecter_ImageList.GetTopBaseNode() as AlgorithmTabRoot;
				}
			});
		}
		return root;
	}

	/// <summary>
	/// 图像清空按钮响应
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void BtnImageClear_Click(object sender, RoutedEventArgs e)
	{
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "ModifyConfig"
		}, AppLocalizationService.GetLang("修改配置") + ": " + GetSevModule().Name);
		byte[] value = new byte[4];
		try
		{
			((IUserBytesData)GetSevModule().Params)["UseModel"] = value;
		}
		catch (Exception)
		{
			return;
		}
		ImageList.Clear();
		CurImageIndexT = 0;
		if (GetSevModule() != null)
		{
			try
			{
				((IUserStringData)GetSevModule().Params)["ClearImage"] = "";
			}
			catch (Exception)
			{
			}
		}
		NotifyPropertyChanged("ImageCount");
		Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
		(GetRoot()?.FindBaseNodeByName("CurrentImagePath") as ButtonSelecter_ImageList).FreshImageListFlag++;
	}

	/// <summary>
	/// 添加图片按钮响应
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void BtnImageAdd_Click(object sender, RoutedEventArgs e)
	{
		if (Islocal)
		{
			isWindowsPicture = true;
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.CheckFileExists = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.Multiselect = true;
			string text = "|*.bmp;*.jpeg;*.jpg;*.png;*.tif;*.tiff";
			if (GetSevModule()?.ModuleTypeName == "ImageSource3DModule")
			{
				text = "|*.raw";
			}
			string filter = (openFileDialog.Filter = AppLocalizationService.GetLang("图像文件") + text);
			openFileDialog.Filter = filter;
			string path = ConfigurationHelper.INIGetDefaultOpenPath(GetSevModule()?.ModuleDir);
			SunEyeVision.UIHelper.Extern.UIHelper.CheckInitDirectory(openFileDialog, path);
			if (openFileDialog.ShowDialog() == false)
			{
				return;
			}
			DoAddImages(openFileDialog.FileNames);
			if (File.Exists(openFileDialog.FileName))
			{
				ConfigurationHelper.INISetDefaultOpenPath(Path.GetDirectoryName(openFileDialog.FileName), GetSevModule()?.ModuleDir);
			}
		}
		(GetRoot()?.FindBaseNodeByName("CurrentImagePath") as ButtonSelecter_ImageList).FreshImageListFlag++;
	}

	protected void LocalImage_Click(object sender, RoutedEventArgs e)
	{
		isWindowsPicture = true;
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.CheckPathExists = true;
		openFileDialog.Multiselect = true;
		openFileDialog.Filter = AppLocalizationService.GetLang("图像文件") + "|*.bmp;*.jpeg;*.jpg;*.png;*.tif;*.tiff";
		string path = ConfigurationHelper.INIGetDefaultOpenPath(GetSevModule()?.ModuleDir);
		SunEyeVision.UIHelper.Extern.UIHelper.CheckInitDirectory(openFileDialog, path);
		if (openFileDialog.ShowDialog() != false)
		{
			DoAddImages(openFileDialog.FileNames);
			if (File.Exists(openFileDialog.FileName))
			{
				ConfigurationHelper.INISetDefaultOpenPath(Path.GetDirectoryName(openFileDialog.FileName), GetSevModule()?.ModuleDir);
			}
		}
	}

	protected void LinuxImage_Click(object sender, RoutedEventArgs e)
	{
		isWindowsPicture = false;
		SunEyeVision.DirectoryBrowser.OpenFileDialog openFileDialog = new SunEyeVision.DirectoryBrowser.OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.Filter = AppLocalizationService.GetLang("图像文件") + "|*.bmp;*.jpeg;*.jpg;*.png;*.tif;*.tiff";
		string initialDirectory = ConfigurationHelper.INIGetDefaultOpenRemotePath(GetSevModule()?.ModuleDir);
		openFileDialog.InitialDirectory = initialDirectory;
		if (openFileDialog.ShowDialog() != false)
		{
			DoAddImages(openFileDialog.FileNames);
			string directoryName = openFileDialog.GetDirectoryName();
			ConfigurationHelper.INISetDefaultOpenRemotePath(directoryName, GetSevModule()?.ModuleDir);
		}
	}

	private void DoAddImages(string[] fileNames)
	{
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "ModifyConfig"
		}, AppLocalizationService.GetLang("修改配置") + ": " + GetSevModule().Name);
		byte[] value = new byte[4];
		try
		{
			((IUserBytesData)GetSevModule().Params)["UseModel"] = value;
		}
		catch (Exception)
		{
			return;
		}
		for (int i = 0; i < fileNames.Length; i++)
		{
			string path = "/Picture/";
			if (Islocal)
			{
				if (!AddImageLocal(fileNames[i]))
				{
					break;
				}
			}
			else if (!AddImage(fileNames[i], path))
			{
				break;
			}
		}
		UpdateImageListSource();
		Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
	}

	private bool AddImage(string fileName, string path)
	{
		if (isWindowsPicture)
		{
			if (!AddImageToLinux(fileName, path))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
				return false;
			}
		}
		else
		{
			if (!AddImageToServer(fileName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
				return false;
			}
			if (!AddImageToList(fileName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_LocalImageNeed"), MessageIcons.Error);
				return false;
			}
		}
		return true;
	}

	private bool AddImageLocal(string fileName)
	{
		try
		{
			if (!AddImageToServer(fileName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
				return false;
			}
			if (!AddImageToList(fileName))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_LocalImageNeed"), MessageIcons.Error);
				return false;
			}
		}
		catch (Exception ex)
		{
			if (ex is SevCoreException ex2)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), ErrorCodeInfo.GetErrorInfo(ex2.errorCode), MessageIcons.Error);
			}
			else
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), ex.Message, MessageIcons.Error);
			}
			return false;
		}
		return true;
	}

	private bool AddImageToLinux(string fileName, string strRemoteFile)
	{
		if (!ServerSDKAPI.FtpCreatDir(CSevObjectBase.mhandle, strRemoteFile))
		{
		}
		string path = fileName;
		bool flag = ServerSDKAPI.FtpCheckFileName(CSevObjectBase.mhandle, strRemoteFile + Path.GetFileName(fileName));
		string text = fileName.GetHashCode().ToString();
		if (!flag)
		{
			path = ((!Path.GetDirectoryName(fileName).EndsWith("\\")) ? (Path.GetDirectoryName(fileName) + "\\" + Path.GetFileNameWithoutExtension(fileName) + "_" + text + Path.GetExtension(fileName)) : (Path.GetDirectoryName(fileName) + Path.GetFileNameWithoutExtension(fileName) + "_" + text + Path.GetExtension(fileName)));
		}
		string text2 = "/root/vmtempfiles/ftp";
		string text3 = strRemoteFile + Path.GetFileName(path);
		flag = ServerSDKAPI.FtpUploadFile(ptr, fileName, text3, bCreatDir: true, bCover: true);
		string text4 = text2 + text3;
		if (AddImageToServer(text4) && AddImageToList(text4))
		{
			return true;
		}
		return false;
	}

	private bool AddImageToServer(string fileName)
	{
		if (GetSevModule() != null && ImageList.FirstOrDefault((ImageEntity x) => x.ImagePath == fileName) == null)
		{
			((IUserStringData)GetSevModule().Params)["AddImage"] = fileName;
		}
		return true;
	}

	/// <summary>
	/// 根据图像名称获取列表中的图像实例
	/// </summary>
	/// <param name="ImagePath"></param>
	/// <returns></returns>
	private ImageEntity GetImageEntitybyPath(string ImagePath)
	{
		foreach (ImageEntity image in ImageList)
		{
			if (image.ImagePath == ImagePath)
			{
				return image;
			}
		}
		return null;
	}

	/// <summary>
	/// 添加路径中的所有图像
	/// </summary>
	/// <param name="dir">文件夹路径</param>
	/// <returns></returns>
	private void AddImageByDir(string dir, int folderLayer = 1)
	{
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "ModifyConfig"
		}, AppLocalizationService.GetLang("修改配置") + ": " + GetSevModule().Name);
		byte[] value = new byte[4];
		try
		{
			((IUserBytesData)GetSevModule().Params)["UseModel"] = value;
		}
		catch (Exception)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(dir))
			{
				return;
			}
			string[] array = (from x in Directory.GetFileSystemEntries(dir)
				orderby x.Length, x
				select x).ToArray();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (File.Exists(text))
				{
					// 原厂按模块名 "ImageSourceModule" 判定是否过滤成图片；本方模块名迁为
					// "ImageSource"，写死名字会失配，导致目录里的标定/配置文件也被列进缩略图，
					// 点中后按图片解码直接报错。改按接口判定，与模块名无关。
					if (GetSevModule() is SunEyeVision.Controls.Interface.IImageSourceNode)
					{
						if (Path.GetExtension(text).ToUpper() != ".JPG" && Path.GetExtension(text).ToUpper() != ".JPEG" && Path.GetExtension(text).ToUpper() != ".BMP" && Path.GetExtension(text).ToUpper() != ".PNG" && Path.GetExtension(text).ToUpper() != ".TIF" && Path.GetExtension(text).ToUpper() != ".TIFF")
						{
							continue;
						}
					}
					else if (GetSevModule()?.ModuleTypeName == "ImageSource3DModule" && Path.GetExtension(text).ToUpper() != ".RAW")
					{
						continue;
					}
					string path = "/Picture/";
					if (Islocal)
					{
						if (!AddImageLocal(text))
						{
							break;
						}
					}
					else if (!AddImage(text, path))
					{
						break;
					}
				}
				else if (folderLayer <= 1)
				{
					AddImageByDir(text, folderLayer + 1);
				}
			}
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_ReadImageFail"), MessageIcons.Error);
			LogHelper.Error("Message:" + ex2.Message + "StackTrace:" + ex2.StackTrace);
		}
	}

	/// <summary>
	/// 添加图像至图像列表
	/// </summary>
	/// <param name="strResult">图像文件路径</param>
	private bool AddImageToList(string strResult)
	{
		if (string.IsNullOrEmpty(strResult))
		{
			return false;
		}
		if (ImageList.FirstOrDefault((ImageEntity x) => x.ImagePath == strResult) == null)
		{
			ImageList.Add(new ImageEntity
			{
				ImagePath = strResult
			});
		}
		return true;
	}

	/// <summary>
	/// 添加文件夹按钮响应
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void BtnImageAddFolder_Click(object sender, RoutedEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if (Islocal)
		{
			isWindowsPicture = true;
			CommonOpenFileDialog val = new CommonOpenFileDialog();
			val.IsFolderPicker = true;
			val.Multiselect = false;
			CommonFileDialogResult val2 = ((CommonFileDialog)val).ShowDialog();
			try
			{
				if ((int)val2 != 2)
				{
					string dir = ((CommonFileDialog)val).FileName.Trim();
					AddImageByDir(dir);
					UpdateImageListSource();
				}
			}
			catch
			{
			}
			finally
			{
				((CommonFileDialog)val).Dispose();
			}
		}
		(GetRoot()?.FindBaseNodeByName("CurrentImagePath") as ButtonSelecter_ImageList).FreshImageListFlag++;
	}

	protected void LocalImageFolder_Click(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		isWindowsPicture = true;
		CommonOpenFileDialog val = new CommonOpenFileDialog();
		val.IsFolderPicker = true;
		val.Multiselect = false;
		CommonFileDialogResult val2 = ((CommonFileDialog)val).ShowDialog();
		try
		{
			if ((int)val2 != 2)
			{
				string dir = ((CommonFileDialog)val).FileName.Trim();
				AddImageByDir(dir);
				UpdateImageListSource();
			}
		}
		catch
		{
		}
		finally
		{
			((CommonFileDialog)val).Dispose();
		}
	}

	/// <summary>
	/// 获取当前文件夹下所有文件（夹）集合字符串信息
	/// </summary>
	/// <param name="fileName"></param>
	/// <returns></returns>
	protected string GetFiles(string fileName)
	{
		int nDataLength = 0;
		byte[] dataByte = new byte[0];
		string empty = string.Empty;
		bool flag = ServerSDKAPI.FtpRemoteList(CSevObjectBase.mhandle, fileName, ref nDataLength, ref dataByte);
		if (!flag && nDataLength > 0)
		{
			dataByte = new byte[nDataLength];
			flag = ServerSDKAPI.FtpRemoteList(CSevObjectBase.mhandle, fileName, ref nDataLength, ref dataByte);
		}
		if (flag)
		{
			return Encoding.UTF8.GetString(dataByte);
		}
		return string.Empty;
	}

	protected void LinuxImageFolder_Click(object sender, RoutedEventArgs e)
	{
		isWindowsPicture = false;
		List<string> list = new List<string>();
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() != true)
		{
			return;
		}
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "ModifyConfig"
		}, AppLocalizationService.GetLang("修改配置") + ": " + GetSevModule().Name);
		byte[] value = new byte[4];
		try
		{
			((IUserBytesData)GetSevModule().Params)["UseModel"] = value;
		}
		catch (Exception)
		{
			return;
		}
		try
		{
			string text = folderBrowserDialog.FilePath.Trim();
			string text2 = "";
			text2 = ((!(text.Substring(0, 21) == "/root/vmtempfiles/ftp")) ? (text + "//") : (text.Remove(0, 21) + "//"));
			ImvsSdkDefine.FTP_REMOTE_FILE_LIST_INFO ftpFileInfo = default;
			if (ServerSDKAPI.FtpRemoteFileList(CSevObjectBase.mhandle, text2, ref ftpFileInfo))
			{
				for (int i = 0; i < ftpFileInfo.FileNum; i++)
				{
					ImvsSdkDefine.FTP_REMOTE_FILE_INFO fTP_REMOTE_FILE_INFO = (ImvsSdkDefine.FTP_REMOTE_FILE_INFO)Marshal.PtrToStructure(ftpFileInfo.FTPFileInfos + i * Marshal.SizeOf(typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO)), typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO));
					string text3 = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FileName).TrimEnd(default(char));
					string text4 = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FileTime).TrimEnd(default(char));
					string text5 = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FilePermission).TrimEnd(default(char));
					if (text5.StartsWith("d"))
					{
						string strRemoteDir = text.Remove(0, 21) + "/" + text3 + "//";
						ImvsSdkDefine.FTP_REMOTE_FILE_LIST_INFO ftpFileInfo2 = default;
						if (ServerSDKAPI.FtpRemoteFileList(CSevObjectBase.mhandle, strRemoteDir, ref ftpFileInfo2))
						{
							for (int j = 0; j < ftpFileInfo2.FileNum; j++)
							{
								ImvsSdkDefine.FTP_REMOTE_FILE_INFO fTP_REMOTE_FILE_INFO2 = (ImvsSdkDefine.FTP_REMOTE_FILE_INFO)Marshal.PtrToStructure(ftpFileInfo2.FTPFileInfos + j * Marshal.SizeOf(typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO)), typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO));
								string text6 = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO2.FileName).TrimEnd(default(char));
								string item = text3 + "/" + text6;
								list.Add(item);
							}
						}
						if (IntPtr.Zero != ftpFileInfo2.FTPFileInfos)
						{
							Marshal.FreeHGlobal(ftpFileInfo2.FTPFileInfos);
							ftpFileInfo2.FTPFileInfos = IntPtr.Zero;
						}
					}
					else
					{
						list.Add(text3);
					}
				}
				foreach (string item2 in list)
				{
					string text7 = item2.Split('.').LastOrDefault().ToUpper();
					if (!(text7 != "JPG") || !(text7 != "JPEG") || !(text7 != "BMP") || !(text7 != "PNG") || !(text7 != "TIF") || !(text7 != "TIFF"))
					{
						string fileName = text + "/" + item2;
						if (!AddImage(fileName, ""))
						{
							break;
						}
					}
				}
				UpdateImageListSource();
			}
			if (IntPtr.Zero != ftpFileInfo.FTPFileInfos)
			{
				Marshal.FreeHGlobal(ftpFileInfo.FTPFileInfos);
				ftpFileInfo.FTPFileInfos = IntPtr.Zero;
			}
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), AppLocalizationService.GetLang("Lang_ReadImageFail"), MessageIcons.Error);
			LogHelper.Error("Message:" + ex2.Message + "StackTrace:" + ex2.StackTrace);
		}
	}

	/// <summary>
	/// 耗时操作同时处理界面事件
	/// </summary>
	public void DoEvents()
	{
		DispatcherFrame dispatcherFrame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (DispatcherOperationCallback)((object f) =>
		{
			((DispatcherFrame)f).Continue = false;
			return (object)null;
		}), dispatcherFrame);
		Dispatcher.PushFrame(dispatcherFrame);
	}

	/// <summary>
	/// 判断子控件是否在父控件中可见
	/// </summary>
	/// <param name="child">子控件</param>
	/// <param name="parent">父控件</param>
	/// <returns></returns>
	private bool IsChildVisibleInParent(FrameworkElement child, FrameworkElement parent)
	{
		Rect rect = child.TransformToAncestor(parent)?.TransformBounds(new Rect(new Point(0.0, 0.0), child.RenderSize)) ?? new Rect(new Point(0.0, 0.0), child.RenderSize);
		return new Rect(new Point(0.0, 0.0), parent.RenderSize).IntersectsWith(rect);
	}

	/// <summary>
	/// 界面刷新图像源列表
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	public void InterfaceUpdateImageList(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			ImageList.Clear();
			if (GetRoot()?.FindBaseNodeByName("AutoPlay") is SunEyeVision.XmlParser.ParamTab.Boolean boolean)
			{
				boolean.CurValueA = Convert.ToBoolean(((IUserStringData)GetSevModule().Params)["AutoPlay"]);
			}
		});
		RefreshImageList();
	}

	/// <summary>
	/// 更新当前图像列表的缩略图
	/// </summary>
	private void UpdateImageListSource()
	{
		try
		{
			int num = curScrollOffset;
			int num2 = num + (int)Math.Ceiling(curActualWidth / 76.0);
			if (num2 > ImageList.Count)
			{
				num2 = ImageList.Count;
			}
			LogHelper.Info($"startIndex={num},endIndex={num2},ImageList.Count={ImageList.Count}");
			for (int i = num; i < num2; i++)
			{
				lock (mutexrefreshImageThread)
				{
					if (dataNumForReceiveStore < maxStoreLen)
					{
						forReceiveStore[dataNumForReceiveStore] = i;
						dataNumForReceiveStore++;
					}
				}
			}
			NotifyPropertyChanged("ImageCount");
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
		}
	}

	private void LoadThumbnailImage(int index)
	{
		try
		{
			LogHelper.Info($"LoadThumbnailImage:{index}");
			int num = curScrollOffset;
			int num2 = num + (int)Math.Ceiling(curActualWidth / 76.0);
			LogHelper.Info($"index={index},startIndex={num},endIndex={num2},ImageList.Count={ImageList.Count}");
			if (index < num || index >= num2 || index >= ImageList.Count)
			{
				return;
			}
			ImageEntity imageEntity = ImageList[index];
			if (imageEntity == null || imageEntity.ImageSource != null)
			{
				return;
			}
			ImageData imageData = null;
			if (Islocal)
			{
				// 原件这里走 ImageData.GetImageDataFromFile（依赖 MVD 原生 SDK，缺运行时时只返回 null，
				// 缩略图就整排黑块）；缩略图只是普通位图，改用 WPF 解码这条纯托管路径。
				imageData = ((!(Path.GetExtension(imageEntity.ImagePath)?.ToLower() == ".raw")) ? ImageData.GetImageDataFromFileByWpf(imageEntity.ImagePath, 72, 52) : ImageData.GetImageDataFrom3DFile(imageEntity.ImagePath, 72, 52));
				if (imageData != null)
				{
					LogHelper.Info("缩略图解码成功:" + imageEntity.ImagePath);
					imageEntity.ImageSource = imageData;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
		}
	}

	/// <summary>
	/// 图像列表选项改变响应
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void lst_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		CurImageIndexT = CurSelectedIndex + 1;
		if (0 > CurImageIndex || !needSelectionTrigger || GetSevModule() == null)
		{
			return;
		}
		bool flag = GetRoot()?.FindBaseNodeByName("AutoPlay") is SunEyeVision.XmlParser.ParamTab.Boolean boolean && boolean.CurValueA;
		if (!(GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList))
		{
			return;
		}
		try
		{
			if (buttonSelecter_ImageList.SelectEnable && !ImageList[CurImageIndex].IsCheck)
			{
				GetModuleSel();
			}
			List<ImageEntity> list = (buttonSelecter_ImageList.SelectEnable ? ImageList.Where((ImageEntity p) => p.IsCheck).ToList() : ImageList.ToList());
			int num = list.IndexOf(ImageList[CurImageIndex]);
			int index = ((num == 0) ? (list.Count - 1) : (num - 1));
			string value = (flag ? list[index].ImagePath : list[num].ImagePath);
			((IUserStringData)GetSevModule().Params)["CurrentImagePath"] = value;
			SevProcedure sevProcedure = (GetSevModule() as SevModule).Root;
			if (sevProcedure != null && !sevProcedure.IsVirtual)
			{
				string workStateInfo = "";
				if (!sevProcedure.RunCheck(ref workStateInfo))
				{
					string strMsg = sevProcedure.Name + ":" + workStateInfo;
					SevMessageBox.Show(strMsg, MessageIcons.Error);
				}
				else
				{
					sevProcedure.Run(null, bIsWait: false);
				}
			}
		}
		catch (SevCoreException ex)
		{
			string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			SunEyeVision.Log.LogHelper.Error($"缩略图执行失败：错误码={ex.errorCode} 文案={errorInfo}");
			SevMessageBox.Show(errorInfo, MessageIcons.Error);
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error($"缩略图执行异常：{ex.GetType().Name} {ex.Message}");
		}
	}

	/// <summary>
	/// <c>CurImagePath</c> 端口值更新：把参数值（图片名来源）与缩略图选中项一起刷到本轮真实路径。
	/// 只走这条轻量路径，不做整表刷新——整表刷新会重建 ImageViewList 并清空大图数据源。
	/// </summary>
	private void OnCurImagePathValueChanged(object sender, EventArgs e)
	{
		if (Dispatcher == null || Dispatcher.HasShutdownStarted)
		{
			return;
		}
		Dispatcher.BeginInvoke(new Action(delegate
		{
			try
			{
				if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList selector)
				{
					object obj = ((GetSevModule() as SevModule)?["CurImagePath.Value"] as Array)?.GetValue(0);
					if (obj is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX stringValue
						&& !string.IsNullOrEmpty(stringValue.strValue)
						&& selector.CurValueA != stringValue.strValue)
					{
						selector.CurValueA = stringValue.strValue;
					}
				}
				GetModuleSel();
			}
			catch (Exception ex)
			{
				LogHelper.Error("图像刷新错误OnCurImagePathValueChanged():" + ex.Message);
			}
		}));
	}

	public void OnPreduceResultCallBackArrived(object sender, EventArgs e)
	{
		if (!(e is ValueEventArgs { Value: var value }) || !(value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS { nWorkStatus: 0u, nExecuteCount: >0u }))
		{
			return;
		}
		Task.Run(() =>
		{
			if (e is ValueEventArgs)
			{
				DoRefreshLocalImage();
			}
		});
	}

	private void DoRefreshLocalImage()
	{
		try
		{
			if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList)
			{
				string curValueA = null;
				object obj = ((GetSevModule() as SevModule)?["CurImagePath.Value"] as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)
				{
					curValueA = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)obj).strValue;
				}
				buttonSelecter_ImageList.CurValueA = curValueA;
			}
			if (GetRoot()?.FindBaseNodeByName("RefreshImage") is SunEyeVision.XmlParser.ParamTab.Boolean { CustomVisibleA: not false, CurValueA: not false } && needReflashImages)
			{
				RefreshImageList();
			}
			needReflashImages = false;
		}
		catch (Exception ex)
		{
			LogHelper.Error("图像刷新错误DoRefreshLocalImage():" + ex.Message);
		}
	}

	protected void lst_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		try
		{
			if (!(sender is ListBox listBox))
			{
				return;
			}
			int num = (int)e.HorizontalOffset;
			double actualWidth = listBox.ActualWidth;
			if (num != curScrollOffset || actualWidth != curActualWidth)
			{
				int num2 = num + (int)Math.Ceiling(actualWidth / 76.0);
				if (num2 > ImageList.Count)
				{
					num2 = ImageList.Count;
				}
				LogHelper.Info($"startIndex={num},endIndex={num2},ImageList.Count={ImageList.Count}");
				for (int i = 0; i < ImageList.Count; i++)
				{
					if (i >= num && i < num2)
					{
						lock (mutexrefreshImageThread)
						{
							if (dataNumForReceiveStore < maxStoreLen)
							{
								forReceiveStore[dataNumForReceiveStore] = i;
								dataNumForReceiveStore++;
							}
						}
					}
					else if (i >= num2 || i < num)
					{
						ImageList[i].ImageSource = null;
					}
				}
				curScrollOffset = (int)e.HorizontalOffset;
				curActualWidth = listBox.ActualWidth;
			}
			if (scrollViewer == null)
			{
				ScrollViewer child = SunEyeVision.UIHelper.Extern.UIHelper.GetChild<ScrollViewer>(this);
				if (child != null)
				{
					scrollViewer = child;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
		}
	}

	private void JudgeDrage(DragEventArgs e)
	{
		Array array = (Array)(e.Data?.GetData(DataFormats.FileDrop));
		if (array == null)
		{
			return;
		}
		foreach (object item in array)
		{
			string path = item.ToString();
			string text = Path.GetExtension(path).ToLower();
			if (!File.Exists(path) || (text != ".bmp" && text != ".jpeg" && text != ".jpg" && text != ".png" && text != ".tif" && text != ".tiff"))
			{
				e.Effects = DragDropEffects.None;
				e.Handled = true;
				break;
			}
		}
	}

	protected void lst_DragEnter(object sender, DragEventArgs e)
	{
		JudgeDrage(e);
	}

	protected void lst_DragOver(object sender, DragEventArgs e)
	{
		JudgeDrage(e);
	}

	protected void lst_Drop(object sender, DragEventArgs e)
	{
		Array array = (Array)(e.Data?.GetData(DataFormats.FileDrop));
		if (array == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (object item in array)
		{
			list.Add(item.ToString());
		}
		DoAddImages(list.ToArray());
	}

	protected void ImagePanel_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		ImageListPanelBase imageListPanelBase = sender as ImageListPanelBase;
		ButtonSelecter_ImageList buttonSelecter_ImageList = e.OldValue as ButtonSelecter_ImageList;
		ButtonSelecter_ImageList buttonSelecter_ImageList2 = e.NewValue as ButtonSelecter_ImageList;
		ISevModule sevModule = (buttonSelecter_ImageList?.GetTopBaseNode() as AlgorithmTabRoot)?.Owner as ISevModule;
		ISevModule sevModule2 = (buttonSelecter_ImageList2?.GetTopBaseNode() as AlgorithmTabRoot)?.Owner as ISevModule;
		if (imageListPanelBase == null)
		{
			return;
		}
		if (sevModule != null)
		{
			sevModule.SubscribeCount--;
			if (sevModule.Root != null)
			{
				WeakEventManager<ISevProcedure, EventArgs>.RemoveHandler(sevModule.Root as ISevProcedure, "OnWorkEndStatusCallBack", OnPreduceResultCallBackArrived);
			}
			WeakEventManager<IImageSourceNode, EventArgs>.RemoveHandler(sevModule2 as IImageSourceNode, "ModelChanged", InterfaceUpdateImageList);
			if (curImagePathIO != null)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(curImagePathIO, "ValueChanged", OnCurImagePathValueChanged);
				curImagePathIO = null;
			}
			ChangeShadowDataSource(null);
			if (IsSubscribeFolderMode is NameValueItem nameValueItem)
			{
				nameValueItem.OnCurValueChanged -= OnSubscribeFolderModeChanged;
			}
			_IsSubscribeFolderMode = null;
			OwnerModule = null;
			root = null;
		}
		ImageList.Clear();
		if (sevModule2 != null)
		{
			sevModule2.SubscribeCount++;
			root = buttonSelecter_ImageList2.GetTopBaseNode() as AlgorithmTabRoot;
			if (sevModule2.Root != null)
			{
				WeakEventManager<ISevProcedure, EventArgs>.AddHandler(sevModule2.Root as ISevProcedure, "OnWorkEndStatusCallBack", OnPreduceResultCallBackArrived);
			}
			WeakEventManager<IImageSourceNode, EventArgs>.AddHandler(sevModule2 as IImageSourceNode, "ModelChanged", InterfaceUpdateImageList);
			if (sevModule2 is SevModule sevSourceModule)
			{
				curImagePathIO = sevSourceModule.Outputs.GetIO("CurImagePath");
				if (curImagePathIO != null)
				{
					WeakEventManager<ISevIO, EventArgs>.AddHandler(curImagePathIO, "ValueChanged", OnCurImagePathValueChanged);
				}
			}
			ISevModuleSet sevModuleSet = sevModule2.Root;
			if (sevModuleSet != null)
			{
				ChangeShadowDataSource(sevModuleSet);
			}
		}
		RefreshImageList();
		NotifyPropertyChanged("IsSubscribeFolderMode");
	}

	protected virtual void ChangeShadowDataSource(object source)
	{
	}

	protected void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox { Tag: ImageEntity tag } && needSetSelectImage)
		{
			ChangedExecutePic(tag);
		}
	}

	protected void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (!IsSelectMode || !(sender is Grid { DataContext: ImageEntity dataContext }) || e.ChangedButton != MouseButton.Left)
		{
			return;
		}
		if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
		{
			dataContext.IsCheck = !dataContext.IsCheck;
			ChangedExecutePic(dataContext);
			e.Handled = true;
		}
		else
		{
			if (CurImageIndex < 0 || (!Keyboard.IsKeyDown(Key.LeftShift) && !Keyboard.IsKeyDown(Key.RightShift)))
			{
				return;
			}
			int val = ImageList.IndexOf(dataContext);
			int num = Math.Min(CurImageIndex, val);
			int num2 = Math.Max(CurImageIndex, val);
			if (num2 <= num)
			{
				return;
			}
			for (int i = 0; i < ImageList.Count; i++)
			{
				if (i < num || i > num2)
				{
					if (ImageList[i].IsCheck)
					{
						ImageList[i].IsCheck = false;
						ChangedExecutePic(ImageList[i]);
					}
				}
				else if (!ImageList[i].IsCheck)
				{
					ImageList[i].IsCheck = true;
					ChangedExecutePic(ImageList[i]);
				}
			}
			e.Handled = true;
		}
	}

	/// <summary>
	/// 重新下发待执行图像列表
	/// </summary>
	/// <param name="image"></param>
	private void ChangedExecutePic(ImageEntity image)
	{
		try
		{
			if (image.IsCheck)
			{
				((IUserStringData)GetSevModule().Params)["SelectExecutePic"] = image.ImagePath;
			}
			else
			{
				((IUserStringData)GetSevModule().Params)["CancelExecutePic"] = image.ImagePath;
			}
			OnExcuteTypeParamChanged();
		}
		catch (Exception ex)
		{
			string text = ex.Message;
			if (ex is SevCoreException ex2)
			{
				text = ErrorCodeInfo.GetErrorInfo(ex2.errorCode);
			}
			SevMessageBox.Show(text, MessageIcons.Error);
			LogHelper.Error(text);
		}
	}

	/// <summary>
	/// 获取当前是否选中模式，若是则获取选中项
	/// </summary>
	public void GetModuleSelectMode()
	{
		needSetSelectImage = false;
		try
		{
			if (!(DataContext is ButtonSelecter_ImageList { SelectEnable: not false }))
			{
				return;
			}
			string[] array = ((IUserStringData)GetSevModule().Params)["GetAllExecutePic"]?.Split('|');
			if (array == null || array.Length == 0)
			{
				return;
			}
			foreach (ImageEntity image in ImageList)
			{
				if (array.Contains(image.ImagePath))
				{
					image.IsCheck = true;
				}
				else
				{
					image.IsCheck = false;
				}
			}
		}
		catch (Exception ex)
		{
			string text = ex.Message;
			if (ex is SevCoreException ex2)
			{
				text = ErrorCodeInfo.GetErrorInfo(ex2.errorCode);
			}
			LogHelper.Error("刷新选中模式失败：" + text);
		}
		finally
		{
			needSetSelectImage = true;
		}
	}

	protected void FirstImage_Click(object sender, RoutedEventArgs e)
	{
		if (ImageList.Count == 0)
		{
			return;
		}
		if (IsSelectMode)
		{
			List<ImageEntity> list = ImageList.Where((ImageEntity p) => p.IsCheck).ToList();
			if (list.Count == 0)
			{
				return;
			}
			if (GetRoot()?.FindBaseNodeByName("AutoPlay") is SunEyeVision.XmlParser.ParamTab.Boolean boolean)
			{
				if (!boolean.CurValue)
				{
					((IUserStringData)GetSevModule().Params)["CurrentImagePath"] = list[0].ImagePath;
					if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList)
					{
						buttonSelecter_ImageList.CurValueA = list[0].ImagePath;
					}
				}
				else if (boolean.CurValue)
				{
					((IUserStringData)GetSevModule().Params)["CurrentImagePath"] = list[list.Count - 1].ImagePath;
					if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList2)
					{
						buttonSelecter_ImageList2.CurValueA = list[list.Count - 1].ImagePath;
					}
				}
			}
		}
		else if (GetRoot()?.FindBaseNodeByName("AutoPlay") is SunEyeVision.XmlParser.ParamTab.Boolean boolean2)
		{
			if (!boolean2.CurValue)
			{
				((IUserStringData)GetSevModule().Params)["CurrentImagePath"] = ImageList[0].ImagePath;
				if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList3)
				{
					buttonSelecter_ImageList3.CurValueA = ImageList[0].ImagePath;
				}
			}
			else if (boolean2.CurValue)
			{
				((IUserStringData)GetSevModule().Params)["CurrentImagePath"] = ImageList[ImageCount - 1].ImagePath;
				if (GetRoot()?.FindBaseNodeByName("CurrentImagePath") is ButtonSelecter_ImageList buttonSelecter_ImageList4)
				{
					buttonSelecter_ImageList4.CurValueA = ImageList[ImageCount - 1].ImagePath;
				}
			}
		}
		IsReturnFirstForce = true;
		Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
		{
			scrollViewer?.ScrollToLeftEnd();
		}));
	}

	protected void MenuItem_Click(object sender, RoutedEventArgs e)
	{
		string imagePath = ImageList[CurImageIndex].ImagePath;
		if (Directory.Exists(imagePath))
		{
			Process.Start("Explorer.exe", "/select," + imagePath);
			return;
		}
		IntPtr intPtr = ILCreateFromPathW(imagePath);
		if (!(intPtr != IntPtr.Zero))
		{
			return;
		}
		try
		{
			Marshal.ThrowExceptionForHR(SHOpenFolderAndSelectItems(intPtr, 0u, IntPtr.Zero, 0u));
		}
		finally
		{
			ILFree(intPtr);
		}
	}

	/// <summary>
	/// 3D新增，导入RP文件夹
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	protected void BtnImageAddRpFolder_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		CommonOpenFileDialog val = new CommonOpenFileDialog();
		val.IsFolderPicker = true;
		val.Multiselect = false;
		CommonFileDialogResult val2 = ((CommonFileDialog)val).ShowDialog();
		try
		{
			if ((int)val2 == 2)
			{
				return;
			}
			string value = ((CommonFileDialog)val).FileName.Trim();
			try
			{
				((IUserStringData)GetSevModule().Params)["AddRpDir"] = value;
				string text = ((IUserStringData)GetSevModule().Params)["RpRawDir"];
				if (Directory.Exists(text))
				{
					AddImageByDir(text);
					UpdateImageListSource();
				}
			}
			catch (SevCoreException ex)
			{
				string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImageAdd"), text2, MessageIcons.Error);
			}
		}
		catch
		{
		}
		finally
		{
			((CommonFileDialog)val).Dispose();
		}
	}
}
