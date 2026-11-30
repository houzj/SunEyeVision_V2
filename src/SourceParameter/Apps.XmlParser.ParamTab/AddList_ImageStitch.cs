using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Xml;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.ErrorCodes;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.Xml;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceContracts;

using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.SourceParameter.ParamTab;

public class AddList_ImageStitch : AddList_MultiSubModel
{
	private const string MODULE_NAME = "ImageRoi";

	private const string ADD_FLAG = "Add:";

	private bool isInit = false;

	protected override void CloseTab(SubData_EdgeInspGroup item)
	{
		if (item != null && item.IsOpenDetail)
		{
			item.IsOpenDetail = false;
			(item.EnumEntrysA[1] as SubModuleInfoItemEx).Checked_Btn1 = false;
			item.SetListSource(null, 0);
		}
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		Headers = null;
		string displayName = "ImageSourceModule";
		string displayName2 = "Lang_ROISet";
		HeadItem headItem = new HeadItem
		{
			DisplayName = displayName,
			Width = 120.0
		};
		headItem.SetParentNode(this);
		HeadItem headItem2 = new HeadItem
		{
			DisplayName = displayName2,
			Width = 150.0
		};
		headItem2.SetParentNode(this);
		HeadersA = new ObservableCollection<HeadItem> { headItem, headItem2 };
		return this;
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
	}

	public override void OnInniterBusinessFinish()
	{
		base.OnInniterBusinessFinish();
		foreach (SubData item in EnumEntrysA)
		{
			if (item is SubData_EdgeInspGroup { SourceTab: not null } subData_EdgeInspGroup)
			{
				subData_EdgeInspGroup.SourceTab.DoFinish();
			}
		}
		CurItem = null;
	}

