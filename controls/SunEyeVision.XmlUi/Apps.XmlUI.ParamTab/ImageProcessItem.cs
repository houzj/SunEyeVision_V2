using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Utility;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 图像合成工具「处理列表」中的一行：一个已添加的算法步骤。
///
/// 原厂：<c>IMVSImageCombineProcessModuControl.ImageProcessItem</c>
/// （artifacts/decomp/combine/ctrl/IMVSImageCombineProcessModuControl/ImageProcessItem.cs:13-302）。
/// 行内命令（删除/上移/下移）由 <see cref="DelegateCommand"/> 承载，界面用
/// 行模板里的四个 24×24 图标按钮触发。
///
/// 直接实现 <see cref="INotifyPropertyChanged"/> 而非继承 MVVM 基类：原厂此类型是纯数据行、
/// 只有逐属性通知，界面通过弱事件监听 <see cref="ValueChanged"/>，与基类的批量通知语义不同，
/// 按原厂逐成员迁移以免改变通知时机。
/// </summary>
public class ImageProcessItem : INotifyPropertyChanged
{
	private bool _ispopuopen;

	private bool _valuechanged;

	private DelegateCommand _delegateCommand;

	private DelegateCommand _moveUpCommand;

	private DelegateCommand _moveDownCommand;

	private ImageProcessCategory _category;

	private ObservableCollection<ImageProcessItem> _collection;

	private bool _enable;

	private string _name;

	public bool IsPopuOpen
	{
		get
		{
			return _ispopuopen;
		}
		set
		{
			_ispopuopen = value;
			OnPropertyChanged("IsPopuOpen");
			if (!_ispopuopen && _valuechanged && ValueChanged != null)
			{
				ValueChanged(this, new EventArgs());
			}
			_valuechanged = false;
		}
	}

	/// <summary>
	/// 把本行序列化成原厂 <c>IMAGEPROCESS_SINGLE_INFO</c>：
	/// 类别索引 + 该类别下所有算法参数（<c>AlgorithmIndex</c> 十六进制转整数、值为字符串）+ 启用位。
	/// </summary>
	public IMAGEPROCESS_SINGLE_INFO IMAGEPROCESS_SINGLE_INFO
	{
		get
		{
			IMAGEPROCESS_SINGLE_INFO result = new IMAGEPROCESS_SINGLE_INFO
			{
				nTypeIndex = Category.TypeIndex,
				nReserved = new int[4]
			};
			var nameValueItems = Category.GetNameValueItems();
			result.nParamCount = nameValueItems.Count;
			result.stParamInfo = new IMAGEPROCESS_PARAM_INFO[ImageProcessLayout.MaxParamsPerStep];
			for (int i = 0; i < nameValueItems.Count; i++)
			{
				result.stParamInfo[i].nAlgorithmIndex = Convert.ToInt32(nameValueItems[i].AlgorithmIndex, 16);
				result.stParamInfo[i].chszValue = nameValueItems[i].Value;
			}
			result.bEnabled = Enable;
			return result;
		}
	}

	public ImageProcessCategory Category
	{
		get
		{
			return _category;
		}
		set
		{
			if (_category != null)
			{
				foreach (NameValueItem nameValueItem in _category.GetNameValueItems())
				{
					nameValueItem.PropertyChanged -= OnValueChanged;
				}
			}
			_category = value;
			OnPropertyChanged("Category");
			if (_category == null)
			{
				return;
			}
			foreach (NameValueItem nameValueItem2 in _category.GetNameValueItems())
			{
				nameValueItem2.PropertyChanged += OnValueChanged;
			}
		}
	}

	/// <summary>行号，1 起算；由所属集合的下标变化维护。</summary>
	public int Index { get; set; }

	public ObservableCollection<ImageProcessItem> Parent
	{
		get
		{
			return _collection;
		}
		set
		{
			if (_collection != null)
			{
				_collection.CollectionChanged -= OnCollectionChanged;
			}
			_collection = value;
			if (_collection != null)
			{
				_collection.CollectionChanged += OnCollectionChanged;
			}
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
			OnPropertyChanged("DisplayName");
		}
	}

	public string DisplayName => AppLocalizationService.GetLang(Name);

	public bool Enable
	{
		get
		{
			return _enable;
		}
		set
		{
			_enable = value;
			OnPropertyChanged("Enable");
			if (ValueChanged != null)
			{
				ValueChanged(this, new EventArgs());
			}
		}
	}

	public bool MoveUpEnable
	{
		get
		{
			if (Parent == null)
			{
				return false;
			}
			return Index - 1 > 0;
		}
	}

	public bool MoveDownEnable
	{
		get
		{
			if (Parent == null)
			{
				return false;
			}
			return Index < Parent.Count;
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			return _delegateCommand;
		}
		set
		{
			_delegateCommand = value as DelegateCommand;
			OnPropertyChanged("DeleteCommand");
		}
	}

	public ICommand MoveUpCommand
	{
		get
		{
			return _moveUpCommand;
		}
		set
		{
			_moveUpCommand = value as DelegateCommand;
			OnPropertyChanged("MoveUpCommand");
		}
	}

	public ICommand MoveDownCommand
	{
		get
		{
			return _moveDownCommand;
		}
		set
		{
			_moveDownCommand = value as DelegateCommand;
			OnPropertyChanged("MoveDownCommand");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>行内容或启用位变化时触发，由面板写回 <c>ImageProcessInfo</c>。</summary>
	public event EventHandler ValueChanged;

	private void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	/// <summary>绑定类别与所属集合，并把自己加入集合末尾（原厂 Init）。</summary>
	public void Init(ImageProcessCategory category, ObservableCollection<ImageProcessItem> parent)
	{
		Category = category;
		Parent = parent;
		Parent.Add(this);
	}

	/// <summary>从所属集合移除并解绑类别（原厂 Delete）。</summary>
	public void Delete()
	{
		Parent.Remove(this);
		Category = null;
		Parent = null;
		ValueChanged = null;
	}

	/// <summary>与下一行交换位置（原厂 MoveDown）。</summary>
	public void MoveDown()
	{
		if (MoveDownEnable)
		{
			int index = Index - 1;
			ImageProcessItem item = Parent[Index];
			Parent.RemoveAt(Index);
			Parent.Insert(index, item);
		}
	}

	/// <summary>与上一行交换位置（原厂 MoveUp）。</summary>
	public void MoveUp()
	{
		if (MoveUpEnable)
		{
			int num = Index - 1;
			int index = num - 1;
			ImageProcessItem item = Parent[num];
			Parent.RemoveAt(num);
			Parent.Insert(index, item);
		}
	}

	private void OnValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_valuechanged)
		{
			_valuechanged = true;
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (Parent != null && Parent.Contains(this))
		{
			Index = Parent.IndexOf(this) + 1;
			OnPropertyChanged("Index");
			OnPropertyChanged("MoveUpEnable");
			OnPropertyChanged("MoveDownEnable");
		}
	}

	public ImageProcessItem()
	{
		DeleteCommand = new DelegateCommand(Delete);
		MoveDownCommand = new DelegateCommand(MoveDown);
		MoveUpCommand = new DelegateCommand(MoveUp);
	}
}
