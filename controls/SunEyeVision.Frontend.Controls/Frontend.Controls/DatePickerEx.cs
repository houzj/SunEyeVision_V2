using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace SunEyeVision.Frontend.Controls;

public class DatePickerEx : Control
{
	private TextBox _textBox;

	private Popup _popup;

	private bool _isDateChanged = false;

	private Calendar _calendar;

	public static readonly DependencyProperty SelectedDateProperty;

	public static readonly DependencyProperty DateFormatProperty;

	public DateTime? SelectedDate
	{
		get
		{
			object value = GetValue(SelectedDateProperty);
			if (value == null || !(value is DateTime))
			{
				return null;
			}
			return (DateTime)value;
		}
		set
		{
			SetValue(SelectedDateProperty, value);
		}
	}

	public string DateFormat
	{
		get
		{
			return (string)GetValue(DateFormatProperty);
		}
		set
		{
			SetValue(DateFormatProperty, value);
		}
	}

	static DatePickerEx()
	{
		SelectedDateProperty = DependencyProperty.Register("SelectedDate", typeof(DateTime?), typeof(DatePickerEx));
		DateFormatProperty = DependencyProperty.Register("DateFormat", typeof(string), typeof(DatePickerEx), new PropertyMetadata("yyyy-MM-dd HH:mm:ss"));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DatePickerEx), new FrameworkPropertyMetadata(typeof(DatePickerEx)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_textBox = Template.FindName("PART_TextBox", this) as TextBox;
		if (_textBox == null)
		{
			throw new Exception("PART_TextBox template is missing!");
		}
		_popup = Template.FindName("PART_Popup", this) as Popup;
		if (_popup == null)
		{
			throw new Exception("PART_Popup template is missing!");
		}
		_popup.Opened += PopupCalender_Opened;
		_popup.Closed += Popup_Closed;
		if (!(Template.FindName("PART_PreviousYearButton", this) is Button button))
		{
			throw new Exception("PART_PreviousYearButton template is missing!");
		}
		button.Click += BtnDate_Click;
		if (!(Template.FindName("PART_NextYearButton", this) is Button button2))
		{
			throw new Exception("PART_NextYearButton template is missing!");
		}
		button2.Click += BtnDate_Click;
		_calendar = Template.FindName("PART_Calendar", this) as Calendar;
		if (_calendar == null)
		{
			throw new Exception("PART_Calendar template is missing!");
		}
		_calendar.SelectedDatesChanged += DatePickerEx_SelectedDatesChanged;
	}

	private void BtnDate_Click(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Name: var name }))
		{
			return;
		}
		if (!(name == "PART_PreviousYearButton"))
		{
			if (name == "PART_NextYearButton")
			{
				_calendar.DisplayDate = _calendar.DisplayDate.AddYears(1);
			}
		}
		else
		{
			_calendar.DisplayDate = _calendar.DisplayDate.AddYears(-1);
		}
	}

	private void PopupCalender_Opened(object sender, EventArgs e)
	{
		if (SelectedDate.HasValue)
		{
			_calendar.DisplayDate = SelectedDate.Value;
		}
	}

	private void Popup_Closed(object sender, EventArgs e)
	{
		if (_isDateChanged)
		{
			_textBox.Focus();
			_textBox.SelectionStart = _textBox.Text.Length;
		}
		_isDateChanged = false;
	}

	private void DatePickerEx_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
	{
		_popup.IsOpen = false;
		_isDateChanged = true;
	}
}
