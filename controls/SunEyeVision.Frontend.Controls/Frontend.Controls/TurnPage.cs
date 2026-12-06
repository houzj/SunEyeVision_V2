using System;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SunEyeVision.Frontend.Controls;

public class TurnPage : Control
{
	private const string _defaultText = "...";

	private int _pageIndexCur;

	private int _pageIndexOld;

	private ObservableCollection<string> _packInfoPageList = new ObservableCollection<string>();

	private Button _btnPreview;

	private Button _btnNext;

	private TextBox _textBoxGoto;

	private StackPanel _stackPanelGoto;

	private ListBox _listBox;

	public static readonly DependencyProperty TotalDescPrefixProperty;

	public static readonly DependencyProperty TotalDescPostfixProperty;

	public static readonly DependencyProperty TotalProperty;

	public static readonly DependencyProperty CurrentProperty;

	public static readonly DependencyProperty PageCountProperty;

	public static readonly DependencyProperty GotoPageDescProperty;

	public static readonly DependencyProperty GotoPageUnitProperty;

	public static readonly DependencyProperty PageChangedCommandProperty;

	public static readonly RoutedEvent CurrentPageChangedEvent;

	public string TotalDescPrefix
	{
		get
		{
			return (string)GetValue(TotalDescPrefixProperty);
		}
		set
		{
			SetValue(TotalDescPrefixProperty, value);
		}
	}

	public string TotalDescPostfix
	{
		get
		{
			return (string)GetValue(TotalDescPostfixProperty);
		}
		set
		{
			SetValue(TotalDescPostfixProperty, value);
		}
	}

	public int Total
	{
		get
		{
			return (int)GetValue(TotalProperty);
		}
		set
		{
			SetValue(TotalProperty, value);
		}
	}

	public int Current => _pageIndexCur;

	public int PageCount
	{
		get
		{
			return (int)GetValue(PageCountProperty);
		}
		set
		{
			SetValue(PageCountProperty, value);
		}
	}

	public string GotoPageDesc
	{
		get
		{
			return (string)GetValue(GotoPageDescProperty);
		}
		set
		{
			SetValue(GotoPageDescProperty, value);
		}
	}

	public string GotoPageUnit
	{
		get
		{
			return (string)GetValue(GotoPageUnitProperty);
		}
		set
		{
			SetValue(GotoPageUnitProperty, value);
		}
	}

	public ICommand PageChangedCommand
	{
		get
		{
			return (ICommand)GetValue(PageChangedCommandProperty);
		}
		set
		{
			SetValue(PageChangedCommandProperty, value);
		}
	}

	public event RoutedEventHandler CurrentPageChanged
	{
		add
		{
			AddHandler(CurrentPageChangedEvent, value);
		}
		remove
		{
			RemoveHandler(CurrentPageChangedEvent, value);
		}
	}

	static TurnPage()
	{
		TotalDescPrefixProperty = DependencyProperty.Register("TotalDescPrefix", typeof(string), typeof(TurnPage), new PropertyMetadata("共"));
		TotalDescPostfixProperty = DependencyProperty.Register("TotalDescPostfix", typeof(string), typeof(TurnPage), new PropertyMetadata("页"));
		TotalProperty = DependencyProperty.Register("Total", typeof(int), typeof(TurnPage), new PropertyMetadata(0));
		CurrentProperty = DependencyProperty.Register("Current", typeof(int), typeof(TurnPage), new PropertyMetadata(0));
		PageCountProperty = DependencyProperty.Register("PageCount", typeof(int), typeof(TurnPage), new PropertyMetadata(0, OnPageCountChanged));
		GotoPageDescProperty = DependencyProperty.Register("GotoPageDesc", typeof(string), typeof(TurnPage), new PropertyMetadata("跳转"));
		GotoPageUnitProperty = DependencyProperty.Register("GotoPageUnit", typeof(string), typeof(TurnPage));
		PageChangedCommandProperty = DependencyProperty.Register("PageChangedCommand", typeof(ICommand), typeof(TurnPage));
		CurrentPageChangedEvent = EventManager.RegisterRoutedEvent("CurrentPageChanged", RoutingStrategy.Bubble, typeof(RoutedEventArgs), typeof(TurnPage));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TurnPage), new FrameworkPropertyMetadata(typeof(TurnPage)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_btnPreview = Template.FindName("PART_BtnPreview", this) as Button;
		if (_btnPreview == null)
		{
			throw new Exception("PART_Button template is missing!");
		}
		_btnPreview.Click += BtnPreview_Click;
		_btnNext = Template.FindName("PART_BtnNext", this) as Button;
		if (_btnNext == null)
		{
			throw new Exception("PART_Button template is missing!");
		}
		_btnNext.Click += BtnNext_Click;
		_textBoxGoto = Template.FindName("PART_TextBoxGoto", this) as TextBox;
		if (_textBoxGoto == null)
		{
			throw new Exception("PART_TextBoxGoto template is missing!");
		}
		_textBoxGoto.PreviewTextInput += TextBoxGoto_PreviewTextInput;
		_textBoxGoto.KeyDown += TextBoxGoto_KeyDown;
		_stackPanelGoto = Template.FindName("PART_StackPanelGoto", this) as StackPanel;
		if (_stackPanelGoto == null)
		{
			throw new Exception("PART_StackPanelGoto template is missing!");
		}
		_listBox = Template.FindName("PART_ListBox", this) as ListBox;
		if (_listBox == null)
		{
			throw new Exception("PART_ListBox template is missing!");
		}
		ResetTurnBtnState();
		_listBox.ItemsSource = _packInfoPageList;
		_listBox.SelectionChanged += ListBox_SelectionChanged;
		_listBox.SelectedItem = _pageIndexCur.ToString();
	}

