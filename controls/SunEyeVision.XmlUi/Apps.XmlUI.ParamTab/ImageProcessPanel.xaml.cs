using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 图像合成工具「运行参数 / 处理列表」面板。
///
/// 原厂：<c>IMVSImageCombineProcessModuControl.ImageProcessPanel</c>
/// （artifacts/decomp/combine/ctrl/IMVSImageCombineProcessModuControl/ImageProcessPanel.xaml.cs:19-398，
/// 界面 artifacts/decomp/combine/ctrl/IMVSImageCombineProcessModuControl/ImageProcessPanel.xaml:1-312）。
///
/// 面板不逐个参数散存：整条处理链按原厂 <c>IMAGEPROCESS_COMBINATION_INFO</c> 字节布局
/// 存进模块参数的 <c>IUserBytesData["ImageProcessInfo"]</c>，同时把当前选中的行号写进
/// <c>IUserStringData["ProcedureImageIndex"]</c>（决定执行结果发布哪一步的输出图）。
///
/// 直接实现 <see cref="INotifyPropertyChanged"/>：<see cref="UserControl"/> 不能改继承基类，
/// 与原厂逐属性通知保持一致。
/// </summary>
public partial class ImageProcessPanel : UserControl, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	/// <summary>整条处理链在模块参数里的键（原厂 <c>GetSetData</c>）。</summary>
	private const string PROCESS_INFO_KEY = "ImageProcessInfo";

	/// <summary>当前选中行号在模块参数里的键（决定结果图取哪一步输出）。</summary>
	private const string PROCEDURE_IMAGE_INDEX_KEY = "ProcedureImageIndex";

	private readonly int _dataLen = Marshal.SizeOf<IMAGEPROCESS_COMBINATION_INFO>();

	private readonly int _stepLen = Marshal.SizeOf<IMAGEPROCESS_SINGLE_INFO>();

	private readonly int _headerLen = Marshal.OffsetOf<IMAGEPROCESS_COMBINATION_INFO>(nameof(IMAGEPROCESS_COMBINATION_INFO.stProcessInfo)).ToInt32();

	private ObservableCollection<ImageProcessItem> _items;

	private string[] _operators;

	private IParamsConfig _param;

	private AlgorithmTabRoot _root;

	/// <summary>
	/// 封送布局守护：与原厂控件程序集实测值不一致时立即报错，避免悄悄写出错位字节。
	/// </summary>
	static ImageProcessPanel()
	{
		int paramLen = Marshal.SizeOf<IMAGEPROCESS_PARAM_INFO>();
		int stepLen = Marshal.SizeOf<IMAGEPROCESS_SINGLE_INFO>();
		int chainLen = Marshal.SizeOf<IMAGEPROCESS_COMBINATION_INFO>();
		int paramOffset = Marshal.OffsetOf<IMAGEPROCESS_SINGLE_INFO>(nameof(IMAGEPROCESS_SINGLE_INFO.stParamInfo)).ToInt32();
		int enabledOffset = Marshal.OffsetOf<IMAGEPROCESS_SINGLE_INFO>(nameof(IMAGEPROCESS_SINGLE_INFO.bEnabled)).ToInt32();
		if (paramLen != 0x24 || stepLen != 0x49C || chainLen != 0x9394 || paramOffset != 8 || enabledOffset != 0x488)
		{
			throw new InvalidOperationException(
				$"图像合成参数布局与原厂不符：PARAM={paramLen}(0x{paramLen:X})、STEP={stepLen}(0x{stepLen:X})、"
				+ $"CHAIN={chainLen}(0x{chainLen:X})、stParamInfo={paramOffset}、bEnabled={enabledOffset}；"
				+ "原厂实测为 0x24 / 0x49C / 0x9394 / 8 / 0x488。");
		}
	}

	public static readonly DependencyProperty ParentNodeProperty = DependencyProperty.Register(
		"ParentNode", typeof(object), typeof(ImageProcessPanel), new PropertyMetadata(null));

	/// <summary>参数页数据源（原厂 <c>Param</c>）：<c>AlgorithmTabRoot.UserStringData</c>。</summary>
	public IParamsConfig Param
	{
		get
		{
			if (_param != null)
			{
				return _param;
			}
			if (!(ParentNode is NameValueItem nameValueItem))
			{
				return null;
			}
			if (nameValueItem.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				_param = algorithmTabRoot.UserStringData;
			}
			return _param;
		}
	}

	/// <summary>参数页根节点（原厂 <c>Root</c>）：全部算法类别都挂在它的「运行参数」页签下。</summary>
	public AlgorithmTabRoot Root
	{
		get
		{
			if (_root != null)
			{
				return _root;
			}
			if (!(ParentNode is NameValueItem nameValueItem))
			{
				return null;
			}
			_root = nameValueItem.GetTopBaseNode() as AlgorithmTabRoot;
			return _root;
		}
	}

	/// <summary>已添加的处理步骤，界面列表直接绑定它。</summary>
	public ObservableCollection<ImageProcessItem> Items
	{
		get
		{
			return _items;
		}
		set
		{
			_items = value;
			OnPropertyChanged("Items");
		}
	}

	/// <summary>「添加」弹出菜单里的类别名（本地化后的「运行参数」页签各分组标题）。</summary>
	public string[] Operators
	{
		get
		{
			return _operators;
		}
		set
		{
			_operators = value;
			OnPropertyChanged("Operators");
		}
	}

	public object ParentNode
	{
		get
		{
			return GetValue(ParentNodeProperty);
		}
		set
		{
			SetValue(ParentNodeProperty, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ImageProcessPanel()
	{
		InitializeComponent();
		Items = new ObservableCollection<ImageProcessItem>();
		bool initial = false;
		Loaded += (object s, RoutedEventArgs e) =>
		{
			if (!initial)
			{
				if (Param != null)
				{
					GetData();
					if (Root != null)
					{
						Tab tab = Root.Tabs.OfType<Tab>().FirstOrDefault(p => p.NameA == "运行参数" || p.NameA == "Tab_Run Params");
						if (tab != null)
						{
							Operators = (from p in tab.Categorys.OfType<Category>()
								where !(p is CategoryNoHead)
								select AppLocalizationService.GetLang(p.Name)).ToArray();
						}
					}
				}
				WeakEventManager<ObservableCollection<ImageProcessItem>, NotifyCollectionChangedEventArgs>.AddHandler(
					Items, "CollectionChanged", OnCollectionChanged);
				initial = true;
			}
		};
	}

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	/// <summary>按类别名复制一个尚未填值的新类别（「添加」菜单点击后使用）。</summary>
	private ImageProcessCategory Clone(string categoryname)
	{
		Tab tab = GetRunParamsTab();
		if (tab == null)
		{
			return null;
		}
		ImageProcessCategory source = tab.Categorys.OfType<ImageProcessCategory>()
			.FirstOrDefault(p => AppLocalizationService.GetLang(p.Name) == categoryname || p.Name == categoryname);
		if (source == null)
		{
			return null;
		}
		ImageProcessCategory clone = source.Clone<ImageProcessCategory>();
		if (clone != null)
		{
			clone.SetParentNode(source.GetParentNode());
			foreach (NameValueItem item in clone.ItemsA.OfType<NameValueItem>())
			{
				item.XmlLoadedTask();
				item.NotifyTrigger();
			}
		}
		return clone;
	}

	/// <summary>在给定类别里按算法索引（十六进制串）找到参数项。</summary>
	private static NameValueItem GetNameValueItem(Category category, int algIndex)
	{
		return ((ImageProcessCategory)category).GetNameValueItems()
			.FirstOrDefault(p => Convert.ToInt32(p.AlgorithmIndex, 16) == algIndex);
	}

	/// <summary>
	/// 由序列化出来的一个步骤重建类别实例并回填参数值（原厂 <c>CreatCategory</c>）。
	/// </summary>
	private ImageProcessCategory CreatCategory(IMAGEPROCESS_SINGLE_INFO singleInfo)
	{
		if (singleInfo.nParamCount < 0 || singleInfo.nParamCount > ImageProcessLayout.MaxParamsPerStep)
		{
			throw new InvalidOperationException(
				$"图像合成步骤参数个数 {singleInfo.nParamCount} 超出原厂允许范围 0..{ImageProcessLayout.MaxParamsPerStep}（stParamInfo[32]）。");
		}
		Tab tab = GetRunParamsTab();
		if (tab == null)
		{
			return null;
		}
		ImageProcessCategory source = tab.Categorys.OfType<ImageProcessCategory>()
			.FirstOrDefault(p => p.TypeIndex == singleInfo.nTypeIndex);
		if (source == null)
		{
			return null;
		}
		ImageProcessCategory category = source.Clone<ImageProcessCategory>();
		if (category == null)
		{
			return null;
		}
		category.SetParentNode(source.GetParentNode());
		foreach (NameValueItem item in category.ItemsA.OfType<NameValueItem>())
		{
			item.XmlLoadedTask();
			item.NotifyTrigger();
		}
		for (int i = 0; i < singleInfo.nParamCount; i++)
		{
			IMAGEPROCESS_PARAM_INFO paramInfo = singleInfo.stParamInfo[i];
			NameValueItem nameValueItem = GetNameValueItem(category, paramInfo.nAlgorithmIndex);
			if (nameValueItem == null)
			{
				continue;
			}
			if (nameValueItem is Integer integer)
			{
				integer.CurValueA = int.Parse(paramInfo.chszValue);
			}
			else if (nameValueItem is Float real)
			{
				real.CurValueA = double.Parse(paramInfo.chszValue);
			}
			else if (nameValueItem is Enumeration enumeration)
			{
				enumeration.CurValueA = int.Parse(paramInfo.chszValue);
			}
		}
		return category;
	}

	private Tab GetRunParamsTab()
	{
		if (Param == null || Root == null)
		{
			return null;
		}
		return Root.Tabs.OfType<Tab>().FirstOrDefault(p => p.NameA == "运行参数" || p.NameA == "Tab_Run Params");
	}

	private void ImageProcessItemChanged(object sender, EventArgs e)
	{
		SetData();
		DoSelectChanged();
		(ParentNode as IRunService)?.PreExecuteRun();
	}

	/// <summary>
	/// 从 <c>ImageProcessInfo</c> 还原处理列表（原厂 <c>GetData</c>）。
	/// 按步骤读取而不是整块 <c>PtrToStructure</c>：原厂参数可能只写入了实际步骤数对应的长度，
	/// 整块封送会读到未写入区域；长度或步骤数越界直接报错，不静默截断。
	/// </summary>
	private void GetData()
	{
		if (Param == null)
		{
			return;
		}
		byte[] array = ((IUserBytesData)Param)[PROCESS_INFO_KEY];
		if (array == null || array.Length == 0)
		{
			return;
		}
		if (array.Length < _headerLen)
		{
			throw new InvalidOperationException(
				$"图像合成参数 {PROCESS_INFO_KEY} 长度 {array.Length} 不足组合信息头 {_headerLen} 字节。");
		}
		IntPtr ptr = Marshal.AllocHGlobal(array.Length);
		try
		{
			Marshal.Copy(array, 0, ptr, array.Length);
			int processCount = Marshal.ReadInt32(ptr);
			if (processCount < 0 || processCount > ImageProcessLayout.MaxSteps)
			{
				throw new InvalidOperationException(
					$"图像合成参数 {PROCESS_INFO_KEY} 的处理步骤数 {processCount} 超出原厂允许范围 0..{ImageProcessLayout.MaxSteps}。");
			}
			int required = _headerLen + processCount * _stepLen;
			if (array.Length < required)
			{
				throw new InvalidOperationException(
					$"图像合成参数 {PROCESS_INFO_KEY} 长度 {array.Length} 不足 {processCount} 个步骤所需的 {required} 字节。");
			}
			for (int i = 0; i < processCount; i++)
			{
				IMAGEPROCESS_SINGLE_INFO singleInfo = Marshal.PtrToStructure<IMAGEPROCESS_SINGLE_INFO>(
					IntPtr.Add(ptr, _headerLen + i * _stepLen));
				ImageProcessCategory category = CreatCategory(singleInfo);
				if (category != null)
				{
					ImageProcessItem imageProcessItem = new ImageProcessItem();
					imageProcessItem.Name = category.Name;
					imageProcessItem.Enable = singleInfo.bEnabled;
					imageProcessItem.Init(category, Items);
					WeakEventManager<ImageProcessItem, EventArgs>.AddHandler(
						imageProcessItem, nameof(ImageProcessItem.ValueChanged), ImageProcessItemChanged);
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(ptr);
		}
	}

	/// <summary>把当前处理列表写回 <c>ImageProcessInfo</c>（原厂 <c>SetData</c>）。</summary>
	private void SetData()
	{
		if (Param == null)
		{
			return;
		}
		IMAGEPROCESS_SINGLE_INFO[] steps = Items.Select(p => p.IMAGEPROCESS_SINGLE_INFO).ToArray();
		IMAGEPROCESS_COMBINATION_INFO structure = new IMAGEPROCESS_COMBINATION_INFO
		{
			nProcessCount = steps.Length,
			stProcessInfo = new IMAGEPROCESS_SINGLE_INFO[ImageProcessLayout.MaxSteps],
			nReserved = new int[4]
		};
		Array.Copy(steps, structure.stProcessInfo, steps.Length);
		IntPtr ptr = Marshal.AllocHGlobal(_dataLen);
		try
		{
			Marshal.StructureToPtr(structure, ptr, fDeleteOld: false);
			byte[] bytes = new byte[_dataLen];
			Marshal.Copy(ptr, bytes, 0, _dataLen);
			((IUserBytesData)Param)[PROCESS_INFO_KEY] = bytes;
		}
		finally
		{
			Marshal.FreeHGlobal(ptr);
		}
	}

	/// <summary>「添加」菜单项点击：按类别名复制一份类别并加入处理列表。</summary>
	private void AddNew_OnClick(object sender, RoutedEventArgs e)
	{
		ToggleButton.IsChecked = false;
		if (sender is Button { DataContext: not null } button)
		{
			string categoryname = button.DataContext.ToString();
			ImageProcessCategory category = Clone(categoryname);
			if (category != null)
			{
				ImageProcessItem imageProcessItem = new ImageProcessItem();
				imageProcessItem.Name = category.Name;
				imageProcessItem.Init(category, Items);
				WeakEventManager<ImageProcessItem, EventArgs>.AddHandler(
					imageProcessItem, nameof(ImageProcessItem.ValueChanged), ImageProcessItemChanged);
			}
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		SetData();
		if (e.Action != NotifyCollectionChangedAction.Add)
		{
			DoSelectChanged();
		}
	}

	private void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		DoSelectChanged();
	}

	private void Selector_OnMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		ListBox.SelectedIndex = -1;
	}

	/// <summary>把当前选中行号写入 <c>ProcedureImageIndex</c>；未选中写 -1。</summary>
	private void DoSelectChanged()
	{
		if (Param == null)
		{
			return;
		}
		((IUserStringData)Param)[PROCEDURE_IMAGE_INDEX_KEY] = ListBox.SelectedIndex.ToString();
	}
}
