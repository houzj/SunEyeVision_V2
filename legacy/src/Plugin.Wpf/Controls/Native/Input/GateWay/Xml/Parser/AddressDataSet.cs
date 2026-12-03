using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class AddressDataSet : AddressDataSetBase
{
	public override void ResetAddressInfo()
	{
		List<AddressInfo> list = new List<AddressInfo>();
		List<AddressInfo> list2 = AddressList.FindAll((AddressInfo p) => p.AddressCurrentRow == 0);
		List<AddressInfo> list3 = AddressList.FindAll((AddressInfo p) => p.AddressCurrentRow != 0);
		foreach (AddressInfo item in list2)
		{
			if (item.AddressRowSpan == 1)
			{
				item.AddressIndex = (item.RegisterAddress - HeadAddress) % 10;
				item.AddressRow = (item.RegisterAddress - HeadAddress) / 10;
				item.AddressRowSpan = (item.AddressIndex + item.AddressNum + 9) / 10;
				list.Add(item);
				continue;
			}
			List<AddressInfo> list4 = list3.FindAll((AddressInfo p) => p.AddressId == item.AddressId);
			for (int num = 0; num < list4.Count; num++)
			{
				item.AddressNum += list4[num].AddressNum;
				item.AddressRecMsg = item.AddressRecMsg.Concat(list4[num].AddressRecMsg).ToList();
				list3.Remove(list4[num]);
			}
			item.AddressIndex = (item.RegisterAddress - HeadAddress) % 10;
			item.AddressRow = (item.RegisterAddress - HeadAddress) / 10;
			item.AddressRowSpan = (item.AddressIndex + item.AddressNum + 9) / 10;
			list.Add(item);
		}
		AddressList.Clear();
		foreach (AddressInfo item2 in list)
		{
			if (item2.AddressRowSpan > 1)
			{
				DivideAddressInfo(item2);
			}
			else
			{
				AddressList.Add(item2);
			}
		}
	}

	public override void DivideAddressInfo(AddressInfo info)
	{
		int num = info.AddressIndex + info.AddressNum - 10;
		AddressInfo addressInfo = new AddressInfo
		{
			AddressNum = num,
			AddressIndex = 0,
			AddressName = "",
			AddressToolTips = info.AddressToolTips,
			AddressRow = info.AddressRow + 1,
			AddressId = info.AddressId,
			AddressCurrentRow = info.AddressCurrentRow + 1,
			AddressRowSpan = info.AddressRowSpan,
			AddressType = info.AddressType,
			RegisterAddress = info.RegisterAddress + 10 - info.AddressIndex
		};
		if (info.AddressRecMsg.Count >= 10 - info.AddressIndex + num)
		{
			addressInfo.AddressRecMsg = info.AddressRecMsg.GetRange(10 - info.AddressIndex, num);
		}
		info.AddressNum = 10 - info.AddressIndex;
		AddressList.Add(info);
		if (addressInfo.AddressRowSpan != addressInfo.AddressCurrentRow + 1)
		{
			DivideAddressInfo(addressInfo);
		}
		else
		{
			AddressList.Add(addressInfo);
		}
	}

	public override void DeleteInfoBatch(List<int> deleteIdList)
	{
		List<AddressInfo> list = new List<AddressInfo>();
		for (int i = 0; i < deleteIdList.Count; i++)
		{
			foreach (AddressInfo address in AddressList)
			{
				if (address.AddressId == deleteIdList[i])
				{
					list.Add(address);
				}
			}
		}
		foreach (AddressInfo item in list)
		{
			addressGrid.DeleteAddress(item);
			AddressList.Remove(item);
			if (item.AddressCurrentRow == 0)
			{
				CurAddressNum--;
			}
		}
	}

	public override void ClearAll()
	{
		IsRemoveAddress = true;
		TaskAsyncHelper.RunAsync(() =>
		{
			while (IsUpdateAddressData)
			{
			}
		}, () =>
		{
			try
			{
				addressGrid.ClearAll();
				CurAddressNum = 0;
				AddressList?.Clear();
				CanHide = true;
				UnfoldAction();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("ClearAll is error:" + ex.ToString());
			}
			finally
			{
				IsRemoveAddress = false;
			}
		});
	}

	public override void HeadAddressChanged(int value)
	{
		if (addressGrid != null)
		{
			if (ShowType == AppLocalizationService.GetLang("Lang_GridShow"))
			{
				UnfoldAction();
				ShowType = AppLocalizationService.GetLang("Lang_GridHide");
			}
			HeadAddress = value;
		}
	}

	public override void RegisterNumChanged(int value)
	{
		if (addressGrid != null)
		{
			if (ShowType == AppLocalizationService.GetLang("Lang_GridShow"))
			{
				UnfoldAction();
				ShowType = AppLocalizationService.GetLang("Lang_GridHide");
			}
			RegisterNum = value;
			UpdataCanHide();
		}
	}

	public override int CheckGridVisible(AddressInfo newInfo)
	{
		if (newInfo != null)
		{
			if (newInfo.AddressRow > addressGrid.GridItems.Count - 1)
			{
				return 2;
			}
			return addressGrid.GridItems[newInfo.AddressRow].CheckStatus(newInfo);
		}
		return 2;
	}

	public override int AddAddressInfo(AddressInfo info)
	{
		bool flag = false;
		if (ShowType == AppLocalizationService.GetLang("Lang_GridShow") && info.AddressRowSpan > 1)
		{
			flag = true;
		}
		canHide = false;
		int num = addressGrid.GridItems[info.AddressRow].SetAddressInfo(info);
		if (num == 0)
		{
			CurAddressNum++;
			if (flag)
			{
				UnfoldAction();
				FoldAction();
			}
			UpdataCanHide();
			return num;
		}
		UpdataCanHide();
		return num;
	}

	public override void DeleteAddress(AddressInfo Info)
	{
		addressGrid.DeleteAddress(Info);
		DeleteID(Info.AddressId);
		CurAddressNum--;
		UpdataCanHide();
	}

	public override void ModifyAddressInfo(AddressInfo oldInfo, AddressInfo newInfo)
	{
		DeleteID(oldInfo.AddressId);
		AddressList.Add(newInfo);
		addressGrid.DeleteAddress(oldInfo);
		addressGrid.GridItems[newInfo.AddressRow].SetAddressInfo(newInfo);
		if (ShowType == AppLocalizationService.GetLang("Lang_GridShow") && (newInfo.AddressRowSpan != oldInfo.AddressRowSpan || newInfo.AddressRow != oldInfo.AddressRow))
		{
			UnfoldAction();
			FoldAction();
		}
		UpdataCanHide();
	}

	public override void UpdataRecvMsg(int addressId, string msg)
	{
		if (IsRemoveAddress)
		{
			return;
		}
		IsUpdateAddressData = true;
		try
		{
			AddressInfo addressInfo = AddressList.Find((AddressInfo p) => p.AddressId == addressId && p.AddressCurrentRow == 0);
			if (msg == null || addressInfo == null)
			{
				return;
			}
			bool isNG = true;
			addressInfo.AddressRecMsg.Clear();
			int num = 0;
			foreach (AddressInfo address in AddressList)
			{
				if (address.AddressId == addressId)
				{
					num += address.AddressNum;
				}
			}
			if (msg.Length >= num)
			{
				int num2 = msg.Length / num;
				for (int num3 = 0; num3 < num; num3++)
				{
					if (num3 != num - 1)
					{
						addressInfo.AddressRecMsg.Add(msg.Substring(num3 * num2, num2));
					}
					else
					{
						addressInfo.AddressRecMsg.Add(msg.Substring(num3 * num2, msg.Length - num3 * num2));
					}
				}
				isNG = false;
			}
			addressGrid?.UpdataRecvMsg(addressInfo, isNG);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("UpdataRecvMsg is error:" + ex.ToString());
		}
		finally
		{
			IsUpdateAddressData = false;
		}
	}

	public override void UpdateAddressType(int addressId, int type)
	{
		AddressInfo addressInfo = AddressList.Find((AddressInfo p) => p.AddressId == addressId && p.AddressCurrentRow == 0);
		if (type < 0 || addressInfo == null)
		{
			return;
		}
		foreach (AddressInfo address in AddressList)
		{
			if (address.AddressId == addressId)
			{
				address.AddressType = type;
			}
		}
		addressGrid?.UpdateAddressType(addressInfo);
	}

	public void DeleteID(int id)
	{
		List<AddressInfo> list = new List<AddressInfo>();
		foreach (AddressInfo address in AddressList)
		{
			if (address.AddressId == id)
			{
				list.Add(address);
			}
		}
		foreach (AddressInfo item in list)
		{
			AddressList.Remove(item);
		}
	}

	public override bool CheckHeadChangedID(int num, bool isAdd, ref List<int> outId)
	{
		if (AddressList == null)
		{
			return false;
		}
		for (int i = 0; i < AddressList.Count; i++)
		{
			int num2 = (isAdd ? (AddressList[i].AddressIndex + AddressList[i].AddressRow * 10 + headAddress) : (AddressList[i].AddressIndex + AddressList[i].AddressRow * 10 + headAddress + AddressList[i].AddressNum - 1));
			int num3 = (isAdd ? num : (registerNum + num - 1));
			if (isAdd)
			{
				if (num2 < num3 && !outId.Contains(AddressList[i].AddressId))
				{
					outId.Add(AddressList[i].AddressId);
				}
			}
			else if (num2 > num3 && !outId.Contains(AddressList[i].AddressId))
			{
				outId.Add(AddressList[i].AddressId);
			}
		}
		return outId.Count > 0;
	}

	public void UpdataCanHide()
	{
		CanHide = false;
		foreach (AddressRowControl gridItem in addressGrid.GridItems)
		{
			if (gridItem.ExistAddress == 0)
			{
				CanHide = true;
				break;
			}
		}
	}
}
