using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class CommunicationAddress : ModuleTagInfo, ITreeNode
{
	public delegate void RecvMsgRecordChangedHandler();

	private object lockObj = new object();

	private CommunicationType commType;

	private int index;

	private bool isSelected;

	private bool isExpanded;

	private bool isEnabled;

	private string oldName;

	private string name;

	private string nodeID;

	private string recvMsgRecord;

	public int updataIndex;

	private bool isUpdata = true;

	private DateTime time;

	private int softElementNum = 256;

	public int RecvLen;

	private bool isAddAddress;

	private AlgorithmTabRoot deviceAlgorithmTabItems;

	public CommunicationType CommType
	{
		get
		{
			return commType;
		}
		set
		{
			commType = value;
		}
	}

	public bool IsAddress => true;

	public int SoftElementNum
	{
		get
		{
			return softElementNum;
		}
		set
		{
			if (softElementNum != value)
			{
				softElementNum = value;
				OnPropertyChanged("SoftElementNum");
			}
		}
	}

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			if (isEnabled != value)
			{
				isEnabled = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value != name)
			{
				name = value;
				oldName = name;
				OnPropertyChanged("Name");
				_ = IsModified;
			}
		}
	}

	public virtual string DisplayType => GetType().Name;

	public string DisplayName => nNodeID + " " + Name;

	public string DisplayNameA => DisplayName;

	public string DisplayNameB => (Parent as CommunicationDevice).DisplayNameA + "-" + DisplayName;

	public bool IsModified { get; set; }

	public byte[] ChszRecvCurMsg { get; set; }

	public List<List<byte>> ChszRecvRecord { get; set; }

	public List<string> ChszRecvTime { get; set; }

	public string RecvMsgRecord
	{
		get
		{
			return recvMsgRecord;
		}
		set
		{
			if (value != recvMsgRecord)
			{
				recvMsgRecord = value;
				OnPropertyChanged("RecvMsgRecord");
				OnRecvMsgRecordChanged?.Invoke();
			}
		}
	}

	public int RecvMsgRecordLen { get; set; }

	public int RecvMsgCurrentLen { get; set; }

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			if (value != isExpanded)
			{
				isExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (value != isSelected)
			{
				isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public string NodeID => nNodeID.ToString();

	public ITreeNode Parent { get; set; }

	public bool IsAddAddress
	{
		get
		{
			return isAddAddress;
		}
		set
		{
			if (isAddAddress != value)
			{
				isAddAddress = value;
				OnPropertyChanged("IsAddAddress");
			}
		}
	}

	public override AlgorithmTabRoot AlgorithmItems
	{
		get
		{
			return deviceAlgorithmTabItems;
		}
		set
		{
			deviceAlgorithmTabItems = value;
			deviceAlgorithmTabItems.Owner = this;
			OnPropertyChanged("AlgorithmItems");
		}
	}

	public bool IsPollEnable
	{
		get
		{
			try
			{
				if (AlgorithmItems == null)
				{
					return false;
				}
				Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
				if (category == null)
				{
					return false;
				}
				object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
				if (obj == null || !(obj is GateWay.XmlParser.ParamTab.Boolean { CurValueA: var curValueA }))
				{
					return false;
				}
				return curValueA;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("IsPollEnable get is error:" + ex.ToString());
				return false;
			}
		}
	}

	public int SoftElementType
	{
		get
		{
			try
			{
				if (AlgorithmItems == null)
				{
					return 0;
				}
				Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
				if (category == null)
				{
					return 0;
				}
				object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "SoftElementType");
				if (obj == null || !(obj is Enumeration { CurValueA: var curValueA }))
				{
					return 0;
				}
				return curValueA;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("IsPollEnable get is error:" + ex.ToString());
				return 0;
			}
		}
	}

	public int DB
	{
		get
		{
			try
			{
				if (AlgorithmItems == null)
				{
					return 0;
				}
				Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
				if (category == null)
				{
					return 0;
				}
				object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "DB");
				if (obj == null || !(obj is Integer { CurValueA: var curValueA }))
				{
					return 0;
				}
				return curValueA;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("IsPollEnable get is error:" + ex.ToString());
				return 0;
			}
		}
	}

	public event RecvMsgRecordChangedHandler OnRecvMsgRecordChanged;

	public CommunicationAddress()
	{
		commType = CommunicationType.None;
		isSelected = false;
		isExpanded = false;
		isEnabled = true;
		index = -1;
		nodeID = Guid.NewGuid().ToString();
	}

	public static List<NameValueItem> GetAssociateAddressRule(AlgorithmTabRoot algorithmTabRoot)
	{
		try
		{
			if (algorithmTabRoot == null)
			{
				return null;
			}
			Category category = (Category)((algorithmTabRoot.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
			if (category == null)
			{
				return null;
			}
			object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "AssociateAddressRule");
			if (obj != null && obj is GateWay.XmlParser.ParamTab.String obj2 && !string.IsNullOrEmpty(obj2.CurValueA))
			{
				string[] rules = obj2.CurValueA.Split(';');
				IEnumerable<object> enumerable = category.ItemsA.Where((object p) => p is NameValueItem nameValueItem && rules.Contains(nameValueItem.Name));
				return (enumerable == null) ? null : enumerable.Cast<NameValueItem>()?.ToList();
			}
			return null;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("AssociateAddressRule get is error:" + ex.ToString());
			return null;
		}
	}

	public override string ToString()
	{
		return "CommAddress_" + index + "_" + commType;
	}

	public virtual void CurValueChanged(object sender, EventArgs e)
	{
		if (false)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_InfoTips"), AppLocalizationService.GetLang("Lang_ParamSetFail"), MessageButtons.Normal, MessageIcons.Error);
		}
	}

	public void CutOffRecv()
	{
		int num = 0;
		while (RecvLen > 8192)
		{
			RecvLen -= ChszRecvRecord[num].Count;
			ChszRecvRecord.RemoveAt(num);
			ChszRecvTime.RemoveAt(num);
		}
	}

	public void ShowRecvMsg(byte[] curBytes)
	{
		bool flag = false;
		if ((DateTime.Now - time).Seconds > 1 || time.Year < 2021)
		{
			time = DateTime.Now;
			flag = true;
		}
		if (curBytes == null || curBytes.Length == 0)
		{
			return;
		}
		if (ChszRecvRecord == null)
		{
			ChszRecvRecord = new List<List<byte>>();
		}
		List<byte> list = new List<byte>();
		list = curBytes.ToList();
		lock (CommunicationDeviceMgr.lockObj)
		{
			string item = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss\\:fff");
			if (ChszRecvTime == null)
			{
				ChszRecvTime = new List<string>();
			}
			if (ChszRecvRecord.Count >= 200)
			{
				RecvLen -= ChszRecvRecord[0].Count;
				ChszRecvRecord.RemoveAt(0);
				ChszRecvTime.RemoveAt(0);
				isUpdata = false;
			}
			ChszRecvRecord.Add(list);
			if (ChszRecvTime.Count < ChszRecvRecord.Count)
			{
				ChszRecvTime.Add(item);
			}
			RecvLen += list.Count;
			if (RecvLen > 8192)
			{
				CutOffRecv();
				isUpdata = false;
			}
		}
		if (!CommunicationDeviceMgr.IsVM || CommunicationDeviceMgr.IsShowMsg)
		{
			if (isUpdata)
			{
				UpdateShowText();
			}
			else
			{
				ShowTypeChanged(CommunicationDeviceMgr.Instance.IsHexShow);
			}
			if (flag)
			{
				UpdataAddressInfo("");
			}
		}
	}

	public void UpdateShowText()
	{
		if (!isUpdata)
		{
			ShowTypeChanged(CommunicationDeviceMgr.Instance.IsHexShow);
			return;
		}
		lock (CommunicationDeviceMgr.lockObj)
		{
			if (ChszRecvRecord == null)
			{
				return;
			}
			if (CommunicationDeviceMgr.Instance.IsHexShow)
			{
				for (int i = updataIndex; i < ChszRecvRecord.Count; i++)
				{
					RecvMsgRecordLen = ChszRecvRecord[i].Count;
					RecvMsgRecord = RecvMsgRecord + "#" + (i + 1) + " [" + ChszRecvTime[i] + "] ";
					RecvMsgRecord += CommonTool.ByteToHexStr(ChszRecvRecord[i].ToArray(), RecvMsgRecordLen, " ");
					RecvMsgRecord += Environment.NewLine;
				}
			}
			else
			{
				for (int j = updataIndex; j < ChszRecvRecord.Count; j++)
				{
					RecvMsgRecordLen = ChszRecvRecord[j].Count;
					RecvMsgRecord = RecvMsgRecord + "#" + (j + 1) + " [" + ChszRecvTime[j] + "] ";
					RecvMsgRecord += CommonTool.ByteToStr(ChszRecvRecord[j].ToArray(), RecvMsgRecordLen);
					RecvMsgRecord += Environment.NewLine;
				}
			}
			updataIndex = ChszRecvRecord.Count;
		}
	}

	public void ShowTypeChanged(bool isHexShow)
	{
		lock (CommunicationDeviceMgr.lockObj)
		{
			if (ChszRecvRecord == null)
			{
				return;
			}
			string text = string.Empty;
			if (isHexShow)
			{
				for (int i = 0; i < ChszRecvRecord.Count; i++)
				{
					RecvMsgRecordLen = ChszRecvRecord[i].Count;
					text = text + "#" + (i + 1) + " [" + ChszRecvTime[i] + "] ";
					text += CommonTool.ByteToHexStr(ChszRecvRecord[i].ToArray(), RecvMsgRecordLen, " ");
					text += Environment.NewLine;
				}
			}
			else
			{
				for (int j = 0; j < ChszRecvRecord.Count; j++)
				{
					RecvMsgRecordLen = ChszRecvRecord[j].Count;
					text = text + "#" + (j + 1) + " [" + ChszRecvTime[j] + "] ";
					text += CommonTool.ByteToStr(ChszRecvRecord[j].ToArray(), RecvMsgRecordLen);
					text += Environment.NewLine;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				RecvMsgRecord = text;
				updataIndex = ChszRecvRecord.Count;
				isUpdata = true;
			}
		}
	}

	public void UpdataAddressInfo(string msg, bool isSyn = false)
	{
		string text = "";
		if (isSyn)
		{
			text = msg;
		}
		else if (ChszRecvRecord.Count > 0)
		{
			text = CommonTool.ByteToCanReadStr(ChszRecvRecord[ChszRecvRecord.Count - 1].ToArray(), ChszRecvRecord[ChszRecvRecord.Count - 1].Count);
		}
		if ((Parent as CommunicationDevice).style == CommunicationDevice.AddressStyle.LIST_STYLE)
		{
			AddressObject addressObject = (Parent as CommunicationDevice).AddressParams.FirstOrDefault((AddressObject p) => p.nNodeID == nNodeID);
			if (addressObject != null)
			{
				addressObject.NameA = DisplayName;
				addressObject.CurrentMsgA = text;
			}
		}
		else
		{
			(Parent as CommunicationDevice).addressDataSet?.UpdataRecvMsg(nNodeID, text);
		}
	}

	public void UpdateAddressType(int type)
	{
		if ((Parent as CommunicationDevice).style == CommunicationDevice.AddressStyle.GRID_STYLE)
		{
			(Parent as CommunicationDevice).addressDataSet?.UpdateAddressType(nNodeID, type);
		}
	}

	public string GetFunctionCode()
	{
		return string.Empty;
	}

	public void Dispose()
	{
		if (AlgorithmItems == null)
		{
			return;
		}
		Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
		if (category != null)
		{
			object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "AssociatedAddress");
			if (obj != null && obj is EnumEntryAdr enumEntryAdr)
			{
				enumEntryAdr.OnValueChanged -= CommunicationDeviceMgr.Instance.AssociatedList_OnValueChanged;
			}
			object obj2 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
			if (obj2 != null && obj2 is GateWay.XmlParser.ParamTab.Boolean boolean)
			{
				boolean.OnValueChanged -= CommunicationDeviceMgr.Instance.PollStatus_OnValueChanged;
			}
		}
	}
}
