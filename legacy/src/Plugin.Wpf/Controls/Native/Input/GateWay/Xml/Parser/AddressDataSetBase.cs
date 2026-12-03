using System;
using System.Collections.Generic;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public abstract class AddressDataSetBase : NameValueItem
{
	public enum GridErrorType
	{
		GridConflict = 1,
		GridOverFlow
	}

	public const string showLang = "Lang_GridShow";

	public const string hideLang = "Lang_GridHide";

	public static string[] gridColorArray = new string[3] { "#FFFFBC02", "#FF48B500", "#FF84D333" };

	public AddressGridControl addressGrid;

	public List<AddressInfo> addressList;

	public bool IsRemoveAddress;

	public bool IsUpdateAddressData;

	public double AddressHeight = 310.0;

	public double AddressWidth = 642.0;

	protected int headAddress;

	protected int registerNum = 50;

	protected string showType = AppLocalizationService.GetLang("Lang_GridHide");

	protected int curAddressNum;

	public bool canHide = true;

	private DelegateCommand<object> showCommand;

	public virtual double BaseHeight => 360.0;

	public virtual List<AddressInfo> AddressList
	{
		get
		{
			if (addressList == null)
			{
				addressList = new List<AddressInfo>();
			}
			return addressList;
		}
		set
		{
			addressList = value;
		}
	}

	public virtual double AddressHeightA
	{
		get
		{
			return AddressHeight;
		}
		set
		{
			AddressHeight = value;
			OnPropertyChanged("AddressHeightA");
		}
	}

	public virtual double AddressWidthA
	{
		get
		{
			return AddressWidth;
		}
		set
		{
			AddressWidth = value;
			OnPropertyChanged("AddressWidthA");
		}
	}

	public virtual int HeadAddress
	{
		get
		{
			return headAddress;
		}
		set
		{
			if (value != headAddress && value >= 0)
			{
				int num = ((headAddress - value > 0) ? (headAddress - value) : (value - headAddress));
				headAddress = value;
				addressGrid?.ClearAll();
				if (AddressList.Count > 0)
				{
					ResetAddressInfo();
				}
				addressGrid?.HeadAddressChanged(value);
			}
		}
	}

	public virtual int RegisterNum
	{
		get
		{
			return registerNum;
		}
		set
		{
			if (value != registerNum && value > 0)
			{
				if (value > registerNum)
				{
					addressGrid?.RegisterNumChanged(isAddGrid: true, value);
				}
				else
				{
					addressGrid?.RegisterNumChanged(isAddGrid: false, value);
				}
				registerNum = value;
			}
		}
	}

	public virtual object AddressDevice => (GetTopBaseNode() as AlgorithmTabRoot).Owner;

	public virtual string ShowType
	{
		get
		{
			return showType;
		}
		set
		{
			if (value != showType)
			{
				showType = value;
				OnPropertyChanged("ShowType");
			}
		}
	}

	public virtual int CurAddressNum
	{
		get
		{
			return curAddressNum;
		}
		set
		{
			curAddressNum = ((value >= 0) ? value : 0);
			OnPropertyChanged("CurAddressNum");
		}
	}

	public bool CanHide
	{
		get
		{
			return canHide;
		}
		set
		{
			if (ShowType == AppLocalizationService.GetLang("Lang_GridHide"))
			{
				canHide = value;
				OnPropertyChanged("CanHide");
			}
		}
	}

	public ICommand ShowCommand
	{
		get
		{
			if (showCommand == null)
			{
				showCommand = new DelegateCommand<object>((Action<object>)ShowCmdExecute);
			}
			return (ICommand)showCommand;
		}
	}

	public virtual void ResetAddressInfo()
	{
	}

	public virtual void DivideAddressInfo(AddressInfo info)
	{
	}

	public virtual void ShowCmdExecute(object sender)
	{
		if (sender is AddressGridControl)
		{
			if (ShowType == AppLocalizationService.GetLang("Lang_GridHide"))
			{
				FoldAction();
			}
			else
			{
				UnfoldAction();
			}
		}
	}

	public virtual void UnfoldAction()
	{
		addressGrid.UnfoldAction();
		ShowType = AppLocalizationService.GetLang("Lang_GridHide");
	}

	public virtual void FoldAction()
	{
		if (addressGrid.FoldAction())
		{
			ShowType = AppLocalizationService.GetLang("Lang_GridShow");
		}
	}

	public virtual void DeleteInfoBatch(List<int> deleteIdList)
	{
	}

	public virtual void ClearAll()
	{
	}

	public virtual void HeadAddressChanged(int value)
	{
	}

	public virtual void RegisterNumChanged(int value)
	{
	}

	public virtual int CheckGridVisible(AddressInfo newInfo)
	{
		return 0;
	}

	public virtual int AddAddressInfo(AddressInfo info)
	{
		return 0;
	}

	public virtual void DeleteAddress(AddressInfo Info)
	{
	}

	public virtual void ModifyAddressInfo(AddressInfo oldInfo, AddressInfo newInfo)
	{
	}

	public virtual void UpdataRecvMsg(int addressId, string msg)
	{
	}

	public virtual void UpdateAddressType(int addressId, int type)
	{
	}

	public virtual bool CheckHeadChangedID(int num, bool isAdd, ref List<int> outId)
	{
		return true;
	}
}
