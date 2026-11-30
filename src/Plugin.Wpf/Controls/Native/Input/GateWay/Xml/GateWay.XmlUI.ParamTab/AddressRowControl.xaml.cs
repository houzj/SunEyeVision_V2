using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressRowControl : UserControl, IComponentConnector
{
	public enum GridErrorType
	{
		GridConflict = 1,
		GridOverFlow
	}

	public const int MaxGridNum = 10;

	public List<AddressButtonControl> ButtonItems;

	public List<AddressControl> Items;

	public static readonly DependencyProperty ColumnsNumProperty = DependencyProperty.Register("ColumnsNum", typeof(int), typeof(AddressRowControl), new PropertyMetadata(12, OnColumnsNumChanged));

	public static readonly DependencyProperty ColumnWidthProperty = DependencyProperty.Register("ColumnWidth", typeof(double), typeof(AddressRowControl), new PropertyMetadata(58.0, null));

	public static readonly DependencyProperty GridLineBrushProperty = DependencyProperty.Register("GridLineBrush", typeof(Brush), typeof(AddressRowControl), new PropertyMetadata(new SolidColorBrush(Colors.Gray), null));

	public static readonly DependencyProperty DataGridVisibleProperty = DependencyProperty.Register("DataGridVisible", typeof(Visibility), typeof(AddressRowControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty FoldGridVisibleProperty = DependencyProperty.Register("FoldGridVisible", typeof(Visibility), typeof(AddressRowControl), new PropertyMetadata(Visibility.Collapsed));

	private int realCount = 10;

	public static readonly DependencyProperty AddressContentProperty = DependencyProperty.Register("AddressContent", typeof(string), typeof(AddressRowControl), new PropertyMetadata("0"));

	public AddressGridControl Owner { get; set; }

	public int ColumnsNum
	{
		get
		{
			return (int)GetValue(ColumnsNumProperty);
		}
		set
		{
			SetValue(ColumnsNumProperty, value);
		}
	}

	public double ColumnWidth
	{
		get
		{
			return (double)GetValue(ColumnWidthProperty);
		}
		set
		{
			SetValue(ColumnWidthProperty, value);
		}
	}

	public Brush GridLineBrush
	{
		get
		{
			return (Brush)GetValue(GridLineBrushProperty);
		}
		set
		{
			SetValue(GridLineBrushProperty, value);
		}
	}

	public Visibility DataGridVisible
	{
		get
		{
			return (Visibility)GetValue(DataGridVisibleProperty);
		}
		set
		{
			SetValue(DataGridVisibleProperty, value);
		}
	}

	public Visibility FoldGridVisible
	{
		get
		{
			return (Visibility)GetValue(FoldGridVisibleProperty);
		}
		set
		{
			SetValue(FoldGridVisibleProperty, value);
		}
	}

	public bool IsHead { get; set; }

	public int ExistAddress { get; set; }

	public int Index { get; set; }

	public int RealCount
	{
		get
		{
			return realCount;
		}
		set
		{
			if (value != realCount)
			{
				realCount = value;
				RealCountChanged(realCount);
			}
		}
	}

	public string AddressContent
	{
		get
		{
			return (string)GetValue(AddressContentProperty);
		}
		set
		{
			SetValue(AddressContentProperty, value);
		}
	}

	public AddressRowControl(int realNum, double width)
	{
		InitializeComponent();
		ColumnWidth = width;
		if (Owner == null || !Owner.isMax)
		{
			InitGrid(realNum);
		}
		RealCount = realNum;
	}

	private static void OnColumnsNumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AddressRowControl addressRowControl = (AddressRowControl)d;
	}

	private static void OnAddressInfoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AddressRowControl addressRowControl = (AddressRowControl)d;
	}

	public int SetAddressInfo(AddressInfo info)
	{
		if (info == null || info.AddressNum == 0)
		{
			return 2;
		}
		int num = CheckStatus(info);
		if (num != 0)
		{
			return num;
		}
		if (info.AddressIndex + info.AddressNum > 10)
		{
			int row = info.AddressCurrentRow + 1;
			WrapAction(info, row);
			info.AddressNum -= info.AddressIndex + info.AddressNum - 10;
		}
		GenerateAddressControl(info);
		int num2 = ((info.AddressNum + info.AddressIndex > 10) ? 10 : (info.AddressNum + info.AddressIndex));
		for (int i = info.AddressIndex; i < num2; i++)
		{
			ButtonItems[i].IsUsed = true;
			ButtonItems[i].AddressID = info.AddressId;
		}
		ExistAddress++;
		IsHead = false;
		if (Index + 2 <= Owner.GridItems.Count && Owner.GridItems[Index + 1].ExistAddress == 0 && !Owner.GridItems[Index + 1].IsHead)
		{
			Owner.GridItems[Index + 1].IsHead = true;
		}
		return 0;
	}

	public void InitGrid(int realNum)
	{
		dataGrid.SetBinding(UIElement.VisibilityProperty, new Binding("DataGridVisible")
		{
			Source = this
		});
		foldGrid.SetBinding(UIElement.VisibilityProperty, new Binding("FoldGridVisible")
		{
			Source = this
		});
		DrawFoldRow();
		DrawDataRow(realNum);
	}

	public void DrawFoldRow()
	{
		Border border = new Border
		{
			BorderBrush = new SolidColorBrush(Colors.LightGray),
			BorderThickness = new Thickness(1.0, 0.0, 0.0, 1.0)
		};
		border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEE6D7"));
		TextBlock textBlock = new TextBlock();
		textBlock.Text = "…";
		textBlock.FontFamily = new FontFamily("宋体");
		textBlock.FontSize = 16.0;
		textBlock.TextAlignment = TextAlignment.Center;
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF8B8B8B"));
		border.Child = textBlock;
		border.SetValue(Grid.RowProperty, 0);
		border.SetValue(Grid.ColumnProperty, 0);
		foldGrid.Children.Add(border);
		Border border2 = new Border
		{
			BorderBrush = new SolidColorBrush(Colors.LightGray),
			BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0)
		};
		border2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEE6D7"));
		border2.SetValue(Grid.RowProperty, 0);
		border2.SetValue(Grid.ColumnProperty, 1);
		border2.SetValue(Grid.ColumnSpanProperty, ColumnsNum - 2);
		foldGrid.Children.Add(border2);
		Border border3 = new Border
		{
			BorderBrush = new SolidColorBrush(Colors.LightGray),
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0),
			Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF2F3F5"))
		};
		border3.SetValue(Grid.RowProperty, 0);
		border3.SetValue(Grid.ColumnProperty, ColumnsNum - 1);
		border3.SetValue(Grid.ColumnSpanProperty, 1);
		foldGrid.Children.Add(border3);
	}

	public void DrawDataRow(int realNum)
	{
		if (ButtonItems == null)
		{
			ButtonItems = new List<AddressButtonControl>();
		}
		int count = dataGrid.RowDefinitions.Count;
		Border border = new Border
		{
			BorderBrush = new SolidColorBrush(Colors.LightGray),
			BorderThickness = new Thickness(1.0, 0.0, 1.0, 1.0)
		};
		TextBlock textBlock = new TextBlock();
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.FontSize = 14.0;
		textBlock.FontFamily = new FontFamily("Microsoft YaHei");
		textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF666666"));
		textBlock.SetBinding(TextBlock.TextProperty, new Binding("AddressContent")
		{
			Source = this
		});
		border.Child = textBlock;
		border.SetValue(Grid.RowProperty, 0);
		border.SetValue(Grid.ColumnProperty, 0);
		border.SetValue(Grid.RowSpanProperty, 2);
		dataGrid.Children.Add(border);
		for (int i = 0; i < count; i++)
		{
			if (i % 2 == 0)
			{
				Border border2 = new Border
				{
					BorderBrush = new SolidColorBrush(Colors.LightGray),
					BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0),
					Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF1F1F1"))
				};
				border2.SetValue(Grid.RowProperty, i);
				border2.SetValue(Grid.ColumnProperty, 1);
				border2.SetValue(Grid.ColumnSpanProperty, ColumnsNum - 2);
				dataGrid.Children.Add(border2);
				Border border3 = new Border
				{
					BorderBrush = new SolidColorBrush(Colors.LightGray),
					BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0),
					Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF2F3F5"))
				};
				border3.SetValue(Grid.RowProperty, i);
				border3.SetValue(Grid.ColumnProperty, ColumnsNum - 1);
				border3.SetValue(Grid.ColumnSpanProperty, 1);
				dataGrid.Children.Add(border3);
				continue;
			}
			for (int j = 1; j < ColumnsNum; j++)
			{
				if (j != ColumnsNum - 1)
				{
					Border border4 = new Border
					{
						BorderBrush = new SolidColorBrush(Colors.LightGray),
						BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0)
					};
					AddressButtonControl addressButtonControl = new AddressButtonControl();
					addressButtonControl.Owner = this;
					addressButtonControl.Index = j - 1;
					addressButtonControl.IsEnable = j <= realNum;
					border4.Child = addressButtonControl;
					border4.SetValue(Grid.RowProperty, i);
					border4.SetValue(Grid.ColumnProperty, j);
					ButtonItems.Add(addressButtonControl);
					dataGrid.Children.Add(border4);
				}
				else
				{
					Border border5 = new Border
					{
						BorderBrush = new SolidColorBrush(Colors.LightGray),
						BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0),
						Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF2F3F5"))
					};
					border5.SetValue(Grid.RowProperty, i);
					border5.SetValue(Grid.ColumnProperty, j);
					dataGrid.Children.Add(border5);
				}
			}
		}
	}

	public void WrapAction(AddressInfo info, int row)
	{
		int addressNum = info.AddressIndex + info.AddressNum - 10;
		if (Owner.GridItems.Count >= Index + 2)
		{
			AddressInfo addressInfo = new AddressInfo
			{
				AddressNum = addressNum,
				AddressIndex = 0,
				AddressName = "",
				AddressToolTips = info.AddressToolTips,
				AddressRow = Index + 1,
				AddressId = info.AddressId,
				AddressCurrentRow = row,
				AddressRowSpan = info.AddressRowSpan,
				AddressType = info.AddressType,
				RegisterAddress = info.RegisterAddress + 10 - info.AddressIndex
			};
			Owner.Owner.AddressList.Add(addressInfo);
			Owner.GridItems[Index + 1].SetAddressInfo(addressInfo);
		}
	}

	public int CheckStatus(AddressInfo info)
	{
		int num = ((info.AddressIndex + info.AddressNum > 10) ? 10 : (info.AddressIndex + info.AddressNum));
		for (int i = info.AddressIndex; i < num; i++)
		{
			if (ButtonItems[i].IsUsed && ButtonItems[i].AddressID != info.AddressId)
			{
				return 1;
			}
			if (!ButtonItems[i].IsEnable)
			{
				return 2;
			}
		}
		if (info.AddressIndex + info.AddressNum > 10)
		{
			if (Index + 1 > Owner.GridItems.Count - 1)
			{
				return 2;
			}
			AddressInfo info2 = new AddressInfo
			{
				AddressIndex = 0,
				AddressNum = info.AddressIndex + info.AddressNum - 10,
				AddressName = "",
				AddressToolTips = info.AddressToolTips,
				AddressRow = Index + 1,
				AddressId = info.AddressId
			};
			return Owner.GridItems[Index + 1].CheckStatus(info2);
		}
		return 0;
	}

	public void GenerateAddressControl(AddressInfo addressInfo)
	{
		double width = ((Owner == null) ? ColumnWidth : Owner.GridWidth);
		AddressControl addressControl = new AddressControl(width);
		addressControl.AddressName = addressInfo.AddressName;
		addressControl.AddressToolTips = addressInfo.AddressToolTips;
		addressControl.AddressMode = addressInfo.AddressType;
		addressControl.SetValue(Grid.ColumnProperty, addressInfo.AddressIndex + 1);
		addressControl.SetValue(Grid.RowProperty, 0);
		addressControl.SetValue(Grid.ColumnSpanProperty, addressInfo.AddressNum);
		addressControl.SetValue(Grid.RowSpanProperty, 2);
		if (addressInfo.AddressCurrentRow != addressInfo.AddressRowSpan - 1)
		{
			addressControl.isBtnVisible = false;
		}
		addressControl.DataContext = Owner.DataContext;
		addressControl.DataSource = addressInfo;
		dataGrid.Children.Add(addressControl);
		if (addressInfo.AddressRecMsg != null && addressInfo.AddressRecMsg.Count > 0)
		{
			addressControl.AddressValue = addressInfo.AddressRecMsg;
		}
		else
		{
			List<string> list = new List<string>();
			for (int i = 0; i < addressInfo.AddressNum; i++)
			{
				list.Add("0000");
			}
			addressControl.AddressValue = list;
		}
		if (Items == null)
		{
			Items = new List<AddressControl>();
		}
		Items.Add(addressControl);
	}

	public void Delete(int addressID)
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		foreach (FrameworkElement child in dataGrid.Children)
		{
			if (child is AddressControl addressControl && addressControl.DataSource.AddressId == addressID)
			{
				dataGrid.Children.Remove(child);
				ExistAddress--;
				Items.Remove(addressControl);
				ResetState(addressControl.DataSource);
				break;
			}
		}
	}

	public void ResetState(AddressInfo info)
	{
		int num = ((info.AddressIndex + info.AddressNum > 10) ? 10 : (info.AddressIndex + info.AddressNum));
		for (int i = info.AddressIndex; i < num; i++)
		{
			ButtonItems[i].IsUsed = false;
			ButtonItems[i].AddressID = -1;
		}
		if (info.AddressCurrentRow != 0 && Owner.GridItems.Count > info.AddressRow - 1)
		{
			Owner.GridItems[info.AddressRow - 1].Delete(info.AddressId);
		}
	}

	public void UpdataRecvMsg(int id, List<string> msg, bool isNG, int num = 0)
	{
		CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
		{
			bool flag = false;
			foreach (FrameworkElement child in dataGrid.Children)
			{
				if (child is AddressControl addressControl && addressControl.DataSource.AddressId == id)
				{
					addressControl.AddressValue = "";
					if (isNG)
					{
						addressControl.DataSource.AddressRecMsg.Clear();
						addressControl.AddressValue = "";
					}
					else
					{
						if (msg.Count >= num + addressControl.DataSource.AddressNum)
						{
							addressControl.AddressValue = msg.GetRange(num, addressControl.DataSource.AddressNum);
							addressControl.DataSource.AddressRecMsg = msg.GetRange(num, addressControl.DataSource.AddressNum);
						}
						num += addressControl.DataSource.AddressNum;
					}
					if (addressControl.DataSource.AddressCurrentRow == addressControl.DataSource.AddressRowSpan - 1)
					{
						flag = true;
					}
					break;
				}
			}
			if (!flag)
			{
				Owner.GridItems[Index + 1].UpdataRecvMsg(id, msg, isNG, num);
			}
		});
	}

	public void UpdateAddressType(int id, int type)
	{
		CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
		{
			bool flag = false;
			foreach (FrameworkElement child in dataGrid.Children)
			{
				if (child is AddressControl addressControl && addressControl.DataSource.AddressId == id)
				{
					if (type >= 0 && type < 4)
					{
						addressControl.AddressColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(AddressDataSetBase.gridColorArray[type]));
						addressControl.DataSource.AddressType = type;
					}
					if (addressControl.DataSource.AddressCurrentRow == addressControl.DataSource.AddressRowSpan - 1)
					{
						flag = true;
					}
					break;
				}
			}
			if (!flag)
			{
				Owner.GridItems[Index + 1].UpdateAddressType(id, type);
			}
		});
	}

	public void Clear()
	{
		List<AddressControl> list = new List<AddressControl>();
		foreach (FrameworkElement child in dataGrid.Children)
		{
			if (child is AddressControl item)
			{
				list.Add(item);
			}
		}
		foreach (AddressControl item2 in list)
		{
			dataGrid.Children.Remove(item2);
			ExistAddress--;
			ResetState(item2.DataSource);
		}
	}

	public bool CheckRegisterChangedID(int subNum, ref List<int> outId)
	{
		for (int i = RealCount - subNum; i < RealCount; i++)
		{
			if (ButtonItems[i].IsUsed && !outId.Contains(ButtonItems[i].AddressID))
			{
				outId.Add(ButtonItems[i].AddressID);
			}
		}
		return outId.Count > 0;
	}

	public void RealCountChanged(int count)
	{
		if (count != 0)
		{
			for (int i = count; i < 10; i++)
			{
				ButtonItems[i].IsEnable = false;
			}
		}
	}

	public void AddressControlUpdata(double width)
	{
		if (Items == null)
		{
			return;
		}
		foreach (AddressControl item in Items)
		{
			item.ColumnWidth = width;
		}
	}
}
