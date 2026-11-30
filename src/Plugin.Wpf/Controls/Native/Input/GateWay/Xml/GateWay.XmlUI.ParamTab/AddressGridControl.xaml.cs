using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressGridControl : UserControl, IComponentConnector
{
	public bool isMax;

	private readonly double GridENWidth = 745.0;

	private readonly double GridCHWidth = 642.0;

	public List<AddressRowControl> GridItems;

	public AddressDataSet Owner { get; set; }

	public double GridWidth => mainGrid.ColumnDefinitions[0].ActualWidth;

	public AddressGridControl()
	{
		InitializeComponent();
		Loaded += Grid_Loaded;
		SizeChanged += AddressGridControl_SizeChanged;
	}

	private void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		InsertFrameForGrid(mainGrid);
		if (!isMax)
		{
			InitGrid();
			RePaintGrid();
		}
		if (isMax)
		{
			AddressControlUpdata();
		}
	}

	private void AddressGridControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.WidthChanged && e.PreviousSize.Width > 0.0)
		{
			RePaintGrid();
		}
	}

	public void InsertFrameForGrid(Grid grid)
	{
		int count = grid.RowDefinitions.Count;
		int count2 = grid.ColumnDefinitions.Count;
		for (int i = 0; i < count + 1; i++)
		{
			for (int j = 0; j < count2; j++)
			{
				if (j != count2 - 1)
				{
					Border element = new Border
					{
						BorderBrush = new SolidColorBrush(Colors.LightGray),
						BorderThickness = ((j == 0) ? new Thickness(1.0, 1.0, 1.0, 1.0) : new Thickness(0.0, 1.0, 1.0, 1.0))
					};
					Grid.SetColumn(element, j);
					grid.Children.Add(element);
				}
				else
				{
					Border element2 = new Border
					{
						BorderBrush = new SolidColorBrush(Colors.LightGray),
						BorderThickness = new Thickness(0.0, 0.0, 0.0, 0.0),
						Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF2F3F5"))
					};
					Grid.SetColumn(element2, j);
					grid.Children.Add(element2);
				}
			}
		}
	}

	public void InitGrid()
	{
		if (GridItems == null)
		{
			GridItems = new List<AddressRowControl>();
		}
		if (GridItems.Count > 0)
		{
			return;
		}
		int num = (Owner.RegisterNum + 9) / 10;
		for (int i = 0; i < num; i++)
		{
			int realCount = ((Owner.RegisterNum - i * 10 >= 10) ? 10 : (Owner.RegisterNum - i * 10));
			AddressRowControl addressRowControl = GenerateGridRow(i, realCount);
			if (i == 0)
			{
				addressRowControl.IsHead = true;
			}
			GridItems.Add(addressRowControl);
			addressStack.Children.Add(addressRowControl);
		}
		addressStack.Height = num * 57 + 1;
	}

	private AddressRowControl GenerateGridRow(int index, int realCount)
	{
		AddressRowControl addressRowControl = new AddressRowControl(realCount, GridWidth);
		addressRowControl.Index = index;
		addressRowControl.Owner = this;
		addressRowControl.AddressContent = (Owner.HeadAddress + index * 10).ToString();
		return addressRowControl;
	}

	public bool FoldAction()
	{
		bool flag = false;
		foreach (AddressRowControl gridItem in GridItems)
		{
			if (gridItem.ExistAddress == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < GridItems.Count; i++)
			{
				if (GridItems[i].IsHead && GridItems[i].ExistAddress == 0)
				{
					GridItems[i].FoldGridVisible = Visibility.Visible;
					GridItems[i].DataGridVisible = Visibility.Collapsed;
					num++;
				}
				else if (!GridItems[i].IsHead && GridItems[i].ExistAddress == 0)
				{
					GridItems[i].FoldGridVisible = Visibility.Collapsed;
					GridItems[i].DataGridVisible = Visibility.Collapsed;
				}
				else
				{
					num2++;
				}
			}
			addressStack.Height = num2 * 57 + num * 10 + 1;
		}
		return flag;
	}

	public void UnfoldAction()
	{
		for (int i = 0; i < GridItems.Count; i++)
		{
			GridItems[i].FoldGridVisible = Visibility.Collapsed;
			GridItems[i].DataGridVisible = Visibility.Visible;
		}
		addressStack.Height = GridItems.Count * 57 + 1;
	}

	internal void HeadAddressChanged(int headAddress)
	{
		for (int i = 0; i < GridItems.Count; i++)
		{
			GridItems[i].AddressContent = (headAddress + i * 10).ToString();
		}
		if (Owner.AddressList.Count > 0)
		{
			RePaintGrid();
		}
	}

	internal void RegisterNumChanged(bool isAddGrid, int registerNum)
	{
		if (isAddGrid)
		{
			int num = (registerNum + 9) / 10;
			if (num == GridItems.Count)
			{
				int num2 = ((registerNum % 10 == 0) ? 10 : (registerNum % 10));
				for (int i = GridItems[num - 1].RealCount; i < num2; i++)
				{
					GridItems[num - 1].RealCount++;
					GridItems[num - 1].ButtonItems[i].IsEnable = true;
				}
				return;
			}
			if (GridItems[GridItems.Count - 1].RealCount != 10)
			{
				for (int j = GridItems[GridItems.Count - 1].RealCount; j < 10; j++)
				{
					GridItems[GridItems.Count - 1].RealCount++;
					GridItems[GridItems.Count - 1].ButtonItems[j].IsEnable = true;
				}
			}
			for (int k = GridItems.Count; k < num; k++)
			{
				int realCount = ((registerNum - k * 10 >= 10) ? 10 : (registerNum % 10));
				AddressRowControl addressRowControl = GenerateGridRow(k, realCount);
				GridItems.Add(addressRowControl);
				addressStack.Children.Add(addressRowControl);
			}
			addressStack.Height = GridItems.Count * 57 + 1;
			ResetHead();
		}
		else
		{
			if (isAddGrid)
			{
				return;
			}
			int num3 = (registerNum + 9) / 10;
			if (num3 == GridItems.Count)
			{
				int num4 = registerNum / 10;
				int num5 = ((registerNum + 1 - num4 * 10 >= 0) ? (registerNum - num4 * 10) : 0);
				int num6 = GridItems[num4].RealCount - num5;
				for (int l = GridItems[num4].RealCount - num6; l < GridItems[num4].RealCount; l++)
				{
					int addressID = GridItems[num4].ButtonItems[l].AddressID;
					GridItems[num4].Delete(addressID);
				}
				GridItems[num4].RealCount -= num6;
				return;
			}
			for (int num7 = GridItems.Count - 1; num7 >= num3; num7--)
			{
				GridItems[num7].Clear();
				GridItems.RemoveAt(num7);
				addressStack.Children.RemoveAt(num7);
			}
			if (registerNum % 10 != 0)
			{
				for (int m = registerNum % 10; m < 10; m++)
				{
					GridItems[GridItems.Count - 1].RealCount--;
					GridItems[GridItems.Count - 1].ButtonItems[m].IsEnable = false;
				}
			}
			addressStack.Height = GridItems.Count * 57 + 1;
			ResetHead();
		}
	}

	public void DeleteAddress(AddressInfo addressInfo)
	{
		int num = addressInfo.AddressRowSpan - addressInfo.AddressCurrentRow - 1;
		GridItems[addressInfo.AddressRow + num].Delete(addressInfo.AddressId);
		ResetHead();
	}

	public void ClearAll()
	{
		for (int i = 0; i < GridItems.Count; i++)
		{
			for (int j = 0; j < GridItems[i].RealCount; j++)
			{
				int addressID = GridItems[i].ButtonItems[j].AddressID;
				GridItems[i].Delete(addressID);
			}
		}
		ResetHead();
	}

	private void ResetHead()
	{
		for (int i = 0; i < GridItems.Count; i++)
		{
			if (GridItems[i].ExistAddress == 0)
			{
				if (i == 0)
				{
					GridItems[i].IsHead = true;
				}
				else if (GridItems[i - 1].IsHead || GridItems[i - 1].ExistAddress == 0)
				{
					GridItems[i].IsHead = false;
				}
				else
				{
					GridItems[i].IsHead = true;
				}
			}
			else
			{
				GridItems[i].IsHead = false;
			}
		}
	}

	public void UpdataRecvMsg(AddressInfo addressInfo, bool isNG)
	{
		if (addressInfo.AddressRow < GridItems.Count)
		{
			GridItems[addressInfo.AddressRow].UpdataRecvMsg(addressInfo.AddressId, addressInfo.AddressRecMsg, isNG);
		}
	}

	public void UpdateAddressType(AddressInfo addressInfo)
	{
		if (addressInfo.AddressRow < GridItems.Count)
		{
			GridItems[addressInfo.AddressRow].UpdateAddressType(addressInfo.AddressId, addressInfo.AddressType);
		}
	}

	public bool CheckRegisterChangedID(int num, ref List<int> outId)
	{
		int num2 = num / 10;
		for (int i = num2; i < GridItems.Count; i++)
		{
			List<int> outId2 = new List<int>();
			int num3 = ((num - i * 10 >= 0) ? (num - i * 10) : 0);
			int subNum = GridItems[i].RealCount - num3;
			if (GridItems[i].CheckRegisterChangedID(subNum, ref outId2))
			{
				outId = outId.Union(outId2).ToList();
			}
		}
		return outId.Count > 0;
	}

	public void RePaintGrid()
	{
		if (Owner == null)
		{
			return;
		}
		if (Owner.AddressList != null && Owner.AddressList.Count > 0)
		{
			ClearAll();
			Owner.CurAddressNum = 0;
			foreach (AddressInfo address in Owner.AddressList)
			{
				if (address.AddressRow < 0 || address.AddressRow >= GridItems.Count)
				{
					LogHelper.objLog.Error("info.AddressRow is outofrange:" + address.AddressRow);
				}
				else if (GridItems[address.AddressRow].SetAddressInfo(address) == 0 && address.AddressCurrentRow == 0)
				{
					Owner.CurAddressNum++;
				}
			}
		}
		if (Owner.ShowType == AppLocalizationService.GetLang("Lang_GridShow"))
		{
			Owner.FoldAction();
		}
		else
		{
			Owner.UpdataCanHide();
		}
	}

	public void AddressControlUpdata()
	{
		foreach (AddressRowControl gridItem in GridItems)
		{
			gridItem.AddressControlUpdata(GridWidth);
		}
	}
}
