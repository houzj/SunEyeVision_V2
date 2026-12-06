using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public class EditTabItem : INotifyPropertyChanged
{
	private string _tabItemname = Guid.NewGuid().ToString("N");

	private const int MaxLen = 28;

	private static readonly char[] InvalidChar = new char[9] { '^', '(', ')', '.', '/', '[', ']', '{', '}' };

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	public string TabItemName
	{
		get
		{
			return _tabItemname;
		}
		set
		{
			if (_tabItemname == value || string.IsNullOrEmpty(value))
			{
				return;
			}
			if (value.Length > 28)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				return;
			}
			if (!Regex.IsMatch(value, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$"))
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
				return;
			}
			_tabItemname = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(""));
			}
		}
	}

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;
}