	private static void OnPageCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TurnPage turnPage && e.NewValue != null)
		{
			int num = (int)e.OldValue;
			int num2 = (int)e.NewValue;
			if (num2 > num)
			{
				turnPage.PageCountIncrease();
			}
			else
			{
				turnPage.PageCountDecrease();
			}
			turnPage.PageCountChanged();
		}
	}

	private void BtnPreview_Click(object sender, RoutedEventArgs e)
	{
		_pageIndexOld = _pageIndexCur;
		_pageIndexCur--;
		PageChangedHandle();
	}

	private void BtnNext_Click(object sender, RoutedEventArgs e)
	{
		_pageIndexOld = _pageIndexCur;
		_pageIndexCur++;
		PageChangedHandle();
	}

	private void TextBoxGoto_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		Regex regex = new Regex("[^0-9]+");
		e.Handled = regex.IsMatch(e.Text);
	}

	private void TextBoxGoto_KeyDown(object sender, KeyEventArgs e)
	{
		if (sender is TextBox textBox && e.Key == Key.Return)
		{
			if (!int.TryParse(textBox.Text, out var result))
			{
				result = 1;
				ResetGotoNum(textBox, result);
			}
			if (result > PageCount)
			{
				result = PageCount;
				ResetGotoNum(textBox, result);
			}
			if (_pageIndexCur != result)
			{
				_pageIndexOld = _pageIndexCur;
				_pageIndexCur = result;
				PageChangedHandle();
			}
		}
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_listBox.SelectedItem != null)
		{
			if (int.TryParse(_listBox.SelectedItem.ToString(), out var result) && result != _pageIndexCur)
			{
				_pageIndexOld = _pageIndexCur;
				_pageIndexCur = result;
				PageChangedHandle();
			}
		}
		else
		{
			_pageIndexOld = _pageIndexCur;
			_pageIndexCur = PageCount;
			PageChangedHandle();
		}
	}

	private void PageCountIncrease()
	{
		if (_pageIndexCur == 0)
		{
			_pageIndexCur = 1;
		}
		else
		{
			_pageIndexCur = PageCount;
		}
	}

	private void PageCountDecrease()
	{
		if (_pageIndexCur > PageCount)
		{
			_pageIndexCur = PageCount;
		}
	}

	private void PageCountChanged()
	{
		ResetTurnBtnState();
		if (_listBox != null)
		{
			_listBox.SelectionChanged -= ListBox_SelectionChanged;
		}
		InitPageBtn();
		if (_listBox != null)
		{
			_listBox.SelectedItem = _pageIndexCur.ToString();
			_listBox.SelectionChanged += ListBox_SelectionChanged;
		}
	}

	private void ResetTurnBtnState()
	{
		if (_stackPanelGoto != null && PageCount <= 1)
		{
			_stackPanelGoto.Visibility = Visibility.Collapsed;
		}
		if (PageCount == 0)
		{
			if (_btnPreview != null)
			{
				_btnPreview.Visibility = Visibility.Collapsed;
			}
			if (_btnNext != null)
			{
				_btnNext.Visibility = Visibility.Collapsed;
			}
			return;
		}
		if (_btnPreview != null)
		{
			_btnPreview.Visibility = Visibility.Visible;
			_btnPreview.IsEnabled = _pageIndexCur > 1;
		}
		if (_btnNext != null)
		{
			_btnNext.Visibility = Visibility.Visible;
			_btnNext.IsEnabled = _pageIndexCur < PageCount;
		}
	}

	private void InitPageBtn()
	{
		_packInfoPageList.Clear();
		if (PageCount <= 7)
		{
			for (int i = 1; i <= PageCount; i++)
			{
				_packInfoPageList.Add(i.ToString());
			}
		}
		else if (_pageIndexCur + 3 < PageCount && _pageIndexCur - 3 > 1)
		{
			_packInfoPageList.Add("1");
			_packInfoPageList.Add("2");
			_packInfoPageList.Add("...");
			_packInfoPageList.Add(_pageIndexCur.ToString());
			_packInfoPageList.Add("...");
			_packInfoPageList.Add((PageCount - 1).ToString());
			_packInfoPageList.Add(PageCount.ToString());
		}
		else if (_pageIndexCur + 7 < PageCount)
		{
			for (int j = 1; j <= 5; j++)
			{
				_packInfoPageList.Add(j.ToString());
			}
			_packInfoPageList.Add("...");
			_packInfoPageList.Add(PageCount.ToString());
		}
		else if (_pageIndexCur + 7 - 3 >= PageCount)
		{
			_packInfoPageList.Add("1");
			_packInfoPageList.Add("...");
			for (int k = PageCount - 5 + 1; k <= PageCount; k++)
			{
				_packInfoPageList.Add(k.ToString());
			}
		}
		else
		{
			for (int l = PageCount - 7; l <= PageCount - 7 + 5 - 1; l++)
			{
				_packInfoPageList.Add(l.ToString());
			}
			_packInfoPageList.Add("...");
			_packInfoPageList.Add(PageCount.ToString());
		}
	}

	private void ResetGotoNum(TextBox tb, int num)
	{
		tb.Text = num.ToString();
		tb.SelectionStart = tb.Text.Length;
	}

	private void PageChangedHandle()
	{
		PageCountChanged();
		if (PageChangedCommand != null)
		{
			PageChangedCommand.Execute(_pageIndexCur);
		}
		RoutedEventArgs e = new RoutedEventArgs(CurrentPageChangedEvent, this);
		RaiseEvent(e);
	}

	public void ChangeCurPageIndexCur(string curPageNum)
	{
		_listBox.SelectedItem = curPageNum;
	}
}