	public override void DoAdd(string value = null, string hashCode = null, int moduleInfo = -1)
	{
		bool flag = false;
		if (hashCode == null)
		{
			flag = true;
		}
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: IVmModule owner } algorithmTabRoot) || AddItemTemplates == null)
		{
			return;
		}
		SubModuleInfo subModuleInfo = AddItemTemplates.FirstOrDefault((SubModuleInfo p) => p.Name == "ImageRoi");
		if (subModuleInfo == null)
		{
			return;
		}
		SubModuleInfo subModuleInfo2 = subModuleInfo.Clone<SubModuleInfo>();
		if (subModuleInfo2 != null)
		{
			subModuleInfo2.IsHasIndex = true;
			subModuleInfo2.IndexA = value;
			subModuleInfo2.HashCode = hashCode ?? GenerateUniqueText();
			subModuleInfo2.SetParentNode(owner);
			if (subModuleInfo2.ModuleParamRoot != null)
			{
				subModuleInfo2.ModuleParamRoot.Owner = owner;
			}
			if (flag)
			{
				AddIo(subModuleInfo2);
				SetParamUnit("Add:" + subModuleInfo2.HashCode + "_" + subModuleInfo2.Name + value);
			}
			if (subModuleInfo2.AlgorithmRoot != null)
			{
				subModuleInfo2.AlgorithmRoot.Owner = owner;
				subModuleInfo2.AlgorithmRoot.UserStringData = owner.Params;
				subModuleInfo2.AlgorithmRoot.HashCode = subModuleInfo2.HashCode;
				subModuleInfo2.AlgorithmRoot.Root = algorithmTabRoot;
				subModuleInfo2.AlgorithmRoot.ChangeItemNames(subModuleInfo2.HashCode);
			}
			AddItem(subModuleInfo2);
		}
	}

	private void AddIo(SubModuleInfo newNode)
	{
		if (newNode == null)
		{
			return;
		}
		SubParamRoot moduleParamRoot = newNode.ModuleParamRoot;
		if (moduleParamRoot == null)
		{
			return;
		}
		SunEyeVision.SourceParameter.Category paramCategoryByName = moduleParamRoot.GetParamCategoryByName("Input");
		if (paramCategoryByName == null || !(moduleParamRoot.Owner is VmModule vmModule))
		{
			return;
		}
		foreach (object item in paramCategoryByName.ItemsA)
		{
			ChangeParamName(item, newNode.HashCode);
			DynamicVmIO dynamicVmIO = vmModule.AddIO(item, vmModule, vmModule.Inputs);
		}
	}

	private void ChangeParamName(object obj, string hashCode)
	{
		if (obj is Combination combination)
		{
			combination.Name = combination.Name + "_" + hashCode;
			{
				foreach (object filter2 in combination.Filters)
				{
					ChangeParamName(filter2, hashCode);
				}
				return;
			}
		}
		if (obj is Filter filter)
		{
			filter.Name = filter.Name + "_" + hashCode;
		}
	}

	internal void DeleteIo(string hashCode)
	{
		AlgorithmTabRoot algorithmTabRoot = GetTopBaseNode() as AlgorithmTabRoot;
		VmModule vmModule = algorithmTabRoot.Owner as VmModule;
		List<VmIO> list = vmModule.Inputs.Where((VmIO p) => p.Name.EndsWith(hashCode + "%")).ToList();
		foreach (VmIO item in list)
		{
			vmModule.RemoveIo("Input", item);
		}
	}

	private void AddItem(SubModuleInfo node)
	{
		SubModuleInfoItemEx subModuleInfoItemEx = new SubModuleInfoItemEx
		{
			DisplayType = "Lable_EdgeInspGroup"
		};
		SubModuleInfoItemEx subModuleInfoItemEx2 = new SubModuleInfoItemEx
		{
			DisplayType = "ButtonCommand_ImageStitch"
		};
		SubData_EdgeInspGroup subData_EdgeInspGroup = new SubData_EdgeInspGroup
		{
			info = node,
			EnumEntrysA = new ObservableCollection<object> { subModuleInfoItemEx, subModuleInfoItemEx2 }
		};
		subModuleInfoItemEx.SetParentNode(subData_EdgeInspGroup);
		subModuleInfoItemEx2.SetParentNode(subData_EdgeInspGroup);
		subData_EdgeInspGroup.SetParentNode(this);
		EnumEntrysA.Add(subData_EdgeInspGroup);
	}

	public void UpdateRoiList(int nImageNum)
	{
		try
		{
			if (!isInit)
			{
				return;
			}
			int count = EnumEntrysA.Count;
			if (nImageNum > count)
			{
				for (int i = count; i < nImageNum; i++)
				{
					DoAdd(i.ToString());
				}
			}
			else
			{
				if (nImageNum >= count)
				{
					return;
				}
				for (int num = count - 1; num >= nImageNum; num--)
				{
					if (EnumEntrysA.ElementAt(num) is SubData_EdgeInspGroup subData_EdgeInspGroup)
					{
						if (subData_EdgeInspGroup.EnumEntrys != null)
						{
							foreach (object enumEntry in subData_EdgeInspGroup.EnumEntrys)
							{
								if (enumEntry is IDelete)
								{
									(enumEntry as IDelete).Delete();
								}
							}
						}
						foreach (ROISelecter rOISelecter in subData_EdgeInspGroup.info.AlgorithmRoot.ROISelecters)
						{
							rOISelecter.NormalizeROIList.Clear();
						}
						DeleteIo(subData_EdgeInspGroup.info.HashCode);
					}
					EnumEntrysA.RemoveAt(num);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("UpdateRoiList error：" + ex.Message);
		}
	}

	public override int GetParamUnit()
	{
		try
		{
			if (!isInit)
			{
				IUserStringData moduleTagInfo = GetModuleTagInfo();
				Value = moduleTagInfo[ComName];
				LogHelper.objLog.Info("ComName：" + ComName + " Value--" + Value);
				ParseValue();
				isInit = true;
			}
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error("获取参数：" + ComName + "失败：" + ex.Message);
			return -1;
		}
	}

	private void ParseValue()
	{
		if (string.IsNullOrEmpty(Value))
		{
			return;
		}
		string[] array = Value.Split(' ');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('_');
			if (array3.Length != 2)
			{
				DoAdd(text);
				continue;
			}
			string value = array3[0];
			string hashCode = array3[1];
			DoAdd(value, hashCode);
		}
		if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
		{
			VmModule vmModule = algorithmTabRoot.Owner as VmModule;
			vmModule.LoadModuleRelateIO();
		}
	}

	public int SetParamUnit(string val)
	{
		try
		{
			LogHelper.objLog.Info("ComName：" + ComName + " value--" + val);
			IUserBytesData moduleTagInfo = GetModuleTagInfo();
			moduleTagInfo[ComName] = Encoding.UTF8.GetBytes(val);
			return 0;
		}
		catch (VmException ex)
		{
			MyItemState = ItemState.SetParamErro;
			string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			HikMessageBox.Show(errorInfo, MessageIcons.Error);
			LogHelper.Error("设置参数：" + ComName + "失败：" + errorInfo);
			return -1;
		}
		catch (Exception ex2)
		{
			MyItemState = ItemState.SetParamErro;
			int nErrorCode = 0;
			try
			{
				nErrorCode = Convert.ToInt32(ex2.Message, 16);
			}
			catch
			{
			}
			string errorInfo2 = ErrorCodeInfo.GetErrorInfo(nErrorCode);
			HikMessageBox.Show(errorInfo2, MessageIcons.Error);
			LogHelper.Error("设置参数：" + ComName + "失败：" + ex2.Message + errorInfo2);
			return -1;
		}
	}

	public static string GenerateUniqueText(int num = 8)
	{
		string text = string.Empty;
		string text2 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		char[] array = new char[num];
		byte[] array2 = Guid.NewGuid().ToByteArray();
		for (int i = 0; i < num; i++)
		{
			array[i] = text2[(array2[i] + array2[num + i]) % 35];
		}
		char[] array3 = array;
		foreach (char c in array3)
		{
			text += c;
		}
		return text;
	}
}
