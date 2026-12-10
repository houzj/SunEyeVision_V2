using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class LabelItem : INotifyPropertyChanged, INotifyPropertyChanging
{
	private const int MaxLen = 255;

	private string _globalVariableModuleKey = string.Empty;

	private string _valueType = "string";

	private string _textContent = "Label";

	private string _bindPath;

	private string _formatContent;

	private ObservableCollection<ColorConditionInfo> _colorConditionList = new ObservableCollection<ColorConditionInfo>();

	private DelegateCommand _colorConditionListCommand = null;

	public string GlobalVariableModuleKey
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_globalVariableModuleKey))
			{
				SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
				ISevModule vmModule = modules.FirstOrDefault((SevModule f) => f.ID == 13000);
				if (vmModule != null)
				{
					_globalVariableModuleKey = vmModule.Name;
				}
			}
			return _globalVariableModuleKey;
		}
	}

	public string[] ValueTypeSources => new string[3] { "string", "int", "float" };

	public string ValueType
	{
		get
		{
			return _valueType;
		}
		set
		{
			if (_valueType == null || !(_valueType == value))
			{
				BindPath = null;
				ColorConditionList = null;
				ColorConditionList = new ObservableCollection<ColorConditionInfo>();
				_valueType = value;
				NotifyPropertyChanged("ValueType");
			}
		}
	}

	public string TextContent
	{
		get
		{
			return _textContent;
		}
		set
		{
			if (_textContent == null || !(_textContent == value))
			{
				if (value.Length > 255)
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmNameLong", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("TextContent");
				}
				else
				{
					_textContent = value;
					NotifyPropertyChanged("TextContent");
				}
			}
		}
	}

	public string BindPath
	{
		get
		{
			return _bindPath;
		}
		set
		{
			if (_bindPath != value)
			{
				_bindPath = value;
				if (!string.IsNullOrEmpty(_bindPath))
				{
					Label.SetFormatFromBingdingPath(_bindPath, ValueType, GlobalVariableModuleKey, out _formatContent);
					NotifyPropertyChanged("FormatContent");
				}
				NotifyPropertyChanged("BindPath");
			}
		}
	}

	public string FormatContent
	{
		get
		{
			return _formatContent;
		}
		set
		{
			if (_formatContent != null && _formatContent == value)
			{
				return;
			}
			if (!string.IsNullOrEmpty(_bindPath))
			{
				if (string.IsNullOrEmpty(value))
				{
					SevMessageBox.Show("Lang_ParamErr", "Lang_InvalidValue", MessageIcons.Warning, isTranslate: true);
					return;
				}
				if (value.Length > 255)
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmNameLong", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("TextContent");
					return;
				}
			}
			_formatContent = value;
			NotifyPropertyChanged("FormatContent");
		}
	}

	public ObservableCollection<ColorConditionInfo> ColorConditionList
	{
		get
		{
			return _colorConditionList;
		}
		set
		{
			_colorConditionList = value;
			NotifyPropertyChanged("ColorConditionList");
		}
	}

	public ICommand ColorConditionListCommand
	{
		get
		{
			if (_colorConditionListCommand == null)
			{
				_colorConditionListCommand = new DelegateCommand(ColorConditionListCmdExecute);
			}
			return _colorConditionListCommand;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event PropertyChangingEventHandler PropertyChanging;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	private void ColorConditionListCmdExecute()
	{
		ColorConditionEditorDialog colorConditionEditorDialog = new ColorConditionEditorDialog(ColorConditionList, ValueType);
		if ((colorConditionEditorDialog.ShowDialog() ?? true) && PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs("ColorConditionList"));
		}
	}
}
