using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Apps.Data;
using Apps.ErrorCode;
using Apps.Localization;
using Apps.Log;
using Apps.UIHelper.Extern;
using Hik.Util;
using Hik.Util.Compress;
using Hik.Util.FileUtils;
using HikExternalCall.Common;
using UIVersionControlManager;
using VM.Controls;
using VM.PlatformSDKCS;
using VM.Utility;
using VM.Utility.SingleInstance;
using VMControls.BaseInterface;
using VMControls.Interface;
using VMControls.Interface.CustomAttribute;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("VM.Core")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Microsoft")]
[assembly: AssemblyProduct("VM.Core")]
[assembly: AssemblyCopyright("Copyright © Microsoft 2020")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("5c98e404-3bdc-4373-9ba4-30cf83730ddb")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("1.0.0.0")]
[module: UnverifiableCode]
namespace VM.Core;

/// <summary>
/// DynamicInput3D
/// </summary>
public class DynamicInput
{
	private uint ModuleID;

	/// <summary>
	/// 动态输入
	/// </summary>
	/// <param name="nModuId"></param>
	public DynamicInput(uint nModuId)
	{
		ModuleID = nModuId;
	}

	public void SetInputImage_V2(string strParamName, ImageBaseData stImageData)
	{
		if (string.IsNullOrEmpty(strParamName) || stImageData == null || (17301505 == stImageData.Pixelformat && (int)stImageData.DataLen < stImageData.Width * stImageData.Height) || ((35127316 == stImageData.Pixelformat || 35127329 == stImageData.Pixelformat) && (int)stImageData.DataLen < stImageData.Width * stImageData.Height * 3))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 4;
		string[] array = new string[1];
		string[] array2 = new string[3];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("IMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("int" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						array2[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
						continue;
					}
					if ("image" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						array[0] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
						continue;
					}
					VmException ex5 = new VmException(-536870129);
					throw ex5;
				}
				VmException ex6 = new VmException(-536870129);
				throw ex6;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			VmException ex7 = new VmException(-536870881);
			throw ex7;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 3
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array3 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[3];
		string str = array2[0];
		array3[0].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 128);
		array3[0].nValueNum = 1;
		array3[0].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[0].nValueNum);
		List<byte> list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stImageData.Width));
		Marshal.Copy(list.ToArray(), 0, array3[0].pIntValue, list.Count);
		string str2 = array2[1];
		array3[1].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str2, 128);
		array3[1].nValueNum = 1;
		array3[1].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[1].nValueNum);
		list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stImageData.Height));
		Marshal.Copy(list.ToArray(), 0, array3[1].pIntValue, list.Count);
		string str3 = array2[2];
		array3[2].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str3, 128);
		array3[2].nValueNum = 1;
		int num4 = 0;
		if (17301505 == stImageData.Pixelformat)
		{
			num4 = stImageData.Pixelformat;
			array3[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[2].nValueNum);
			list = new List<byte>();
			list.AddRange(DataTransf.IntToByte(num4));
			Marshal.Copy(list.ToArray(), 0, array3[2].pIntValue, list.Count);
		}
		else
		{
			if (35127316 != stImageData.Pixelformat && 35127329 != stImageData.Pixelformat)
			{
				VmException ex8 = new VmException(-536870911);
				throw ex8;
			}
			num4 = stImageData.Pixelformat;
			array3[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[2].nValueNum);
			list = new List<byte>();
			list.AddRange(DataTransf.IntToByte(num4));
			Marshal.Copy(list.ToArray(), 0, array3[2].pIntValue, list.Count);
		}
		pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
		list = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array4 = array3;
		foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array4)
		{
			list.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
		}
		Marshal.Copy(list.ToArray(), 0, pstIntListInfo.pstIntValueList, list.Count);
		num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		for (int l = 0; l < pstIntListInfo.nNum; l++)
		{
			if (IntPtr.Zero != array3[l].pIntValue)
			{
				Marshal.FreeHGlobal(array3[l].pIntValue);
				array3[l].pIntValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex9 = new VmException(num);
			throw ex9;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str4 = array[0];
		pstImageInfo.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str4, 128);
		pstImageInfo.nDataLen = stImageData.DataLen;
		pstImageInfo.pData = stImageData.ImageDataPtr;
		num = ServerSDKAPI.IMVS_SetInputImage(CVmObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			VmException ex10 = new VmException(num);
			throw ex10;
		}
	}

	public void SetInputBox(string strParamName, List<RectBox> stRoiBox)
	{
		if (string.IsNullOrEmpty(strParamName) || stRoiBox == null || stRoiBox.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 5;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("ROIBOX" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
				else
				{
					if (2 != iMVS_MODULE_IO_INFO2.nDataType)
					{
						continue;
					}
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex7 = new VmException(-536870129);
							throw ex7;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			float[] array2 = new float[stRoiBox.Count];
			float[] array3 = new float[stRoiBox.Count];
			float[] array4 = new float[stRoiBox.Count];
			float[] array5 = new float[stRoiBox.Count];
			float[] array6 = new float[stRoiBox.Count];
			for (int l = 0; l < stRoiBox.Count; l++)
			{
				array2[l] = stRoiBox[l].CenterPoint.X;
				array3[l] = stRoiBox[l].CenterPoint.Y;
				array4[l] = stRoiBox[l].BoxWidth;
				array5[l] = stRoiBox[l].BoxHeight;
				array6[l] = stRoiBox[l].Angle;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array2);
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			list.Add(array6);
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = num2
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array7 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array7[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array[m], 128);
				array7[m].nValueNum = stRoiBox.Count;
				array7[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array7[m].nValueNum);
				list2 = new List<byte>();
				float[] array8 = list[m];
				foreach (float val in array8)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array7[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array9 = array7;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array9)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array7[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array7[num5].pFloatValue);
					array7[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputAnnulus(string strParamName, List<Annulus> stAnnulus)
	{
		if (string.IsNullOrEmpty(strParamName) || stAnnulus == null || stAnnulus.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 6;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("ROIANNULUS" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
				else
				{
					if (2 != iMVS_MODULE_IO_INFO2.nDataType)
					{
						continue;
					}
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex7 = new VmException(-536870129);
							throw ex7;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 6
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stAnnulus.Count];
			float[] array4 = new float[stAnnulus.Count];
			float[] array5 = new float[stAnnulus.Count];
			float[] array6 = new float[stAnnulus.Count];
			float[] array7 = new float[stAnnulus.Count];
			float[] array8 = new float[stAnnulus.Count];
			for (int l = 0; l < stAnnulus.Count; l++)
			{
				array3[l] = stAnnulus[l].CenterPoint.X;
				array4[l] = stAnnulus[l].CenterPoint.Y;
				array5[l] = stAnnulus[l].InnerRadius;
				array6[l] = stAnnulus[l].OuterRadius;
				array7[l] = stAnnulus[l].StartAngle;
				array8[l] = stAnnulus[l].AngleExtend;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			list.Add(array6);
			list.Add(array7);
			list.Add(array8);
			string[] array9 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array9[m], 128);
				array2[m].nValueNum = stAnnulus.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array10 = list[m];
				foreach (float val in array10)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array11 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array11)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputCircle(string strParamName, List<Circle> stCircle)
	{
		if (string.IsNullOrEmpty(strParamName) || stCircle == null || stCircle.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 3;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("CIRCLE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex6 = new VmException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex7 = new VmException(-536870129);
						throw ex7;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 3
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stCircle.Count];
			float[] array4 = new float[stCircle.Count];
			float[] array5 = new float[stCircle.Count];
			for (int l = 0; l < stCircle.Count; l++)
			{
				array3[l] = stCircle[l].Radius;
				array4[l] = stCircle[l].CenterPoint.X;
				array5[l] = stCircle[l].CenterPoint.Y;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			string[] array6 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array6[m], 128);
				array2[m].nValueNum = stCircle.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array7 = list[m];
				foreach (float val in array7)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array8 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array8)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputEllipse(string strParamName, List<Ellipse> stEllipse)
	{
		if (string.IsNullOrEmpty(strParamName) || stEllipse == null || stEllipse.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 5;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("ELLIPSE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex6 = new VmException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex7 = new VmException(-536870129);
						throw ex7;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 5
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stEllipse.Count];
			float[] array4 = new float[stEllipse.Count];
			float[] array5 = new float[stEllipse.Count];
			float[] array6 = new float[stEllipse.Count];
			float[] array7 = new float[stEllipse.Count];
			for (int l = 0; l < stEllipse.Count; l++)
			{
				array3[l] = stEllipse[l].CenterPoint.X;
				array4[l] = stEllipse[l].CenterPoint.Y;
				array5[l] = stEllipse[l].MajorRadius;
				array6[l] = stEllipse[l].MinorRadius;
				array7[l] = stEllipse[l].Angle;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			list.Add(array6);
			list.Add(array7);
			string[] array8 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array8[m], 128);
				array2[m].nValueNum = stEllipse.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array9 = list[m];
				foreach (float val in array9)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array10 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array10)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputLine(string strParamName, List<Line> stLine)
	{
		if (string.IsNullOrEmpty(strParamName) || stLine == null || stLine.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 4;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("LINE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 != iMVS_MODULE_IO_INFO2.nDataType)
				{
					continue;
				}
				if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
				{
					VmException ex5 = new VmException(-536870129);
					throw ex5;
				}
				for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
				{
					ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 4
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stLine.Count];
			float[] array4 = new float[stLine.Count];
			float[] array5 = new float[stLine.Count];
			float[] array6 = new float[stLine.Count];
			for (int l = 0; l < stLine.Count; l++)
			{
				array3[l] = stLine[l].StartPoint.X;
				array4[l] = stLine[l].StartPoint.Y;
				array5[l] = stLine[l].EndPoint.X;
				array6[l] = stLine[l].EndPoint.Y;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			list.Add(array6);
			string[] array7 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array7[m], 128);
				array2[m].nValueNum = stLine.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array8 = list[m];
				foreach (float val in array8)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array9 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array9)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex7 = new VmException(num);
				throw ex7;
			}
			return;
		}
		VmException ex8 = new VmException(-536870881);
		throw ex8;
	}

	public void SetInputPoint(string strParamName, List<PointF> stPointF)
	{
		if (string.IsNullOrEmpty(strParamName) || stPointF == null || stPointF.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 2;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 2
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stPointF.Count];
			float[] array4 = new float[stPointF.Count];
			for (int k = 0; k < stPointF.Count; k++)
			{
				array3[k] = stPointF[k].X;
				array4[k] = stPointF[k].Y;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			string[] array5 = array;
			List<byte> list2;
			for (int l = 0; l < pstFloatListInfo.nNum; l++)
			{
				array2[l].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array5[l], 128);
				array2[l].nValueNum = stPointF.Count;
				array2[l].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[l].nValueNum);
				list2 = new List<byte>();
				float[] array6 = list[l];
				foreach (float val in array6)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[l].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array7 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array7)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num4 = 0; num4 < pstFloatListInfo.nNum; num4++)
			{
				if (IntPtr.Zero != array2[num4].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num4].pFloatValue);
					array2[num4].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex6 = new VmException(num);
				throw ex6;
			}
			return;
		}
		VmException ex7 = new VmException(-536870881);
		throw ex7;
	}

	public void SetInputFixture(string strParamName, Fixture stFixture)
	{
		if (string.IsNullOrEmpty(strParamName) || stFixture == null)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 10;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("FIXTURE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
				else
				{
					if (2 != iMVS_MODULE_IO_INFO2.nDataType)
					{
						continue;
					}
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex7 = new VmException(-536870129);
							throw ex7;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 10
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[pstFloatListInfo.nNum];
			array3[0] = stFixture.stInitPoint.X;
			array3[1] = stFixture.stInitPoint.Y;
			array3[2] = stFixture.fInitAngle;
			array3[3] = stFixture.fInitScaleX;
			array3[4] = stFixture.fInitScaleY;
			array3[5] = stFixture.stRunPoint.X;
			array3[6] = stFixture.stRunPoint.Y;
			array3[7] = stFixture.fRunAngle;
			array3[8] = stFixture.fRunScaleX;
			array3[9] = stFixture.fRunScaleY;
			string[] array4 = array;
			List<byte> list;
			for (int l = 0; l < pstFloatListInfo.nNum; l++)
			{
				array2[l].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array4[l], 128);
				array2[l].nValueNum = 1;
				array2[l].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[l].nValueNum);
				list = new List<byte>();
				list.AddRange(DataTransf.FloatToByte(array3[l]));
				Marshal.Copy(list.ToArray(), 0, array2[l].pFloatValue, list.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array5 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array5)
			{
				list.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int n = 0; n < pstFloatListInfo.nNum; n++)
			{
				if (IntPtr.Zero != array2[n].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[n].pFloatValue);
					array2[n].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputPointset(string strParamName, List<MatchOutline> stMatchOutline)
	{
		if (string.IsNullOrEmpty(strParamName) || stMatchOutline == null || stMatchOutline.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 2;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("CONTOURPOINTS" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType && "float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
				{
					array[0] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			VmException ex5 = new VmException(-536870881);
			throw ex5;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstPointsetInfo = default;
		string str = array[0];
		List<byte> list = new List<byte>();
		foreach (MatchOutline item in stMatchOutline)
		{
			foreach (MatchPoint matchOutlinePoint in item.MatchOutlinePoints)
			{
				list.AddRange(DataTransf.Structure2Bytes(matchOutlinePoint));
			}
		}
		pstPointsetInfo.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 128);
		pstPointsetInfo.nDataLen = (uint)list.Count;
		pstPointsetInfo.pData = Marshal.AllocHGlobal(list.Count * Marshal.SizeOf(typeof(MatchPoint)));
		Marshal.Copy(list.ToArray(), 0, pstPointsetInfo.pData, list.Count);
		num = ServerSDKAPI.IMVS_SetInputPointset(CVmObjectBase.mhandle, ModuleID, ref pstPointsetInfo);
		ExternalCallHelper.FreeBytesIntPtr(pstPointsetInfo.pData);
		if (num != 0)
		{
			VmException ex6 = new VmException(num);
			throw ex6;
		}
	}

	public void SetInputRect(string strParamName, List<RectF> stRectF)
	{
		if (string.IsNullOrEmpty(strParamName) || stRectF == null || stRectF.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 4;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("Rect" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
				else
				{
					if (2 != iMVS_MODULE_IO_INFO2.nDataType)
					{
						continue;
					}
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex7 = new VmException(-536870129);
							throw ex7;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 4
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stRectF.Count];
			float[] array4 = new float[stRectF.Count];
			float[] array5 = new float[stRectF.Count];
			float[] array6 = new float[stRectF.Count];
			for (int l = 0; l < stRectF.Count; l++)
			{
				array3[l] = stRectF[l].RectPoint.X;
				array4[l] = stRectF[l].RectPoint.Y;
				array5[l] = stRectF[l].RectWidth;
				array6[l] = stRectF[l].RectHeight;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			list.Add(array6);
			string[] array7 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array7[m], 128);
				array2[m].nValueNum = stRectF.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array8 = list[m];
				foreach (float val in array8)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array9 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array9)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	public void SetInputClassInfo(string strParamName, List<ClassInfo> stClassInfo)
	{
		if (string.IsNullOrEmpty(strParamName) || stClassInfo == null || stClassInfo.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 2;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("CLASSINFO" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 != iMVS_MODULE_IO_INFO2.nDataType)
				{
					continue;
				}
				if ("string" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
				{
					array[0] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
					continue;
				}
				if ("int" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
				{
					array[1] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
					continue;
				}
				VmException ex5 = new VmException(-536870129);
				throw ex5;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			VmException ex6 = new VmException(-536870881);
			throw ex6;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 1
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[pstIntListInfo.nNum];
		int[] array3 = new int[stClassInfo.Count];
		for (int k = 0; k < stClassInfo.Count; k++)
		{
			array3[k] = stClassInfo[k].GrayValue;
		}
		List<int[]> list = new List<int[]>();
		list.Add(array3);
		List<byte> list2 = new List<byte>();
		for (int l = 0; l < pstIntListInfo.nNum; l++)
		{
			array2[l].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array[1], 128);
			array2[l].nValueNum = stClassInfo.Count;
			array2[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array2[l].nValueNum);
			list2 = new List<byte>();
			int[] array4 = list[l];
			foreach (int val in array4)
			{
				list2.AddRange(DataTransf.IntToByte(val));
			}
			Marshal.Copy(list2.ToArray(), 0, array2[l].pIntValue, list2.Count);
		}
		pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
		list2 = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array5 = array2;
		foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array5)
		{
			list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
		}
		Marshal.Copy(list2.ToArray(), 0, pstIntListInfo.pstIntValueList, list2.Count);
		num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		for (int num3 = 0; num3 < pstIntListInfo.nNum; num3++)
		{
			if (IntPtr.Zero != array2[num3].pIntValue)
			{
				Marshal.FreeHGlobal(array2[num3].pIntValue);
				array2[num3].pIntValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex7 = new VmException(num);
			throw ex7;
		}
		ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo = new ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO
		{
			nNum = 1
		};
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO[] array6 = new ImvsSdkDefine.IMVS_INPUT_STRING_INFO[pstStringListInfo.nNum];
		string[] array7 = new string[stClassInfo.Count];
		for (int num4 = 0; num4 < stClassInfo.Count; num4++)
		{
			array7[num4] = stClassInfo[num4].Name;
		}
		List<string[]> list3 = new List<string[]>();
		list3.Add(array7);
		ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array8 = new ImvsSdkDefine.IMVS_STRING_DATA_INFO[stClassInfo.Count];
		for (int num5 = 0; num5 < stClassInfo.Count; num5++)
		{
			array8[num5].strValue = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(stClassInfo[num5].Name, 4096);
		}
		for (int num6 = 0; num6 < pstStringListInfo.nNum; num6++)
		{
			array6[num6].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array[0], 128);
			array6[num6].nValueNum = stClassInfo.Count;
			array6[num6].pstStringValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)) * array6[num6].nValueNum);
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array9 = array8;
			foreach (ImvsSdkDefine.IMVS_STRING_DATA_INFO iMVS_STRING_DATA_INFO in array9)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_STRING_DATA_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, array6[num6].pstStringValue, list2.Count);
		}
		pstStringListInfo.pstStringValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO)) * pstStringListInfo.nNum);
		list2 = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO[] array10 = array6;
		foreach (ImvsSdkDefine.IMVS_INPUT_STRING_INFO iMVS_INPUT_STRING_INFO in array10)
		{
			list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_STRING_INFO));
		}
		Marshal.Copy(list2.ToArray(), 0, pstStringListInfo.pstStringValueList, list2.Count);
		num = ServerSDKAPI.IMVS_SetInputString(CVmObjectBase.mhandle, ModuleID, ref pstStringListInfo);
		for (int num9 = 0; num9 < pstStringListInfo.nNum; num9++)
		{
			if (IntPtr.Zero != array6[num9].pstStringValue)
			{
				Marshal.FreeHGlobal(array6[num9].pstStringValue);
				array6[num9].pstStringValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstStringListInfo.pstStringValueList)
		{
			Marshal.FreeHGlobal(pstStringListInfo.pstStringValueList);
			pstStringListInfo.pstStringValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex8 = new VmException(num);
			throw ex8;
		}
	}

	public void SetInputPixelImage(string strParamName, PixelImage stPixelImage)
	{
		if (string.IsNullOrEmpty(strParamName) || stPixelImage == null || (17301505 == stPixelImage.Image.Pixelformat && stPixelImage.Image.DataLen < (uint)stPixelImage.Image.Width * stPixelImage.Image.Height) || ((35127316 == stPixelImage.Image.Pixelformat || 35127329 == stPixelImage.Image.Pixelformat) && stPixelImage.Image.DataLen < (uint)stPixelImage.Image.Width * stPixelImage.Image.Height * 3))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 4;
		string[] array = new string[1];
		string[] array2 = new string[1];
		string[] array3 = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("PIXELIMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("IMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)) || "CLASSINFO" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
						{
							ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
							if ("image" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
							{
								array[0] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
								continue;
							}
							if ("string" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
							{
								array2[0] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
								continue;
							}
							if ("int" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
							{
								array3[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
								continue;
							}
							VmException ex5 = new VmException(-536870129);
							throw ex5;
						}
						continue;
					}
					VmException ex6 = new VmException(-536870129);
					throw ex6;
				}
				VmException ex7 = new VmException(-536870129);
				throw ex7;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			VmException ex8 = new VmException(-536870881);
			throw ex8;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 4
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array4 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[pstIntListInfo.nNum];
		string str = array3[0];
		array4[0].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 128);
		array4[0].nValueNum = 1;
		array4[0].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[0].nValueNum);
		List<byte> list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stPixelImage.Image.Width));
		Marshal.Copy(list.ToArray(), 0, array4[0].pIntValue, list.Count);
		string str2 = array3[1];
		array4[1].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str2, 128);
		array4[1].nValueNum = 1;
		array4[1].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[1].nValueNum);
		list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stPixelImage.Image.Height));
		Marshal.Copy(list.ToArray(), 0, array4[1].pIntValue, list.Count);
		string str3 = array3[2];
		array4[2].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str3, 128);
		array4[2].nValueNum = 1;
		int num4 = 0;
		if (stPixelImage.Image.Pixelformat == 17301505)
		{
			num4 = stPixelImage.Image.Pixelformat;
			array4[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[2].nValueNum);
			list = new List<byte>();
			list.AddRange(DataTransf.IntToByte(num4));
			Marshal.Copy(list.ToArray(), 0, array4[2].pIntValue, list.Count);
		}
		else
		{
			if (stPixelImage.Image.Pixelformat != 35127316 && stPixelImage.Image.Pixelformat != 35127329)
			{
				VmException ex9 = new VmException(-536870911);
				throw ex9;
			}
			num4 = stPixelImage.Image.Pixelformat;
			array4[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[2].nValueNum);
			list = new List<byte>();
			list.AddRange(DataTransf.IntToByte(num4));
			Marshal.Copy(list.ToArray(), 0, array4[2].pIntValue, list.Count);
		}
		string str4 = array3[3];
		int[] array5 = new int[stPixelImage.Info.Count];
		for (int l = 0; l < stPixelImage.Info.Count; l++)
		{
			array5[l] = stPixelImage.Info[l].GrayValue;
		}
		array4[3].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str4, 128);
		array4[3].nValueNum = stPixelImage.Info.Count;
		array4[3].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[3].nValueNum);
		list = new List<byte>();
		int[] array6 = array5;
		foreach (int val in array6)
		{
			list.AddRange(DataTransf.IntToByte(val));
		}
		Marshal.Copy(list.ToArray(), 0, array4[3].pIntValue, list.Count);
		pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
		list = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array7 = array4;
		foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array7)
		{
			list.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
		}
		Marshal.Copy(list.ToArray(), 0, pstIntListInfo.pstIntValueList, list.Count);
		num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		for (int num5 = 0; num5 < pstIntListInfo.nNum; num5++)
		{
			if (IntPtr.Zero != array4[num5].pIntValue)
			{
				Marshal.FreeHGlobal(array4[num5].pIntValue);
				array4[num5].pIntValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex10 = new VmException(num);
			throw ex10;
		}
		ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo = new ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO
		{
			nNum = 1
		};
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO structure2 = default;
		int count = stPixelImage.Info.Count;
		ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array8 = new ImvsSdkDefine.IMVS_STRING_DATA_INFO[count];
		for (int num6 = 0; num6 < count; num6++)
		{
			array8[num6].strValue = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(stPixelImage.Info[num6].Name, 4096);
		}
		int count2 = list.Count;
		string str5 = array2[0];
		structure2.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str5, 128);
		structure2.nValueNum = count;
		structure2.pstStringValue = Marshal.AllocHGlobal(structure2.nValueNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)));
		list = new List<byte>();
		ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array9 = array8;
		foreach (ImvsSdkDefine.IMVS_STRING_DATA_INFO iMVS_STRING_DATA_INFO in array9)
		{
			list.AddRange(DataTransf.Structure2Bytes(iMVS_STRING_DATA_INFO));
		}
		Marshal.Copy(list.ToArray(), 0, structure2.pstStringValue, list.Count);
		pstStringListInfo.pstStringValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO)) * pstStringListInfo.nNum);
		Marshal.StructureToPtr(structure2, pstStringListInfo.pstStringValueList, fDeleteOld: true);
		num = ServerSDKAPI.IMVS_SetInputString(CVmObjectBase.mhandle, ModuleID, ref pstStringListInfo);
		if (IntPtr.Zero != structure2.pstStringValue)
		{
			Marshal.FreeHGlobal(structure2.pstStringValue);
			structure2.pstStringValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstStringListInfo.pstStringValueList)
		{
			Marshal.FreeHGlobal(pstStringListInfo.pstStringValueList);
			pstStringListInfo.pstStringValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex11 = new VmException(num);
			throw ex11;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str6 = array[0];
		pstImageInfo.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str6, 128);
		pstImageInfo.nDataLen = stPixelImage.Image.DataLen;
		pstImageInfo.pData = stPixelImage.Image.ImageDataPtr;
		num = ServerSDKAPI.IMVS_SetInputImage(CVmObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			VmException ex12 = new VmException(num);
			throw ex12;
		}
	}

	/// <summary>
	/// 设置多边形输入
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPolygon"></param>
	public void SetInputPolygon(string strParamName, List<Polygon> stPolygon)
	{
		if (string.IsNullOrEmpty(strParamName) || stPolygon == null || stPolygon.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 3;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("ROIPOLYGON" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex6 = new VmException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("int" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex7 = new VmException(-536870129);
						throw ex7;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
			{
				nNum = 1
			};
			ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[pstIntListInfo.nNum];
			int[] array3 = new int[stPolygon.Count];
			int num4 = 0;
			for (int l = 0; l < stPolygon.Count; l++)
			{
				array3[l] = stPolygon[l].VertexPoints.Length;
				num4 = array3[l] + num4;
			}
			List<int[]> list = new List<int[]>();
			list.Add(array3);
			string[] array4 = array;
			List<byte> list2;
			for (int m = 0; m < pstIntListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array4[0], 128);
				array2[m].nValueNum = stPolygon.Count;
				array2[m].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array2[m].nValueNum);
				list2 = new List<byte>();
				int[] array5 = list[m];
				foreach (int val in array5)
				{
					list2.AddRange(DataTransf.IntToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pIntValue, list2.Count);
			}
			pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(pstIntListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array6 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array6)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstIntListInfo.pstIntValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
			for (int num6 = 0; num6 < pstIntListInfo.nNum; num6++)
			{
				if (IntPtr.Zero != array2[num6].pIntValue)
				{
					Marshal.FreeHGlobal(array2[num6].pIntValue);
					array2[num6].pIntValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
			{
				Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
				pstIntListInfo.pstIntValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 2
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array7 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array8 = new float[num4];
			float[] array9 = new float[num4];
			int num7 = 0;
			for (int num8 = 0; num8 < stPolygon.Count; num8++)
			{
				for (int num9 = 0; num9 < stPolygon[num8].VertexPoints.Length; num9++)
				{
					num7 = num8 * stPolygon[num8].VertexPoints.Length + num9;
					array8[num7] = stPolygon[num8].VertexPoints[num9].X;
					array9[num7] = stPolygon[num8].VertexPoints[num9].Y;
				}
			}
			List<float[]> list3 = new List<float[]>();
			list3.Add(array8);
			list3.Add(array9);
			list2 = new List<byte>();
			for (int num10 = 0; num10 < pstFloatListInfo.nNum; num10++)
			{
				array7[num10].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array4[num10 + 1], 128);
				array7[num10].nValueNum = num4;
				array7[num10].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array7[num10].nValueNum);
				list2 = new List<byte>();
				float[] array10 = list3[num10];
				foreach (float val2 in array10)
				{
					list2.AddRange(DataTransf.FloatToByte(val2));
				}
				Marshal.Copy(list2.ToArray(), 0, array7[num10].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array11 = array7;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array11)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num13 = 0; num13 < pstFloatListInfo.nNum; num13++)
			{
				if (IntPtr.Zero != array7[num13].pFloatValue)
				{
					Marshal.FreeHGlobal(array7[num13].pFloatValue);
					array7[num13].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex9 = new VmException(num);
				throw ex9;
			}
			return;
		}
		VmException ex10 = new VmException(-536870881);
		throw ex10;
	}

	/// <summary>
	/// 设置位姿输入
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPosture"></param>
	public void SetInputPosture(string strParamName, List<Posture> stPosture)
	{
		if (string.IsNullOrEmpty(strParamName) || stPosture == null || stPosture.Count == 0)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		bool flag = false;
		int num2 = 3;
		string[] array = new string[num2];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("POSTURE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num3 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("POINT" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex5 = new VmException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							VmException ex6 = new VmException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex7 = new VmException(-536870129);
						throw ex7;
					}
					array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
				}
			}
			flag = true;
			break;
		}
		if (flag)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
			{
				nNum = 3
			};
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array2 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
			float[] array3 = new float[stPosture.Count];
			float[] array4 = new float[stPosture.Count];
			float[] array5 = new float[stPosture.Count];
			for (int l = 0; l < stPosture.Count; l++)
			{
				array3[l] = stPosture[l].stPoint.X;
				array4[l] = stPosture[l].stPoint.Y;
				array5[l] = stPosture[l].R;
			}
			List<float[]> list = new List<float[]>();
			list.Add(array3);
			list.Add(array4);
			list.Add(array5);
			string[] array6 = array;
			List<byte> list2;
			for (int m = 0; m < pstFloatListInfo.nNum; m++)
			{
				array2[m].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array6[m], 128);
				array2[m].nValueNum = stPosture.Count;
				array2[m].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array2[m].nValueNum);
				list2 = new List<byte>();
				float[] array7 = list[m];
				foreach (float val in array7)
				{
					list2.AddRange(DataTransf.FloatToByte(val));
				}
				Marshal.Copy(list2.ToArray(), 0, array2[m].pFloatValue, list2.Count);
			}
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
			list2 = new List<byte>();
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array8 = array2;
			foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array8)
			{
				list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
			}
			Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
			num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
			for (int num5 = 0; num5 < pstFloatListInfo.nNum; num5++)
			{
				if (IntPtr.Zero != array2[num5].pFloatValue)
				{
					Marshal.FreeHGlobal(array2[num5].pFloatValue);
					array2[num5].pFloatValue = IntPtr.Zero;
				}
			}
			if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
			{
				Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
				pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
			}
			if (num != 0)
			{
				VmException ex8 = new VmException(num);
				throw ex8;
			}
			return;
		}
		VmException ex9 = new VmException(-536870881);
		throw ex9;
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<VmDynamicIODefine.IoNameInfo> GetAllInputNameInfo()
	{
		List<VmDynamicIODefine.IoNameInfo> list = new List<VmDynamicIODefine.IoNameInfo>();
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex2 = new VmException(-536870910);
			throw ex2;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		VmDynamicIODefine.IoNameInfo item = default;
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO stIo = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			if (IsFilterNameInfo(stIo))
			{
				continue;
			}
			IMVS_MODULE_BASE_DATA_TYPE iMVS_MODULE_BASE_DATA_TYPE = ConvertTypeName(Encoding.UTF8.GetString(stIo.szParamType).TrimEnd(default(char)));
			if (iMVS_MODULE_BASE_DATA_TYPE != IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_UNDEFINED)
			{
				string text = DeleteSpecifyChar(Encoding.UTF8.GetString(stIo.szParamName).TrimEnd(default(char)), "%");
				if (text.Length + 1 > 128)
				{
					VmException ex3 = new VmException(-536870657);
					throw ex3;
				}
				item.Name = text;
				item.TypeName = iMVS_MODULE_BASE_DATA_TYPE;
				list.Add(item);
			}
		}
		return list;
	}

	private IMVS_MODULE_BASE_DATA_TYPE ConvertTypeName(string typeName)
	{
		switch (typeName)
		{
		case "int":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_INT;
		case "float":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_FLOAT;
		case "string":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_STRING;
		case "byte":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_BYTE;
		case "IMAGE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_IMAGE_DATA;
		case "PIXELIMAGE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_PIXELIMAGE;
		case "BOX":
		case "ROIBOX":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_BOX;
		case "POINT":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POINT_F;
		case "LINE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_LINE;
		case "CIRCLE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE;
		case "FIXTURE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_FIXTURE;
		case "ANNULUS":
		case "ROIANNULUS":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS;
		case "RECT":
		case "Rect":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_F;
		case "CLASSINFO":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CLASSINFO;
		case "POLYGON":
		case "ROIPOLYGON":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POLYGON;
		case "POSTURE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POSTURE;
		case "ELLIPSE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ELLIPSE;
		case "double":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_DOUBLE;
		default:
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_UNDEFINED;
		}
	}

	private bool IsFilterNameInfo(ImvsSdkDefine.IMVS_MODULE_IO_INFO stIo)
	{
		string strA = Encoding.UTF8.GetString(stIo.szParamName, 0, stIo.szParamName.Length).TrimEnd(default(char));
		if (string.Compare(strA, "fArrivalTimeStampLow") == 0 || string.Compare(strA, "fArrivalTimeStampHigh") == 0 || string.Compare(strA, "fLeaveTimeStampLow") == 0 || string.Compare(strA, "fLeaveTimeStampHigh") == 0 || string.Compare(strA, "LoopIndex") == 0 || string.Compare(strA, "ModuStatus") == 0)
		{
			return true;
		}
		return false;
	}

	private string DeleteSpecifyChar(string strInput, string strFlag)
	{
		if (strInput == null || strFlag == null)
		{
			return "";
		}
		string text = "";
		string text2 = "";
		string text3 = strInput;
		if (strInput.Length > 0)
		{
			text = strInput.Substring(0, 1);
			if (string.Compare(strFlag, text) == 0)
			{
				text3 = strInput.Substring(1, strInput.Length - 1);
			}
			if (text3.Length > 0)
			{
				text2 = text3.Substring(text3.Length - 1, 1);
				if (string.Compare(strFlag, text2) == 0)
				{
					text3 = text3.Substring(0, text3.Length - 1);
				}
			}
		}
		return text3;
	}

	private string ReName(string strName)
	{
		if ("LoopIndex" != strName)
		{
			strName = "%" + strName + "%";
			return strName;
		}
		return strName;
	}

	public void SetRangeImageData(string strParamName, RangeImageBaseData_V2 stImageData)
	{
		if (string.IsNullOrEmpty(strParamName) || stImageData == null || (VMPixelFormat.VM_PIXEL_MONO_08 == stImageData.Pixelformat && stImageData.DataLen < stImageData.Width * stImageData.Height) || (VMPixelFormat.VM_PIXEL_RGB24_C3 == stImageData.Pixelformat && stImageData.DataLen < stImageData.Width * stImageData.Height * 3) || (VMPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == stImageData.IntensityImageData.Pixelformat && stImageData.IntensityImageData.DataLen < stImageData.IntensityImageData.Height * stImageData.IntensityImageData.Width * 2 * 3) || (VMPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == stImageData.IntensityImageData.Pixelformat && stImageData.IntensityImageData.DataLen < stImageData.IntensityImageData.Height * stImageData.IntensityImageData.Width * 2))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CVmObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			VmException ex2 = new VmException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			VmException ex3 = new VmException(-536870910);
			throw ex3;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		bool flag = false;
		string[] array = new string[2];
		string[] array2 = new string[9];
		string[] array3 = new string[3];
		for (int i = 0; i < structure.nNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(structure.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
			string text2 = Encoding.UTF8.GetString(iMVS_MODULE_IO_INFO.szParamName, 0, iMVS_MODULE_IO_INFO.szParamName.Length).TrimEnd(default(char));
			if (!(text == text2))
			{
				continue;
			}
			if ("STEREOIMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO.szParamType).TrimEnd(default(char)))
			{
				VmException ex4 = new VmException(-536870129);
				throw ex4;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < iMVS_MODULE_IO_INFO.nNum; j++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO.pstCombInfo + j * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("int" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						array2[num2++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
						continue;
					}
					if ("float" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						array3[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
						continue;
					}
					if ("image" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						array[num4++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamName).TrimEnd(default(char));
						continue;
					}
					VmException ex5 = new VmException(-536870129);
					throw ex5;
				}
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("IMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						VmException ex6 = new VmException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("int" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							array2[num2++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
							continue;
						}
						if ("image" == Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							array[num4++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
							continue;
						}
						VmException ex7 = new VmException(-536870129);
						throw ex7;
					}
					continue;
				}
				VmException ex8 = new VmException(-536870129);
				throw ex8;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			VmException ex9 = new VmException(-536870130);
			throw ex9;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 9
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array4 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[pstIntListInfo.nNum];
		int[] array5 = new int[pstIntListInfo.nNum];
		array5[0] = stImageData.IntensityImageData.Width;
		array5[1] = stImageData.IntensityImageData.Height;
		array5[2] = (int)stImageData.IntensityImageData.Pixelformat;
		array5[3] = stImageData.Width;
		array5[4] = stImageData.Height;
		array5[5] = (int)stImageData.Pixelformat;
		array5[6] = stImageData.Xoffset;
		array5[7] = stImageData.Yoffset;
		array5[8] = stImageData.Zoffset;
		ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
		{
			nNum = 3
		};
		ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array6 = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[pstFloatListInfo.nNum];
		float[] array7 = new float[pstFloatListInfo.nNum];
		array7[0] = stImageData.Xscale;
		array7[1] = stImageData.Yscale;
		array7[2] = stImageData.Zscale;
		string[] array8 = array2;
		List<byte> list;
		for (int l = 0; l < pstIntListInfo.nNum; l++)
		{
			array4[l].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array8[l], 128);
			array4[l].nValueNum = 1;
			if (2 == l || 5 == l)
			{
				VMPixelFormat vMPixelFormat = VMPixelFormat.VM_PIXEL_NULL;
				if (2 == l)
				{
					vMPixelFormat = stImageData.IntensityImageData.Pixelformat;
				}
				else if (5 == l)
				{
					vMPixelFormat = stImageData.Pixelformat;
				}
				array4[l].nValueNum = 1;
				int num5 = 0;
				if (VMPixelFormat.VM_PIXEL_MONO_08 != stImageData.Pixelformat)
				{
					continue;
				}
				if (VMPixelFormat.VM_PIXEL_MONO_08 == vMPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (VMPixelFormat.VM_PIXEL_RGB24_C3 == vMPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (VMPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == vMPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (VMPixelFormat.PixelType_Gvsp_Coord3D_C16 != vMPixelFormat)
				{
					VmException ex10 = new VmException(-536870911);
					throw ex10;
				}
				num5 = array5[l];
				array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
				list = new List<byte>();
				list.AddRange(DataTransf.IntToByte(num5));
				Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
			}
			else
			{
				array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
				list = new List<byte>();
				list.AddRange(DataTransf.IntToByte(array5[l]));
				Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
			}
		}
		pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(pstIntListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)));
		list = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array9 = array4;
		foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array9)
		{
			list.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
		}
		Marshal.Copy(list.ToArray(), 0, pstIntListInfo.pstIntValueList, list.Count);
		num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		for (int n = 0; n < pstIntListInfo.nNum; n++)
		{
			if (IntPtr.Zero != array4[n].pIntValue)
			{
				Marshal.FreeHGlobal(array4[n].pIntValue);
				array4[n].pIntValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex11 = new VmException(num);
			throw ex11;
		}
		string[] array10 = array3;
		List<byte> list2;
		for (int num6 = 0; num6 < pstFloatListInfo.nNum; num6++)
		{
			array6[num6].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(array10[num6], 128);
			array6[num6].nValueNum = 1;
			array6[num6].pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * array6[num6].nValueNum);
			list2 = new List<byte>();
			list2.AddRange(DataTransf.FloatToByte(array7[num6]));
			Marshal.Copy(list2.ToArray(), 0, array6[num6].pFloatValue, list2.Count);
		}
		pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(pstFloatListInfo.nNum * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)));
		list2 = new List<byte>();
		ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO[] array11 = array6;
		foreach (ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO in array11)
		{
			list2.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_FLOAT_INFO));
		}
		Marshal.Copy(list2.ToArray(), 0, pstFloatListInfo.pstFloatValueList, list2.Count);
		num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
		for (int num8 = 0; num8 < pstFloatListInfo.nNum; num8++)
		{
			if (IntPtr.Zero != array6[num8].pFloatValue)
			{
				Marshal.FreeHGlobal(array6[num8].pFloatValue);
				array6[num8].pFloatValue = IntPtr.Zero;
			}
		}
		if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
		{
			Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
			pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			VmException ex12 = new VmException(num);
			throw ex12;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str = array[0];
		pstImageInfo.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 128);
		pstImageInfo.nDataLen = stImageData.DataLen;
		pstImageInfo.pData = stImageData.ImageData;
		num = ServerSDKAPI.IMVS_SetInputImage(CVmObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			VmException ex13 = new VmException(num);
			throw ex13;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo2 = default;
		str = array[1];
		pstImageInfo2.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 128);
		pstImageInfo2.nDataLen = stImageData.IntensityImageData.DataLen;
		pstImageInfo2.pData = stImageData.IntensityImageData.ImageData;
		num = ServerSDKAPI.IMVS_SetInputImage(CVmObjectBase.mhandle, ModuleID, ref pstImageInfo2);
		if (num != 0)
		{
			VmException ex14 = new VmException(num);
			throw ex14;
		}
	}

	public void SetImageData3D(string strParamName, ImageBaseData3D_V2 stImageData)
	{
		if (7 == stImageData.ImageMode)
		{
			SetRangeImageData(strParamName, stImageData.RangeImageData);
			return;
		}
		VmException ex = new VmException(-536870130);
		throw ex;
	}
}
/// <summary>
/// DynamicOutput3D
/// </summary>
public class DynamicOutput
{
	private VmModule moduTool;

	private uint m_nModuleId;

	public DynamicOutput(VmModule ModuTool)
	{
		if (ModuTool == null)
		{
			throw new VmException(-536870911);
		}
		m_nModuleId = ModuTool.ID;
		moduTool = ModuTool;
	}

	/// <summary>
	/// 获取整型输出(结果为空时nValueNum为0且pIntVal和nReserved为null)
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public IntDataArray GetOutputInt(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		IntDataArray result = default;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (!iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			return result;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
		for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
		{
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 1)
			{
				continue;
			}
			string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
			if (strParam == text)
			{
				result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
				result.pIntVal = new int[result.nValueNum];
				for (int j = 0; j < result.nValueNum; j++)
				{
					result.pIntVal[j] = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pIntValue[j];
				}
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// 获取浮点型输出(结果为空时nValueNum为0且pFloatVal和nReserved为null)
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public FloatDataArray GetOutputFloat(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		FloatDataArray result = default;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (!iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			return result;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
		for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
		{
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 2)
			{
				continue;
			}
			string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
			if (strParam == text)
			{
				result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
				result.pFloatVal = new float[result.nValueNum];
				for (int j = 0; j < result.nValueNum; j++)
				{
					result.pFloatVal[j] = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pFloatValue[j];
				}
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// 获取字符串型输出(结果为空时nValueNum为0且astStringVal和nReserved为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public StringDataArray GetOutputString(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		StringDataArray result = default;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (!iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			return result;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
		for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
		{
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 3)
			{
				continue;
			}
			string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
			if (strParam == text)
			{
				result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
				result.astStringVal = new StringData[result.nValueNum];
				for (int j = 0; j < result.nValueNum; j++)
				{
					result.astStringVal[j].strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pStringValue[j].strValue;
				}
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// 获取二进制数据型输出(结果为空时strValue为null)
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public StringData GetOutputByteArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		StringData result = default;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 6)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum > 0)
					{
						result.strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pByteValue[0].strValue;
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 图像型结果(结果为空时nDataLen为0且pData和nReserved为null)
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public ByteArrayData GetOutputImage(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		ByteArrayData result = default;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (!iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			return result;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
		for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
		{
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 4)
			{
				continue;
			}
			string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
			if (strParam == text)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum > 0)
				{
					byte[] data = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pImageValue[0].GetData(bUseMemPool: false);
					result.nDataLen = (uint)(data?.Length ?? 0);
					result.pData = data;
				}
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// 点集型结果
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public MatchOutline GetOutputPointset(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new VmException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
		}
		MatchOutline matchOutline = new MatchOutline();
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
		if (!iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
		{
			return matchOutline;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
		for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
		{
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 5)
			{
				continue;
			}
			string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
			if (!(strParam == text))
			{
				continue;
			}
			if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum <= 0)
			{
				break;
			}
			byte[] data = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pChunkValue[0].GetData();
			if (data != null)
			{
				int num = data.Length / 16;
				IntPtr intPtr = Marshal.AllocHGlobal(16);
				int num2 = 0;
				for (int j = 0; j < data.Length; j += 16)
				{
					Marshal.Copy(data, j, intPtr, 16);
					matchOutline.MatchOutlinePoints.Add((MatchPoint)Marshal.PtrToStructure(intPtr, typeof(MatchPoint)));
					num2++;
				}
				Marshal.FreeHGlobal(intPtr);
			}
			break;
		}
		return matchOutline;
	}

	public ImageBaseData GetOutputImageV2(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		byte[] imageByteData = null;
		string sharedMemAddress = null;
		IVmImageData imageByteData2 = moduTool.GetImageByteData("%" + strParam + "%", ref imageByteData, ref sharedMemAddress);
		if (imageByteData2 == null)
		{
			return null;
		}
		ImageBaseData imageBaseData = null;
		if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == moduTool.ModuResultMemType)
		{
			imageBaseData = new ImageBaseData();
			imageBaseData.Width = imageByteData2.Width;
			imageBaseData.Height = imageByteData2.Height;
			imageBaseData.Pixelformat = imageByteData2.ImageFormat;
			if (sharedMemAddress != null)
			{
				ServerSDKManager.serverSDKManager.mModuleResultManager.InitImageObjBySharedMem(ref imageBaseData, sharedMemAddress, moduTool.ExecuteCount);
			}
		}
		else
		{
			uint dataLen = (uint)(imageByteData?.Length ?? 0);
			imageBaseData = new ImageBaseData(imageByteData, dataLen, imageByteData2.Width, imageByteData2.Height, imageByteData2.ImageFormat);
		}
		return imageBaseData;
	}

	public List<PointF> GetOutputPointArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmPoint[] vmIOPointValue = moduTool.GetVmIOPointValue("%" + strParam + "%");
		if (vmIOPointValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		List<PointF> list = new List<PointF>(vmIOPointValue.Length);
		IVmPoint[] array = vmIOPointValue;
		foreach (IVmPoint vmPoint in array)
		{
			if (vmPoint != null)
			{
				pointF = new PointF(vmPoint.X, vmPoint.Y);
				list.Add(pointF);
			}
		}
		return list;
	}

	/// <summary>
	/// 获取多边形结果
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public List<Polygon> GetOutputPolygonArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmROIPolygon[] vmIOROIPolygonValue = moduTool.GetVmIOROIPolygonValue("%" + strParam + "%");
		if (vmIOROIPolygonValue == null)
		{
			return null;
		}
		Polygon polygon = new Polygon();
		PointF pointF = new PointF();
		List<Polygon> list = new List<Polygon>(vmIOROIPolygonValue.Length);
		IVmROIPolygon[] array = vmIOROIPolygonValue;
		foreach (IVmROIPolygon vmROIPolygon in array)
		{
			if (vmROIPolygon != null)
			{
				PointF[] array2 = new PointF[vmROIPolygon.Num];
				int num = 0;
				IVmPoint[] points = vmROIPolygon.Points;
				foreach (IVmPoint vmPoint in points)
				{
					pointF = new PointF(vmPoint.X, vmPoint.Y);
					array2[num] = pointF;
					num++;
				}
				polygon = new Polygon(array2);
				list.Add(polygon);
			}
		}
		return list;
	}

	/// <summary>
	/// 获取直线输出集合
	/// </summary>
	/// <param name="strParam"></param>
	/// <returns></returns>
	public List<Line> GetOutputLineArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmLine[] vmIOLineValue = moduTool.GetVmIOLineValue("%" + strParam + "%");
		if (vmIOLineValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		PointF pointF2 = new PointF();
		Line line = new Line();
		List<Line> list = new List<Line>(vmIOLineValue.Length);
		IVmLine[] array = vmIOLineValue;
		foreach (IVmLine vmLine in array)
		{
			if (vmLine != null)
			{
				pointF = new PointF(vmLine.StartPoint.X, vmLine.StartPoint.Y);
				pointF2 = new PointF(vmLine.EndPoint.X, vmLine.EndPoint.Y);
				double num = Math.Atan2(vmLine.EndPoint.Y - vmLine.StartPoint.Y, vmLine.EndPoint.X - vmLine.StartPoint.X) * 180.0 / Math.PI;
				line = new Line(pointF, pointF2, (float)num);
				list.Add(line);
			}
		}
		return list;
	}

	public List<Circle> GetOutputCircleArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmCircle[] vmIOCircleValue = moduTool.GetVmIOCircleValue("%" + strParam + "%");
		if (vmIOCircleValue == null)
		{
			return null;
		}
		Circle circle = new Circle();
		PointF pointF = new PointF();
		List<Circle> list = new List<Circle>(vmIOCircleValue.Length);
		IVmCircle[] array = vmIOCircleValue;
		foreach (IVmCircle vmCircle in array)
		{
			if (vmCircle != null)
			{
				pointF = new PointF(vmCircle.CenterPoint.X, vmCircle.CenterPoint.Y);
				circle = new Circle(pointF, vmCircle.Radius);
				list.Add(circle);
			}
		}
		return list;
	}

	public List<Ellipse> GetOutputEllipseArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmEllipse[] vmIOEllipseValue = moduTool.GetVmIOEllipseValue("%" + strParam + "%");
		if (vmIOEllipseValue == null)
		{
			return null;
		}
		Ellipse ellipse = new Ellipse();
		PointF pointF = new PointF();
		List<Ellipse> list = new List<Ellipse>(vmIOEllipseValue.Length);
		IVmEllipse[] array = vmIOEllipseValue;
		foreach (IVmEllipse vmEllipse in array)
		{
			if (vmEllipse != null)
			{
				pointF = new PointF(vmEllipse.CenterPoint.X, vmEllipse.CenterPoint.Y);
				ellipse = new Ellipse(pointF, vmEllipse.MajorRadius, vmEllipse.MinorRadius, vmEllipse.Angle);
				list.Add(ellipse);
			}
		}
		return list;
	}

	public List<RectBox> GetOutputRectBoxArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmROIBox[] vmIORoiBoxValue = moduTool.GetVmIORoiBoxValue("%" + strParam + "%");
		if (vmIORoiBoxValue == null)
		{
			return null;
		}
		RectBox rectBox = new RectBox();
		PointF pointF = new PointF();
		List<RectBox> list = new List<RectBox>(vmIORoiBoxValue.Length);
		IVmROIBox[] array = vmIORoiBoxValue;
		foreach (IVmROIBox vmROIBox in array)
		{
			if (vmROIBox != null)
			{
				pointF = new PointF(vmROIBox.CenterPoint.X, vmROIBox.CenterPoint.Y);
				rectBox = new RectBox(pointF, vmROIBox.Width, vmROIBox.Height, vmROIBox.Angle);
				list.Add(rectBox);
			}
		}
		return list;
	}

	public List<RectF> GetOutputRectFArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmRect[] vmIORectValue = moduTool.GetVmIORectValue("%" + strParam + "%");
		if (vmIORectValue == null)
		{
			return null;
		}
		RectF rectF = new RectF();
		PointF pointF = new PointF();
		List<RectF> list = new List<RectF>(vmIORectValue.Length);
		IVmRect[] array = vmIORectValue;
		foreach (IVmRect vmRect in array)
		{
			if (vmRect != null)
			{
				pointF = new PointF(vmRect.CenterPoint.X, vmRect.CenterPoint.Y);
				rectF = new RectF(pointF, vmRect.Width, vmRect.Height);
				list.Add(rectF);
			}
		}
		return list;
	}

	public List<Fixture> GetOutputFixtureArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmFixture[] vmIOFixtureValue = moduTool.GetVmIOFixtureValue("%" + strParam + "%");
		if (vmIOFixtureValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		PointF pointF2 = new PointF();
		Fixture fixture = new Fixture();
		List<Fixture> list = new List<Fixture>(vmIOFixtureValue.Length);
		IVmFixture[] array = vmIOFixtureValue;
		foreach (IVmFixture vmFixture in array)
		{
			if (vmFixture != null)
			{
				pointF = new PointF(vmFixture.FixtureInfo.Point.X, vmFixture.FixtureInfo.Point.Y);
				pointF2 = new PointF(vmFixture.UnFixtureInfo.Point.X, vmFixture.UnFixtureInfo.Point.Y);
				fixture = new Fixture(pointF, vmFixture.FixtureInfo.Angle, vmFixture.FixtureInfo.ScaleX, vmFixture.FixtureInfo.ScaleY, pointF2, vmFixture.UnFixtureInfo.Angle, vmFixture.UnFixtureInfo.ScaleX, vmFixture.UnFixtureInfo.ScaleY);
				list.Add(fixture);
			}
		}
		return list;
	}

	public List<Annulus> GetOutputAnnulusArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmROIAnnulus[] vmIOROIAnnulusValue = moduTool.GetVmIOROIAnnulusValue("%" + strParam + "%");
		if (vmIOROIAnnulusValue == null)
		{
			return null;
		}
		Annulus annulus = new Annulus();
		PointF pointF = new PointF();
		List<Annulus> list = new List<Annulus>(vmIOROIAnnulusValue.Length);
		IVmROIAnnulus[] array = vmIOROIAnnulusValue;
		foreach (IVmROIAnnulus vmROIAnnulus in array)
		{
			if (vmROIAnnulus != null)
			{
				pointF = new PointF(vmROIAnnulus.CenterPoint.X, vmROIAnnulus.CenterPoint.Y);
				annulus = new Annulus(pointF, vmROIAnnulus.InnerRadius, vmROIAnnulus.OuterRadius, vmROIAnnulus.StartAngle, vmROIAnnulus.AngleExtend);
				list.Add(annulus);
			}
		}
		return list;
	}

	public List<ClassInfo> GetOutputClassInfoArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmClassInfo[] vmIOClassInfoValue = moduTool.GetVmIOClassInfoValue("%" + strParam + "%");
		if (vmIOClassInfoValue == null)
		{
			return null;
		}
		ClassInfo classInfo = new ClassInfo();
		List<ClassInfo> list = new List<ClassInfo>(vmIOClassInfoValue.Length);
		IVmClassInfo[] array = vmIOClassInfoValue;
		foreach (IVmClassInfo vmClassInfo in array)
		{
			if (vmClassInfo != null)
			{
				classInfo = new ClassInfo
				{
					Name = vmClassInfo.ClassName,
					GrayValue = vmClassInfo.GrayValue
				};
				list.Add(classInfo);
			}
		}
		return list;
	}

	public PixelImage GetOutputPixelImage(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		byte[] imageByteData = null;
		string sharedMemAddress = null;
		IVmPixelImageData pixelImageByteData = moduTool.GetPixelImageByteData("%" + strParam + "%", ref imageByteData, ref sharedMemAddress);
		if (pixelImageByteData == null)
		{
			return null;
		}
		ImageBaseData imageBaseData = null;
		if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == moduTool.ModuResultMemType)
		{
			imageBaseData = new ImageBaseData();
			imageBaseData.Width = pixelImageByteData.ImageData.Width;
			imageBaseData.Height = pixelImageByteData.ImageData.Height;
			imageBaseData.Pixelformat = pixelImageByteData.ImageData.ImageFormat;
			if (sharedMemAddress != null)
			{
				ServerSDKManager.serverSDKManager.mModuleResultManager.InitImageObjBySharedMem(ref imageBaseData, sharedMemAddress, moduTool.ExecuteCount);
			}
		}
		else
		{
			uint dataLen = (uint)(imageByteData?.Length ?? 0);
			imageBaseData = new ImageBaseData(imageByteData, dataLen, pixelImageByteData.ImageData.Width, pixelImageByteData.ImageData.Height, pixelImageByteData.ImageData.ImageFormat);
		}
		List<ClassInfo> list = new List<ClassInfo>(pixelImageByteData.ClassInfo.Length);
		IVmClassInfo[] classInfo = pixelImageByteData.ClassInfo;
		foreach (IVmClassInfo vmClassInfo in classInfo)
		{
			if (vmClassInfo != null)
			{
				ClassInfo item = new ClassInfo
				{
					Name = vmClassInfo.ClassName,
					GrayValue = vmClassInfo.GrayValue
				};
				list.Add(item);
			}
		}
		return new PixelImage
		{
			Image = imageBaseData,
			Info = list
		};
	}

	public List<Posture> GetOutputIoPostureArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		IVmPosture[] vmIOPostureValue = moduTool.GetVmIOPostureValue("%" + strParam + "%");
		if (vmIOPostureValue == null)
		{
			return null;
		}
		Posture posture = new Posture();
		PointF pointF = new PointF();
		List<Posture> list = new List<Posture>(vmIOPostureValue.Length);
		IVmPosture[] array = vmIOPostureValue;
		foreach (IVmPosture vmPosture in array)
		{
			if (vmPosture != null)
			{
				pointF = new PointF(vmPosture.Point.X, vmPosture.Point.Y);
				posture = new Posture(pointF, vmPosture.R);
				list.Add(posture);
			}
		}
		return list;
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<VmDynamicIODefine.IoNameInfo> GetAllOutputNameInfo()
	{
		List<VmDynamicIODefine.IoNameInfo> list = new List<VmDynamicIODefine.IoNameInfo>();
		foreach (DynamicVmIO item in moduTool.Outputs.OfType<DynamicVmIO>())
		{
			if (item.Visible)
			{
				IMVS_MODULE_BASE_DATA_TYPE iMVS_MODULE_BASE_DATA_TYPE = ConvertTypeName(item.TypeName);
				if (iMVS_MODULE_BASE_DATA_TYPE != IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_UNDEFINED)
				{
					list.Add(new VmDynamicIODefine.IoNameInfo
					{
						Name = Regex.Replace(item.Name, "%(.+)%", "$1"),
						TypeName = iMVS_MODULE_BASE_DATA_TYPE
					});
				}
			}
		}
		return list;
	}

	private IMVS_MODULE_BASE_DATA_TYPE ConvertTypeName(string typeName)
	{
		switch (typeName)
		{
		case "int":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_INT;
		case "float":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_FLOAT;
		case "string":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_STRING;
		case "byte":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_BYTE;
		case "IMAGE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_IMAGE_DATA;
		case "PIXELIMAGE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_PIXELIMAGE;
		case "BOX":
		case "ROIBOX":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_BOX;
		case "POINT":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POINT_F;
		case "LINE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_LINE;
		case "CIRCLE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE;
		case "FIXTURE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_FIXTURE;
		case "ANNULUS":
		case "ROIANNULUS":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS;
		case "RECT":
		case "Rect":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_F;
		case "CLASSINFO":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CLASSINFO;
		case "POLYGON":
		case "ROIPOLYGON":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POLYGON;
		case "POSTURE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POSTURE;
		case "ELLIPSE":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ELLIPSE;
		case "double":
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_DOUBLE;
		default:
			return IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_UNDEFINED;
		}
	}

	/// <summary>
	/// 剔除指定字符
	/// </summary>
	private string DeleteSpecifyChar(string strInput, string strFlag)
	{
		string text = strInput;
		if (strInput.Length > 0)
		{
			string text2 = strInput.Substring(0, 1);
			if (strFlag == text2)
			{
				text = strInput.Substring(1, strInput.Length - 1);
			}
			if (text.Length > 0)
			{
				string text3 = text.Substring(text.Length - 1, 1);
				if (strFlag == text3)
				{
					text = text.Remove(text.Length - 1, 1);
				}
			}
		}
		return text;
	}

	public RangeImageBaseData_V2 GetOutputRangeImage(string strParam)
	{
		IVmRangeImageData vmIORangeImageValue = moduTool.GetVmIORangeImageValue("%" + strParam + "%");
		if (vmIORangeImageValue == null)
		{
			return null;
		}
		VMPixelFormat value = (VMPixelFormat)(vmIORangeImageValue.IntensityImageData?.ImageFormat).Value;
		ImageBaseData_V2 intensityImageData = new ImageBaseData_V2(vmIORangeImageValue.IntensityImageData.Data, (uint)vmIORangeImageValue.IntensityImageData.DataLenth, vmIORangeImageValue.IntensityImageData.Width, vmIORangeImageValue.IntensityImageData.Height, value);
		VMPixelFormat rangeImageFormat = (VMPixelFormat)vmIORangeImageValue.RangeImageFormat;
		return new RangeImageBaseData_V2(vmIORangeImageValue.RangeData, (uint)vmIORangeImageValue.RangeDataLenth, intensityImageData, vmIORangeImageValue.RangeWidth, vmIORangeImageValue.RangeHeight, rangeImageFormat, vmIORangeImageValue.Xoffset, vmIORangeImageValue.Yoffset, vmIORangeImageValue.Zoffset, vmIORangeImageValue.Xscale, vmIORangeImageValue.Yscale, vmIORangeImageValue.Zscale);
	}

	public ImageBaseData3D_V2 GetOutputImageBaseData3D(string strParam)
	{
		IVm3DImageData vmIO3DImageValue = moduTool.GetVmIO3DImageValue("%" + strParam + "%");
		if (vmIO3DImageValue == null)
		{
			return null;
		}
		VMPixelFormat value = (VMPixelFormat)(vmIO3DImageValue.RangeImageData.IntensityImageData?.ImageFormat).Value;
		ImageBaseData_V2 intensityImageData = new ImageBaseData_V2(vmIO3DImageValue.RangeImageData.IntensityImageData.Data, (uint)vmIO3DImageValue.RangeImageData.IntensityImageData.DataLenth, vmIO3DImageValue.RangeImageData.IntensityImageData.Width, vmIO3DImageValue.RangeImageData.IntensityImageData.Height, value);
		VMPixelFormat rangeImageFormat = (VMPixelFormat)vmIO3DImageValue.RangeImageData.RangeImageFormat;
		RangeImageBaseData_V2 rangeImageData = new RangeImageBaseData_V2(vmIO3DImageValue.RangeImageData.RangeData, (uint)vmIO3DImageValue.RangeImageData.RangeDataLenth, intensityImageData, vmIO3DImageValue.RangeImageData.RangeWidth, vmIO3DImageValue.RangeImageData.RangeHeight, rangeImageFormat, vmIO3DImageValue.RangeImageData.Xoffset, vmIO3DImageValue.RangeImageData.Yoffset, vmIO3DImageValue.RangeImageData.Zoffset, vmIO3DImageValue.RangeImageData.Xscale, vmIO3DImageValue.RangeImageData.Yscale, vmIO3DImageValue.RangeImageData.Zscale);
		return new ImageBaseData3D_V2(vmIO3DImageValue.ImageMode, rangeImageData);
	}
}
/// <summary>
/// 动态IO
/// </summary>
public class DynamicVmIO : VmIO
{
	/// <summary>
	/// 值类型IO的类型名称数组
	/// </summary>
	private static readonly string[] ioValueTypeStrings = new string[7] { "int", "float", "string", "image", "pointset", "byte", "double" };

	public override bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			if (visible != value)
			{
				visible = value;
				OnPropertyChanged("Visible");
				OnVisibleChanged();
			}
		}
	}

	public override string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(name) && (name[0] != '%' || name[name.Length - 1] != '%'))
			{
				name = AppLocalizationService.UnDoTranslate(name);
			}
			return name;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && (value[0] != '%' || value[value.Length - 1] != '%'))
			{
				value = AppLocalizationService.UnDoTranslate(value);
			}
			if (!Check(value) || !(Name != value))
			{
				return;
			}
			VmIO oldRelateIO = null;
			VmIO oldRelateIndex = null;
			List<Tuple<int, VmIO, VmIO>> nextSubIO = null;
			if (CollectionParent != null)
			{
				oldRelateIO = RelateIO;
				oldRelateIndex = RelateIndex;
				if (IsLeafNode)
				{
					nextSubIO = ClearRelation();
				}
			}
			string oldName = Name;
			string fullName = FullName;
			name = value;
			OnPropertyChanged("Name");
			OnNameChanged(oldName, oldRelateIO, oldRelateIndex, nextSubIO);
			Root?.InvokeOnModuleIONameChanged(oldName, name);
			if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(FullName))
			{
				((IVmSolution)VmSolution.Instance).OnModuleActionChanged("ReName", fullName, FullName);
			}
		}
	}

	public override string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			if (value != typeName)
			{
				if (CollectionParent != null && IsLeafNode)
				{
					ClearRelation();
				}
				typeName = value;
				OnPropertyChanged("TypeName");
				OnTypeNameChanged();
			}
		}
	}

	internal bool IsLoading { get; set; }

	private void UpdateRunParamSubscribe(string oldName)
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribedByRunParams(Root.ID, oldName);
			if (iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum <= 0)
			{
				return;
			}
			ServerSDKManager.serverSDKManager.mModuleManager.DeleteIOBeSubscribedByParams(Root.ID, oldName);
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
			for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
				List<VmModule> subScribeVisible = Root.GetSubScribeVisible(Root.ID == 13000);
				VmModule vmModule = subScribeVisible.Single((VmModule p) => p.ID == subScribeInfo.nSubModuleID);
				if (vmModule.Params.Data != null)
				{
					string paramName = VM.PlatformSDKCS.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
					string newSubscribe = ModulePathName + "[]";
					(vmModule.Params.Data as IUpdateItemRoot).UpdateRunParamSubscribe(paramName, newSubscribe);
				}
			}
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("Update running param subscribe error, " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("Update running param subscribe error: " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	private bool Check(string value)
	{
		if (value.Contains(".") || value.Contains("`") || value.Contains("{") || value.Contains("}") || value.Contains("[") || value.Contains("]") || value.Contains("(") || value.Contains(")") || value.Contains("<") || value.Contains(">"))
		{
			return false;
		}
		return true;
	}

	public void SetIsForce(bool value)
	{
		IsForce = value;
	}

	/// <summary>
	/// 显示修改时
	/// </summary>
	private void OnVisibleChanged()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 类型修改时
	/// </summary>
	/// <param name="oldTypeName"></param>
	private void OnTypeNameChanged()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 名称修改时
	/// </summary>
	private void OnNameChanged(string oldName, VmIO oldRelateIO, VmIO oldRelateIndex, List<Tuple<int, VmIO, VmIO>> nextSubIO)
	{
		if (IsLoading)
		{
			return;
		}
		VmIOCollection collectionParent = CollectionParent;
		if (collectionParent == null)
		{
			return;
		}
		VmModule vmModule = null;
		bool? flag = null;
		if (collectionParent.Parent is VmModule vmModule2)
		{
			vmModule = vmModule2;
			flag = collectionParent == vmModule.Inputs;
			if (IsLeafNode)
			{
				RelateIO = oldRelateIO;
				RelateIndex = oldRelateIndex;
				if (nextSubIO != null)
				{
					foreach (Tuple<int, VmIO, VmIO> item7 in nextSubIO)
					{
						int item = item7.Item1;
						VmIO item2 = item7.Item2;
						VmIO item3 = item7.Item3;
						switch (item)
						{
						case 0:
							item2.RelateIO = this;
							item2.RelateIndex = item3;
							break;
						case 1:
							item2.RelateIndex = this;
							break;
						case 2:
							item2.RelateIO = this;
							item2.RelateIndex = this;
							break;
						}
					}
				}
			}
		}
		else if (collectionParent.Parent is VmIO)
		{
			if (IsLeafNode)
			{
				if (oldRelateIO != null)
				{
					RelateIO = null;
					RelateIO = oldRelateIO;
				}
				if (oldRelateIndex != null)
				{
					RelateIndex = null;
					RelateIndex = oldRelateIndex;
				}
			}
			if (nextSubIO != null)
			{
				foreach (Tuple<int, VmIO, VmIO> item8 in nextSubIO)
				{
					int item4 = item8.Item1;
					VmIO item5 = item8.Item2;
					VmIO item6 = item8.Item3;
					switch (item4)
					{
					case 0:
						item5.RelateIO = this;
						item5.RelateIndex = item6;
						break;
					case 1:
						item5.RelateIndex = this;
						break;
					case 2:
						item5.RelateIO = this;
						item5.RelateIndex = this;
						break;
					}
				}
			}
		}
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 增加时
	/// </summary>
	/// <param name="vmIOCollection"></param>
	internal override void OnAddCollection(VmIOCollection vmIOCollection)
	{
		base.OnAddCollection(vmIOCollection);
		UpdateDynamciIOInfo(vmIOCollection);
	}

	/// <summary>
	/// 更新动态IO数据到模块底层
	/// </summary>
	/// <param name="vmIOCollection"></param>
	private void UpdateDynamciIOInfo(VmIOCollection vmIOCollection)
	{
		if (IsLoading || vmIOCollection == null)
		{
			return;
		}
		VmModule vmModule = null;
		bool? flag = null;
		if (vmIOCollection.Parent is VmModule vmModule2)
		{
			vmModule = vmModule2;
			flag = vmIOCollection == vmModule.Inputs;
		}
		else if (vmIOCollection.Parent is VmIO vmIO)
		{
			vmModule = vmIO.Root;
			flag = vmModule.Inputs.GetAllTrunkIO().Contains(vmIO);
		}
		if (vmModule == null || !flag.HasValue)
		{
			return;
		}
		if (flag.Value)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.ValiteType("ModifyConfig"))
			{
				vmModule.RegisterInputIOToIoc();
				RegisterSubscribeToIoc(vmModule);
			}
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST dynamicIoCollection = GetDynamicIoCollection(vmModule.Inputs);
			dynamicIoCollection.nIoClass = 1;
			if (!Root.IsOnDispose)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(vmModule.ID, dynamicIoCollection);
			}
			return;
		}
		IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
		if (unRedoService2 != null && unRedoService2.ValiteType("ModifyConfig"))
		{
			vmModule.RegisterOutputIOToIoc();
			RegisterSubscribeToIoc(vmModule);
		}
		VmIOCollection vmIOCollection2 = new VmIOCollection(vmModule.Outputs);
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST dynamicIoCollection2 = GetDynamicIoCollection(vmIOCollection2);
		dynamicIoCollection2.nIoClass = 2;
		if (!Root.IsOnDispose)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(vmModule.ID, dynamicIoCollection2);
		}
	}

	private void RegisterSubscribeToIoc(VmModule module)
	{
		Expression<Func<object>> oldSubList = () => module.GetModuleAllSubscribe();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + module.FullName + AppLocalizationService.GetLang("RunParam_Subscribe");
		Ioc.Get<IUnRedoService>()?.Register(new SubscribeUnRedoAction(Subscribe_Redo, Subscribe_Undo, Subscribe_Update, new UnRedo_SubscribeData
		{
			ModuleFullName = module.FullName,
			OldSubList = oldSubList,
			NewSubList = null
		}), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterSubscribe(builder, operation));
	}

	/// <summary>
	/// 把动态IO集合转换为IMVS_MODULE_IO_INFO_LIST结构体
	/// </summary>
	/// <param name="vmIOCollection"></param>
	/// <returns></returns>
	private ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST GetDynamicIoCollection(VmIOCollection vmIOCollection)
	{
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		iMVS_MODULE_IO_INFO_LIST.nReserved = new uint[4];
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = iMVS_MODULE_IO_INFO_LIST;
		try
		{
			int num = (iMVS_MODULE_IO_INFO_LIST2.nNum = vmIOCollection.Count);
			if (num > 0)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO[] array = new ImvsSdkDefine.IMVS_MODULE_IO_INFO[num];
				IntPtr intPtr = Marshal.AllocHGlobal(num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)));
				byte[] array2 = new byte[num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO))];
				for (int i = 0; i < num; i++)
				{
					array[i] = GetDynamicIOInfo(vmIOCollection[i]);
				}
				byte[] array3 = ExternalCallHelper.StructsToBytes(array);
				Marshal.Copy(array3, 0, intPtr, array3.Length);
				iMVS_MODULE_IO_INFO_LIST2.pstModuIoInfo = intPtr;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("Get IMVS_MODULE_IO_INFO_LIST from vmIOCollection fail:" + ex.Message + ".");
		}
		return iMVS_MODULE_IO_INFO_LIST2;
	}

	/// <summary>
	/// 释放IMVS_MODULE_IO_INFO_LIST指针内存
	/// </summary>
	/// <param name="ioInfoList"></param>
	private static void FreeIOInfoList(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST ioInfoList)
	{
	}

	/// <summary>
	/// 释放IMVS_MODULE_IO_INFO指针内存
	/// </summary>
	/// <param name="ioInfo"></param>
	private static void FrreIOInfo(ImvsSdkDefine.IMVS_MODULE_IO_INFO ioInfo)
	{
	}

	/// <summary>
	/// IO转换为IMVS_MODULE_IO_INFO
	/// </summary>
	/// <param name="vmIO"></param>
	/// <returns></returns>
	internal ImvsSdkDefine.IMVS_MODULE_IO_INFO GetDynamicIOInfo(VmIO vmIO)
	{
		if (vmIO == null)
		{
			throw new Exception("VmIO not found");
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO result = new ImvsSdkDefine.IMVS_MODULE_IO_INFO
		{
			szParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(vmIO.Name, 128),
			szParamType = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(vmIO.TypeName, 128)
		};
		if (ioValueTypeStrings.Contains(vmIO.TypeName))
		{
			result.nDataType = 1;
			string str = $"CustomVisible={vmIO.CustomVisibleA};IsForce={vmIO.IsForce};CanSubscribe={vmIO.CanSubscribeA};IsPrefer={vmIO.IsPrefer};Visible={vmIO.Visible};VisibleInResultTree={vmIO.VisibleInResultTree};IsPrivate={vmIO.IsPrivate};IsReturnRelateValue={vmIO.IsReturnRelateValue};AllowAutoSubscribe={vmIO.AutoSubscribe};AutoSubscribeByOther={vmIO.AutoSubscribeByOther};IsResultShow={vmIO.IsResultShow};AutoSubscribeName={vmIO.autoSubscribeName}";
			result.szExtraData = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str, 512);
		}
		else
		{
			result.nDataType = 2;
			string str2 = $"CanSubscribe={vmIO.CanSubscribeA};IsPrefer={vmIO.IsPrefer};Visible={vmIO.Visible};VisibleInResultTree={vmIO.VisibleInResultTree};AutoSubscribeName={vmIO.autoSubscribeName}";
			result.szExtraData = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(str2, 512);
			int num = (result.nNum = vmIO.Children.Count);
			if (num > 0)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO[] array = new ImvsSdkDefine.IMVS_MODULE_IO_INFO[num];
				IntPtr intPtr = Marshal.AllocHGlobal(num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)));
				byte[] array2 = new byte[num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO))];
				for (int i = 0; i < num; i++)
				{
					array[i] = GetDynamicIOInfo(vmIO.Children[i]);
				}
				byte[] array3 = ExternalCallHelper.StructsToBytes(array);
				Marshal.Copy(array3, 0, intPtr, array3.Length);
				result.pstCombInfo = intPtr;
			}
		}
		return result;
	}

	/// <summary>
	/// 删除时
	/// </summary>
	internal override void OnRemoveCollection()
	{
		base.OnRemoveCollection();
		ClearIOInfo();
		((IVmSolution)VmSolution.Instance).OnModuleActionChanged("DeleteVMIO", FullName, string.Empty);
	}

	private void ClearIOInfo()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}
}
public class VmSolution : VmModuleSet, IVmSolution, IChildren, IZoomIndex, IVMRun
{
	public enum ContinuousRunStatus
	{
		EndOnce,
		StartOnce
	}

	public delegate void ContinuousRunStatusCallBack(ContinuousRunStatus stat, uint procID);

	public delegate void ModuleInfoCallBack(object sender, ModuInfo cameraInfo);

	internal struct WaitNotifyPage
	{
		internal bool IsRunning;

		internal uint FunID;

		internal int OperID;
	}

	private const uint DEFAULT_PROCESS_ID = 100000u;

	private const uint GLOBAL_ID = 70000u;

	private const string GLOBAL_KEY = "VMSOLUTION";

	private bool isDisplayProgress;

	private bool isGlobalRuning = false;

	private bool _IsContinuousSelfExecute = false;

	private bool _isSaving = false;

	private bool gloalScriptContinusRunEnable = false;

	private Dictionary<uint, uint> dictProcessIDStopStatus = new Dictionary<uint, uint>();

	private static bool isLoading;

	internal static bool _failReflashFlag;

	internal static object _failFlagObject;

	private static bool isTakeOver;

	private static object SolObj;

	private static uint nGroupId;

	private static string strGroupName;

	internal static Thread refreshParamthread;

	private static bool dataNumForReceiveStore;

	private static uint nProcessId;

	private static string strProcessName;

	/// <summary>
	/// 流程模块加载完成标记
	/// </summary>
	private static bool mbImportProcedureEndFlag;

	/// <summary>
	/// 组模块加载完成标记
	/// </summary>
	private static bool mbImportGroupEndFlag;

	/// <summary>
	/// 正在加载的Group的上级
	/// </summary>
	private IVmModuleSet importGroupModuleSet;

	private VmModule importedGroupModule;

	private VmProcedure importedProcedure;

	internal static bool mbExportProcedureEndFlag;

	internal static int MaxModuleCount;

	/// <summary>
	/// 流程升级标志
	/// </summary>
	internal static bool mbUpgradeProcedureEndFlag;

	/// <summary>
	/// Group升级标志
	/// </summary>
	internal static bool mbUpgradeGroupEndFlag;

	internal bool IsDispose = false;

	/// <summary>
	/// 所有生成的模块，包含流程和组模块
	/// </summary>
	internal ConcurrentDictionary<uint, VmModule> AllModules = new ConcurrentDictionary<uint, VmModule>();

	public static VmIO ExternIO;

	private int proceZoomIndex = 9;

	/// <summary>
	/// 标识导入流程是否忽略全局模块
	/// </summary>
	internal static bool IsIgnoreGlobalModule;

	public static bool IsParamModifyExecute;

	public static bool IsModelModifyExecute;

	private static VmSolution instance;

	private static Dictionary<uint, WaitNotifyPage> _waitNotifyPages;

	private static Thread refreshNotifyPageThread;

	private static object waitNotifyLock;

	private static Dictionary<uint, int> _waitDoneProcedureCache;

	private static Thread refreshProcessTimeThread;

	private static object currentObj;

	internal static ConcurrentDictionary<uint, bool> _updateContinueStatus;

	/// <summary>
	/// 方案执行事件标志
	/// </summary>
	private static bool mbSolRunFlag;

	private static int mnSolRunErrorde;

	private bool isOnExecuteAfterLoad;

	private static DogStateEnum _DogState;

	private static string _strDogState;

	private static string _strDongleSerialNo;

	private static int _softLanguage;

	/// <summary>
	/// 相机数量
	/// </summary>
	private static int _cameraNum;

	/// <summary>
	/// 加密狗剩余时间(小时数)
	/// </summary>
	private static int _RemainTime;

	private static int _MemeryUsed;

	private static int _CPUUsed;

	private static int _NetUsed;

	private static Thread callbackthread;

	private static bool isCallBackThreadAlive;

	private static object threadLock;

	private static int callbackNumForReceiveStore;

	private static int callbackNumForSendStore;

	private static int maxCallBackStoreLen;

	private static object[] callbackReceiveStore;

	private static object[] callbackSendStore;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static bool <IsCallBackCacheEnable>k__BackingField;

	/// <summary>
	/// 一键标定相关数据，导入一键标定流程时使用
	/// </summary>
	internal object importCalibData = null;

	private object customModule;

	private static bool isClearLastExecuteResult;

	private static bool isOpenSetValueToDisplay;

	private bool? isSubscribeInWindow = null;

	internal static VmSolution VirtualSol { get; }

	public static ConcurrentDictionary<string, string> ModulePathList { get; }

	/// <summary>
	/// 虚拟流程，用于存放独立group
	/// </summary>
	internal static VmIndependentProcedure VirtualPro { get; }

	/// <summary>
	/// 全局运行标志位
	/// </summary>
	private bool IsGlobalRuning
	{
		get
		{
			return isGlobalRuning;
		}
		set
		{
			if (isGlobalRuning != value)
			{
				this.SetProperty(ref isGlobalRuning, value, "IsGlobalRuning");
			}
		}
	}

	/// <summary>
	/// 辅助标志，由单独运行流程导致
	/// </summary>
	internal bool InternalContinousRunEnable => AllModules.Values.OfType<VmProcedure>().Any((VmProcedure p) => p.ContinuousRunEnable);

	/// <summary>
	/// 是否正在保存方案
	/// </summary>
	private bool IsSaving => _isSaving;

	/// <summary>
	/// 是否正在加载方案
	/// </summary>
	internal static bool IsLoading => isLoading;

	/// <summary>
	/// 全流程百分比
	/// </summary>
	internal int ProceZoomIndex
	{
		get
		{
			byte[] array = ((IVmModule)this).UserData["ProceZoomIndex"];
			if (array == null)
			{
				return proceZoomIndex;
			}
			return int.Parse(Hik.Util.StringUtil.UTF8GetString(array));
		}
		set
		{
			if (proceZoomIndex != value)
			{
				proceZoomIndex = value;
				try
				{
					((IVmModule)this).UserData["ProceZoomIndex"] = Hik.Util.StringUtil.UTF8GetBytesPadZero(proceZoomIndex.ToString());
				}
				catch (Exception ex)
				{
					HikMessageBox.Show(ex.Message);
				}
				OnPropertyChanged("PartentZoomIndex");
			}
		}
	}

	internal static bool FailReflashFlag => _failReflashFlag;

	/// <summary>
	/// 是否接管
	/// </summary>
	internal static bool IsTakeOver => isTakeOver;

	/// <summary>
	/// 方案密码(内部使用)
	/// </summary>
	private string SolutionPassword
	{
		get
		{
			return ModuleFilePassword;
		}
		set
		{
			ModuleFilePassword = value;
		}
	}

	/// <summary>
	/// 流程ID
	/// </summary>
	public override uint ID
	{
		get
		{
			return 70000u;
		}
		set
		{
			throw new Exception("预留,未实现");
		}
	}

	/// <summary>
	/// 运行标志位（所有流程标志位的或）
	/// </summary>
	public override bool IsRunning
	{
		get
		{
			bool flag = Instance.AllModules.Values.Where((VmModule p) => p != null && p.Parent == this).OfType<VmProcedure>().Any((VmProcedure p) => p.IsRunning);
			Ioc.Get<IUnRedoService>()?.SetRunningStatus(flag);
			return flag;
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public override bool ContinuousRunEnable
	{
		get
		{
			return GloalScriptContinusRunEnable || InternalContinousRunEnable || _IsContinuousSelfExecute;
		}
		set
		{
			if (GloalScriptContinusRunEnable != value)
			{
				GloalScriptContinusRunEnable = value;
			}
			if (!value)
			{
				((IVmSolution)this).IsContinuousSelfExecute = value;
			}
			if (!value)
			{
				Modules.OfType<VmProcedure>().ToList().ForEach((VmProcedure p) =>
				{
					p.ContinuousRunEnable = value;
				});
			}
		}
	}

	/// <summary>
	/// 全局脚本连续运行|停止运行标志位
	/// </summary>
	public bool GloalScriptContinusRunEnable
	{
		get
		{
			return gloalScriptContinusRunEnable;
		}
		set
		{
			if (gloalScriptContinusRunEnable == value)
			{
				return;
			}
			if (value)
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartContinueRun();
				foreach (VmProcedure item in Modules.OfType<VmProcedure>())
				{
					if (dictProcessIDStopStatus.ContainsKey(item.ID))
					{
						dictProcessIDStopStatus[item.ID] = 0u;
					}
					else
					{
						dictProcessIDStopStatus.Add(item.ID, 0u);
					}
				}
			}
			else
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStopRun();
				dictProcessIDStopStatus.Clear();
			}
			gloalScriptContinusRunEnable = value;
			Modules.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
			{
				x.IsGlobalRuning = value;
			});
			OnPropertyChanged("IsRunning");
			OnPropertyChanged("ContinuousRunEnable");
			OnPropertyChanged("GloalScriptContinusRunEnable");
		}
	}

	/// <summary>
	/// 方案路径
	/// </summary>
	public string SolutionPath
	{
		get
		{
			return ModuleFilePath;
		}
		private set
		{
			ModuleFilePath = value;
		}
	}

	/// <summary>
	/// 当前方案路径是否包含密码
	/// </summary>
	public bool IsHasPassword
	{
		get
		{
			if (!string.IsNullOrEmpty(SolutionPassword))
			{
				return true;
			}
			return false;
		}
	}

	/// <summary>
	/// 路径获取对象
	/// </summary>
	public override object this[string sub]
	{
		get
		{
			if (sub == null)
			{
				return null;
			}
			if (sub.Length == 0)
			{
				return this;
			}
			if (sub.Contains("[Params]"))
			{
				return sub;
			}
			string[] array = sub.Split('.');
			string procInfo = array[0];
			VmModule vmModule = Modules.FirstOrDefault((VmModule p) => p.Name == procInfo);
			if (vmModule == null && procInfo == VirtualPro.Name)
			{
				vmModule = VirtualPro;
			}
			if (procInfo == "[UserVar]")
			{
				vmModule = AllModules.Values?.FirstOrDefault((VmModule p) => p != null && ((IVmModule)p).ModuleType == 5);
			}
			if (sub.Contains('.'))
			{
				return vmModule?[sub.Remove(0, array[0].Length + 1)];
			}
			return vmModule;
		}
	}

	/// <summary>
	/// 方案模块名称
	/// </summary>
	public override string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = "SolutionModule";
			}
			return _StrModuleName;
		}
		set
		{
		}
	}

	public static VmSolution Instance
	{
		get
		{
			return instance;
		}
		private set
		{
			if (instance == value)
			{
				return;
			}
			instance.AllModules.Values.ToList().ForEach((VmModule p) =>
			{
				if (p != null)
				{
					p.IsActive = false;
				}
			});
			VmSolution param = instance;
			instance = value;
			RestoreDefaultDisplay?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = param
			});
		}
	}

	object IVmSolution.this[string sub] => this[sub];

	IList IChildren.Children => Modules;

	bool IVMRun.IsRunning => IsRunning || IsGlobalRuning || gloalScriptContinusRunEnable || _IsContinuousSelfExecute;

	bool IVmSolution.IsContinuousSelfExecute
	{
		get
		{
			return _IsContinuousSelfExecute;
		}
		set
		{
			if (_IsContinuousSelfExecute != value)
			{
				_IsContinuousSelfExecute = value;
				Modules.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
				{
					x.IsGlobalRuning = value;
				});
				OnPropertyChanged("IsRunning");
				OnPropertyChanged("ContinuousRunEnable");
				OnPropertyChanged("IsContinuousSelfExecute");
			}
		}
	}

	int IZoomIndex.PartentZoomIndex
	{
		get
		{
			return ProceZoomIndex;
		}
		set
		{
			ProceZoomIndex = value;
		}
	}

	bool IVmSolution.IsLoading => IsLoading;

	bool IVmSolution.IsSaving => IsSaving;

	bool IVmSolution.IsTakeOver => IsTakeOver;

	bool IVmSolution.IsIgnoreGlobalModule
	{
		get
		{
			return IsIgnoreGlobalModule;
		}
		set
		{
			IsIgnoreGlobalModule = value;
		}
	}

	bool IVmSolution.IsSolutionModified => IsSolModifyInfo();

	/// <summary>
	/// 获取句柄（内部使用）
	/// </summary>
	public IntPtr BaseHandle => CVmObjectBase.mhandle;

	/// <summary>
	/// 是否正在静默执行
	/// </summary>
	public bool IsOnExecuteAfterLoad
	{
		get
		{
			return isOnExecuteAfterLoad;
		}
		set
		{
			if (isOnExecuteAfterLoad != value)
			{
				isOnExecuteAfterLoad = value;
				OnPropertyChanged("IsOnExecuteAfterLoad");
			}
		}
	}

	public static DogStateEnum DogState
	{
		get
		{
			return _DogState;
		}
		set
		{
			if (_DogState != value)
			{
				_DogState = value;
				instance.OnPropertyChanged("DogState");
			}
		}
	}

	public static string StrDogState
	{
		get
		{
			return _strDogState;
		}
		set
		{
			if (_strDogState != value)
			{
				_strDogState = value;
				instance.OnPropertyChanged("StrDogState");
			}
		}
	}

	public static string StrDongleSerialNo
	{
		get
		{
			return _strDongleSerialNo;
		}
		set
		{
			if (_strDongleSerialNo != value)
			{
				_strDongleSerialNo = value;
				instance.OnPropertyChanged("StrDongleSerialNo");
			}
		}
	}

	public static int SoftLanguage
	{
		get
		{
			return _softLanguage;
		}
		set
		{
			if (_softLanguage != value)
			{
				_softLanguage = value;
				instance.OnPropertyChanged("SoftLanguage");
			}
		}
	}

	public static int CameraNum
	{
		get
		{
			return _cameraNum;
		}
		set
		{
			if (_cameraNum != value)
			{
				_cameraNum = value;
				instance.OnPropertyChanged("CameraNum");
			}
		}
	}

	public static int RemainTime
	{
		get
		{
			return _RemainTime;
		}
		set
		{
			if (_RemainTime != value)
			{
				_RemainTime = value;
				instance.OnPropertyChanged("RemainTime");
			}
		}
	}

	/// <summary>
	/// 内存使用率
	/// </summary>
	public static int MemeryUsed
	{
		get
		{
			return _MemeryUsed;
		}
		set
		{
			if (_MemeryUsed != value)
			{
				_MemeryUsed = value;
				instance.OnPropertyChanged("MemeryUsed");
			}
		}
	}

	/// <summary>
	/// CPU使用率
	/// </summary>
	public static int CPUUsed
	{
		get
		{
			return _CPUUsed;
		}
		set
		{
			if (_CPUUsed != value)
			{
				_CPUUsed = value;
				instance.OnPropertyChanged("CPUUsed");
			}
		}
	}

	/// <summary>
	/// 网络使用率
	/// </summary>
	public static int NetUsed
	{
		get
		{
			return _NetUsed;
		}
		set
		{
			if (_NetUsed != value)
			{
				_NetUsed = value;
				instance.OnPropertyChanged("NetUsed");
			}
		}
	}

	/// <summary>
	/// 是否开启回调数据缓存
	/// </summary>
	public static bool IsCallBackCacheEnable
	{
		[CompilerGenerated]
		get
		{
			return <IsCallBackCacheEnable>k__BackingField;
		}
		[CompilerGenerated]
		set
		{
			<IsCallBackCacheEnable>k__BackingField = value;
		}
	}

	[ParsePropertyVisible]
	object IVmSolution.CustomModule
	{
		get
		{
			return customModule;
		}
		set
		{
			customModule = value;
		}
	}

	/// <summary>
	/// 流程执行结束后是否清空上一次执行结果
	/// </summary>
	bool IVmSolution.IsClearLastExecuteResult
	{
		get
		{
			return isClearLastExecuteResult;
		}
		set
		{
			isClearLastExecuteResult = value;
		}
	}

	/// <summary>
	/// VmIO值改变时是否通知界面
	/// </summary>
	bool IVmSolution.IsOpenSetValueToDisplay
	{
		get
		{
			return isOpenSetValueToDisplay;
		}
		set
		{
			isOpenSetValueToDisplay = value;
		}
	}

	/// <summary>
	/// 是否默认开启悬浮订阅窗口
	/// </summary>
	bool IVmSolution.IsSubscribeInWindow
	{
		get
		{
			if (!isSubscribeInWindow.HasValue)
			{
				byte[] array = null;
				bool result = false;
				try
				{
					array = Instance.UserData["IsSubscribeInWindow"];
					if (array != null)
					{
						bool.TryParse(ByteUtil.GetStringFromByte(array), out result);
					}
					isSubscribeInWindow = result;
				}
				catch (Exception)
				{
				}
			}
			return isSubscribeInWindow ?? false;
		}
		set
		{
			isSubscribeInWindow = value;
			OnPropertyChanged("IsSubscribeInWindow");
			try
			{
				byte[] value2 = null;
				if (isSubscribeInWindow.HasValue)
				{
					value2 = ByteUtil.GetBytes(isSubscribeInWindow.ToString());
				}
				Instance.UserData["IsSubscribeInWindow"] = value2;
			}
			catch (Exception)
			{
			}
		}
	}

	public event ContinuousRunStatusCallBack OnContinuousRunStatusCallBack;

	public static event EventHandler InstanceChanged;

	public static event EventHandler RestoreDefaultDisplay;

	public static event ObjectEventHandler OnSolutionLoadBeginCallBack;

	public static event EndEventHandler OnSolutionLoadEndCallBack;

	public static event ObjectEventHandler OnModelLoadWarn;

	public static event ObjectEventHandler OnSolutionSaveBeginCallBack;

	public static event EndEventHandler OnSolutionSaveEndCallBack;

	public static event ObjectEventHandler OnGlobalScriptReportCallBack;

	public static event EventHandler OnExecuteAfterLoadStart;

	public static event ObjectEventHandler OnExecuteAfterLoad;

	public static event EventHandler OnExecuteAfterLoadFinally;

	public static event ObjectEventHandler OnReportModuleData;

	/// <summary>
	/// 模块方案加载进度
	/// </summary>
	public static event ObjectEventHandler OnSolutionLoadProgressCallBack;

	public static event ObjectEventHandler OnSolutionSaveProgressCallBack;

	public static event EventHandler OnTakeOverEnd;

	public static event ObjectEventHandler OnProcessImportBeginCallBack;

	public static event EndEventHandler OnProcessImportEndCallBack;

	public static event ObjectEventHandler OnProcessImportProgressCallBack;

	public static event ObjectEventHandler OnProcessExportBeginCallBack;

	public static event ObjectEventHandler OnProcessExportProgressCallBack;

	public static event EndEventHandler OnProcessExportEndCallBack;

	public static event ObjectEventHandler OnGroupImportBeginCallBack;

	public static event EndEventHandler OnGroupImportEndCallBack;

	public static event ObjectEventHandler OnGroupImportProgressCallBack;

	public static event ObjectEventHandler OnGroupExportBeginCallBack;

	public static event EndEventHandler OnGroupExportEndCallBack;

	public static event ObjectEventHandler OnGroupExportProgressCallBack;

	public static event ObjectEventHandler OnProxyCrashNoticeCallBack;

	public static event ObjectEventHandler OnServerStatusCallBack;

	public static event ObjectEventHandler OnProcedureUnRegister;

	public static event ObjectEventHandler OnProcedureUpgradeBeginCallBack;

	public static event ObjectEventHandler OnProcedureUpgradeEndCallBack;

	public static event ObjectEventHandler OnGroupUpgradeBeginCallBack;

	public static event ObjectEventHandler OnGroupUpgradeEndCallBack;

	/// <summary>
	/// 流程工作状态
	/// </summary>
	public static event WorkStatusCallBack OnWorkStatusEvent;

	/// <summary>
	/// 加密狗状态
	/// </summary>
	public static event DongleCallBack OnDongleEvent;

	/// <summary>
	/// 开始加载方案
	/// </summary>
	public static event ModuleSolutionLoadBeginCallBack OnSolutionLoadBeginEvent;

	/// <summary>
	/// 方案加载结束
	/// </summary>
	public static event ModuleSolutionLoadEndCallBack OnSolutionLoadEndEvent;

	/// <summary>
	/// 模块方案加载进度
	/// </summary>
	public static event ModuleSolutionLoadProcessCallBack OnSolutionLoadProgressEvent;

	/// <summary>
	/// 服务状态回调 (目前服务异常时触发，状态对应错误码，VM单进程版本不触发此事件)
	/// </summary>
	public static event ServerStatusCallBack OnServerStatusEvent;

	/// <summary>
	/// 代理崩溃 (VM单进程版本不触发此事件)
	/// </summary>
	public static event ProxyCrashNotice OnProxyCrashEvent;

	/// <summary>
	/// 流程解注册状态信息
	/// </summary>
	public static event ProcedureUnRegisterCallBack OnProcedureUnRegisterEvent;

	/// <summary>
	/// 方案加载时模块错误警告信息
	/// </summary>
	public static event ModelLoadWarn OnModelLoadWarnEvent;

	/// <summary>
	/// 连续执行开始状态信息
	/// </summary>
	public static event ModuleStartContinuouslyProcessStatusCallBack OnProcessStatusStartEvent;

	/// <summary>
	/// 连续执行结束状态信息
	/// </summary>
	public static event ModuleStopRunProcessStatusCallBack OnProcessStatusStopEvent;

	/// <summary>
	/// 模块结果信息回调
	/// </summary>
	public static event ModuleResultExDataCallBack OnModuleResultCallbackEvent;

	/// <summary>
	/// 接收数据回调 (设备ID(1字节) AddressID(1字节) 数据)
	/// </summary>
	public static event CommunicationDataCallBack OnCommunicationRecvCallBackEvent;

	/// <summary>
	/// 通信状态回调 (状态 设备ID(1字节))
	/// </summary>
	public static event CommunicationDataCallBack OnCommunicationStatusCallBackEvent;

	/// <summary>
	/// 相机取图开始信息回调 需要在MVS中开启相机Event中的Frame Start
	/// </summary>
	public static event CameraCollectCallBack OnCameraCollectStartCallBackEvent;

	/// <summary>
	/// 相机取图结束信息回调
	/// </summary>
	public static event CameraCollectCallBack OnCameraCollectCallBackEvent;

	/// <summary>
	/// 相机连接状态回调（相机断线后，打开全局相机模块配置界面需要较长时间，请耐心等待！）
	/// </summary>
	public static event CameraConnectStatusCallBack OnCameraConnectStatusCallBackEvent;

	/// <summary>
	/// 相机模块添加事件
	/// </summary>
	public static event ModuleInfoCallBack OnGlobalCameraModuleAddedEvent;

	/// <summary>
	/// 相机模块删除事件
	/// </summary>
	public static event ModuleInfoCallBack OnGlobalCameraModuleDeletedEvent;

	/// <summary>
	/// 相机连接状态回调
	/// </summary>
	private event EventHandler<EventArgs> OnCameraConnectStatusCallBackEventF;

	event EventHandler<EventArgs> IVmSolution.OnCameraConnectStatusCallBackEvent
	{
		add
		{
			OnCameraConnectStatusCallBackEventF += value;
		}
		remove
		{
			OnCameraConnectStatusCallBackEventF -= value;
		}
	}

	/// <summary>
	/// 通信状态回调 (状态 设备ID(1字节))
	/// </summary>
	private event EventHandler<EventArgs> OnCommunicationStatusCallBackEventF;

	event EventHandler<EventArgs> IVmSolution.OnCommunicationStatusCallBackEvent
	{
		add
		{
			OnCommunicationStatusCallBackEventF += value;
		}
		remove
		{
			OnCommunicationStatusCallBackEventF -= value;
		}
	}

	/// <summary>
	/// 通信连接状态回调
	/// </summary>
	public static event CommuConnectCallBack OnCommuConnectCallBackEvent;

	internal event ReportModuleStatusCallBack reportModuleStatusCallBack;

	/// <summary>
	/// 相机模块重命名事件
	/// </summary>
	private static event EventHandler OnGlobalCameraModuleRenamedEvent;

	event EventHandler IVmSolution.OnGlobalCameraModuleRenamedEvent
	{
		add
		{
			OnGlobalCameraModuleRenamedEvent += value;
		}
		remove
		{
			OnGlobalCameraModuleRenamedEvent -= value;
		}
	}

	/// <summary>
	/// 新增模块事件
	/// </summary>
	private static event EventHandler OnModuleAddedEvent;

	event EventHandler IVmSolution.OnModuleAddedEvent
	{
		add
		{
			OnModuleAddedEvent += value;
		}
		remove
		{
			OnModuleAddedEvent -= value;
		}
	}

	private static event EventHandler ModuleActionEvnetChangedCallBack;

	event EventHandler IVmSolution.ModuleActionEvnetChangedCallBack
	{
		add
		{
			ModuleActionEvnetChangedCallBack += value;
		}
		remove
		{
			ModuleActionEvnetChangedCallBack -= value;
		}
	}

	/// <summary>
	/// 通过GUID路径获取对象,IO还是名字
	/// </summary>
	/// <returns></returns>
	public override object GetObjectByGUIDPath(string sub)
	{
		if (sub == null)
		{
			return null;
		}
		if (sub.Length == 0)
		{
			return this;
		}
		if (sub.Contains("[Params]"))
		{
			return sub;
		}
		string[] array = sub.Split('.');
		string procInfo = array[0];
		VmModule vmModule = Modules.FirstOrDefault((VmModule p) => p.GUID == procInfo);
		if (vmModule == null && procInfo == VirtualPro.Name)
		{
			vmModule = VirtualPro;
		}
		if (sub.Contains('.'))
		{
			return vmModule?.GetObjectByGUIDPath(sub.Remove(0, array[0].Length + 1));
		}
		return vmModule;
	}

	private void ResetInstance()
	{
		instance.AllModules.Values.ToList().ForEach((VmModule p) =>
		{
			if (p != null)
			{
				p.IsActive = false;
			}
			if (p is IVmProcedure vmProcedure)
			{
				vmProcedure.DeleteRefrence();
			}
		});
		RestoreDefaultDisplay?.Invoke(SolObj, new ObjectEventArgs());
		instance.AllModules = new ConcurrentDictionary<uint, VmModule>();
		instance.ModuleFilePassword = null;
		instance.ModuleFilePath = null;
		instance.gloalScriptContinusRunEnable = false;
		ResetLazyBuilder();
		instance.isSubscribeInWindow = null;
	}

	static VmSolution()
	{
		_failReflashFlag = true;
		_failFlagObject = new object();
		SolObj = new object();
		nGroupId = 0u;
		strGroupName = "";
		refreshParamthread = null;
		dataNumForReceiveStore = false;
		nProcessId = 0u;
		strProcessName = "";
		mbImportProcedureEndFlag = true;
		mbImportGroupEndFlag = true;
		mbExportProcedureEndFlag = true;
		MaxModuleCount = 2048;
		mbUpgradeProcedureEndFlag = true;
		mbUpgradeGroupEndFlag = true;
		VirtualSol = new VmSolution();
		ExternIO = new VmIO
		{
			Name = "TRIGGER_STRING",
			TypeName = "string"
		};
		ModulePathList = new ConcurrentDictionary<string, string>();
		IsIgnoreGlobalModule = false;
		IsParamModifyExecute = false;
		IsModelModifyExecute = true;
		instance = new VmSolution();
		_waitNotifyPages = new Dictionary<uint, WaitNotifyPage>();
		refreshNotifyPageThread = null;
		waitNotifyLock = new object();
		_waitDoneProcedureCache = new Dictionary<uint, int>();
		refreshProcessTimeThread = null;
		currentObj = new object();
		_updateContinueStatus = new ConcurrentDictionary<uint, bool>();
		mbSolRunFlag = false;
		mnSolRunErrorde = 0;
		_DogState = DogStateEnum.Default;
		_softLanguage = -1;
		_RemainTime = int.MaxValue;
		_MemeryUsed = -1;
		_CPUUsed = -1;
		_NetUsed = -1;
		callbackthread = null;
		isCallBackThreadAlive = true;
		threadLock = new object();
		callbackNumForReceiveStore = 0;
		callbackNumForSendStore = 0;
		maxCallBackStoreLen = 10000;
		callbackReceiveStore = new object[maxCallBackStoreLen];
		callbackSendStore = new object[maxCallBackStoreLen];
		<IsCallBackCacheEnable>k__BackingField = false;
		isClearLastExecuteResult = false;
		isOpenSetValueToDisplay = true;
		string text = "";
		string currentPath = CurrentPathHelper.Instance.GetCurrentPath();
		using (StreamReader streamReader = new StreamReader(currentPath + "ModulePathGenerate.txt"))
		{
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(new string[1] { " # " }, StringSplitOptions.None);
				ModulePathList.TryAdd(array[0], currentPath + array[1]);
			}
		}
		VirtualPro = new VmIndependentProcedure(100000u, "流程100000");
		VirtualPro.Parent = VirtualSol;
		refreshParamthread = new Thread(() =>
		{
			while (true)
			{
				if (dataNumForReceiveStore)
				{
					lock (refreshParamthread)
					{
						dataNumForReceiveStore = false;
					}
					instance.reportModuleStatusCallBack?.Invoke(default);
					VirtualPro.VmSolution_reportModuleStatusCallBack(default);
				}
				Thread.Sleep(15);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshParamthread.Start();
		CallBackExecutAndProcessTime();
		CreateCallBackQueue();
		CallBackWaitNotify();
	}

	private static void CallBackWaitNotify()
	{
		refreshNotifyPageThread = new Thread(() =>
		{
			while (true)
			{
				try
				{
					if (_waitNotifyPages.Count > 0)
					{
						Queue<WaitNotifyPage> queue = new Queue<WaitNotifyPage>();
						lock (waitNotifyLock)
						{
							foreach (WaitNotifyPage value2 in _waitNotifyPages.Values)
							{
								queue.Enqueue(value2);
							}
							_waitNotifyPages = new Dictionary<uint, WaitNotifyPage>();
						}
						while (queue.Count > 0)
						{
							WaitNotifyPage waitNotifyPage = queue.Dequeue();
							instance.AllModules.TryGetValue(waitNotifyPage.FunID, out var value);
							if (value == null)
							{
								LogHelper.Error($"未从instance.AllModules捕获到流程{waitNotifyPage.FunID}");
							}
							else if (waitNotifyPage.OperID == 0)
							{
								(value as VmProcedure).UpdateRunStatus(waitNotifyPage.IsRunning);
							}
							else
							{
								(value as VmProcedure).UpdateContinusRunStatusSync(waitNotifyPage.IsRunning);
							}
						}
					}
				}
				catch (Exception ex)
				{
					LogHelper.Error(ex.Message + ex.StackTrace);
				}
				SpinWait.SpinUntil(() => false, 30);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshNotifyPageThread.Start();
	}

	private static void CallBackExecutAndProcessTime()
	{
		refreshProcessTimeThread = new Thread(() =>
		{
			while (true)
			{
				if (_waitDoneProcedureCache.Count > 0)
				{
					Dictionary<uint, int> dictionary = null;
					lock (currentObj)
					{
						dictionary = _waitDoneProcedureCache;
						_waitDoneProcedureCache = new Dictionary<uint, int>();
					}
					dictionary.Keys.ToList().ForEach((uint x) =>
					{
						try
						{
							instance.AllModules.TryGetValue(x, out var value);
							value?.OnPropertyChanged("ProcessTime");
							value?.OnPropertyChanged("ExecuteCount");
						}
						catch (Exception)
						{
							LogHelper.Error("发送PopertyChanged--ProcessTime和ExecuteCount出现异常");
						}
					});
				}
				Thread.Sleep(150);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshProcessTimeThread.Start();
	}

	private VmSolution()
	{
	}

	/// <summary>
	/// 该类型模块是否加载
	/// </summary>
	/// <param name="moduleType"></param>
	/// <returns></returns>
	bool IVmSolution.IsModuleTypeLoaded(string moduleType)
	{
		return AllModules.Values.Any((VmModule p) => p.StrModuleName == moduleType);
	}

	/// <summary>
	/// 返回路径列表(内部使用)
	/// </summary>
	/// <returns></returns>
	List<string> IVmSolution.GetAllModulePathList()
	{
		List<string> list = new List<string>();
		ICollection<VmModule> values = instance.AllModules.Values;
		return (from p in values.OfType<IVmModule>()
			select p.ModuleDir).Distinct().ToList();
	}

	List<IVmModule> IVmSolution.GetAllModule()
	{
		ICollection<VmModule> values = instance.AllModules.Values;
		return values.OfType<IVmModule>().ToList();
	}

	/// <summary>
	/// 关闭全部模块回调(已弃用)
	/// </summary>
	[Obsolete("CH: 弃用,推荐(DisableModulesCallback()) | EN: Obsolete,recommend(DisableModulesCallback())", false)]
	void IVmSolution.CloseAllModulesCallBack()
	{
		List<VmModule> list = new List<VmModule>();
		GetAllModule(list);
		List<VmModule> list2 = list.Where((VmModule p) => p.ReportResultEnable)?.ToList();
		foreach (VmModule item in list2)
		{
			((IVmModule)item).SubscribeCount = 0;
			item.ReportResultEnable = false;
		}
	}

	/// <summary>
	/// 重置所有模块回调状态
	/// </summary>
	void IVmSolution.ResetAllModulesCallBackStatus()
	{
		try
		{
			List<VmModule> list = Instance.AllModules.Values.ToList();
			foreach (VmProcedure item in list.OfType<VmProcedure>())
			{
				IVmProcedure vmProcedure;
				if ((vmProcedure = item) != null && vmProcedure.NeedGetAllModulesCallBack)
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SetAllReportModuleResult();
					return;
				}
			}
			List<uint> list2 = list?.Where((VmModule p) => p.ReportResultEnable)?.Select((VmModule p) => p.ID)?.ToList();
			if (list2 == null || list2.Count == 0)
			{
				ServerSDKManager.serverSDKManager.mSolutionManager.SetNoneReportModuleResult();
				return;
			}
			ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST reportModuleResult = new ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST
			{
				nNum = list2.Count,
				anReportModuIds = new uint[2064]
			};
			for (int num = 0; num < list2.Count; num++)
			{
				reportModuleResult.anReportModuIds[num] = list2[num];
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult(reportModuleResult);
		}
		catch (Exception ex)
		{
			if (ex is VmException ex2)
			{
				LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex2.errorCode) + "Error Code = " + ex2.errorCode);
			}
		}
	}

	void IVmSolution.Import(string path)
	{
		Import(path);
	}

	void IVmSolution.Import(string path, string password)
	{
		Import(path, password);
	}

	void IVmSolution.SetServerReadyEvent()
	{
		TempVmSolution.Init();
		try
		{
			ServerSDKManager.serverSDKManager.mSolutionManager.SetServerReadyEvent();
		}
		catch (Exception)
		{
		}
	}

	void IVmSolution.Export(string path, string password, bool bDisplayProgress)
	{
		Export(path, password, bDisplayProgress);
	}

	void IVmSolution.ExportAs(string path, string password, bool bDisplayProgress)
	{
		ExportAs(path, password, bDisplayProgress);
	}

	IVmProcedure IVmSolution.CreateProcedure()
	{
		ImvsSdkDefine.IMVS_PROCESS_INFO data = CreateToProcessInfo();
		return ChangToProcess(data);
	}

	/// <summary>
	/// 新建方案(内部使用)
	/// </summary>
	void IVmSolution.CreatNewInstance()
	{
		TempVmSolution.Init();
		SolutionPassword = "";
		ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
		Instance = new VmSolution();
		Instance.CreatNewProcedure();
	}

	bool IVmSolution.CheckBeforeRun(ref string message)
	{
		return CheckBeforeRun(ref message);
	}

	/// <summary>
	/// 显示进度条(内部使用)
	/// </summary>
	void IVmSolution.DisplayProgress(string message)
	{
		Instance.DisplayProgress(message);
	}

	/// <summary>
	/// 关闭进度条(内部使用)
	/// </summary>
	void IVmSolution.CloseProgress()
	{
		Instance.CloseProgress();
	}

	private static void CheckSol(string path, string password)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new VmException(-536870397, "(VmSolution.Load(string path)) path:" + AppLocalizationService.GetLang("Lang_ParamErr"));
		}
		uint nHasPwd = 0u;
		uint nValidFormat = 0u;
		ServerSDKManager.serverSDKManager.mSolutionManager.CheckSolution(path, ref nHasPwd, ref nValidFormat);
		if (nHasPwd == 1 && string.IsNullOrEmpty(password))
		{
			throw new VmException(-536868864, "(VmSolution.Load(string path)) " + AppLocalizationService.GetLang("请输入密码"));
		}
	}

	private static bool InternalExport(string path = null, string password = null, bool bDisplayProgress = true, bool isExportAs = false, string initDir = null)
	{
		try
		{
			TempVmSolution.Init();
			if (Instance._isSaving)
			{
				return false;
			}
			Instance._isSaving = true;
			LogHelper.Debug($"InternalExport_isSaving_{Instance._isSaving}");
			string text = "";
			Instance.isDisplayProgress = bDisplayProgress;
			if (password == null)
			{
				if (Instance.SolutionPassword != null)
				{
					text = Instance.SolutionPassword;
				}
			}
			else
			{
				text = password;
			}
			if (path == null)
			{
				path = ((isExportAs || Instance.ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Lang_SolutionFile", "|*." + AppFileExtension.Solution, initDir) : Instance.ModuleFilePath);
			}
			if (string.IsNullOrEmpty(path))
			{
				Instance._isSaving = false;
				return false;
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SyncSaveSolution(path, text, IntPtr.Zero, 0u);
			Instance.SolutionPassword = text;
			Instance.SolutionPath = path;
			return true;
		}
		catch (Exception ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"InternalExport0_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			throw ex;
		}
	}

	private string BaseSave()
	{
		return base.Save();
	}

	private string BaseSaveAs(string path, string passWord)
	{
		return base.SaveAs(path, passWord);
	}

	internal static IMVSGroup internalImportIndependentGroup(string path, string password = null)
	{
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_MODULE_INFO proInfo = ServerSDKManager.serverSDKManager.mCollectionManager.ImportIndependentGroup(100000u, path, password, 0u);
			string str = "IMVSGroup";
			proInfo.strModuleName = Hik.Util.StringUtil.UTF8GetFixLenBytes(str, 64);
			IMVSGroup iMVSGroup = VmModuleSet.CreatModuleByInfo(proInfo) as IMVSGroup;
			iMVSGroup.Parent = VirtualPro;
			iMVSGroup.ModuleFilePath = path;
			iMVSGroup.ModuleFilePassword = password;
			VirtualPro.Modules.Add(iMVSGroup);
			return iMVSGroup;
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	internal static VmProcedure InternalImportProcedure(string strPath, string strPassword, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u, object calibData = null)
	{
		TempVmSolution.Init();
		string strPath2 = strPath;
		return ImportProFile(ref strPath2, strPassword, isForceIgnoreGlobal, nIdAllocateWay, isFromCopy: false, isFromCalibration: true, calibData) as VmProcedure;
	}

	private static void Delete_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		object obj = Instance[data.FullName];
		if (data.Path == null)
		{
			data.Path = (string)(obj as VmProcedure).Export();
		}
		if (obj != null)
		{
			(obj as VmProcedure).Dispose();
		}
	}

	private static void Import_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		if (data.Path != null)
		{
			ImportProFile(ref data.Path, null, isForceIgnoreGlobal: true, 1u);
		}
		else
		{
			((IVmSolution)instance).CreateProcedure();
		}
	}

	internal static object Export_Procedure(VmProcedure vmProcedure)
	{
		vmProcedure.UserData["CalibData"] = null;
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (!Directory.Exists(baseDirectory + "\\TempFiles"))
		{
			Directory.CreateDirectory(baseDirectory + "\\TempFiles");
		}
		string text = baseDirectory + "TempFiles\\0." + AppFileExtension.Process;
		string text2 = "." + AppFileExtension.Process;
		string directoryName = Path.GetDirectoryName(text);
		string text3 = text;
		string text4 = null;
		if (File.Exists(text3))
		{
			for (uint num = 1u; num <= 800; num++)
			{
				text3 = directoryName + "\\" + num + text2;
				if (!File.Exists(text3))
				{
					text4 = text3;
					break;
				}
			}
		}
		else
		{
			text4 = text3;
		}
		string text5 = text4;
		LogHelper.Info("Export proPath: " + text5);
		try
		{
			mbExportProcedureEndFlag = false;
			ServerSDKManager.serverSDKManager.mCollectionManager.ExportProcess(vmProcedure.ID, text5, "");
			SyncWaitor.Wait(ref mbExportProcedureEndFlag);
		}
		catch (VmException ex)
		{
			if (ex.errorCode != 0 && ex.errorCode == -536870093)
			{
				string text6 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text6 = text6 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				HikMessageBox.Show(text6, MessageIcons.Error);
			}
			text5 = null;
		}
		return text5;
	}

	internal static IMVSGroup internalImportGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, uint nIdAllocateWay = 0u, bool isFromCopy = false)
	{
		TempVmSolution.Init();
		if (!mbImportGroupEndFlag)
		{
			return null;
		}
		VmModule obj = moduleSet as VmModule;
		if (obj == null || obj.disposedValue)
		{
			return null;
		}
		string text = null;
		bool flag = true;
		if (strPath == null)
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenGroup");
			text = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Group文件", "|*." + AppFileExtension.Group, initPath);
			if (File.Exists(text))
			{
				ConfigurationHelper.INISetStringValue("OpenGroup", Path.GetDirectoryName(text));
			}
		}
		else
		{
			text = strPath;
			flag = false;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo = default;
			if (ServerSDKAPI.IMVS_GetGroVersion(CVmObjectBase.mhandle, text, "", ref pstVersionInfo) == 0)
			{
				string lang = AppLocalizationService.GetLang("Lang_version");
				if (string.Compare(pstVersionInfo.strCurrentVesionInfo, "V4.0.0") < 0)
				{
					HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolVersion_OutOfDate") + "\r\n" + AppLocalizationService.GetLang("版本信息") + pstVersionInfo.strCurrentVesionInfo, MessageIcons.Error);
					return null;
				}
				if (string.Compare(pstVersionInfo.strCurrentVesionInfo, lang) < 0)
				{
					if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "CompatibleTool.exe") || !File.Exists(AppDomain.CurrentDomain.BaseDirectory + "CompatibleTool.exe.config"))
					{
						HikMessageBox.Show("CompatibleTool.exe" + AppLocalizationService.GetLang("Lang_FileNotEixt"), MessageIcons.Ok, MessageButtons.NoButton, 3000u);
						return null;
					}
					mbUpgradeGroupEndFlag = false;
					OnGroupUpgradeBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
					{
						Param = (AppLocalizationService.GetLang("group_upgrade") ?? "")
					});
					string text2 = Path.GetDirectoryName(text) + "\\" + Path.GetFileNameWithoutExtension(text) + "_";
					int? num = null;
					string text3;
					do
					{
						text3 = text2 + lang + ((!num.HasValue) ? "" : $"_{num}") + Path.GetExtension(text);
						num = (num ?? 0) + 1;
					}
					while (File.Exists(text3));
					Process[] processesByName = Process.GetProcessesByName("CompatibleTool");
					if (processesByName.Length != 0 && processesByName[0].MainModule.FileName != AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "CompatibleTool.exe")
					{
						processesByName[0].Kill();
					}
					string text4 = text3;
					Process process = new Process();
					process.StartInfo.FileName = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "CompatibleTool.exe";
					process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
					process.StartInfo.Arguments = "VMGroup;\"" + text + "\";;\"" + text3 + "\";" + lang;
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.Start();
					process.WaitForExit();
					string strMsg = process.StandardOutput.ReadToEnd();
					OnGroupUpgradeEndCallBack?.Invoke(SolObj, null);
					if (!File.Exists(text4))
					{
						HikMessageBox.Show(AppLocalizationService.GetLang("group_upgrade_fail") ?? "", strMsg, MessageIcons.Error);
						return null;
					}
					text = text4;
					HikMessageBox.Show(AppLocalizationService.GetLang("group_upgraded") + "\r\n" + Path.GetFileName(text), MessageIcons.Ok);
				}
			}
		}
		if (text != null)
		{
			if (!isFromCopy)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ImportGroup") + ": " + text);
			}
			VmModuleSet vmModuleSet = moduleSet as VmModuleSet;
			try
			{
				LogHelper.Info("Import group path: " + text);
				instance.importGroupModuleSet = moduleSet;
				if (moduleSet is IMVSGroup)
				{
					ServerSDKManager.serverSDKManager.mCollectionManager.ImportGroup(vmModuleSet.Root.ID, vmModuleSet.ID, text, strPassword ?? "", nIdAllocateWay);
				}
				else
				{
					ServerSDKManager.serverSDKManager.mCollectionManager.ImportGroup(vmModuleSet.ID, 0u, text, strPassword ?? "", nIdAllocateWay);
				}
				mbImportGroupEndFlag = false;
				SyncWaitor.Wait(ref mbImportGroupEndFlag);
				instance.importGroupModuleSet = null;
				if (instance.importedGroupModule != null)
				{
					IMVSGroup iMVSGroup = instance.importedGroupModule as IMVSGroup;
					if (iMVSGroup != null)
					{
						iMVSGroup.Parent = moduleSet;
						IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
						if (unRedoService != null && unRedoService.IsNeedExport())
						{
							object obj2 = new VmModuleDataInfo
							{
								strModuleFullName = iMVSGroup.FullName
							};
							string displayName = AppLocalizationService.GetLang("增加") + AppLocalizationService.GetLang("Lang_Modu") + ":" + iMVSGroup.FullName.Substring(iMVSGroup.FullName.LastIndexOf('.') + 1);
							Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(iMVSGroup.Import_Module, iMVSGroup.Delete_Module, obj2 as VmModuleDataInfo, iMVSGroup.Update_Module), displayName);
						}
						LogHelper.Info("Add module:" + iMVSGroup.Name);
					}
					instance.importedGroupModule = null;
					iMVSGroup.ModuleFilePath = text;
					iMVSGroup.ModuleFilePassword = strPassword;
					return iMVSGroup;
				}
			}
			catch (VmException ex)
			{
				string text5 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text5 = text5 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ImportGroupFail"), text5, MessageIcons.Error);
				LogHelper.Error("Import group error:" + text);
			}
		}
		else
		{
			LogHelper.Error("Import group path is empty.");
		}
		return null;
	}

	/// <summary>
	/// 导入Group时特殊处理
	/// </summary>
	private void ModifyImportGroup(IMVSGroup Group)
	{
		foreach (VmModule module in Group.Modules)
		{
			if (module is IMVSGroup iMVSGroup)
			{
				ModifyImportGroup(iMVSGroup);
			}
			else if (module.IsImportProcess)
			{
				module.ImportProcess();
			}
		}
	}

	/// <summary>
	/// 方案另存为
	/// </summary>
	private static void ExportAs(string path, string password = null, bool bDisplayProgress = true)
	{
		try
		{
			TempVmSolution.Init();
			if (Instance._isSaving)
			{
				return;
			}
			Instance._isSaving = true;
			LogHelper.Debug($"ExportAs_isSaving_{Instance._isSaving}");
			Instance.isDisplayProgress = bDisplayProgress;
			string strPassword = "";
			if (password == null)
			{
				if (Instance.SolutionPassword != null)
				{
					strPassword = Instance.SolutionPassword;
				}
			}
			else
			{
				strPassword = password;
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SyncSaveSolution(path, strPassword, IntPtr.Zero, 0u);
		}
		catch (VmException ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"ExportAs1_isSaving_{Instance._isSaving}");
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			if (bDisplayProgress)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), text, MessageIcons.Error);
			}
			LogHelper.Error("ExportAs error:" + text);
		}
		catch (Exception ex2)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"ExportAs2_isSaving_{Instance._isSaving}");
			if (bDisplayProgress)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), ex2.Message, MessageIcons.Error);
			}
			LogHelper.Error("ExportAs error:" + ex2.Message);
		}
	}

	private void CreatNewProcedure()
	{
		new VmProcedure(this);
	}

	internal override void UpdateContinusRunStatus(bool isRun)
	{
		gloalScriptContinusRunEnable = isRun;
		AllModules.Values.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
		{
			x.UpdateGlobalRunStatus(isRun);
		});
		OnPropertyChanged("IsRunning");
		OnPropertyChanged("ContinuousRunEnable");
		OnPropertyChanged("GloalScriptContinusRunEnable");
	}

	/// <summary>
	/// 加载流程
	/// </summary>
	private VmProcedure ChangToProcess(ImvsSdkDefine.IMVS_PROCESS_INFO data, object calibData = null)
	{
		VmModule vmModule = VmModuleSet.CreatModuleByInfo(data);
		if (calibData != null)
		{
			if (calibData is IParent)
			{
				(calibData as IParent).Parent = vmModule;
			}
			(vmModule as IVmProcedure).NeedGetAllModulesCallBack = true;
			(vmModule as IVmProcedure).CalibrationData = calibData;
		}
		(vmModule as IVmProcedure).IsBootMode = calibData != null;
		Modules.Add(vmModule);
		return vmModule as VmProcedure;
	}

	/// <summary>
	/// 运行前检查
	/// </summary>
	private bool CheckBeforeRun(ref string message)
	{
		IEnumerable<VmProcedure> source = instance.Modules.OfType<VmProcedure>();
		IVmProcedure vmProcedure;
		if ((vmProcedure = source.FirstOrDefault((VmProcedure x) => ((IChildren)x).Children.Count == 0)) != null)
		{
			message = vmProcedure.Name + ":" + AppLocalizationService.GetLang("等待添加组件");
			return false;
		}
		string vmModuleName = "";
		IVmProcedure vmProcedure2;
		if ((vmProcedure2 = source.FirstOrDefault((VmProcedure x) =>
		{
			IVmModule vmModule;
			if ((vmModule = (from p in ((IChildren)x).Children.OfType<IVmModule>()
				where !p.IsForbidden
				select p).FirstOrDefault((IVmModule p) => (!p.IsReady) ?? false)) != null)
			{
				vmModuleName = vmModule.ID + " " + vmModule.Name;
				return true;
			}
			return false;
		})) != null)
		{
			message = vmProcedure2.Name + ":" + vmModuleName + " " + AppLocalizationService.GetLang("Param not Complete");
			return false;
		}
		return true;
	}

	private static string UnRedoMaskMessage()
	{
		return string.IsNullOrEmpty(Ioc.Get<IUnRedoService>()?.GetExportMessage()) ? "流程导出中" : Ioc.Get<IUnRedoService>()?.GetExportMessage();
	}

	/// <summary>
	/// 加载流程(内部使用)
	/// </summary>
	protected override void LoadModules()
	{
		VmModuleCollection<VmModule> vmModuleCollection = new VmModuleCollection<VmModule>();
		try
		{
			LoadProcedures(vmModuleCollection);
			LoadGlobleModules(vmModuleCollection);
		}
		catch
		{
		}
		finally
		{
			Modules = vmModuleCollection;
		}
	}

	/// <summary>
	/// 加载流程
	/// </summary>
	private void LoadProcedures(VmModuleCollection<VmModule> moduleList)
	{
		try
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (!iMVS_PROCESS_INFO_LIST.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nNum; i++)
			{
				ImvsSdkDefine.IMVS_PROCESS_INFO proInfo = valueOrDefault.astProcessInfo[i];
				VmModule vmModule = VmModuleSet.CreatModuleByInfo(proInfo);
				vmModule.PreAddModuleTo(this);
				moduleList.Add(vmModule);
				if (!_updateContinueStatus.TryGetValue(vmModule.ID, out var value))
				{
					continue;
				}
				vmModule.UpdateContinusRunStatus(value);
				lock (waitNotifyLock)
				{
					if (_waitNotifyPages.ContainsKey(vmModule.ID))
					{
						_waitNotifyPages[vmModule.ID] = new WaitNotifyPage
						{
							OperID = 1,
							FunID = vmModule.ID,
							IsRunning = value
						};
					}
					else
					{
						_waitNotifyPages.Add(vmModule.ID, new WaitNotifyPage
						{
							OperID = 1,
							FunID = vmModule.ID,
							IsRunning = value
						});
					}
				}
			}
		}
		catch (VmException ex)
		{
			if (ex.errorCode != -536869120)
			{
				throw ex;
			}
		}
	}

	/// <summary>
	/// 加载全局模块(内部使用)
	/// </summary>
	internal void LoadGlobleModules(VmModuleCollection<VmModule> moduleList, bool coverGlobalmodu = false)
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST? allGlobalModule = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GetAllGlobalModule();
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST? iMVS_MODULE_INFO_LIST = allGlobalModule;
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST valueOrDefault = iMVS_MODULE_INFO_LIST.GetValueOrDefault();
			if (!iMVS_MODULE_INFO_LIST.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO proInfo = valueOrDefault.astModuleInfo[i];
				if (Enumerable.Count(moduleList, (VmModule p) => p.ID == proInfo.nNodeID) > 0)
				{
					if (coverGlobalmodu)
					{
						moduleList.FirstOrDefault((VmModule p) => p.ID == proInfo.nNodeID)?.ReloadModule();
					}
				}
				else
				{
					VmModule vmModule = VmModuleSet.CreatModuleByInfo(proInfo);
					vmModule.PreAddModuleTo(this);
					moduleList.Add(vmModule);
				}
			}
		}
		catch (VmException ex)
		{
			if (ex.errorCode != -536869120)
			{
				throw ex;
			}
		}
	}

	private void DisplayProgress(string message)
	{
		OnSolutionLoadBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = message
		});
	}

	private void CloseProgress()
	{
		EndEventArgs e = new EndEventArgs();
		e.ErrorCode = 0;
		OnSolutionLoadEndCallBack?.Invoke(SolObj, e);
	}

	protected override List<LinkModuleInfo> GetLinkStack(string type, bool isCurrentLevel)
	{
		if (isCurrentLevel)
		{
			return null;
		}
		List<LinkModuleInfo> linkInfos = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST proList = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				int i;
				for (i = 0; i < proList.nNum; i++)
				{
					List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, proList.astProcessInfo[i].nProcID, 1u, isCurrentLevel: false);
					linkStackInner.ForEach((LinkModuleInfo x) =>
					{
						x.RootID = proList.astProcessInfo[i].nProcID;
						linkInfos.Add(x);
					});
				}
			}
		}
		return linkInfos;
	}

	protected override VmModule CreateLinkModuleTrans(LinkModuleInfo moduleInfo, int index)
	{
		VmModuleSet vmModuleSet = Instance.Modules.FirstOrDefault((VmModule x) => x.ID == moduleInfo.RootID) as VmModuleSet;
		if (vmModuleSet == null && VirtualPro.ID == moduleInfo.RootID)
		{
			vmModuleSet = VirtualPro;
			return (vmModuleSet.Modules.FirstOrDefault((VmModule x) => x.ID == moduleInfo.ParentID) is VmModuleSet vmModuleSet2) ? vmModuleSet2.CreateLinkModule(moduleInfo, index) : null;
		}
		return vmModuleSet?.CreateLinkModule(moduleInfo, index);
	}

	/// <summary>
	/// CH: 获取加密狗信息 目前仅用于校验加密狗 | EN: Get information of dongle. Currently only used to check dongle.
	/// </summary>
	public static void GetDongleInfo()
	{
		int num = ServerSDKAPI.IMVS_GetDongleInfo();
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	/// <summary>
	/// CH: 导入方案,功能与Import一致 | EN: Load solution
	/// </summary>
	/// <param name="path">方案路径</param>
	/// <param name="password">方案密码</param>
	/// <param name="isSilentExecute">是否静默执行</param>
	public static void Load(string path, string password = null, bool isSilentExecute = false)
	{
		try
		{
			TempVmSolution.Init();
			CheckSol(path, password);
			Import(path, password);
			if (CVmObjectBase.GetIsSDKMode())
			{
				if (isSilentExecute)
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute(1);
				}
				else
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SetServerReadyEvent();
				}
			}
		}
		catch (Exception ex)
		{
			throw VmExceptionTool.GetVmException(ex);
		}
	}

	/// <summary>
	/// CH: 保存方案 | EN: Save Solution
	/// </summary>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	public new static string Save()
	{
		return instance.BaseSave();
	}

	/// <summary>
	///  CH: 另存方案 | EN: Save as Solution
	/// </summary>
	/// <returns></returns>
	public new static string SaveAs(string path, string passWord = null)
	{
		return instance.BaseSaveAs(path, passWord);
	}

	/// <summary>
	/// CH:异步执行一次 | EN:Async Run once
	/// </summary>
	public override void Run()
	{
		IsGlobalRuning = true;
		LogHelper.Info("全局点击Run设置IsGlobalRuning为true");
		try
		{
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartRunOnce();
		}
		catch (Exception ex)
		{
			IsGlobalRuning = false;
			throw ex;
		}
		IsGlobalRuning = false;
		LogHelper.Info("全局点击Run设置IsGlobalRuning为false");
	}

	/// <summary>
	/// CH:开启全部模块结果回调 | EN: Enable all module result callback
	/// </summary>
	public void EnableModulesCallback()
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_ALL);
	}

	/// <summary>
	/// CH:关闭全部模块结果回调 | EN: Unenbale all module result callback
	/// </summary>
	public void DisableModulesCallback()
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_NONE);
		Instance.AllModules.Values?.ToList().ForEach((VmModule x) =>
		{
			x.isSetCallBack = 0;
		});
	}

	/// <summary>
	///  CH: 加载*.prc文件 | EN:Load *.prc File (内部使用)
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static VmProcedure LoadProcedure(string strPath, string strPassword = null, object calibData = null)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal: true, 0u, calibData);
	}

	IVmProcedure IVmSolution.LoadProcedure(string strPath, string strPassword, object calibData)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal: true, 0u, calibData);
	}

	/// <summary>
	///  CH: 加载*.gro文件(独立Group) | EN:Load *.gro File(Independent Group)
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>  
	public static IMVSGroup LoadIndependentGroup(string strPath, string strPassword = null)
	{
		return internalImportIndependentGroup(strPath, strPassword);
	}

	/// <summary>
	///  CH: 加载*.gro文件 | EN:Load *.gro File
	/// </summary>
	/// <param name="moduleSet">CH: 父模块 | EN:Parent Module</param>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>
	public static IMVSGroup LoadGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false)
	{
		return internalImportGroup(moduleSet, strPath, strPassword, 0u, isFromCopy);
	}

	/// <summary>
	///  CH: 导出*.sol文件 | EN:Save *.sol File
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	public override string ExportFile(string path = null, string passWord = null, bool isExportAs = false, string initDir = null)
	{
		InternalExport(path, passWord, bDisplayProgress: true, isExportAs, initDir);
		return Instance.ModuleFilePath;
	}

	/// <summary>
	/// 获取VM内部异常，用于规范抛出去的异常
	/// </summary>
	/// <returns></returns>
	public static VmException GetVmException(Exception ex)
	{
		VmException result = null;
		while (ex != null)
		{
			if (ex is VmException)
			{
				result = (VmException)ex;
				break;
			}
			ex = ex.InnerException;
		}
		return result;
	}

	/// <summary>
	/// 启动新建方案(内部使用)
	/// </summary>
	public static void StartNewInstance()
	{
		TempVmSolution.Init();
		Instance = new VmSolution();
		ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process"));
	}

	/// <summary>
	/// (内部使用)
	/// </summary>
	public static bool GetSolutionTakeState()
	{
		TempVmSolution.Init();
		ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO iMVS_STATUS_TAKEOVER_INFO = default;
		int nRet = 0;
		iMVS_STATUS_TAKEOVER_INFO = ServerSDKManager.serverSDKManager.mVmInterfaceManager.GetTakeoverStatus(ref nRet, isThrow: false).Value;
		while (true)
		{
			switch (nRet)
			{
			case -536870899:
				break;
			default:
				return false;
			case 0:
				switch (iMVS_STATUS_TAKEOVER_INFO.nTakeoverStatus)
				{
				case 1u:
				{
					ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO iMVS_PLATFORM_DETAILED_INFO = default;
					iMVS_PLATFORM_DETAILED_INFO = ServerSDKManager.serverSDKManager.mVmInterfaceManager.GetPlatformDetailedInfo().Value;
					string solutionPath = Hik.Util.StringUtil.UTF8GetString(iMVS_PLATFORM_DETAILED_INFO.strSolutionPath);
					string solutionPassword = Hik.Util.StringUtil.UTF8GetString(iMVS_PLATFORM_DETAILED_INFO.strPassWord);
					instance.SolutionPath = solutionPath;
					instance.SolutionPassword = solutionPassword;
					OnTakeOverEnd?.Invoke(null, null);
					break;
				}
				}
				isTakeOver = iMVS_STATUS_TAKEOVER_INFO.nTakeoverStatus == 1;
				return isTakeOver;
			}
			iMVS_STATUS_TAKEOVER_INFO = ServerSDKManager.serverSDKManager.mVmInterfaceManager.GetTakeoverStatus(ref nRet, isThrow: false).Value;
			Thread.Sleep(200);
		}
	}

	/// <summary>
	/// 创建空方案(内部使用)
	/// </summary>
	public static void CreatSolInstance()
	{
		try
		{
			TempVmSolution.Init();
			ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
			Instance = new VmSolution();
			ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process"));
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("CreatSolInstance error: " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("CreatSolInstance error: \r\n" + ex2.StackTrace);
		}
	}

	/// <summary>
	/// 创建空方案For独立Group(内部使用)
	/// </summary>
	public static void CreatSolInstanceForIndependentGroup()
	{
		try
		{
			TempVmSolution.Init();
			Instance = new VmSolution();
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// 释放所有资源，仅在退出程序前执行一次，避免在析构函数中调用
	/// </summary>
	public override void Dispose()
	{
		if (CVmObjectBase.GetIsSDKMode())
		{
			LogHelper.Info("DestoryThirdHandle.");
			bool isDisposeEnd = false;
			Task.Run(() =>
			{
				ServerSDKManager.serverSDKManager.mVmInterfaceManager.DestoryThirdHandle();
				isDisposeEnd = true;
			});
			SyncWaitor.Wait(ref isDisposeEnd);
		}
		else
		{
			base.Dispose();
			Dispose(isTakeOver: false);
			IsDispose = true;
			isTakeOver = false;
		}
		customModule = null;
	}

	/// <summary>
	/// Dispose(内部使用)
	/// </summary>
	/// <param name="isTakeOver"></param>
	public void Dispose(bool isTakeOver)
	{
		LogHelper.Info("DestoryHandle.");
		ServerSDKManager.serverSDKManager.mVmInterfaceManager.DestoryHandle(isTakeOver ? 1 : 0);
	}

	/// <summary>
	/// CH:设置默认打开方案 | EN: Set Default Open Solution
	/// <param name="solInfo">CH: 方案信息 | EN:Solution Info</param>
	/// </summary>
	public void SetAutoLoadSolution(ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		solInfo.strPassWord = Hik.Util.StringUtil.UTF8GetFixLenBytes(SolutionPassword, 32);
		solInfo.strSolutionPath = Hik.Util.StringUtil.UTF8GetFixLenBytes(SolutionPath, 780);
		ServerSDKManager.serverSDKManager.mVmInterfaceManager.SetAutoLoadSolution(solInfo);
	}

	/// <summary>
	/// CH:方案是否含有密码 | EN: Soution has password
	/// </summary>
	/// <param name="path">CH:方案路径 | EN:solution path</param>
	/// <returns> 有密码，返回true;无密码,返回false</returns>
	public bool HasPassword(string path)
	{
		try
		{
			uint nHasPwd = 0u;
			uint nValidFormat = 0u;
			ServerSDKManager.serverSDKManager.mSolutionManager.CheckSolution(path, ref nHasPwd, ref nValidFormat);
			if (1 == nHasPwd)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:获取当前方案版本 |EN:Get solution version
	/// </summary>
	/// <returns> 方案版本号</returns>
	public string GetSolutionVersion(string strPath, string strPassWord)
	{
		try
		{
			TempVmSolution.Init();
			string text = ServerSDKManager.serverSDKManager.mSolutionManager.GetSolutionVersion(strPath, strPassWord);
			if ("V4.2.1" == text)
			{
				text = "V4.2.0";
			}
			return text;
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:关闭方案 |EN:Close solution
	/// </summary>
	public void CloseSolution()
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
	}

	/// <summary>
	/// CH:删除流程 |EN:Delete procedure
	/// </summary>
	/// <param name="strProcedureName">CH:流程名 |EN:procedure name</param>
	public void DeleteOneProcedure(string strProcedureName)
	{
		try
		{
			TempVmSolution.Init();
			if (strProcedureName == null || "" == strProcedureName)
			{
				VmException ex = new VmException(-536870911);
				throw ex;
			}
			VmProcedure vmProcedure = (VmProcedure)Instance[strProcedureName];
			if (vmProcedure == null)
			{
				VmException ex2 = new VmException(-536870122);
				throw ex2;
			}
			vmProcedure.Dispose();
		}
		catch (Exception ex3)
		{
			throw GetVmException(ex3);
		}
	}

	/// <summary>
	/// CH:判断方案是否修改|EN:Solution is modify
	/// </summary>
	/// <returns> 方案修改，返回true;方案未修改,返回false</returns>
	public bool IsSolModifyInfo()
	{
		return ServerSDKManager.serverSDKManager.mSolutionManager.IsSolModifyInfo();
	}

	/// <summary>
	/// CH:禁用一个流程 |EN:Disable procedure
	/// </summary>
	/// <param name="strProcessName">CH:流程名称|EN:Procedure name</param>
	public void DisableProcedure(string strProcessName)
	{
		TempVmSolution.Init();
		if (strProcessName == null || "" == strProcessName)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		VmProcedure vmProcedure = (VmProcedure)Instance[strProcessName];
		if (vmProcedure == null)
		{
			VmException ex2 = new VmException(-536870122);
			throw ex2;
		}
		vmProcedure.IsForbidden = true;
	}

	/// <summary>
	/// CH:启用一个流程 |EN:Enable procedure
	/// </summary>
	/// <param name="strProcessName">CH:流程名称|EN:Procedure name</param>
	public void EnableProcedure(string strProcessName)
	{
		try
		{
			TempVmSolution.Init();
			if (strProcessName == null || "" == strProcessName)
			{
				VmException ex = new VmException(-536870911);
				throw ex;
			}
			VmProcedure vmProcedure = (VmProcedure)Instance[strProcessName];
			if (vmProcedure == null)
			{
				VmException ex2 = new VmException(-536870122);
				throw ex2;
			}
			vmProcedure.IsForbidden = false;
		}
		catch (Exception ex3)
		{
			throw GetVmException(ex3);
		}
	}

	/// <summary>
	/// CH:流程是否禁用|EN:Procedure is disabled
	/// </summary>
	/// <param name="strProcessName">流程名称</param>
	/// <returns> 流程禁用，返回true;流程启用,返回false </returns>
	public bool IsProcedureDisable(string strProcessName)
	{
		try
		{
			TempVmSolution.Init();
			if (strProcessName == null || "" == strProcessName)
			{
				VmException ex = new VmException(-536870911);
				throw ex;
			}
			VmProcedure vmProcedure = (VmProcedure)Instance[strProcessName];
			if (vmProcedure == null)
			{
				VmException ex2 = new VmException(-536870122);
				throw ex2;
			}
			return !vmProcedure.IsForbidden;
		}
		catch (Exception ex3)
		{
			throw GetVmException(ex3);
		}
	}

	/// <summary>
	/// CH:获取当前方案中所有流程列表|EN:Get procedure list from solution
	/// </summary>
	/// <returns> 流程列表</returns>
	public ProcessInfoList GetAllProcedureList()
	{
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList().Value;
			ProcessInfoList result = new ProcessInfoList
			{
				nNum = value.nNum,
				astProcessInfo = new ProcessInfo[1000]
			};
			for (int i = 0; i < value.nNum; i++)
			{
				result.astProcessInfo[i].nProcessID = value.astProcessInfo[i].nProcID;
				result.astProcessInfo[i].pProcessName = value.astProcessInfo[i].strProcName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:获取当前方案中所有流程对象|EN:Get procedure objects from solution
	/// </summary>
	/// <returns> 流程对象</returns>
	public void GetAllProcedureObjects(ref List<VmProcedure> procedures)
	{
		if (procedures == null)
		{
			procedures = new List<VmProcedure>();
		}
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList().Value;
			procedures.Clear();
			for (int i = 0; i < value.nNum; i++)
			{
				string sub = Encoding.UTF8.GetString(value.astProcessInfo[i].strProcName).TrimEnd(default(char));
				VmProcedure item = (VmProcedure)this[sub];
				procedures.Add(item);
			}
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// 获取模块全路径信息列表
	/// </summary>
	/// <returns></returns>
	public List<FullMoudleInfo> GetFullModuleList(string ID = null)
	{
		List<FullMoudleInfo> list = new List<FullMoudleInfo>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue && valueOrDefault.nNum != 0)
			{
				if (!string.IsNullOrEmpty(ID))
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO = valueOrDefault.astProcessInfo.FirstOrDefault((ImvsSdkDefine.IMVS_PROCESS_INFO x) => x.nProcID.ToString() == ID);
					GetInnerFullModuleList(list, iMVS_PROCESS_INFO.nProcID, 1u, iMVS_PROCESS_INFO.nProcID, Hik.Util.StringUtil.UTF8GetString(iMVS_PROCESS_INFO.strProcName));
					return list;
				}
				for (int num = 0; num < valueOrDefault.nNum; num++)
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO2 = valueOrDefault.astProcessInfo[num];
					GetInnerFullModuleList(list, iMVS_PROCESS_INFO2.nProcID, 1u, iMVS_PROCESS_INFO2.nProcID, Hik.Util.StringUtil.UTF8GetString(iMVS_PROCESS_INFO2.strProcName));
				}
			}
		}
		return list;
	}

	private void GetInnerFullModuleList(List<FullMoudleInfo> resultMoudleInfo, uint nodeID, uint nObjectType, uint processID, string path = null)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (!firstLayerModuleTree.HasValue || !firstLayerModuleTree.HasValue)
		{
			return;
		}
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
		ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
		if (!iMVS_NODE_TREE_INFO.HasValue)
		{
			return;
		}
		for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = valueOrDefault.astChildNodeInfo[i];
			FullMoudleInfo item = default;
			string text = Hik.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
			item.ID = iMVS_MODULE_INFO.nNodeID;
			item.Name = Hik.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strDisplayName);
			item.ParentID = nodeID;
			item.ProcessID = processID;
			item.FullName = path;
			if (text == "IMVSGroup")
			{
				GetInnerFullModuleList(resultMoudleInfo, item.ID, 20u, processID, path + "." + item.Name);
			}
			resultMoudleInfo.Add(item);
		}
	}

	public ModuleInfoList GetAllModuleList()
	{
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllModuleList().Value;
			ModuleInfoList result = new ModuleInfoList
			{
				nNum = value.nNum,
				astModuleInfo = new ModuInfo[2064]
			};
			for (int i = 0; i < value.nNum; i++)
			{
				result.astModuleInfo[i].nModuleID = value.astModuleInfo[i].nNodeID;
				result.astModuleInfo[i].nProcessID = value.astModuleInfo[i].nProcessID;
				result.astModuleInfo[i].pDisplayName = value.astModuleInfo[i].strDisplayName;
				result.astModuleInfo[i].pModuleName = value.astModuleInfo[i].strModuleName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:设置模块结果缓存配置|EN:Set module result chcahe num
	/// </summary>
	/// <param name="bBufferEnable">CH:缓存使能|EN:Cache enable</param>
	/// <param name="nBufferNum">CH:缓存结果数量|EN:Cache num</param>
	public void SetModuleResultBuffer(bool bBufferEnable, uint nBufferNum)
	{
		try
		{
			TempVmSolution.Init();
			ServerSDKManager.serverSDKManager.mVmInterfaceManager.SetModuleResultBuffer(bBufferEnable, nBufferNum);
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:获取模块结果缓存配置|EN:Get module result chcahe num
	/// </summary>
	/// <param name="bBufferEnable">CH:缓存使能|EN:Cache enable</param>
	/// <param name="nBufferNum">CH:缓存结果数量|EN:Cache num</param>
	public void GetModuleResultBuffer(ref bool bBufferEnable, ref uint nBufferNum)
	{
		try
		{
			TempVmSolution.Init();
			ServerSDKManager.serverSDKManager.mVmInterfaceManager.GetModuleResultBuffer(ref bBufferEnable, ref nBufferNum);
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// CH:设置连续运行时间间隔|EN:Set continue run interval
	/// </summary>
	/// <param name="nMillSecond">CH:时间间隔|EN:Time interval</param>
	public void SetRunInterval(uint nMillSecond)
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetcontinousRunInterval(nMillSecond);
	}

	public uint GetModuleCount()
	{
		uint result = 0u;
		try
		{
			TempVmSolution.Init();
			result = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllModuleList().Value.nNum;
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("GetModuleCount error: " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("GetModuleCount error: " + ex2.Message);
			throw GetVmException(ex2);
		}
		return result;
	}

	/// <summary>
	/// CH:同步执行一次 | EN:Synchronize run once
	/// </summary>
	public void SyncRun()
	{
		IsGlobalRuning = true;
		try
		{
			TempVmSolution.Init();
			mbSolRunFlag = false;
			mnSolRunErrorde = 0;
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartRunOnce();
		}
		catch (Exception ex)
		{
			IsGlobalRuning = false;
			throw GetVmException(ex);
		}
		uint nShieldFlag = 0u;
		ServerSDKManager.serverSDKManager.mProcessManager.GetAllProcedureShieldState(ref nShieldFlag);
		if (1 == nShieldFlag)
		{
			VmException ex2 = new VmException(-536870115);
			throw ex2;
		}
		IsGlobalRuning = false;
		SyncWaitor.Wait(ref mbSolRunFlag);
		if (mnSolRunErrorde != 0)
		{
			throw new VmException(mnSolRunErrorde);
		}
	}

	void IVmSolution.InvokeGlobalCameraModuleAddedOrDeleted(IVmModule module, int type, object arsg)
	{
		ModuInfo cameraInfo = new ModuInfo
		{
			nModuleID = module.ID,
			nProcessID = 0u,
			pDisplayName = Hik.Util.StringUtil.UTF8GetBytesPadZero(module.Name),
			pModuleName = Hik.Util.StringUtil.UTF8GetBytesPadZero(module.ModuleTypeName)
		};
		switch (type)
		{
		case 1:
			OnGlobalCameraModuleAddedEvent?.Invoke(module, cameraInfo);
			break;
		case 2:
			OnGlobalCameraModuleDeletedEvent?.Invoke(module, cameraInfo);
			break;
		case 3:
			OnGlobalCameraModuleRenamedEvent?.Invoke(module, arsg as NameChangedEventArgs);
			break;
		}
	}

	/// <summary>
	/// 导入方案
	/// </summary>
	[Obsolete("CH: 弃用,推荐(Load(string path, string password = null)) | EN: Obsolete,recommend(Load(string path, string password = null))", false)]
	public static void Import(string path, string password)
	{
		TempVmSolution.Init();
		bool isReportSilent = !(Ioc.Get<IUnRedoService>()?.IsInUnRedo() ?? false);
		try
		{
			ServerSDKManager.serverSDKManager.mSolutionManager.SyncLoadSolution(path, password ?? "", isReportSilent);
		}
		catch (VmException ex)
		{
			if (ex.errorCode != 0 && ex.errorCode != -536870093)
			{
				throw ex;
			}
			if (CVmObjectBase.GetIsSDKMode())
			{
				throw ex;
			}
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
	}

	[Obsolete("CH: 弃用,推荐(Load(string path, string password = null))| EN: Obsolete,recommend(Load(string path, string password = null))", false)]
	public static void Import(string path)
	{
		TempVmSolution.Init();
		CheckSol(path, null);
		Import(path, null);
	}

	/// <summary>
	/// 保存方案
	/// </summary>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string password = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public static bool Export(string path = null, string password = null, bool bDisplayProgress = true, bool isExportAs = false, string initDir = null)
	{
		try
		{
			return InternalExport(path, password, bDisplayProgress, isExportAs, initDir);
		}
		catch (VmException ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"Export_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			if (bDisplayProgress)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), text, MessageIcons.Error);
			}
			LogHelper.Error("Export error:" + text);
			return false;
		}
		catch (Exception ex2)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"Export_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			if (bDisplayProgress)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), ex2.Message, MessageIcons.Error);
			}
			LogHelper.Error("Export error:" + ex2.Message);
			return false;
		}
	}

	/// <summary>
	/// 导入流程
	/// </summary>   
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static object ImportProFile(string strPath, string strPassword = null, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal, nIdAllocateWay);
	}

	/// <summary>
	/// CH: 应调用本类ImportProcedure方法 | EN:Should Use ImportProcedure Method Replace in this Class 
	/// </summary>
	/// <param name="strPath"></param>
	/// <param name="isForceIgnoreGlobal">默认忽略全局变量</param>
	/// <param name="nIdAllocateWay"></param>
	/// <param name="isFromCalib">是否来源于copy</param>
	/// <param name="isFromCalibration">是否来源于一键标定</param>
	/// <param name="calibData">一键标定引导数据</param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static object ImportProFile(ref string strPath, string strPassword = null, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u, bool isFromCopy = false, bool isFromCalibration = false, object calibData = null)
	{
		TempVmSolution.Init();
		if (!mbImportProcedureEndFlag)
		{
			return null;
		}
		bool flag = IsIgnoreGlobalModule & isForceIgnoreGlobal;
		bool flag2 = (string.IsNullOrEmpty(strPath) ? true : false);
		bool flag3 = false;
		if (flag2)
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenProcess");
			strPath = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Lang_ProcessFile", "|*." + AppFileExtension.Process, initPath);
			if (File.Exists(strPath))
			{
				ConfigurationHelper.INISetStringValue("OpenProcess", Path.GetDirectoryName(strPath));
			}
		}
		if (strPath != null)
		{
			if (flag2)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ImportProcess") ?? "");
			}
			try
			{
				LogHelper.Info("Import procedure path: " + strPath);
				if (!flag2 & isFromCopy)
				{
					SyncWaitor.Wait(ref mbExportProcedureEndFlag);
				}
				bool flag4 = false;
				if (!string.IsNullOrEmpty(strPath))
				{
					string lang = AppLocalizationService.GetLang("Lang_version");
					string prcVersion = ServerSDKManager.serverSDKManager.mProcessManager.GetPrcVersion(strPath, string.Empty);
					flag3 = true;
					if (string.Compare(prcVersion, "V4.0.0") < 0)
					{
						HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolVersion_OutOfDate") + "\r\n" + AppLocalizationService.GetLang("版本信息") + prcVersion, MessageIcons.Error);
						return null;
					}
					if (string.Compare(prcVersion, lang) < 0)
					{
						if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "CompatibleTool.exe") || !File.Exists(AppDomain.CurrentDomain.BaseDirectory + "CompatibleTool.exe.config"))
						{
							HikMessageBox.Show("CompatibleTool.exe" + AppLocalizationService.GetLang("Lang_FileNotEixt"), MessageIcons.Ok, MessageButtons.NoButton, 3000u);
							return null;
						}
						mbUpgradeProcedureEndFlag = false;
						OnProcedureUpgradeBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
						{
							Param = (AppLocalizationService.GetLang("procedure_upgrade") ?? "")
						});
						string text = Path.GetDirectoryName(strPath) + "\\" + Path.GetFileNameWithoutExtension(strPath) + "_";
						int? num = null;
						string text2;
						do
						{
							text2 = text + lang + ((!num.HasValue) ? "" : $"_{num}") + Path.GetExtension(strPath);
							num = (num ?? 0) + 1;
						}
						while (File.Exists(text2));
						Process[] processesByName = Process.GetProcessesByName("CompatibleTool");
						if (processesByName.Length != 0 && processesByName[0].MainModule.FileName != AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "CompatibleTool.exe")
						{
							processesByName[0].Kill();
						}
						string text3 = text2;
						Process process = new Process();
						process.StartInfo.FileName = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "CompatibleTool.exe";
						process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
						process.StartInfo.Arguments = "VMProcedure;\"" + strPath + "\";;\"" + text2 + "\";" + lang;
						process.StartInfo.UseShellExecute = false;
						process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
						process.StartInfo.CreateNoWindow = true;
						process.StartInfo.RedirectStandardOutput = true;
						process.StartInfo.RedirectStandardError = true;
						process.Start();
						process.WaitForExit();
						string strMsg = process.StandardOutput.ReadToEnd();
						OnProcedureUpgradeEndCallBack?.Invoke(SolObj, null);
						if (!File.Exists(text3))
						{
							flag4 = false;
							HikMessageBox.Show(AppLocalizationService.GetLang("procedure_upgrade_fail") ?? "", strMsg, MessageIcons.Error);
							return null;
						}
						strPath = text3;
						flag4 = true;
					}
				}
				ServerSDKManager.serverSDKManager.mCollectionManager.ImportProcess(strPath, "", isFromCopy ? 2u : (flag ? 1u : 0u), nIdAllocateWay);
				mbImportProcedureEndFlag = false;
				if (calibData != null)
				{
					instance.importCalibData = calibData;
				}
				SyncWaitor.Wait(ref mbImportProcedureEndFlag);
				if (flag4)
				{
					HikMessageBox.Show(AppLocalizationService.GetLang("procedure_upgraded") + "\r\n" + Path.GetFileName(strPath), MessageIcons.Ok);
				}
				if (instance.importedProcedure != null)
				{
					VmProcedure vmProcedure = instance.importedProcedure;
					if (vmProcedure != null)
					{
						if (!isFromCalibration)
						{
							IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
							if (unRedoService != null && unRedoService.IsNeedExport())
							{
								try
								{
									string displayName = AppLocalizationService.GetLang("增加") + ":" + vmProcedure.FullName;
									Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Import_Process, Delete_Process, new UnRedo_ProcessData
									{
										Path = null,
										FullName = vmProcedure.FullName,
										Point = null,
										Calib = null
									}), displayName);
									Ioc.Get<IUnRedoService>()?.ModifyDisplayInfo(strPath);
								}
								finally
								{
									Ioc.Get<IUnRedoService>()?.GetExportMessage("");
								}
							}
						}
						LogHelper.Info("Add module:" + vmProcedure.Name);
					}
					instance.importedProcedure = null;
					vmProcedure.ModuleFilePath = strPath;
					vmProcedure.ModuleFilePassword = strPassword;
					return vmProcedure;
				}
			}
			catch (VmException ex)
			{
				string text4 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text4 = text4 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				if (flag2 || ex.errorCode == -536869094 || ex.errorCode == -536870396 || !flag3)
				{
					HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ImportProcessFail"), text4, MessageIcons.Error);
				}
				LogHelper.Error("Import procedure error:" + strPath);
			}
			catch (Exception ex2)
			{
				LogHelper.Error("Import procedure error:" + ex2.Message + "\r\n" + ex2.StackTrace);
				return null;
			}
		}
		else
		{
			LogHelper.Error("Import procedure path is empty.");
			Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
		}
		return null;
	}

	/// <summary>
	/// Group导入
	/// </summary>
	/// <param name="moduleSet"></param>
	/// <param name="strPath"></param>
	/// <param name="strPassword"></param>
	/// <param name="nIdAllocateWay"></param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(LoadGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false)) | EN: Obsolete,recommend(ImportGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false))", false)]
	public static IVMGroup ImportFile(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, uint nIdAllocateWay = 0u)
	{
		return internalImportGroup(moduleSet, strPath, strPassword, nIdAllocateWay);
	}

	/// <summary>
	/// 停止上报所有模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(DisableModulesCallback()) | EN: Obsolete,recommend(DisableModulesCallback())", false)]
	public void StopReportModuleResults()
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetNoneReportModuleResult();
	}

	/// <summary>
	/// 上报所有模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(EnableModulesCallback()) | EN: Obsolete,recommend(EnableModulesCallback())", false)]
	public void ReportAllModuleResults()
	{
		TempVmSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetAllReportModuleResult();
	}

	/// <summary>
	/// 上报指定模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(XXmodule.EnableResultCallback()) | EN: Obsolete,recommend(XXmodule.EnableResultCallback())", false)]
	public void ReportModuleResults(List<uint> moduleIds)
	{
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST reportModuleResult = new ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST
			{
				nNum = moduleIds.Count,
				anReportModuIds = new uint[2064]
			};
			for (int i = 0; i < moduleIds.Count; i++)
			{
				reportModuleResult.anReportModuIds[i] = moduleIds[i];
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult(reportModuleResult);
		}
		catch (Exception ex)
		{
			throw GetVmException(ex);
		}
	}

	/// <summary>
	/// 创建流程（内部使用）
	/// </summary>
	[Obsolete("CH: 弃用 | EN: Obsolet", false)]
	public VmProcedure CreateProcedure(ImvsSdkDefine.IMVS_PROCESS_INFO info, object calibData = null)
	{
		if (Enumerable.Count(Instance.Modules, (VmModule p) => p.ID == info.nProcID) == 0)
		{
			Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
			VmProcedure result = ChangToProcess(info, calibData);
			Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
			return result;
		}
		return null;
	}

	/// <summary>
	/// 获取VM内部异常，用于规范抛出去的异常
	/// </summary>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(GetVmException(Exception ex)) | EN: Obsolete,recommend(GetVmException(Exception ex))", false)]
	public static VmException GetVmException1(Exception ex)
	{
		VmException result = null;
		while (ex != null)
		{
			if (ex is VmException)
			{
				result = (VmException)ex;
				break;
			}
			ex = ex.InnerException;
		}
		return result;
	}

	/// <summary>
	/// 载入独立Group
	/// </summary>
	/// <param name="strPath"></param>
	/// <param name="strPassword"></param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(LoadIndependentGroup(string strPath, string strPassword = null)) | EN: Obsolete,recommend(LoadIndependentGroup(string strPath, string strPassword = null))", false)]
	public static IMVSGroup ImportIndependentGroup(string strPath, string strPassword = null)
	{
		return internalImportIndependentGroup(strPath, strPassword);
	}

	/// <summary>
	/// 静默执行，在OnExecuteAfterLoad中需要调用，否则出错
	/// </summary>
	public void SilentExecute(int bIfAllModu = 0)
	{
		LogHelper.Info("sileentExecute ------begin");
		OnExecuteAfterLoadStart?.Invoke(instance, null);
		LogHelper.Info("OnExecuteAfterLoadStart ------end");
		IsOnExecuteAfterLoad = true;
		try
		{
			LogHelper.Info("ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute ------beigin");
			ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute(bIfAllModu);
			LogHelper.Info("ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute ------end");
		}
		catch (VmException vmException)
		{
			LogHelper.Error("(VmSolution.SilentExecute)");
			ShowMessage.ShowVmExceptionMessage(vmException, 3000u);
		}
		catch (Exception ex)
		{
			LogHelper.Error("(VmSolution.SilentExecute)" + ex.Message);
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		IsOnExecuteAfterLoad = false;
		LogHelper.Info("OnExecuteAfterLoadFinally ------beigin");
		OnExecuteAfterLoadFinally?.Invoke(instance, null);
		LogHelper.Info("OnExecuteAfterLoadFinally ------end");
	}

	internal static void MSolutionManager_OnExecuteAfterLoad(ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO stExecuteState)
	{
		OnExecuteAfterLoad?.Invoke(null, new ObjectEventArgs
		{
			Param = (stExecuteState.nStatus == 0)
		});
	}

	internal static void MSolutionManager_OnDongleCallBack(ImvsSdkDefine.IMVS_DONGLE_INFO moduleInfo)
	{
		OnDongleEvent?.Invoke(moduleInfo);
		CameraNum = moduleInfo.nCameraNum;
		RemainTime = moduleInfo.nRemainTime;
		switch (moduleInfo.nDongleStatus)
		{
		case 0:
		{
			DogState = DogStateEnum.NORMAL;
			string text = Hik.Util.StringUtil.UTF8GetString(moduleInfo.strDongleType);
			UIVersionControlManagerCS.DongleSeriesEnum nDongleSeries = (UIVersionControlManagerCS.DongleSeriesEnum)moduleInfo.nDongleSeries;
			StrDogState = text + "(" + nDongleSeries.ToString() + ")";
			StrDongleSerialNo = Hik.Util.StringUtil.UTF8GetString(moduleInfo.strDongleSerialNo) ?? "";
			SoftLanguage = moduleInfo.nSoftLanguage;
			break;
		}
		case -536869120:
		case -536869116:
		case -536869115:
		case -536869114:
		case -536869093:
			DogState = DogStateEnum.UNDETECTED;
			break;
		case -536869119:
		case -536869118:
		case -536869117:
		case -536869113:
			DogState = DogStateEnum.OVERDUE;
			break;
		}
	}

	internal static void MSolutionManager_OnProxyCrashNotice(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo)
	{
		LogHelper.Error("底层代理崩溃回调通知");
		if (proxyCrashInfo.nHasSolStatu == 0)
		{
			instance.GloalScriptContinusRunEnable = false;
			instance.Modules.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
			{
				x.UpdateContinusRunStatus(isRun: false);
			});
			instance.AllModules.Clear();
		}
		OnProxyCrashNoticeCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = proxyCrashInfo.nHasSolStatu
		});
		OnProxyCrashEvent?.Invoke(proxyCrashInfo);
	}

	internal static void MSolutionManager_OnServerStatusCallBack(ImvsSdkDefine.IMVS_SERVER_INFO serverInfo)
	{
		OnServerStatusCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = serverInfo.nServerStatus
		});
		OnServerStatusEvent?.Invoke(serverInfo);
	}

	internal static void MSolutionManager_OnResourceUsagePushCallBack(ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO resourceInfo)
	{
		MemeryUsed = resourceInfo.nMemUsage;
		CPUUsed = resourceInfo.nCPUUsage;
		NetUsed = resourceInfo.nNetWorkUsage;
	}

	/// <summary>
	///             保存方案开始
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveBeginCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO solutionSaveBeginInfo)
	{
		if (Instance.isDisplayProgress)
		{
			OnSolutionSaveBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = "方案保存中"
			});
		}
	}

	/// <summary>
	/// 保存方案结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveEndCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO solutionSaveEndInfo)
	{
		if (Instance.isDisplayProgress)
		{
			EndEventArgs e = new EndEventArgs();
			e.ClientType = solutionSaveEndInfo.nClientType;
			e.ErrorCode = (int)solutionSaveEndInfo.nStatus;
			if (solutionSaveEndInfo.nStatus != 0)
			{
				e.BoxTitle = AppLocalizationService.GetLang("Lang_SolSaveFail");
			}
			OnSolutionSaveEndCallBack?.Invoke(SolObj, e);
		}
		Instance._isSaving = false;
		LogHelper.Debug($"MSolutionManager_OnSolutionSaveEndCallBack_{Instance._isSaving}");
	}

	/// <summary>
	/// 保存方案进度
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveProgressCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO solutionSaveProcessInfo)
	{
		if (Instance.isDisplayProgress)
		{
			OnSolutionSaveProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = solutionSaveProcessInfo.nProcess
			});
		}
	}

	/// <summary>
	/// 加载方案进度
	/// </summary>
	internal static void MSolutionManager_OnSolutionLoadProgressCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO solutionLoadProcessInfo)
	{
		OnSolutionLoadProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = solutionLoadProcessInfo.nProcess
		});
		OnSolutionLoadProgressEvent?.Invoke(solutionLoadProcessInfo);
	}

	/// <summary>
	/// 方案加载开始
	/// </summary>
	internal static void MSolutionManager_OnSolutionLoadBeginCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO solutionLoadBeginInfo)
	{
		isLoading = true;
		OnSolutionLoadBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "方案加载中"
		});
		OnSolutionLoadBeginEvent?.Invoke(solutionLoadBeginInfo);
	}

	/// <summary>
	/// 方案加载结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionLoadEndCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO solutionLoadEndInfo)
	{
		isLoading = false;
		_failReflashFlag = true;
		EndEventArgs e = new EndEventArgs();
		e.ClientType = solutionLoadEndInfo.nClientType;
		e.ErrorCode = (int)solutionLoadEndInfo.nStatus;
		if (e.ErrorCode != -536870093)
		{
			_failReflashFlag = false;
		}
		try
		{
			if (e.ErrorCode == 0 || e.ErrorCode == -536870093)
			{
				string strPassword = "";
				Instance.SolutionPath = ServerSDKManager.serverSDKManager.mSolutionManager.GetSolutionPath(out strPassword);
				Instance.SolutionPassword = strPassword;
			}
			else
			{
				Instance.SolutionPath = null;
				Instance.SolutionPassword = null;
			}
		}
		catch (VmException)
		{
			instance.SolutionPath = Hik.Util.StringUtil.UTF8GetString(solutionLoadEndInfo.strSolPath);
		}
		if (solutionLoadEndInfo.nStatus != 0 && !_failReflashFlag)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_SolLoadErr");
			Instance = new VmSolution();
		}
		try
		{
			if (!CVmObjectBase.GetIsSDKMode())
			{
				((IVmSolution)instance).ResetAllModulesCallBackStatus();
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is VmException ex3)
			{
				LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex3.errorCode) + "Error Code = " + ex3.errorCode);
			}
		}
		LogHelper.Info("加载方案后失败状态 ------begin");
		if (_failReflashFlag)
		{
			ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
			{
				anModuleId = new uint[2064],
				nReserved = new uint[4]
			};
			int num = 0;
			foreach (VmModule value2 in Instance.AllModules.Values)
			{
				stModuleId.anModuleId[num++] = value2.ID;
			}
			stModuleId.nNum = num;
			if (num > 0)
			{
				lock (_failFlagObject)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiObjectLoadState(stModuleId).Value;
					for (int i = 0; i < value.nNum; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo = value.astModuState[i];
						VmModule vmModule = Instance.AllModules.Values.FirstOrDefault((VmModule p) => p.ID == stateInfo.nModuleId);
						if (vmModule != null)
						{
							switch (stateInfo.nEnable)
							{
							case 1u:
								vmModule.isLoadFailed = false;
								vmModule.OnPropertyChanged("IsLoadFailed");
								break;
							case 0u:
								vmModule.isLoadFailed = true;
								vmModule.OnPropertyChanged("IsLoadFailed");
								break;
							case 2u:
								vmModule.isLoadFailed = null;
								vmModule.OnPropertyChanged("IsLoadFailed");
								break;
							}
							vmModule.initLoadState = true;
						}
					}
				}
			}
		}
		LogHelper.Info("加载方案后失败状态 ------end");
		OnSolutionLoadEndCallBack?.Invoke(SolObj, e);
		OnSolutionLoadEndEvent?.Invoke(solutionLoadEndInfo);
	}

	/// <summary>
	/// 方案加载警告信息
	/// </summary>
	internal static void MSolutionManager_OnModelLoadWarn(ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST moduleInfoList)
	{
		if (moduleInfoList.nModuleNum != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < moduleInfoList.nModuleNum; i++)
			{
				ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO iMVS_LOAD_MODULE_ERROR_INFO = moduleInfoList.astLoadModuErrInfo[i];
				stringBuilder.Append(iMVS_LOAD_MODULE_ERROR_INFO.nModuleID).Append(" ").Append(Hik.Util.StringUtil.UTF8GetString(iMVS_LOAD_MODULE_ERROR_INFO.strModuleName))
					.Append(" ")
					.Append(AppLocalizationService.GetLang("errInfo:"))
					.Append(ErrorCodeInfo.GetErrorInfo(iMVS_LOAD_MODULE_ERROR_INFO.nErrorCode))
					.Append("\r\n");
			}
			OnModelLoadWarn?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = stringBuilder.ToString()
			});
		}
		OnModelLoadWarnEvent?.Invoke(moduleInfoList);
	}

	/// <summary>
	/// 加载方案通知界面获取
	/// </summary>
	internal static void MSolutionManager_OnUIGlobalProcessObjectIDCallBack(ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO uiGlobalProcessObjectInfo)
	{
		LogHelper.Info("通知获取界面数据回调开始");
		_updateContinueStatus = new ConcurrentDictionary<uint, bool>();
		LogHelper.Info("开始获取界面数据");
		Instance = new VmSolution();
		LogHelper.Info("结束获取界面数据");
		LogHelper.Info("通知获取界面数据回调结束");
	}

	/// <summary>
	/// 全局脚本回调
	/// </summary>
	internal static void MSolutionManager_OnGlobalScriptRecvDataCallBack(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO globalScrptReportInfo)
	{
		object obj = UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(globalScrptReportInfo.pData);
		if (obj == null)
		{
			return;
		}
		if (obj is string text && text.Contains("execute error"))
		{
			if (mbSolRunFlag)
			{
				return;
			}
			string[] array = text.Split(':');
			if (array.Length > 1)
			{
				uint result = 0u;
				if (uint.TryParse(array[1], out result))
				{
					mnSolRunErrorde = (int)result;
				}
				else
				{
					int.TryParse(array[1], out mnSolRunErrorde);
				}
			}
			mbSolRunFlag = true;
		}
		else
		{
			OnGlobalScriptReportCallBack?.Invoke(null, new ObjectEventArgs
			{
				Param = obj
			});
		}
	}

	/// <summary>
	/// 全局/局部变量上报事件
	/// </summary>
	internal static void MSolutionManager_OnVarValueChangeCallBack(ImvsSdkDefine.IMVS_VAR_REPORT_VALUE_INFO varChangeInfo)
	{
		if (!instance.AllModules.TryGetValue(varChangeInfo.nModuleID, out var value) || varChangeInfo.pData == IntPtr.Zero)
		{
			return;
		}
		try
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX resultInfo = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX)Marshal.PtrToStructure(varChangeInfo.pData, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(resultInfo);
			Dictionary<int, VmIO> dictionary = value.Outputs.leafIOs;
			Dictionary<int, VmIO> dictionary2 = value.Outputs.leafIOsWithoutTimeStamp;
			List<VmIO> list = new List<VmIO>();
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				int hashCode = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName.GetHashCode();
				if (!dictionary2.ContainsKey(hashCode))
				{
					continue;
				}
				VmIO vmIO = dictionary2[hashCode];
				vmIO._value = null;
				vmIO._valueList.Clear();
				vmIO.isNull = true;
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum > 0)
				{
					try
					{
						vmIO.SetValueFromServer(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i]);
					}
					catch (Exception ex)
					{
						LogHelper.Error("SetValueFromServer exception:" + ex.ToString());
					}
				}
				while (vmIO.CombinRoot != null)
				{
					vmIO = vmIO.CombinRoot;
				}
				if (!list.Contains(vmIO))
				{
					list.Add(vmIO);
				}
			}
			(value as IVarModule).VarValueReport(list);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("OnVarValueChangeCallBack is error:" + ex2.ToString());
		}
	}

	/// <summary>
	/// 上报事件
	/// </summary>
	internal static void MSolutionManager_OnReportDataToVM(ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO algResultInfou)
	{
		OnReportModuleData?.Invoke(null, new ObjectEventArgs
		{
			Param = algResultInfou
		});
	}

	/// <summary>
	/// 关闭方案
	/// </summary>
	internal static void MSolutionManager_OnCloseSolutionCallBack(ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO closeSolInfo)
	{
		if (closeSolInfo.nClientType != 0)
		{
			Instance = new VmSolution();
		}
	}

	/// <summary>
	/// 流程解注册
	/// </summary>
	internal static void MSolutionManager_OnProcedureUnRegister(ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO procUnregisterInfo)
	{
		if (procUnregisterInfo.nClientType != 0)
		{
			OnProcedureUnRegister?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = procUnregisterInfo.nProcessID
			});
		}
		OnProcedureUnRegisterEvent?.Invoke(procUnregisterInfo);
	}

	/// <summary>
	/// 数据队列上报
	/// </summary>
	internal static void MSolutionManager_DataQueueReportData(ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO dataqueueInfo)
	{
	}

	/// <summary>
	/// 通信数据接收
	/// </summary>
	internal static void MSolutionManager_OnCommuRecvData(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportData)
	{
		OnCommunicationRecvCallBackEvent?.Invoke(reportData);
	}

	/// <summary>
	/// 通信设备状态
	/// </summary>
	internal static void MSolutionManager_OnCommuStatus(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportData)
	{
		OnCommunicationStatusCallBackEvent?.Invoke(reportData);
		instance.OnCommunicationStatusCallBackEventF?.Invoke(instance, new ObjectEventArgs
		{
			Param = reportData
		});
	}

	/// <summary>
	/// 相机取图结束信息
	/// </summary>
	internal static void MSolutionManager_OnCameraCollect(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectInfo)
	{
		OnCameraCollectCallBackEvent?.Invoke(cameraCollectInfo);
	}

	/// <summary>
	/// 相机取图开始信息
	/// </summary>
	internal static void MSolutionManager_OnCameraCollectStart(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectStartInfo)
	{
		OnCameraCollectStartCallBackEvent?.Invoke(cameraCollectStartInfo);
	}

	/// <summary>
	/// 相机连接状态
	/// </summary>
	internal static void MSolutionManager_OnCameraConnectStatus(ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO cameraConnectStatusInfo)
	{
		OnCameraConnectStatusCallBackEvent?.Invoke(cameraConnectStatusInfo);
		instance.OnCameraConnectStatusCallBackEventF?.Invoke(instance, new ObjectEventArgs
		{
			Param = cameraConnectStatusInfo
		});
	}

	/// <summary>
	/// 通信连接状态
	/// </summary>
	internal static void MSolutionManager_OnCommuConnect(ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO connectCollectInfo)
	{
		OnCommuConnectCallBackEvent?.Invoke(connectCollectInfo);
	}

	/// <summary>
	/// 接管方案时，运行状态回调
	/// </summary>
	internal static void MProcessManager_OnProcessExecuteStatusCallBack(ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST statusInfo)
	{
		uint statusNum = statusInfo.nNum;
		if (statusNum < 1)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				bool flag = false;
				if (statusInfo.stProcExecuteInfo[statusNum - 1].nProcessID == 10999)
				{
					statusNum--;
					while (statusNum != instance.AllModules.Values.OfType<VmProcedure>().Count() && !instance.IsDispose)
					{
						Thread.Sleep(1);
					}
					if (statusInfo.stProcExecuteInfo[statusNum].nProcRunStatus == 1)
					{
						flag = true;
						instance.UpdateContinusRunStatus(isRun: true);
					}
				}
				else
				{
					while (statusNum != instance.AllModules.Values.OfType<VmProcedure>().Count() && !instance.IsDispose)
					{
						Thread.Sleep(1);
					}
				}
				for (int i = 0; i < statusNum; i++)
				{
					if (statusInfo.stProcExecuteInfo[i].nProcRunStatus == 1 && !flag && instance.AllModules.ContainsKey(statusInfo.stProcExecuteInfo[i].nProcessID))
					{
						(instance.AllModules[statusInfo.stProcExecuteInfo[i].nProcessID] as VmProcedure)?.UpdateContinusRunStatus(isRun: true);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Error("OnProcessExecuteStatusCallBack异常信息：" + ex.Message);
				LogHelper.Error("OnProcessExecuteStatusCallBack堆栈信息：" + ex.StackTrace);
			}
		});
	}

	/// <summary>
	/// 流程停止回调
	/// </summary>
	internal static void MProcessManager_OnModuleStopRunProcessStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO statusInfo)
	{
		OnProcessStatusStopEvent?.Invoke(statusInfo);
		_updateContinueStatus.AddOrUpdate(statusInfo.nProcessID, addValue: false, (uint oldKey, bool oldValue) => false);
		try
		{
			if (instance.dictProcessIDStopStatus.ContainsKey(statusInfo.nProcessID))
			{
				instance.dictProcessIDStopStatus[statusInfo.nProcessID] = statusInfo.nStopAction;
			}
			if ((statusInfo.nStopAction == 2 || statusInfo.nStopAction == 3 || statusInfo.nStopAction == 1) && instance.AllModules.ContainsKey(statusInfo.nProcessID))
			{
				(instance.AllModules[statusInfo.nProcessID] as VmProcedure)?.UpdateContinusRunStatus(isRun: false);
				lock (waitNotifyLock)
				{
					if (_waitNotifyPages.ContainsKey(statusInfo.nProcessID))
					{
						LogHelper.Info($"入队MProcessManager_OnModuleStopRunProcessStatusCallBack流程停止回调流程ID为{statusInfo.nProcessID}空闲状态为0");
						_waitNotifyPages[statusInfo.nProcessID] = new WaitNotifyPage
						{
							OperID = 1,
							FunID = statusInfo.nProcessID,
							IsRunning = false
						};
					}
					else
					{
						LogHelper.Info($"入队MProcessManager_OnModuleStopRunProcessStatusCallBack流程停止回调流程ID为{statusInfo.nProcessID}空闲状态为0");
						_waitNotifyPages.Add(statusInfo.nProcessID, new WaitNotifyPage
						{
							OperID = 1,
							FunID = statusInfo.nProcessID,
							IsRunning = false
						});
					}
				}
			}
			if (instance.dictProcessIDStopStatus.Count > 0 && instance.dictProcessIDStopStatus.FirstOrDefault((KeyValuePair<uint, uint> x) => x.Value == 0 || x.Value == 1).Key == 0)
			{
				instance.GloalScriptContinusRunEnable = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnModuleStopRunProcessStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 单个流程连续运行开始回调
	/// </summary>
	internal static void MProcessManager_OnProcessStartContinuousStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO statusInfo)
	{
		try
		{
			OnProcessStatusStartEvent?.Invoke(statusInfo);
			_updateContinueStatus.AddOrUpdate(statusInfo.nProcessID, addValue: true, (uint oldKey, bool oldValue) => true);
			if (!instance.AllModules.TryGetValue(statusInfo.nProcessID, out var value))
			{
				return;
			}
			LogHelper.Info($"连续执行开始回调MProcessManager_OnProcessStartContinuousStatusCallBack，给对应流程{statusInfo.nProcessID}的执行状态设置为true");
			(value as VmProcedure)?.UpdateContinusRunStatus(isRun: true);
			lock (waitNotifyLock)
			{
				if (_waitNotifyPages.ContainsKey(value.ID))
				{
					LogHelper.Info($"入队连续执行开始回调{value.ID}isRuning为true");
					_waitNotifyPages[value.ID] = new WaitNotifyPage
					{
						OperID = 1,
						FunID = value.ID,
						IsRunning = true
					};
				}
				else
				{
					LogHelper.Info($"入队连续执行开始回调{value.ID}isRuning为true");
					_waitNotifyPages.Add(value.ID, new WaitNotifyPage
					{
						OperID = 1,
						FunID = value.ID,
						IsRunning = true
					});
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnProcessStartContinuousStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 所有流程连续运行回调 调用所有流程连续运行会进入该回调
	/// </summary>
	internal static void MSolutionManager_OnModuleContinousRunStatusCallBack(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO statusInfo)
	{
		try
		{
			if (!Instance.GloalScriptContinusRunEnable)
			{
				Instance.AllModules.Values.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
				{
					if (!x.IsForbidden)
					{
						x.UpdateContinusRunStatus(isRun: true);
						lock (waitNotifyLock)
						{
							if (_waitNotifyPages.ContainsKey(x.ID))
							{
								_waitNotifyPages[x.ID] = new WaitNotifyPage
								{
									OperID = 1,
									FunID = x.ID,
									IsRunning = true
								};
							}
							else
							{
								_waitNotifyPages.Add(x.ID, new WaitNotifyPage
								{
									OperID = 1,
									FunID = x.ID,
									IsRunning = true
								});
							}
						}
					}
				});
				return;
			}
			Instance.AllModules.Values.OfType<VmProcedure>().ToList().ForEach((VmProcedure x) =>
			{
				if (!x.IsForbidden)
				{
					lock (waitNotifyLock)
					{
						if (_waitNotifyPages.ContainsKey(x.ID))
						{
							_waitNotifyPages[x.ID] = new WaitNotifyPage
							{
								OperID = 0,
								FunID = x.ID,
								IsRunning = true
							};
						}
						else
						{
							_waitNotifyPages.Add(x.ID, new WaitNotifyPage
							{
								OperID = 0,
								FunID = x.ID,
								IsRunning = true
							});
						}
					}
				}
			});
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnModuleContinousRunStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 模块状态 OK或者NG
	/// </summary>
	internal static void MModuleManager_OnReportModuleStatusCallBack(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		lock (refreshParamthread)
		{
			VmModule value = null;
			instance.AllModules.TryGetValue(reportModuleStatusInfo.nProcID, out value);
			if (value == null && reportModuleStatusInfo.nProcID == VirtualPro.ID)
			{
				value = VirtualPro;
			}
			if (value == null)
			{
				return;
			}
			(value as VmProcedure).forReceiveStore = reportModuleStatusInfo;
			if (reportModuleStatusInfo.nNum > 0 && reportModuleStatusInfo.pstModuleStatuInfo[0].bIsSelfRun == 1)
			{
				(value as VmProcedure).forReceiveStore = reportModuleStatusInfo;
				if (reportModuleStatusInfo.nNum > 0 && reportModuleStatusInfo.pstModuleStatuInfo[0].bIsSelfRun == 1)
				{
					(value as VmProcedure).AddSelfExcuteReceiveData(reportModuleStatusInfo.pstModuleStatuInfo.Where((ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO p) => p.bIsSelfRun == 1).ToList());
				}
				(value as VmProcedure).dataNumForSelfStore = true;
			}
			(value as VmProcedure).dataNumForReceiveStore = true;
			dataNumForReceiveStore = true;
		}
	}

	/// <summary>
	/// 流程工作状态空闲忙碌回调
	/// </summary>
	internal static void MProcessManager_OnWorkStatusCallBack(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
	{
		try
		{
			OnWorkStatusEvent?.Invoke(workStatusInfo);
			if (instance.AllModules.Values.OfType<VmProcedure>().Count() <= 0)
			{
				return;
			}
			instance.OnContinuousRunStatusCallBack?.Invoke((ContinuousRunStatus)workStatusInfo.nWorkStatus, workStatusInfo.nProcessID);
			if (!instance.AllModules.ContainsKey(workStatusInfo.nProcessID))
			{
				return;
			}
			VmModule proc = instance.AllModules[workStatusInfo.nProcessID];
			if (proc == null)
			{
				return;
			}
			if (workStatusInfo.nExecuteCount != 0)
			{
				if (workStatusInfo.nWorkStatus == 0)
				{
					proc.ExecuteCount = workStatusInfo.nExecuteCount;
					(proc as VmProcedure).ProcessTime = workStatusInfo.fProcessTime;
					lock (currentObj)
					{
						if (!_waitDoneProcedureCache.ContainsKey(workStatusInfo.nProcessID))
						{
							_waitDoneProcedureCache.Add(workStatusInfo.nProcessID, 0);
						}
					}
					(proc as VmProcedure).canModuleSelfExecute = true;
					List<VmModule> list = instance.AllModules.Values?.Where((VmModule p) => p.Parent == proc)?.ToList();
					if (list != null)
					{
						foreach (VmModule item in list)
						{
							if (item is IMVSGroup { ReportResultEnable: false } iMVSGroup)
							{
								iMVSGroup.RaiseGroupSubModuleValueChanged();
							}
						}
					}
					(proc as VmProcedure)?.InvokeOnWorkEndStatusCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
				}
				else
				{
					if (isClearLastExecuteResult && workStatusInfo.nExecuteCount > 1)
					{
						List<VmModule> list2 = instance.AllModules.Values?.Where((VmModule p) => p.Root == proc)?.ToList();
						if (list2 != null)
						{
							foreach (VmModule item2 in list2)
							{
								List<VmIO> list3 = item2.Outputs.leafIOsWithoutTimeStamp.Values.ToList();
								foreach (VmIO item3 in list3)
								{
									item3.SetNoneValueWithoutRaiseEvent();
								}
								item2.IsEmpty = true;
							}
						}
					}
					(proc as VmProcedure)?.InvokeOnWorkBeginStatusCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
				}
				Tuple<VmModule, ValueEventArgs> data = new Tuple<VmModule, ValueEventArgs>(proc, new ValueEventArgs
				{
					Value = workStatusInfo,
					ExecuteCount = workStatusInfo.nExecuteCount
				});
				instance.EnqueueForCallBack(data);
			}
			proc.OnModuleResultCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
			LogHelper.Info($"---MProcessManager_OnWorkStatusCallBack回调入队前判断---流程ID为{workStatusInfo.nProcessID}空闲状态为{workStatusInfo.nWorkStatus}");
			if (proc.ContinuousRunEnable || Instance.ContinuousRunEnable)
			{
				return;
			}
			lock (waitNotifyLock)
			{
				if (_waitNotifyPages.ContainsKey(workStatusInfo.nProcessID))
				{
					int operID = ((_waitNotifyPages[workStatusInfo.nProcessID].OperID != 0) ? 2 : 0);
					_waitNotifyPages[workStatusInfo.nProcessID] = new WaitNotifyPage
					{
						OperID = operID,
						FunID = workStatusInfo.nProcessID,
						IsRunning = (workStatusInfo.nWorkStatus == 1)
					};
				}
				else
				{
					_waitNotifyPages.Add(workStatusInfo.nProcessID, new WaitNotifyPage
					{
						OperID = 0,
						FunID = workStatusInfo.nProcessID,
						IsRunning = (workStatusInfo.nWorkStatus == 1)
					});
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("ErrorOnWorkStatusCallBack" + ex.Message + ex.StackTrace);
		}
	}

	/// <summary>
	/// 方案执行结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionRunEndCallBack()
	{
		mbSolRunFlag = true;
	}

	/// <summary>
	/// 设置流程回调延时
	/// </summary>
	public static void SetProcedureDelayTime(uint millseconds)
	{
		ServerSDKManager.serverSDKManager.mSolutionManager.SetExecuteDelayTime(millseconds);
	}

	internal static void MModuleManager_OnModuleResultCallBack(ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result, bool isCallBack)
	{
		try
		{
			if (!instance.AllModules.TryGetValue(result.nModuleID, out var value))
			{
				return;
			}
			if (isCallBack && value is IMVSGroup module && result.pInfo.Any((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "StartIndex"))
			{
				int num = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "StartIndex").pIntValue[0];
				int num2 = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "EndIndex").pIntValue[0];
				int num3 = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "LoopIndex").pIntValue[0];
				uint nStatus = result.nStatus;
				int num4 = num3 - num + 1;
				if (num4 > 0)
				{
					bool value2 = num3 + 1 == num2 || nStatus == 5 || nStatus == 2;
					SetValue(module, ref result, value2);
					return;
				}
			}
			SetValue(value, ref result, null, isCallBack);
		}
		catch (Exception ex)
		{
			LogHelper.Error("异常信息：" + ex.Message);
			LogHelper.Error("堆栈信息：" + ex.StackTrace);
		}
	}

	/// <summary>
	/// 模块结果回调
	/// </summary>
	internal static void MModuleManager_OnModuleResultCallBack(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result)
	{
		OnModuleResultCallbackEvent?.Invoke(result);
		MModuleManager_OnModuleResultCallBack(ref result, isCallBack: true);
		FunctionCameraManager.Execute("GetFrameMeanCount");
	}

	/// <summary>
	/// 设置模块结果回调的值到VMIO
	/// </summary>
	/// <param name="module">回调模块</param>
	/// <param name="result">回调结果结构体</param>
	/// <param name="isLoopEnd">是否循环结束，null-非循环结果，true-循环结束，false-循环未结束</param>
	/// <param name="isCallBack">是否回调结果</param>
	private static void SetValue(VmModule module, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result, bool? isLoopEnd = null, bool isCallBack = true)
	{
		bool flag = module is IVmModuleSet;
		module.InitCurrentIO();
		Dictionary<int, VmIO> dictionary = (flag ? module.leafIOs : module.Outputs.leafIOs);
		Dictionary<int, VmIO> dictionary2 = (flag ? module.leafIOsWithoutTimeStamp : module.Outputs.leafIOsWithoutTimeStamp);
		bool flag2 = false;
		bool flag3 = false;
		if (result.pInfo.Any((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "ModuInLoop"))
		{
			int num = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "ModuInLoop").pIntValue[0];
			flag2 = num == 1 || num == 2;
			flag3 = num == 2;
		}
		if (isLoopEnd.HasValue)
		{
			flag2 = true;
		}
		bool flag4 = result.bIsSelfExecute == 1;
		if (((module.ExecuteCount != result.nExecuteCount || (flag4 && !flag2)) | flag3) || !module.NeedMergeValueInLoop || module is VmProcedure)
		{
			foreach (VmIO value in dictionary2.Values)
			{
				value._ExecuteCount = result.nExecuteCount;
				value._value = null;
				value._valueList.Clear();
				value.isNull = true;
				value.RaiseValueChanged = !flag2 | flag4;
			}
		}
		module.executeCount = result.nExecuteCount;
		List<int> list = new List<int>();
		for (int num2 = 0; num2 < result.nResultNum; num2++)
		{
			int hashCode = result.pInfo[num2].strParamName.GetHashCode();
			if (dictionary2.ContainsKey(hashCode))
			{
				VmIO.SetValueFromServer(dictionary2[hashCode], ref result.pInfo[num2], isCallBack);
				dictionary2[hashCode].isNull = false;
			}
			list.Add(hashCode);
		}
		foreach (int key in dictionary2.Keys)
		{
			if (dictionary2[key] != null && dictionary2[key].TypeName != null)
			{
				if (isLoopEnd == false)
				{
					dictionary2[key].RaiseValueChanged = false;
				}
				else if (!list.Contains(key))
				{
					dictionary2[key].SetValueFromDefault();
				}
			}
		}
		if (isLoopEnd == true)
		{
			if (!(module.Parent is IMVSGroup))
			{
				if (module.ReportResultEnable)
				{
					foreach (VmIO value2 in dictionary.Values)
					{
						if (!value2.RaiseValueChanged)
						{
							value2.RaiseValueChanged = true;
							if (value2.GetCurValueCount() > 0)
							{
								value2.InvokeValueChangedEvent();
							}
						}
					}
				}
				IMVSGroup iMVSGroup = module as IMVSGroup;
				iMVSGroup.RaiseGroupSubModuleValueChanged();
			}
			module.IsEmpty = false;
			if (isCallBack)
			{
				module.OnModuleResultCallBack(result, result.nExecuteCount);
				Tuple<VmModule, ValueEventArgs> data = new Tuple<VmModule, ValueEventArgs>(module, new ValueEventArgs
				{
					Value = result,
					ExecuteCount = result.nExecuteCount
				});
				instance.EnqueueForCallBack(data);
			}
		}
		else if (!isLoopEnd.HasValue)
		{
			module.Inputs.SetExecuteCount(result.nExecuteCount);
			module.Outputs.SetExecuteCount(result.nExecuteCount);
			module.IsEmpty = false;
			if (isCallBack)
			{
				module.OnModuleResultCallBack(result, result.nExecuteCount);
				Tuple<VmModule, ValueEventArgs> data2 = new Tuple<VmModule, ValueEventArgs>(module, new ValueEventArgs
				{
					Value = result,
					ExecuteCount = result.nExecuteCount
				});
				instance.EnqueueForCallBack(data2);
			}
			if (result.bIsSelfExecute == 1 && !((IVmSolution)Instance).IsContinuousSelfExecute)
			{
				((IVmProcedure)module.Root)?.SetInnerModuleIsSelfRuning(false);
				module.IsRunning = false;
			}
		}
	}

	private static void CreateCallBackQueue()
	{
		callbackthread = new Thread(() =>
		{
			while (isCallBackThreadAlive)
			{
				if (callbackNumForReceiveStore > 0)
				{
					object[] array = callbackSendStore;
					lock (threadLock)
					{
						callbackSendStore = callbackReceiveStore;
						callbackNumForSendStore = callbackNumForReceiveStore;
						callbackNumForReceiveStore = 0;
						callbackReceiveStore = array;
					}
					for (int i = 0; i < callbackNumForSendStore; i++)
					{
						DequeueForCallBack(callbackSendStore[i]);
						callbackSendStore[i] = null;
					}
					callbackNumForSendStore = 0;
				}
				SpinWait.SpinUntil(() => false, 1);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		callbackthread.Start();
	}

	private static void DequeueForCallBack(object data)
	{
		if (data is Tuple<VmIO, ValueEventArgs> tuple)
		{
			tuple.Item1.OnValueChanged(tuple.Item2);
		}
		else if (data is Tuple<VmModule, ValueEventArgs> tuple2)
		{
			if (tuple2.Item2.Value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS)
			{
				(tuple2.Item1 as VmProcedure)?.OnAsyncWorkStatusCallBack(tuple2.Item2);
			}
			else
			{
				tuple2.Item1.OnAsyncModuleResultCallBackArrived(tuple2.Item2);
			}
		}
	}

	internal void EnqueueForCallBack(object data)
	{
		if (IsCallBackCacheEnable)
		{
			lock (threadLock)
			{
				if (callbackNumForReceiveStore < maxCallBackStoreLen)
				{
					callbackReceiveStore[callbackNumForReceiveStore] = data;
					callbackNumForReceiveStore++;
				}
				else
				{
					LogHelper.Error("CallBackStore overflow!!!");
				}
				return;
			}
		}
		DequeueForCallBack(data);
	}

	/// <summary>
	/// 扩大回调缓存队列长度（必须在程序未加载任何方案时调用）
	/// </summary>
	/// <param name="newLength"></param>
	public static void ExpandCallBackQueueLength(int newLength)
	{
		lock (threadLock)
		{
			if (newLength > maxCallBackStoreLen)
			{
				maxCallBackStoreLen = newLength;
				callbackNumForReceiveStore = 0;
				callbackNumForSendStore = 0;
				callbackReceiveStore = new object[maxCallBackStoreLen];
				callbackSendStore = new object[maxCallBackStoreLen];
			}
		}
	}

	/// <summary>
	/// 关闭回调缓存队列（必须在程序未加载任何方案时调用）
	/// </summary>
	public static void ShutDownCallBackQueue()
	{
		if (callbackthread != null)
		{
			isCallBackThreadAlive = false;
			callbackthread = null;
		}
	}

	/// <summary>
	/// 流程导入开始
	/// </summary>
	internal static void MProcessManager_OnProcessImportBeginCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO processImportBeginInfo)
	{
		OnProcessImportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "Lang_ProcessImporting"
		});
	}

	/// <summary>
	/// 流程导入进度
	/// </summary>
	internal static void MProcessManager_OnProcessImportProgressCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO processImportProgressInfo)
	{
		OnProcessImportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = processImportProgressInfo.nProgress
		});
	}

	/// <summary>
	/// 流程导入UI数据
	/// </summary>
	internal static void MProcessManager_OnProcessImportUiDataCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO processImportUiDataInfo)
	{
		nProcessId = processImportUiDataInfo.nProcessId;
		strProcessName = Hik.Util.StringUtil.UTF8GetString(processImportUiDataInfo.strProcessName);
	}

	/// <summary>
	/// 流程导入结束
	/// </summary>
	internal static void MProcessManager_OnProcessImportEndCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO processImportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = processImportEndInfo.nClientType;
		e.ErrorCode = processImportEndInfo.nErrorCode;
		if (processImportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_LoopAddErr");
		}
		OnProcessImportEndCallBack?.Invoke(SolObj, e);
		if (processImportEndInfo.nErrorCode == 0)
		{
			Instance.LoadGlobleModules(Instance.Modules);
			ImvsSdkDefine.IMVS_PROCESS_INFO proInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = processImportEndInfo.nProcessId,
				strProcName = processImportEndInfo.strProcessName,
				nModuleType = 1u
			};
			Instance.importedProcedure = instance.AddModuleByInfo(proInfo, Instance.importCalibData);
			if (Instance.importCalibData != null)
			{
				Instance.importCalibData = null;
			}
		}
		mbImportProcedureEndFlag = true;
	}

	/// <summary>
	/// 流程导出开始
	/// </summary>
	internal static void MProcessManager_OnProcessExportBeginCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO processExportBeginInfo)
	{
		OnProcessExportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = UnRedoMaskMessage()
		});
	}

	/// <summary>
	/// 流程导出进度
	/// </summary>
	internal static void MProcessManager_OnProcessExportProgressCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO processExportProgressInfo)
	{
		OnProcessExportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = processExportProgressInfo.nProgress
		});
	}

	/// <summary>
	/// 流程导出结束
	/// </summary>
	internal static void MProcessManager_OnProcessExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = processExportEndInfo.nClientType;
		e.ErrorCode = processExportEndInfo.nErrorCode;
		if (processExportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_ProcessExportFail");
		}
		OnProcessExportEndCallBack?.Invoke(SolObj, e);
		mbExportProcedureEndFlag = true;
	}

	/// <summary>
	/// Group导入开始
	/// </summary>
	internal static void MModuleManager_OnImportGroupBeginCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO groupImportBeginInfo)
	{
		OnGroupImportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = AppLocalizationService.GetLang("Lang_GroupImporting")
		});
	}

	/// <summary>
	/// Group导入进度
	/// </summary>
	internal static void MModuleManager_OnImportGroupProcessCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO groupImportProcessInfo)
	{
		OnGroupImportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = groupImportProcessInfo.nProgress
		});
	}

	/// <summary>
	/// Group导入UI数据
	/// </summary>
	internal static void MModuleManager_OnImportGroupUiDataCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO groupImportUiDataInfo)
	{
		nGroupId = groupImportUiDataInfo.nGroupId;
		strGroupName = Hik.Util.StringUtil.UTF8GetString(groupImportUiDataInfo.strGroupName);
	}

	/// <summary>
	/// Group导入结束
	/// </summary>
	internal static void MModuleManager_OnImportGroupEndCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO groupImportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = groupImportEndInfo.nClientType;
		e.ErrorCode = groupImportEndInfo.nErrorCode;
		if (groupImportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_GroupImportError");
		}
		OnGroupImportEndCallBack?.Invoke(SolObj, e);
		if (groupImportEndInfo.nErrorCode == 0)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO proInfo = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = groupImportEndInfo.nGroupNewId,
				nProcessID = groupImportEndInfo.nProcessId,
				strDisplayName = groupImportEndInfo.strGroupNewName,
				strModuleName = Hik.Util.StringUtil.UTF8GetBytesPadZero("IMVSGroup")
			};
			if (Instance != null && Instance.importGroupModuleSet != null)
			{
				Instance.importedGroupModule = (Instance.importGroupModuleSet as VmModuleSet).AddModuleByInfo(proInfo);
				if (Instance.importedGroupModule != null)
				{
					Instance.importedGroupModule.Parent = Instance.importGroupModuleSet as VmModuleSet;
					Instance.importedGroupModule.NotifyReadyStateToParent();
				}
			}
		}
		mbImportGroupEndFlag = true;
	}

	/// <summary>
	/// Gorup导出开始
	/// </summary>
	internal static void MModuleManager_OnExportGroupBeginCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO groupExportBeginInfo)
	{
		OnGroupExportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "Group导出中"
		});
	}

	/// <summary>
	/// Group导出进度
	/// </summary>
	internal static void MModuleManager_OnExportGroupProcessCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO groupExportProcessInfo)
	{
		OnGroupExportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = groupExportProcessInfo.nProgress
		});
	}

	/// <summary>
	/// Group导出进度
	/// </summary>
	internal static void MModuleManager_OnExportGroupEndCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO groupExportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = groupExportEndInfo.nClientType;
		e.ErrorCode = groupExportEndInfo.nErrorCode;
		if (groupExportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_GroupExportFail");
		}
		OnGroupExportEndCallBack?.Invoke(SolObj, e);
	}

	void IVmSolution.InvokeModuleAddedEvent(IVmModule module)
	{
		OnModuleAddedEvent?.Invoke(module, null);
	}

	void IVmSolution.OnModuleActionChanged(string actionName, string moduleName, string newModuleName)
	{
		ModuleActionEvnetChangedCallBack?.Invoke(this, new ModuleActionEventArgs
		{
			ActionName = actionName,
			ModuleName = moduleName,
			NewModuleName = newModuleName
		});
	}
}
/// <summary>
/// 3D图像源模块数据类型
/// </summary>
public enum ImageSource3DModuleType
{
	/// <summary>
	/// 轮廓仪深度图
	/// </summary>
	ProfileRangeImageData,
	/// <summary>
	/// RGBD深度图
	/// </summary>
	RGBDRangeImageData,
	/// <summary>
	/// 通用
	/// </summary>
	StereoImageData,
	/// <summary>
	/// 轮廓仪亮度图
	/// </summary>
	ProfileIntensityImageData,
	/// <summary>
	/// RGBDrgb图
	/// </summary>
	RGBDRgbImageData,
	/// <summary>
	/// 深度图属性
	/// </summary>
	RangeAttribute,
	/// <summary>
	/// RGBD属性
	/// </summary>
	RGBDInnerParam
}
/// <summary>
/// 深度图像接口
/// </summary>
public interface IVmRangeImageData
{
	/// <summary>
	/// 深度图像数据
	/// </summary>
	IntPtr RangeData { get; }

	/// <summary>
	/// 深度图像数据长度
	/// </summary>
	int RangeDataLenth { get; }

	/// <summary>
	/// 亮度图像数据
	/// </summary>
	IVmImageData IntensityImageData { get; }

	/// <summary>
	/// 深度图像宽度
	/// </summary>
	int RangeWidth { get; }

	/// <summary>
	/// 深度图像高度
	/// </summary>
	int RangeHeight { get; }

	/// <summary>
	/// 深度图像像素格式
	/// </summary>
	int RangeImageFormat { get; }

	/// <summary>
	/// X偏移量
	/// </summary>
	int Xoffset { get; }

	/// <summary>
	/// Y偏移量
	/// </summary>
	int Yoffset { get; }

	/// <summary>
	/// Z偏移量
	/// </summary>
	int Zoffset { get; }

	/// <summary>
	/// X比例
	/// </summary>
	float Xscale { get; }

	/// <summary>
	/// Y比例
	/// </summary>
	float Yscale { get; }

	/// <summary>
	/// Z比例
	/// </summary>
	float Zscale { get; }
}
/// <summary>
/// 3D图像接口
/// </summary>
public interface IVm3DImageData
{
	/// <summary>
	/// 图像类型
	/// </summary>
	int ImageMode { get; }

	/// <summary>
	/// 深度图数据
	/// </summary>
	IVmRangeImageData RangeImageData { get; }
}
/// <summary>
/// Vm数据类型集合
/// </summary>
public static class VmDataType
{
	/// <summary>
	/// 深度图像
	/// </summary>
	public class VmRangeImageData : IVmRangeImageData
	{
		/// <summary>
		/// 深度图像数据
		/// </summary>
		public IntPtr rangeData;

		/// <summary>
		/// 深度图像数据长度
		/// </summary>
		public int rangeDataLenth;

		/// <summary>
		/// 亮度图像数据
		/// </summary>
		public VmImageData intensityImageData;

		/// <summary>
		/// 深度图像宽度
		/// </summary>
		public int rangeWidth;

		/// <summary>
		/// 深度图像高度
		/// </summary>
		public int rangeHeight;

		/// <summary>
		/// 深度图像像素格式
		/// </summary>
		public int rangeImageFormat;

		/// <summary>
		/// X偏移量
		/// </summary>
		public int xoffset;

		/// <summary>
		/// Y偏移量
		/// </summary>
		public int yoffset;

		/// <summary>
		/// Z偏移量
		/// </summary>
		public int zoffset;

		/// <summary>
		/// X比例
		/// </summary>
		public float xscale;

		/// <summary>
		/// Y比例
		/// </summary>
		public float yscale;

		/// <summary>
		/// Z比例
		/// </summary>
		public float zscale;

		IntPtr IVmRangeImageData.RangeData => rangeData;

		int IVmRangeImageData.RangeDataLenth => rangeDataLenth;

		IVmImageData IVmRangeImageData.IntensityImageData => intensityImageData;

		int IVmRangeImageData.RangeWidth => rangeWidth;

		int IVmRangeImageData.RangeHeight => rangeHeight;

		int IVmRangeImageData.RangeImageFormat => rangeImageFormat;

		int IVmRangeImageData.Xoffset => xoffset;

		int IVmRangeImageData.Yoffset => yoffset;

		int IVmRangeImageData.Zoffset => zoffset;

		float IVmRangeImageData.Xscale => xscale;

		float IVmRangeImageData.Yscale => yscale;

		float IVmRangeImageData.Zscale => zscale;
	}

	/// <summary>
	/// 3D图像
	/// </summary>
	public class Vm3DImageData : IVm3DImageData
	{
		/// <summary>
		/// 图像类型（1:原始图 4:轮廓图 7:深度图）
		/// </summary>
		public int imageMode;

		/// <summary>
		/// 深度图数据
		/// </summary>
		public VmRangeImageData rangeImageData;

		int IVm3DImageData.ImageMode => imageMode;

		IVmRangeImageData IVm3DImageData.RangeImageData => rangeImageData;
	}

	public class RgbdImageData : IVmRangeImageData
	{
		/// <summary>
		/// 深度图像数据
		/// </summary>
		public IntPtr RangeData { get; set; }

		/// <summary>
		/// 深度图像数据长度
		/// </summary>
		public int RangeDataLenth { get; set; }

		/// <summary>
		/// Rgb图像数据
		/// </summary>
		public IVmImageData RgbImageData { get; set; }

		/// <summary>
		/// 深度图像宽度
		/// </summary>
		public int RangeWidth { get; set; }

		/// <summary>
		/// 深度图像高度
		/// </summary>
		public int RangeHeight { get; set; }

		/// <summary>
		/// 深度图像像素格式
		/// </summary>
		public int RangeImageFormat { get; set; }

		/// <summary>
		/// X偏移量
		/// </summary>
		public int Xoffset { get; set; }

		/// <summary>
		/// Y偏移量
		/// </summary>
		public int Yoffset { get; set; }

		/// <summary>
		/// Z偏移量
		/// </summary>
		public int Zoffset { get; set; }

		/// <summary>
		/// X比例
		/// </summary>
		public float Xscale { get; set; }

		/// <summary>
		/// Y比例
		/// </summary>
		public float Yscale { get; set; }

		/// <summary>
		/// Z比例
		/// </summary>
		public float Zscale { get; set; }

		/// <summary>
		/// RGBD图像属性
		/// </summary>
		public CameraIntrinsicParam CameraIntrinsicParam { get; set; }

		public IVmImageData IntensityImageData => null;
	}

	/// <summary>
	/// RGBD图像属性
	/// </summary>
	public class CameraIntrinsicParam
	{
		/// <summary>
		/// 深度图像到rgb的外参4*4
		/// </summary>
		public double[] Depth2rgbMatrix { get; set; }

		/// <summary>
		/// rbgd相机内参矩阵3*3
		/// </summary>
		public double[] RgbCamMatrix { get; set; }

		/// <summary>
		/// rbgd相机畸变系数
		/// </summary>
		public double[] RgbDisCoeffs { get; set; }

		/// <summary>
		/// depth相机畸变系数
		/// </summary>
		public double[] DepthDisCoeffs { get; set; }

		public byte[] ToRangeIntrinsicByte()
		{
			RangeIntrinsic rangeIntrinsic = new RangeIntrinsic
			{
				Depth2rgbMatrix = Depth2rgbMatrix,
				RgbCamMatrix = RgbCamMatrix,
				RgbDisCoeffs = RgbDisCoeffs,
				DepthDisCoeffs = DepthDisCoeffs
			};
			return DataTransf.Structure2Bytes(rangeIntrinsic);
		}
	}

	public struct RangeIntrinsic
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public double[] Depth2rgbMatrix;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
		public double[] RgbCamMatrix;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public double[] RgbDisCoeffs;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public double[] DepthDisCoeffs;
	}

	/// <summary>
	/// 图像数据
	/// </summary>
	public class VmImageData : IVmImageData
	{
		/// <summary>
		/// 图像宽度
		/// </summary>
		public int width;

		/// <summary>
		/// 图像高度
		/// </summary>
		public int height;

		/// <summary>
		/// 图像数据
		/// </summary>
		public IntPtr data;

		/// <summary>
		/// 图像数据长度
		/// </summary>
		public int dataLenth;

		/// <summary>
		/// 图像像素格式
		/// </summary>
		public int imageFormat;

		int IVmImageData.Width => width;

		int IVmImageData.Height => height;

		IntPtr IVmImageData.Data => data;

		int IVmImageData.DataLenth => dataLenth;

		int IVmImageData.ImageFormat => imageFormat;
	}

	/// <summary>
	/// 类别信息
	/// </summary>
	public class VmClassInfo : IVmClassInfo
	{
		/// <summary>
		/// 分类名称
		/// </summary>
		public string className;

		/// <summary>
		/// 灰度值
		/// </summary>
		public int grayValue;

		string IVmClassInfo.ClassName => className;

		int IVmClassInfo.GrayValue => grayValue;
	}

	/// <summary>
	/// 像素分类信息
	/// </summary>
	public class VmPixelImageData : IVmPixelImageData
	{
		/// <summary>
		/// 像素图数据
		/// </summary>
		public VmImageData imageData;

		/// <summary>
		/// 分类数据
		/// </summary>
		public VmClassInfo[] classInfo;

		IVmImageData IVmPixelImageData.ImageData => imageData;

		IVmClassInfo[] IVmPixelImageData.ClassInfo => classInfo;
	}

	/// <summary>
	/// 点信息
	/// </summary>
	public class VmPoint : IVmPoint
	{
		/// <summary>
		/// 点x值
		/// </summary>
		public float x;

		/// <summary>
		/// 点y值
		/// </summary>
		public float y;

		float IVmPoint.X => x;

		float IVmPoint.Y => y;
	}

	/// <summary>
	/// 线信息
	/// </summary>
	public class VmLine : IVmLine
	{
		/// <summary>
		/// 起点
		/// </summary>
		public IVmPoint startPoint;

		/// <summary>
		/// 终点
		/// </summary>
		public IVmPoint endPoint;

		IVmPoint IVmLine.StartPoint => startPoint;

		IVmPoint IVmLine.EndPoint => endPoint;
	}

	/// <summary>
	/// ROI信息
	/// </summary>
	public class VmROIBox : IVmROIBox
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// ROI宽度
		/// </summary>
		public float width;

		/// <summary>
		/// ROI高度
		/// </summary>
		public float height;

		/// <summary>
		/// ROI角度
		/// </summary>
		public float angle;

		IVmPoint IVmROIBox.CenterPoint => centerPoint;

		float IVmROIBox.Width => width;

		float IVmROIBox.Height => height;

		float IVmROIBox.Angle => angle;
	}

	/// <summary>
	/// 圆信息
	/// </summary>
	public class VmCircle : IVmCircle
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 半径
		/// </summary>
		public float radius;

		IVmPoint IVmCircle.CenterPoint => centerPoint;

		float IVmCircle.Radius => radius;
	}

	/// <summary>
	/// 椭圆信息
	/// </summary>
	public class VmEllipse : IVmEllipse
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 长半轴
		/// </summary>
		public float majorradius;

		/// <summary>
		/// 短半轴
		/// </summary>
		public float minorradius;

		/// <summary>
		/// 角度
		/// </summary>
		public float angle;

		IVmPoint IVmEllipse.CenterPoint => centerPoint;

		float IVmEllipse.MajorRadius => majorradius;

		float IVmEllipse.MinorRadius => minorradius;

		float IVmEllipse.Angle => angle;
	}

	/// <summary>
	/// 基准点信息
	/// </summary>
	public class VmFixturePointInfo : IVmFixturePointInfo
	{
		/// <summary>
		/// 点
		/// </summary>
		public IVmPoint point;

		/// <summary>
		/// 角度
		/// </summary>
		public float angle;

		/// <summary>
		/// 尺度X
		/// </summary>
		public float scaleX;

		/// <summary>
		/// 尺度Y
		/// </summary>
		public float scaleY;

		IVmPoint IVmFixturePointInfo.Point => point;

		float IVmFixturePointInfo.Angle => angle;

		float IVmFixturePointInfo.ScaleX => scaleX;

		float IVmFixturePointInfo.ScaleY => scaleY;
	}

	/// <summary>
	/// 位置修正信息
	/// </summary>
	public class VmFixture : IVmFixture
	{
		/// <summary>
		/// 基准点信息
		/// </summary>
		public IVmFixturePointInfo fixtureInfo;

		/// <summary>
		/// 运行点信息
		/// </summary>
		public IVmFixturePointInfo unFixtureInfo;

		IVmFixturePointInfo IVmFixture.FixtureInfo => fixtureInfo;

		IVmFixturePointInfo IVmFixture.UnFixtureInfo => unFixtureInfo;
	}

	/// <summary>
	/// 圆环信息
	/// </summary>
	public class VmROIAnnulus : IVmROIAnnulus
	{
		/// <summary>
		/// 中心坐标
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 内圆半径
		/// </summary>
		public float innerRadius;

		/// <summary>
		/// 外圆半径
		/// </summary>
		public float outerRadius;

		/// <summary>
		/// 起始角度
		/// </summary>
		public float startAngle;

		/// <summary>
		/// 角度范围
		/// </summary>
		public float angleExtend;

		IVmPoint IVmROIAnnulus.CenterPoint => centerPoint;

		float IVmROIAnnulus.InnerRadius => innerRadius;

		float IVmROIAnnulus.OuterRadius => outerRadius;

		float IVmROIAnnulus.StartAngle => startAngle;

		float IVmROIAnnulus.AngleExtend => angleExtend;
	}

	/// <summary>
	/// 矩形数据
	/// </summary>
	public class VmRect : IVmRect
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 宽度
		/// </summary>
		public float width;

		/// <summary>
		/// 高度
		/// </summary>
		public float height;

		IVmPoint IVmRect.CenterPoint => centerPoint;

		float IVmRect.Width => width;

		float IVmRect.Height => height;
	}

	/// <summary>
	/// 多边形ROI信息
	/// </summary>
	public class VmROIPolygon : IVmROIPolygon
	{
		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		/// <summary>
		/// 点集
		/// </summary>
		public IVmPoint[] points;

		int IVmROIPolygon.Num => num;

		IVmPoint[] IVmROIPolygon.Points => points;
	}

	/// <summary>
	/// 姿态位置信息
	/// </summary>
	public class VmPosture : IVmPosture
	{
		/// <summary>
		/// 平面坐标
		/// </summary>
		public IVmPoint point;

		/// <summary>
		/// R坐标
		/// </summary>
		public float r;

		IVmPoint IVmPosture.Point => point;

		float IVmPosture.R => r;
	}

	/// <summary>
	/// 等级点
	/// </summary>
	public class VmLevelPoint : IVmLevelPoint
	{
		/// <summary>
		/// 位置
		/// </summary>
		public IVmPoint point;

		/// <summary>
		/// 等级
		/// </summary>
		public VmLevelEnum vmLevelEnum;

		IVmPoint IVmLevelPoint.Point => point;

		VmLevelEnum IVmLevelPoint.VmLevelEnum => vmLevelEnum;
	}

	/// <summary>
	/// 轮廓点集接口
	/// </summary>
	public class VmContourPoints : IVmContourPoints
	{
		/// <summary>
		/// 等级点集
		/// </summary>
		public IVmLevelPoint[] levelPoint;

		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		IVmLevelPoint[] IVmContourPoints.LevelPoint => levelPoint;

		int IVmContourPoints.Num => num;
	}
}
/// <summary>
/// 3D点云拓展信息
/// </summary>
public class PcdExtinfoF32
{
	/// <summary>
	/// 坐标系类型(MVB3D_PCD_COOR_TYPE)
	/// </summary>
	public int CoorType { get; set; }

	/// <summary>
	/// 尺寸标记
	/// </summary>
	public int flag_size { get; set; }

	/// <summary>
	/// 长度
	/// </summary>
	public float length { get; set; }

	/// <summary>
	/// 宽度
	/// </summary>
	public float width { get; set; }

	/// <summary>
	/// 高度标记
	/// </summary>
	public int flag_height { get; set; }

	/// <summary>
	/// 高度
	/// </summary>
	public float height { get; set; }

	/// <summary>
	/// 面积标记
	/// </summary>
	public int flag_area { get; set; }

	/// <summary>
	/// 点云面积
	/// </summary>
	public float area { get; set; }

	/// <summary>
	/// 密度标记
	/// </summary>
	public int flag_density { get; set; }

	/// <summary>
	/// 点云密度
	/// </summary>
	public float density { get; set; }

	/// <summary>
	/// 体积标记
	/// </summary>
	public int flag_volume { get; set; }

	/// <summary>
	/// 体积
	/// </summary>
	public float volume { get; set; }

	/// <summary>
	/// 中心点标记
	/// </summary>
	public int flag_center { get; set; }

	/// <summary>
	/// 中心点
	/// </summary>
	public PointF32 center { get; set; }

	/// <summary>
	/// 凸包标记
	/// </summary>
	public int flag_cvx { get; set; }

	/// <summary>
	/// 凸包点
	/// </summary>
	public PointF32[] cvx_hull { get; set; }

	/// <summary>
	/// 凸包点数
	/// </summary>
	public int cvx_pnt_num { get; set; }

	/// <summary>
	/// 外接矩标记
	/// </summary>
	public int flag_rect { get; set; }

	/// <summary>
	/// 外接矩角点
	/// </summary>
	public PointF32[] rect_pt { get; set; }

	/// <summary>
	/// 矩形度标记
	/// </summary>
	public int flag_rect_rat { get; set; }

	/// <summary>
	/// 矩形度
	/// </summary>
	public float rect_rat { get; set; }

	/// <summary>
	/// 平面标记
	/// </summary>
	public int flag_plane { get; set; }

	/// <summary>
	/// 平面方程
	/// </summary>
	public PlaneCoeF32 plane_coe { get; set; }

	/// <summary>
	/// 法向量标记
	/// </summary>
	public int flag_normal { get; set; }

	/// <summary>
	/// 法向量
	/// </summary>
	public VEC3F32 pcd_normal { get; set; }

	/// <summary>
	/// 坐标范围标记
	/// </summary>
	public int flag_range { get; set; }

	/// <summary>
	/// 坐标范围
	/// </summary>
	public AxisBox3DF32 range { get; set; }

	/// <summary>
	/// 包围盒标记
	/// </summary>
	public int flag_bbox { get; set; }

	/// <summary>
	/// 包围盒角点
	/// </summary>
	public PointF32[] bbox { get; set; }

	/// <summary>
	/// 内切圆标记
	/// </summary>
	public int flag_incircle { get; set; }

	/// <summary>
	/// 内切圆心
	/// </summary>
	public PointF32 incircle_center { get; set; }

	/// <summary>
	/// 内切圆长轴
	/// </summary>
	public float long_axis { get; set; }

	/// <summary>
	/// 内切圆短轴
	/// </summary>
	public float short_axis { get; set; }

	/// <summary>
	/// 外接圆标记
	/// </summary>
	public int flag_outcircle { get; set; }

	/// <summary>
	/// 外接圆心
	/// </summary>
	public PointF32 outcircle_center { get; set; }

	/// <summary>
	/// 外接圆半径
	/// </summary>
	public float outcircle_radius { get; set; }

	/// <summary>
	/// 位姿标记
	/// </summary>
	public int flag_pose { get; set; }

	/// <summary>
	/// 位姿
	/// </summary>
	/// MVB3D_RTMAT_F32
	public RtmatF32[] pose { get; set; }

	/// <summary>类别标记
	///
	/// </summary>
	public int flag_class { get; set; }

	/// <summary>
	/// 类别
	/// </summary>
	public int class_type { get; set; }

	/// <summary>
	/// 量纲标记
	/// </summary>
	public int flag_dimension { get; set; }

	/// <summary>
	/// 缩放系数（输出结果除以该系数后可还原回原结果）
	/// </summary>
	public float dimension_scale { get; set; }

	/// <summary>
	/// 保留字节
	/// </summary>
	public int[] nReserved { get; set; }

	/// <summary>
	/// PcdExtinfoF32 构造函数
	/// </summary>
	public PcdExtinfoF32()
	{
		CoorType = 1;
		center = new PointF32();
		cvx_hull = new PointF32[16]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		rect_pt = new PointF32[4]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		plane_coe = new PlaneCoeF32();
		pcd_normal = new VEC3F32();
		range = new AxisBox3DF32();
		bbox = new PointF32[8]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		incircle_center = new PointF32();
		outcircle_center = new PointF32();
		pose = new RtmatF32[4]
		{
			new RtmatF32(),
			new RtmatF32(),
			new RtmatF32(),
			new RtmatF32()
		};
		nReserved = new int[16];
	}
}
/// <summary>
/// 点云坐标系类型
/// </summary>
public enum PcdCoorType
{
	/// <summary>
	/// 最小类型数量
	/// </summary>
	MIN = 1,
	/// <summary>
	/// RGB相机坐标系
	/// </summary>
	RGB = MIN,
	/// <summary>
	/// 深度图相机坐标系
	/// </summary>
	DEPTH = 2,
	/// <summary>
	/// 机器人坐标系
	/// </summary>
	ROBOT = 3,
	/// <summary>
	/// 工作台坐标系
	/// </summary>
	WORK = 4,
	/// <summary>
	/// 物体自身坐标系
	/// </summary>
	OBJ = 5,
	/// <summary>
	/// 自定义坐标系
	/// </summary>
	DEFINE = 6,
	/// <summary>
	/// 默认值
	/// </summary>
	DEFAULT = DEFINE,
	/// <summary>
	/// 最大类型数量
	/// </summary>
	MAX = DEFINE
}
/// <summary>
/// 无角度包围盒
/// </summary>
public class AxisBox3DF32
{
	/// <summary>
	///
	/// </summary>
	public float min_x { get; set; }

	/// <summary>
	///
	/// </summary>
	public float min_y { get; set; }

	/// <summary>
	///
	/// </summary>
	public float min_z { get; set; }

	/// <summary>
	///
	/// </summary>
	public float max_x { get; set; }

	/// <summary>
	///
	/// </summary>
	public float max_y { get; set; }

	/// <summary>
	///
	/// </summary>
	public float max_z { get; set; }
}
/// <summary>
/// 3D坐标点(F32)
/// </summary>
public class PointF32
{
	/// <summary>
	/// 空间x坐标
	/// </summary>
	public float X { get; set; }

	/// <summary>
	/// 空间y坐标
	/// </summary>
	public float Y { get; set; }

	/// <summary>
	/// 空间z坐标
	/// </summary>
	public float Z { get; set; }

	/// <summary>
	///
	/// </summary>
	public PointF32()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
	}
}
/// <summary>
/// 点向量信息
/// </summary>
public class VEC3F32
{
	/// <summary>
	/// X 分量
	/// </summary>
	public float X { get; set; }

	/// <summary>
	/// Y 分量
	/// </summary>
	public float Y { get; set; }

	/// <summary>
	/// Z 分量
	/// </summary>
	public float Z { get; set; }
}
/// <summary>
///  点距测量输出平面
/// </summary>
public class PlaneCoeF32
{
	/// <summary>
	/// 平面方程系数A
	/// </summary>
	public float a { get; set; }

	/// <summary>
	/// 平面方程系数B
	/// </summary>
	public float b { get; set; }

	/// <summary>
	/// 平面方程系数C
	/// </summary>
	public float c { get; set; }

	/// <summary>
	/// 平面方程系数D
	/// </summary>
	public float d { get; set; }
}
/// <summary>
/// 齐次矩阵
/// 4
/// </summary>
public class RtmatF32
{
	/// <summary>
	///
	/// </summary>
	public float[] RtmatX { get; set; }

	/// <summary>
	///
	/// </summary>
	public RtmatF32()
	{
		RtmatX = new float[4];
	}
}
/// <summary>
/// VmModule3D
/// </summary>
public class VmModule : VmFrameTreeBase, IVmModule, IVmFrameBase, IParent, IDisposable, IVmExternPath, IUserData, IVMRun, IParamsConfig, IUserStringData, IUserBytesData, ICatchCoreInfo, IParamsOperator
{
	private struct IMVS_PATMATCH_POINT_INFO
	{
		public float MatchOutlineX;

		public float MatchOutlineY;

		public float MatchOutlineScore;

		public int MatchOutlineIndex;
	}

	public delegate void RenameDelegate(string oldName, string newName);

	private const string DYNAMIC_OUT_STR = "DynamicOutputParam";

	private const string DYNAMIC_IN_STR = "DynamicInputParam";

	private const string DYNAMIC_DISPLAY_STR = "DynamicDisplayParam";

	public static readonly string[] fTimeStamp = new string[4] { "fArrivalTimeStampLow", "fArrivalTimeStampHigh", "fLeaveTimeStampLow", "fLeaveTimeStampHigh" };

	internal string _StrModuleName;

	private string _ModuleDir;

	protected bool? _IsReady;

	private bool? isRunOK;

	private ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo;

	internal Dictionary<int, VmIO> allIos = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOsWithoutTimeStamp = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOs = new Dictionary<int, VmIO>();

	private bool nextAndPreModules_IsLoaded = false;

	internal bool relateIO_IsLoaded = false;

	private int SubscribeCount = 0;

	internal bool isForbidden = false;

	internal bool bInitForbidden = true;

	private VmProcedure root = null;

	internal bool? isLoadFailed = false;

	internal bool initLoadState = false;

	internal int isSetCallBack = 0;

	protected internal bool disposedValue = false;

	internal bool IsOnDispose = false;

	private Dictionary<string, object> ExternPathStartNodes = new Dictionary<string, object>();

	/// <summary>
	/// 用户数据，UserData[KeyName] = null时，删除该key
	/// </summary>
	private UserData _userData = new UserData();

	/// <summary>
	/// CH: 内部参数 | EN: Internal Param
	/// </summary>
	private ModuleParam _params = new ModuleParam();

	private bool outputs_IsLoaded = false;

	private bool inputs_IsLoaded = false;

	protected bool IsParastic = false;

	protected VmModule HostModule = null;

	internal uint executeCount;

	private float moduleTime;

	private float algorithmTime;

	private bool configAvailable = true;

	internal VmModuleCollection<VmModule> _NextModules = new VmModuleCollection<VmModule>();

	private ObservableCollection<IndexData> _SourceIndexList = new ObservableCollection<IndexData>();

	private ObservableCollection<IndexData> _TargetIndexList = new ObservableCollection<IndexData>();

	private bool reportResultEnable = false;

	private object position;

	internal bool isRunning = false;

	private static Dictionary<uint, uint> HasInserted = new Dictionary<uint, uint>();

	private const string GUIDKey = "GUID";

	/// <summary>
	/// @~chinese 模块结果内存管理类型 @~english Module Result Memory Type
	/// </summary>
	public ModuResultMemoryTypeEnum ModuResultMemType = ModuResultMemoryTypeEnum.Memory_Deep_Copy;

	private int SyncBindingFlag = 0;

	private int MaxConnecion { get; set; } = int.MaxValue;

	internal bool IsActive { get; set; }

	public VmProcedure Root
	{
		get
		{
			if (root == null)
			{
				object obj = Parent;
				while (obj != null && !(obj is VmProcedure))
				{
					obj = (obj as VmFrameTreeBase)?.Parent;
				}
				root = obj as VmProcedure;
			}
			return root;
		}
	}

	/// <summary>
	/// 模块id
	/// </summary>
	public virtual uint ID
	{
		get
		{
			return moduleInfo.nNodeID;
		}
		set
		{
			if (value != moduleInfo.nNodeID)
			{
				moduleInfo.nNodeID = value;
			}
		}
	}

	public override string GUID => guid;

	/// <summary>
	/// 模块显示名称
	/// </summary>
	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (!(name != value))
			{
				return;
			}
			ServerSDKManager.serverSDKManager.mModuleManager.SetModuDisplayName(ID, value);
			string fullName = FullName;
			string text = name;
			name = value;
			foreach (VmModule preModule in PreModules)
			{
				byte[] value2 = preModule.UserData["SourceIndex" + text];
				byte[] value3 = preModule.UserData["TargetIndex" + text];
				preModule.UserData["SourceIndex" + text] = null;
				preModule.UserData["TargetIndex" + text] = null;
				preModule.UserData["SourceIndex" + name] = value2;
				preModule.UserData["TargetIndex" + name] = value3;
			}
			NotifyNameChangedToParent(text);
			OnPropertyChanged("Name");
			((IVmSolution)VmSolution.Instance).OnModuleActionChanged("ReName", fullName, FullName);
		}
	}

	public override string FullName => base.FullName;

	public override string FullGUID => base.FullGUID;

	/// <summary>
	/// 模块名称
	/// </summary>
	public virtual string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = ((moduleInfo.strModuleName == null) ? null : Hik.Util.StringUtil.UTF8GetString(moduleInfo.strModuleName));
			}
			return _StrModuleName;
		}
		set
		{
			this.SetProperty(ref _StrModuleName, value, "StrModuleName");
		}
	}

	/// <summary>
	/// 模块订阅是否已完成
	/// </summary>
	public virtual bool? IsReady
	{
		get
		{
			if (!_IsReady.HasValue)
			{
				byte[] array = UserData["IsReady"];
				if (array != null)
				{
					_IsReady = array[0] == 1;
				}
			}
			return _IsReady;
		}
		set
		{
			if (_IsReady != value)
			{
				_IsReady = value;
				if (!value.HasValue)
				{
					UserData["IsReady"] = null;
				}
				else
				{
					UserData["IsReady"] = ((!_IsReady.Value) ? new byte[1] : new byte[1] { 1 });
				}
				NotifyReadyStateToParent();
				OnPropertyChanged("IsReady");
			}
		}
	}

	/// <summary>
	/// 执行是否ok
	/// </summary>
	public bool? IsRunOK
	{
		get
		{
			return isRunOK;
		}
		set
		{
			this.SetProperty(ref isRunOK, value, "IsRunOK");
		}
	}

	public virtual UserData UserData => _userData;

	private UserData InnerUserData { get; } = new UserData
	{
		isUsedForDynamicUIParam = true
	};

	IUserData IVmModule.InnerUserData => InnerUserData;

	public ModuleParam Params => _params;

	/// <summary>
	/// 模块运行参数管理
	/// </summary>
	public VmParamSubManager ParamSubManager { get; private set; }

	private VmIOCollection _Inputs { get; set; } = new VmIOCollection();

	private VmIOCollection _Outputs { get; set; } = new VmIOCollection();

	public virtual VmIOCollection Outputs
	{
		get
		{
			if (!outputs_IsLoaded)
			{
				if (!VmSolution.IsLoading)
				{
					outputs_IsLoaded = true;
					int num = InitOutputDynamicIO();
					if (num != 0)
					{
						outputs_IsLoaded = false;
					}
				}
				else
				{
					LogHelper.Error("未加载完成方案，禁止访问模块输入输出" + new StackTrace().ToString());
				}
			}
			return _Outputs;
		}
		set
		{
			_Outputs = value;
		}
	}

	public virtual VmIOCollection Inputs
	{
		get
		{
			if (!inputs_IsLoaded)
			{
				if (!VmSolution.IsLoading)
				{
					inputs_IsLoaded = true;
					int num = InitInputDynamicIO();
					if (num != 0)
					{
						outputs_IsLoaded = false;
					}
				}
				else
				{
					LogHelper.Error("未加载完成方案，禁止访问模块输入输出" + new StackTrace().ToString());
				}
			}
			return _Inputs;
		}
		set
		{
			_Inputs = value;
		}
	}

	public virtual bool IsContainsModel => false;

	public virtual bool IsGlobalModu => false;

	public virtual bool IsDynamicModu => false;

	public virtual bool IsConfigTriggerSaveModel => false;

	public virtual bool NeedConfirm { get; set; } = false;

	/// <summary>
	/// 是否叠加循环内的值
	/// </summary>
	public virtual bool NeedMergeValueInLoop => true;

	public virtual bool IsImportProcess => false;

	/// <summary>
	/// 流程执行次数
	/// </summary>
	public virtual uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			this.SetProperty(ref executeCount, value, "ExecuteCount");
		}
	}

	/// <summary>
	/// 模块耗时
	/// </summary>
	public float ModuleTime
	{
		get
		{
			return moduleTime;
		}
		set
		{
			this.SetProperty(ref moduleTime, value, "ModuleTime");
		}
	}

	/// <summary>
	/// 流程执行时间
	/// </summary>
	public virtual float ProcessTime
	{
		get
		{
			if (((IVmFrameBase)this).GetParent<VmProcedure>() != null)
			{
				return ((IVmFrameBase)this).GetParent<VmProcedure>().ProcessTime;
			}
			return 0f;
		}
		internal set
		{
			OnPropertyChanged("ProcessTime");
		}
	}

	/// <summary>
	/// 算法耗时
	/// </summary>
	public float AlgorithmTime
	{
		get
		{
			return algorithmTime;
		}
		set
		{
			this.SetProperty(ref algorithmTime, value, "AlgorithmTime");
		}
	}

	/// <summary>
	/// 权限
	/// 打开配置界面
	/// </summary>
	public bool ConfigAvailable
	{
		get
		{
			try
			{
				byte[] array = UserData["ConfigAvailable"];
				if (array != null)
				{
					configAvailable = ExternalCallHelper.BytesToStruct<bool>(array, 0, array.Length);
				}
			}
			catch (VmException ex)
			{
				string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("ConfigAvailable get error:" + text);
				return false;
			}
			return configAvailable;
		}
		set
		{
			if (value != configAvailable)
			{
				this.SetProperty(ref configAvailable, value, "ConfigAvailable");
				try
				{
					UserData["ConfigAvailable"] = ExternalCallHelper.StructToBytes(value);
				}
				catch (VmException ex)
				{
					string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
					text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
					LogHelper.Error("ConfigAvailable set error:" + text);
				}
			}
		}
	}

	/// <summary>
	/// 配置界面打开前检查，密码校验或者模块需要打开前初始化的内容
	/// </summary>
	public virtual bool ConfigCheck => true;

	internal VmModuleCollection<VmModule> NextModules
	{
		get
		{
			if (!nextAndPreModules_IsLoaded)
			{
				nextAndPreModules_IsLoaded = true;
				LoadNextAndPreModules();
			}
			return _NextModules;
		}
		set
		{
			this.SetProperty(ref _NextModules, value, "NextModules");
		}
	}

	private VmModuleCollection<VmModule> _PreModules { get; set; } = new VmModuleCollection<VmModule>();

	internal VmModuleCollection<VmModule> PreModules
	{
		get
		{
			if (!nextAndPreModules_IsLoaded)
			{
				nextAndPreModules_IsLoaded = true;
				LoadNextAndPreModules();
			}
			return _PreModules;
		}
		set
		{
			this.SetProperty(ref _NextModules, value, "PreModules");
		}
	}

	internal ObservableCollection<IndexData> SourceIndexList => _SourceIndexList;

	internal ObservableCollection<IndexData> TargetIndexList => _TargetIndexList;

	/// <summary>
	/// 结果回调使能
	/// </summary>
	public virtual bool ReportResultEnable
	{
		get
		{
			return reportResultEnable;
		}
		internal set
		{
			if (IsActive && reportResultEnable != value)
			{
				if (value)
				{
					RefreshResult();
				}
				reportResultEnable = value;
				((IVmSolution)VmSolution.Instance).ResetAllModulesCallBackStatus();
			}
		}
	}

	/// <summary>
	/// 是否加载失败
	/// </summary>
	public virtual bool? IsLoadFailed
	{
		get
		{
			if (!initLoadState)
			{
				try
				{
					uint nEnableFlag = 1u;
					ServerSDKManager.serverSDKManager.mModuleManager.GetModuleFailedState(ID, ref nEnableFlag);
					switch (nEnableFlag)
					{
					case 1u:
						isLoadFailed = false;
						break;
					case 0u:
						isLoadFailed = true;
						break;
					case 2u:
						isLoadFailed = null;
						break;
					}
				}
				catch (VmException ex)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex2.Message);
				}
				initLoadState = true;
			}
			return isLoadFailed;
		}
		set
		{
			if (!IsActive)
			{
				OnPropertyChanged("IsLoadFailed");
			}
			else if (isLoadFailed != value)
			{
				isLoadFailed = value;
				NotifyReadyStateToParent();
				OnPropertyChanged("IsLoadFailed");
			}
		}
	}

	/// <summary>
	/// 是否禁用
	/// </summary>
	public virtual bool IsForbidden
	{
		get
		{
			if (bInitForbidden)
			{
				try
				{
					uint nEnableFlag = 1u;
					ServerSDKManager.serverSDKManager.mModuleManager.GetModuleState(ID, ref nEnableFlag);
					isForbidden = nEnableFlag == 0;
				}
				catch (VmException ex)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex2.Message);
				}
				bInitForbidden = false;
			}
			return isForbidden;
		}
		set
		{
			if (!IsActive)
			{
				OnPropertyChanged("IsForbidden");
			}
			else if (isForbidden != value)
			{
				try
				{
					ServerSDKManager.serverSDKManager.mModuleManager.EnableModule(ID, (!value) ? 1u : 0u);
					isForbidden = value;
					NotifyReadyStateToParent();
					OnPropertyChanged("IsForbidden");
				}
				catch (VmException ex)
				{
					LogHelper.Error(FullName + " Set IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Set IsForbidden Error: " + ex2.Message);
				}
			}
		}
	}

	/// <summary>
	/// 模块位置
	/// </summary>
	public virtual object Position
	{
		get
		{
			return position;
		}
		set
		{
			if (!GetEqualPoint(position, value))
			{
				position = value;
				OnPropertyChanged("Position");
			}
		}
	}

	/// <summary>
	/// 执行标志位
	/// </summary>
	public virtual bool IsRunning
	{
		get
		{
			return isRunning;
		}
		internal set
		{
			if (this.SetProperty(ref isRunning, value, "IsRunning"))
			{
				(this as VmModuleSet)?.SetGlobalRunState(value);
				(Parent as ModelBase)?.OnPropertyChanged("IsRunning");
				if (!(Parent is VmSolution))
				{
					VmSolution.Instance.OnPropertyChanged("IsRunning");
				}
			}
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public virtual bool ContinuousRunEnable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string UniqueName => Name;

	public override string UniqueGUID => GUID;

	uint IVmModule.ModuleType => moduleInfo.nModuleType;

	bool IVMRun.RunEnable
	{
		get
		{
			if (((IVmFrameBase)this).GetParent<IVmProcedure>() is VmIndependentProcedure)
			{
				return false;
			}
			return true;
		}
	}

	bool IVMRun.IsRunning
	{
		get
		{
			int result;
			if (!isRunning)
			{
				VmProcedure vmProcedure = Root;
				if (vmProcedure == null || !vmProcedure.IsRunning)
				{
					result = (((IVmSolution)VmSolution.Instance).IsContinuousSelfExecute ? 1 : 0);
					goto IL_002a;
				}
			}
			result = 1;
			goto IL_002a;
			IL_002a:
			return (byte)result != 0;
		}
	}

	/// <summary>
	/// 模块所在路径
	/// </summary>
	string IVmModule.ModuleDir
	{
		get
		{
			if (_ModuleDir == null)
			{
				if (VmSolution.ModulePathList != null && VmSolution.ModulePathList.ContainsKey(StrModuleName))
				{
					_ModuleDir = VmSolution.ModulePathList[StrModuleName];
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					foreach (DirectoryInfo directoryInfo2 in directories)
					{
						if ((from p in directoryInfo2.GetDirectories()
							select p.Name).Contains(StrModuleName))
						{
							_ModuleDir = directoryInfo2.FullName + "\\" + StrModuleName;
							VmSolution.ModulePathList?.TryAdd(StrModuleName, _ModuleDir);
							break;
						}
					}
				}
			}
			return _ModuleDir;
		}
	}

	IUserData IVmModule.UserData => UserData;

	IParamsConfig IVmModule.Params => Params;

	bool IVmModule.IsActive
	{
		get
		{
			return IsActive;
		}
		set
		{
			IsActive = value;
		}
	}

	/// <summary>
	/// 最大连接数
	/// </summary>
	int IVmModule.MaxConnecion => MaxConnecion;

	IVmModuleSet IVmModule.Root => Root;

	IList IVmModule.Inputs => Inputs;

	IList IVmModule.Outputs => Outputs;

	IList IVmModule.SourceIndexs => SourceIndexList;

	IList IVmModule.TargetIndexs => TargetIndexList;

	IList IVmModule.PreModules => PreModules;

	IList IVmModule.NextModules => NextModules;

	string IVmModule.ModuleTypeName => StrModuleName ?? (GetType().Name.EndsWith("Tool") ? GetType().Name.Remove(GetType().Name.Length - 4) : GetType().Name);

	int IVmModule.SubscribeCount
	{
		get
		{
			return SubscribeCount;
		}
		set
		{
			if (SubscribeCount != value)
			{
				int subscribeCount = SubscribeCount;
				SubscribeCount = value;
				if (subscribeCount == 0 && SubscribeCount == 1)
				{
					ReportResultEnable = true;
				}
				if (subscribeCount == 1 && SubscribeCount == 0)
				{
					ReportResultEnable = false;
				}
			}
		}
	}

	bool IVmModule.IsOnDispose => IsOnDispose;

	public IList FrontModules => GetFrontParamItems();

	byte[] IUserData.this[string key]
	{
		get
		{
			return UserData?[key];
		}
		set
		{
			UserData[key] = value;
		}
	}

	public bool IsEmpty { get; set; } = true;

	protected internal virtual bool IsGression => false;

	/// <summary>
	/// 模块保存加载路径
	/// </summary>
	public string ModuleFilePath { get; internal set; }

	/// <summary>
	/// 模块密码(内部使用)
	/// </summary>
	internal string ModuleFilePassword { get; set; }

	Dictionary<string, byte[]> IParamsOperator.ParamsDictionary { get; set; } = new Dictionary<string, byte[]>();

	string IParamsConfig.XmlPath
	{
		get
		{
			return Params.XmlPath;
		}
		set
		{
			Params.XmlPath = value;
		}
	}

	uint IParamsConfig.TimeOut
	{
		get
		{
			return Params.TimeOut;
		}
		set
		{
			Params.TimeOut = value;
		}
	}

	byte[] IUserBytesData.this[string key]
	{
		get
		{
			return ((IUserBytesData)Params)[key];
		}
		set
		{
			((IUserBytesData)Params)[key] = value;
		}
	}

	string IUserStringData.this[string key]
	{
		get
		{
			return ((IUserStringData)Params)[key];
		}
		set
		{
			((IUserStringData)Params)[key] = value;
		}
	}

	/// <summary>
	/// 模块结果回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为模块结果结构体ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data）
	/// </summary>
	public event EventHandler ModuleResultCallBackArrived;

	private event EventHandler asyncModuleResultCallBackArrived;

	/// <summary>
	/// 异步回调，VM内部渲染使用
	/// </summary>
	event EventHandler IVmModule.AsyncModuleResultCallBackArrived
	{
		add
		{
			asyncModuleResultCallBackArrived += value;
		}
		remove
		{
			asyncModuleResultCallBackArrived -= value;
		}
	}

	public event EventHandler ModuleParamChanged;

	public IVmRangeImageData GetVmIORangeImageValue(VmIO io)
	{
		if (io.TypeName == "IMAGE")
		{
			VmDataType.VmRangeImageData vmRangeImageData = new VmDataType.VmRangeImageData();
			object obj = (io.Childs[0].Value as Array)?.GetValue(0);
			if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
			{
				vmRangeImageData.rangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
				vmRangeImageData.rangeDataLenth = lenth;
				string intensityImageIoName = GetIntensityImageIoName(io.Parent as VmIO);
				vmRangeImageData.intensityImageData = GetVmIOImageValue(intensityImageIoName) as VmDataType.VmImageData;
				vmRangeImageData.rangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
				vmRangeImageData.rangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
				int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
				vmRangeImageData.rangeImageFormat = rangeImageFormat;
				VmIO childIoByName;
				if ((childIoByName = GetChildIoByName(io.Parent as VmIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
				{
					vmRangeImageData.xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
					vmRangeImageData.yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
					vmRangeImageData.zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
					vmRangeImageData.xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
					vmRangeImageData.yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
					vmRangeImageData.zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
				}
				return vmRangeImageData;
			}
			return null;
		}
		throw ThrowTypeOfIOError();
	}

	/// <summary>
	/// 获取IO3D图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVm3DImageData GetVmIO3DImageValue(string vmIOName)
	{
		if (GetIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "IMAGE3D")
			{
				VmDataType.Vm3DImageData vm3DImageData = new VmDataType.Vm3DImageData();
				int num = (int)(io.Childs[0].Value as Array)?.GetValue(0);
				int num2 = num;
				if (num2 == 7)
				{
					vm3DImageData.rangeImageData = GetVmIORangeImageValue(io.Childs[1].Name) as VmDataType.VmRangeImageData;
					return vm3DImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO深度图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmRangeImageData GetVmIORangeImageValue(string vmIOName)
	{
		if (GetIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				VmDataType.VmRangeImageData vmRangeImageData = new VmDataType.VmRangeImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress))
					{
						iMVS_MODULE_CHUNK_VALUE_EX_Data.IsMemory = true;
					}
					vmRangeImageData.rangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					vmRangeImageData.rangeDataLenth = lenth;
					string intensityImageIoName = GetIntensityImageIoName(io.Parent as VmIO);
					vmRangeImageData.intensityImageData = GetVmIOImageValue(intensityImageIoName) as VmDataType.VmImageData;
					vmRangeImageData.rangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
					vmRangeImageData.rangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
					int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					vmRangeImageData.rangeImageFormat = rangeImageFormat;
					VmIO childIoByName;
					if ((childIoByName = GetChildIoByName(io.Parent as VmIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
					{
						vmRangeImageData.xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
						vmRangeImageData.yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
						vmRangeImageData.zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
						vmRangeImageData.xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
						vmRangeImageData.yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
						vmRangeImageData.zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
					}
					return vmRangeImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO RGB图像值
	/// </summary>
	/// <param name="vmIOName"></param>
	/// <returns></returns>
	public VmDataType.RgbdImageData GetVmIORgbdImageValue(string vmIOName)
	{
		if (GetIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				VmDataType.RgbdImageData rgbdImageData = new VmDataType.RgbdImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					rgbdImageData.RangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					rgbdImageData.RangeDataLenth = lenth;
					rgbdImageData.RangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
					rgbdImageData.RangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
					int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					rgbdImageData.RangeImageFormat = rangeImageFormat;
					VmIO childIoByName;
					if ((childIoByName = GetChildIoByName(io.Parent as VmIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
					{
						rgbdImageData.Xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.Yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.Zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.Xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.Yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.Zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
					}
					rgbdImageData.RgbImageData = GetVmIOImageValue(ImageSource3DModuleType.RGBDRgbImageData.ToString()) as VmDataType.VmImageData;
					rgbdImageData.CameraIntrinsicParam = new VmDataType.CameraIntrinsicParam
					{
						Depth2rgbMatrix = new double[16],
						RgbCamMatrix = new double[9],
						DepthDisCoeffs = new double[5],
						RgbDisCoeffs = new double[5]
					};
					if (GetIOByName("Depth2Rgb", out var io2))
					{
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[0] = (double)(io2.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[1] = (double)(io2.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[2] = (double)(io2.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[3] = (double)(io2.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[4] = (double)(io2.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[5] = (double)(io2.Childs[5].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[6] = (double)(io2.Childs[6].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[7] = (double)(io2.Childs[7].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[8] = (double)(io2.Childs[8].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[9] = (double)(io2.Childs[9].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[10] = (double)(io2.Childs[10].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[11] = (double)(io2.Childs[11].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[12] = (double)(io2.Childs[12].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[13] = (double)(io2.Childs[13].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[14] = (double)(io2.Childs[14].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[15] = (double)(io2.Childs[15].Value as Array).GetValue(0);
					}
					if (GetIOByName("RgbCamMatrix", out var io3))
					{
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[0] = (double)(io3.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[1] = (double)(io3.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[2] = (double)(io3.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[3] = (double)(io3.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[4] = (double)(io3.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[5] = (double)(io3.Childs[5].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[6] = (double)(io3.Childs[6].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[7] = (double)(io3.Childs[7].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[8] = (double)(io3.Childs[8].Value as Array).GetValue(0);
					}
					if (GetIOByName("RgbDisCoeffs", out var io4))
					{
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[0] = (double)(io4.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[1] = (double)(io4.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[2] = (double)(io4.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[3] = (double)(io4.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[4] = (double)(io4.Childs[4].Value as Array).GetValue(0);
					}
					if (GetIOByName("DepthDisCoeffs", out var io5))
					{
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[0] = (double)(io5.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[1] = (double)(io5.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[2] = (double)(io5.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[3] = (double)(io5.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[4] = (double)(io5.Childs[4].Value as Array).GetValue(0);
					}
					return rgbdImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO 点云图数据
	/// </summary>
	/// <param name="PointcloudParam"></param>
	/// <returns></returns>
	public PointCloudImageData GetVmIOPointCloudImageValue(GetIOPointCloudDataParam PointcloudParam)
	{
		ImageData imageData = new PointCloudImageData();
		ImageData imageData2 = new ImageData();
		if (GetIOByName(PointcloudParam.PcdInputImageData, out var io))
		{
			if (!(io.TypeName == "IMAGE"))
			{
				throw ThrowTypeOfIOError();
			}
			object obj = (io.Childs[0].Value as Array)?.GetValue(0);
			if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
			{
				PointcloudParam.PointMemoryPtr = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
				if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress))
				{
					imageData2.MemoryAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetRealMemoryAddress();
				}
				imageData2.ImageBuffer = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData();
				imageData2.Size = lenth;
				imageData2.NeedConvertColor = true;
				imageData2.Width = (int)(io.Childs[1].Value as Array).GetValue(0);
				imageData2.Height = (int)(io.Childs[2].Value as Array).GetValue(0);
				int num = (int)(io.Childs[3].Value as Array).GetValue(0);
				imageData2.PixelFormat = ImageData.GetPixelFormatByProtocol((uint)num);
				imageData2.DetailedPixelFormat = (uint)num;
			}
		}
		ImageData imageData3 = new ImageData();
		if (GetIOByName(PointcloudParam.NormalsInputImageData, out var io2))
		{
			if (!(io2.TypeName == "IMAGE"))
			{
				throw ThrowTypeOfIOError();
			}
			object obj2 = (io2.Childs[0].Value as Array)?.GetValue(0);
			if (obj2 is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data2)
			{
				PointcloudParam.NormalMemoryPtr = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetData(out var lenth2);
				if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data2.MemoryAddress))
				{
					imageData3.MemoryAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetRealMemoryAddress();
				}
				imageData3.ImageBuffer = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetData();
				imageData3.Size = lenth2;
				imageData3.NeedConvertColor = true;
				imageData3.Width = (int)(io2.Childs[1].Value as Array).GetValue(0);
				imageData3.Height = (int)(io2.Childs[2].Value as Array).GetValue(0);
				int num2 = (int)(io2.Childs[3].Value as Array).GetValue(0);
				imageData3.PixelFormat = ImageData.GetPixelFormatByProtocol((uint)num2);
				imageData3.DetailedPixelFormat = (uint)num2;
			}
		}
		PointcloudParam.PcdExtInfo = new PcdExtinfoF32();
		if (GetIOByName(PointcloudParam.ExtInfo, out var io3))
		{
			if (!(io3.TypeName == "PCDEXTINFO"))
			{
				throw ThrowTypeOfIOError();
			}
			foreach (VmIO child in io3.Childs)
			{
				if (child.Name.Equals("ExtInfoData"))
				{
					PointcloudParam.PcdExtInfo.CoorType = Convert.ToInt32(GetValue(child.Childs[0].Value));
					PointcloudParam.PcdExtInfo.flag_size = Convert.ToInt32(GetValue(child.Childs[1].Value));
					PointcloudParam.PcdExtInfo.length = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.width = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.flag_height = Convert.ToInt32(GetValue(child.Childs[4].Value));
					PointcloudParam.PcdExtInfo.height = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.flag_area = Convert.ToInt32(GetValue(child.Childs[6].Value));
					PointcloudParam.PcdExtInfo.area = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.flag_density = Convert.ToInt32(GetValue(child.Childs[8].Value));
					PointcloudParam.PcdExtInfo.density = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.flag_volume = Convert.ToInt32(GetValue(child.Childs[10].Value));
					PointcloudParam.PcdExtInfo.volume = (float)GetValue(child.Childs[11].Value);
				}
				if (child.Name.Equals("FlagCenter"))
				{
					PointcloudParam.PcdExtInfo.flag_center = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Center"))
				{
					PointcloudParam.PcdExtInfo.center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("FlagCvx"))
				{
					PointcloudParam.PcdExtInfo.flag_cvx = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("CvxHull"))
				{
					PointcloudParam.PcdExtInfo.cvx_hull[0].X = (float)GetValue(child.Childs[0].Childs[0].Value);
					PointcloudParam.PcdExtInfo.cvx_hull[0].Y = (float)GetValue(child.Childs[0].Childs[1].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[0].Z = (float)GetValue(child.Childs[0].Childs[2].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].X = (float)GetValue(child.Childs[0].Childs[3].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].Y = (float)GetValue(child.Childs[0].Childs[4].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].Z = (float)GetValue(child.Childs[0].Childs[5].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].X = (float)GetValue(child.Childs[0].Childs[6].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].Y = (float)GetValue(child.Childs[0].Childs[7].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].Z = (float)GetValue(child.Childs[0].Childs[8].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].X = (float)GetValue(child.Childs[0].Childs[9].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].Y = (float)GetValue(child.Childs[0].Childs[10].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].Z = (float)GetValue(child.Childs[0].Childs[11].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].X = (float)GetValue(child.Childs[0].Childs[12].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].Y = (float)GetValue(child.Childs[0].Childs[13].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].Z = (float)GetValue(child.Childs[0].Childs[14].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].X = (float)GetValue(child.Childs[0].Childs[15].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].Y = (float)GetValue(child.Childs[0].Childs[16].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].Z = (float)GetValue(child.Childs[0].Childs[17].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].X = (float)GetValue(child.Childs[0].Childs[18].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].Y = (float)GetValue(child.Childs[0].Childs[19].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].Z = (float)GetValue(child.Childs[0].Childs[20].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].X = (float)GetValue(child.Childs[0].Childs[21].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].Y = (float)GetValue(child.Childs[0].Childs[22].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].Z = (float)GetValue(child.Childs[0].Childs[23].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].X = (float)GetValue(child.Childs[1].Childs[0].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].Y = (float)GetValue(child.Childs[1].Childs[1].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].Z = (float)GetValue(child.Childs[1].Childs[2].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].X = (float)GetValue(child.Childs[1].Childs[3].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].Y = (float)GetValue(child.Childs[1].Childs[4].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].Z = (float)GetValue(child.Childs[1].Childs[5].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].X = (float)GetValue(child.Childs[1].Childs[6].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].Y = (float)GetValue(child.Childs[1].Childs[7].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].Z = (float)GetValue(child.Childs[1].Childs[8].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].X = (float)GetValue(child.Childs[1].Childs[9].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].Y = (float)GetValue(child.Childs[1].Childs[10].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].Z = (float)GetValue(child.Childs[1].Childs[11].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].X = (float)GetValue(child.Childs[1].Childs[12].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].Y = (float)GetValue(child.Childs[1].Childs[13].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].Z = (float)GetValue(child.Childs[1].Childs[14].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].X = (float)GetValue(child.Childs[1].Childs[15].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].Y = (float)GetValue(child.Childs[1].Childs[16].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].Z = (float)GetValue(child.Childs[1].Childs[17].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].X = (float)GetValue(child.Childs[1].Childs[18].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].Y = (float)GetValue(child.Childs[1].Childs[19].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].Z = (float)GetValue(child.Childs[1].Childs[20].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].X = (float)GetValue(child.Childs[1].Childs[21].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].Y = (float)GetValue(child.Childs[1].Childs[22].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].Z = (float)GetValue(child.Childs[1].Childs[23].Value as Array);
				}
				if (child.Name.Equals("CvxPntNum"))
				{
					PointcloudParam.PcdExtInfo.cvx_pnt_num = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("FlagRect"))
				{
					PointcloudParam.PcdExtInfo.flag_rect = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("RectPt"))
				{
					PointcloudParam.PcdExtInfo.rect_pt[0].X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.rect_pt[0].Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.rect_pt[0].Z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].X = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].Y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].Z = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].X = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].Y = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].Z = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].X = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].Y = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].Z = (float)GetValue(child.Childs[11].Value);
				}
				if (child.Name.Equals("FlagRectRat"))
				{
					PointcloudParam.PcdExtInfo.flag_rect_rat = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("RectRat"))
				{
					PointcloudParam.PcdExtInfo.rect_rat = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagPlane"))
				{
					PointcloudParam.PcdExtInfo.flag_plane = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("PlaneCoe"))
				{
					PointcloudParam.PcdExtInfo.plane_coe.a = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.plane_coe.b = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.plane_coe.c = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.plane_coe.d = (float)GetValue(child.Childs[3].Value);
				}
				if (child.Name.Equals("FlagNormal"))
				{
					PointcloudParam.PcdExtInfo.flag_normal = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("PcdNormal"))
				{
					PointcloudParam.PcdExtInfo.pcd_normal.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.pcd_normal.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.pcd_normal.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("FlagRange"))
				{
					PointcloudParam.PcdExtInfo.flag_range = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Range"))
				{
					PointcloudParam.PcdExtInfo.range.min_x = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.range.min_y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.range.min_z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.range.max_x = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.range.max_y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.range.max_z = (float)GetValue(child.Childs[5].Value);
				}
				if (child.Name.Equals("FlagBbox"))
				{
					PointcloudParam.PcdExtInfo.flag_bbox = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Bbox"))
				{
					PointcloudParam.PcdExtInfo.bbox[0].X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.bbox[0].Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.bbox[0].Z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.bbox[1].X = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.bbox[1].Y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.bbox[1].Z = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.bbox[2].X = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.bbox[2].Y = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.bbox[2].Z = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.bbox[3].X = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.bbox[3].Y = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.bbox[3].Z = (float)GetValue(child.Childs[11].Value);
					PointcloudParam.PcdExtInfo.bbox[4].X = (float)GetValue(child.Childs[12].Value);
					PointcloudParam.PcdExtInfo.bbox[4].Y = (float)GetValue(child.Childs[13].Value);
					PointcloudParam.PcdExtInfo.bbox[4].Z = (float)GetValue(child.Childs[14].Value);
					PointcloudParam.PcdExtInfo.bbox[5].X = (float)GetValue(child.Childs[15].Value);
					PointcloudParam.PcdExtInfo.bbox[5].Y = (float)GetValue(child.Childs[16].Value);
					PointcloudParam.PcdExtInfo.bbox[5].Z = (float)GetValue(child.Childs[17].Value);
					PointcloudParam.PcdExtInfo.bbox[6].X = (float)GetValue(child.Childs[18].Value);
					PointcloudParam.PcdExtInfo.bbox[6].Y = (float)GetValue(child.Childs[19].Value);
					PointcloudParam.PcdExtInfo.bbox[6].Z = (float)GetValue(child.Childs[20].Value);
					PointcloudParam.PcdExtInfo.bbox[7].X = (float)GetValue(child.Childs[21].Value);
					PointcloudParam.PcdExtInfo.bbox[7].Y = (float)GetValue(child.Childs[22].Value);
					PointcloudParam.PcdExtInfo.bbox[7].Z = (float)GetValue(child.Childs[23].Value);
				}
				if (child.Name.Equals("FlagIncircle"))
				{
					PointcloudParam.PcdExtInfo.flag_incircle = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("IncircleCenter"))
				{
					PointcloudParam.PcdExtInfo.incircle_center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.incircle_center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.incircle_center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("LongAxis"))
				{
					PointcloudParam.PcdExtInfo.long_axis = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("ShortAxis"))
				{
					PointcloudParam.PcdExtInfo.short_axis = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagOutcircle"))
				{
					PointcloudParam.PcdExtInfo.flag_outcircle = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("OutcircleCenter"))
				{
					PointcloudParam.PcdExtInfo.outcircle_center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.outcircle_center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.outcircle_center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("OutcircleRadius"))
				{
					PointcloudParam.PcdExtInfo.outcircle_radius = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagPose"))
				{
					PointcloudParam.PcdExtInfo.flag_pose = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Pose"))
				{
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[0] = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[1] = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[2] = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[3] = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[0] = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[1] = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[2] = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[3] = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[0] = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[1] = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[2] = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[3] = (float)GetValue(child.Childs[11].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[0] = (float)GetValue(child.Childs[12].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[1] = (float)GetValue(child.Childs[13].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[2] = (float)GetValue(child.Childs[14].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[3] = (float)GetValue(child.Childs[15].Value);
				}
				if (child.Name.Equals("FlagClass"))
				{
					PointcloudParam.PcdExtInfo.flag_class = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("ClassType"))
				{
					PointcloudParam.PcdExtInfo.class_type = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("FlagDimension"))
				{
					PointcloudParam.PcdExtInfo.flag_dimension = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("DimensionScale"))
				{
					PointcloudParam.PcdExtInfo.dimension_scale = Convert.ToInt32(GetValue(child.Value));
				}
			}
		}
		(imageData as PointCloudImageData).SubDatas = new List<ImageData>();
		(imageData as PointCloudImageData).SubDatas.Add(imageData2);
		(imageData as PointCloudImageData).NormalDatas = new List<ImageData>();
		(imageData as PointCloudImageData).NormalDatas.Add(imageData3);
		return (PointCloudImageData)imageData;
	}

	/// <summary>
	/// 获取子节点
	/// Name 获取
	/// </summary>
	/// <param name="parentIo"></param>
	/// <param name="childName"></param>
	/// <returns></returns>
	private VmIO GetChildIoByName(VmIO parentIo, string childName)
	{
		return parentIo?.Children.FirstOrDefault((VmIO a) => a.Name.Contains(childName));
	}

	/// <summary>
	/// 获取图像
	/// Name 获取
	/// </summary>
	/// <param name="parentIo"></param>
	/// <returns></returns>
	private string GetIntensityImageIoName(VmIO parentIo)
	{
		if (parentIo != null)
		{
			foreach (VmIO child in parentIo.Children)
			{
				if (child.Name.Contains(ImageSource3DModuleType.ProfileIntensityImageData.ToString()))
				{
					return child.Name;
				}
			}
		}
		return ImageSource3DModuleType.ProfileIntensityImageData.ToString();
	}

	private object GetValue(object value)
	{
		object result = 0f;
		if (value == null)
		{
			return result;
		}
		IEnumerator enumerator = (value as Array).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				if (current != null)
				{
					result = current;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return result;
	}

	protected VmIOCollection GetIntputs()
	{
		return _Inputs;
	}

	protected VmIOCollection GetOutputs()
	{
		return _Outputs;
	}

	private bool GetEqualPoint(object oldPoint, object newPoint)
	{
		if (oldPoint != newPoint)
		{
			if (oldPoint is Point point && newPoint is Point point2 && true && point.X == point2.X && point.Y == point2.Y)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	void IVmModule.ModulePaste(object moduMap)
	{
		ModulePaste(moduMap);
	}

	/// <summary>
	/// 自动订阅
	/// </summary>
	/// <param name="target"></param>
	void IVmModule.AutoLinkData(IVmModule source)
	{
		HasInserted = new Dictionary<uint, uint>();
		ReAutoLinkData(source);
	}

	private void ReAutoLinkData(IVmModule source)
	{
		if (!HasInserted.ContainsKey(source.ID))
		{
			HasInserted.Add(source.ID, 0u);
			AutoLinkData(source);
			RefreshNextRelation(source);
		}
	}

	bool IVmModule.IsExistName(string name)
	{
		return allIos.ContainsKey(name.GetHashCode());
	}

	object IVmExternPath.GetExternNode(string sub)
	{
		return GetSelfExternNode(sub);
	}

	protected virtual object GetSelfExternNode(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		string[] array = sub.Split('.');
		object obj = null;
		string key = array[0];
		if (ExternPathStartNodes.ContainsKey(key))
		{
			obj = ExternPathStartNodes[key];
		}
		else
		{
			Hashtable hashtable = ActivatorWrap.TypeTable.Clone() as Hashtable;
			Type type = (from p in hashtable.Values.OfType<Type>()
				where p.IsDefined(typeof(VmExternPathAttribute), inherit: false) && (p.GetCustomAttribute(typeof(VmExternPathAttribute), inherit: false) as VmExternPathAttribute).KeyName == key
				select p).Single();
			hashtable = null;
			obj = ActivatorWrap.CreateInstance(type);
			(obj as IVmExternPath)?.InitNode(this);
			ExternPathStartNodes.Add(key, obj);
		}
		int num = sub.IndexOf('.') + 1;
		if (num != 0)
		{
			string key2 = sub.Substring(num);
			obj = (obj as IVmExternPath).GetExternNode(key2);
			(obj as IVmExternPath)?.InitNode();
		}
		return obj;
	}

	void IVmExternPath.InitNode(object datas)
	{
	}

	void IVmExternPath.PasteNode(object datas)
	{
	}

	/// <summary>
	/// 特殊模块的操作，例如分支，分支字符模块
	/// </summary>
	/// <param name="objParam"></param>
	bool IVmModule.SpModuleCheck(object objParam)
	{
		return SpModuleCheck(objParam);
	}

	private void BindingSynchronization()
	{
	}

	public VmModule()
	{
		_Inputs.Parent = this;
		_Outputs.Parent = this;
		BindingSynchronization();
		InitBase();
	}

	public VmModule(object param, string typeName = null)
	{
		_Inputs.Parent = this;
		_Outputs.Parent = this;
		BindingSynchronization();
		if (param is VmProcedure vmProcedure)
		{
			CreateToModuleSet(vmProcedure, typeName, 1u, vmProcedure.ID);
			ReFlashReadyState();
		}
		else if (param is IMVSGroup iMVSGroup)
		{
			CreateToModuleSet(iMVSGroup, typeName, 20u, iMVSGroup.ID);
			ReFlashReadyState();
		}
		else if (param is VmSolution vmModuleSet)
		{
			CreateToModuleSet(vmModuleSet, typeName, 1u, 10999u);
			ReFlashReadyState();
		}
		else if (param is ImvsSdkDefine.IMVS_MODULE_INFO module)
		{
			Init(module);
		}
		else if (param is ImvsSdkDefine.IMVS_PROCESS_INFO pro)
		{
			Init(pro);
		}
		VmSolution.Instance.AllModules.AddOrUpdate(ID, this, (uint oldKey, VmModule oldValue) => this);
		((IVmSolution)VmSolution.Instance)?.InvokeModuleAddedEvent((IVmModule)this);
	}

	internal VmModule(ImvsSdkDefine.IMVS_MODULE_INFO module)
	{
		BindingSynchronization();
		Init(module);
	}

	internal VmModule(ImvsSdkDefine.IMVS_MODULE_INFO module, VmModuleSet vmModuleSet)
	{
		BindingSynchronization();
		Init(module, vmModuleSet);
	}

	public VmModule(ISubjectModel proxyModule)
	{
		HostModule = proxyModule as VmModule;
		InitParasticValue();
	}

	private void InitParasticValue()
	{
		IsParastic = true;
		IsActive = false;
		Parent = HostModule.Parent;
		_params = HostModule.Params;
		_userData = HostModule.UserData;
	}

	private void DeInitParasticValue()
	{
		IsParastic = false;
		HostModule = null;
		Parent = null;
		_params = null;
		_userData = null;
	}

	private void Init(ModelBase vmModuleSet, uint Id, string strDisplayName)
	{
		Inputs.Parent = this;
		Outputs.Parent = this;
		ID = Id;
		name = strDisplayName;
		StrModuleName = "IMVSGroup";
		InitBase();
		InitIO();
		AddModuleTo(vmModuleSet);
	}

	private void Init(ImvsSdkDefine.IMVS_PROCESS_INFO pro)
	{
		if (this is VmProcedure vmProcedure)
		{
			InitBase();
			vmProcedure.Init(pro);
			InitIO();
		}
	}

	private void Init(ImvsSdkDefine.IMVS_MODULE_INFO module, ModelBase vmModuleSet = null)
	{
		moduleInfo = module;
		name = Hik.Util.StringUtil.UTF8GetString(module.strDisplayName);
		InitBase();
		InitIO();
		if (vmModuleSet != null)
		{
			AddModuleTo(vmModuleSet);
		}
		if (ServerSDKManager.serverSDKManager.mModuleManager.CheckUIParamExist(ID, "GUID"))
		{
			GUID = new Guid(UserData["GUID"]).ToString();
			return;
		}
		Guid guid = Guid.NewGuid();
		UserData["GUID"] = guid.ToByteArray();
		GUID = guid.ToString();
	}

	private void AddModuleTo(ModelBase set)
	{
		PreAddModuleTo(set);
		(set as IChildren).Children.Add(this);
	}

	internal void PreAddModuleTo(ModelBase set)
	{
		Parent = set;
		if (!IsGlobalModu)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.IsNeedExport())
			{
				object obj = new VmModuleDataInfo
				{
					strModuleFullName = FullName
				};
				string displayName = AppLocalizationService.GetLang("增加") + AppLocalizationService.GetLang("Lang_Modu") + ":" + FullName.Substring(name.LastIndexOf('.') + 1);
				Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(Import_Module, Delete_Module, obj as VmModuleDataInfo, Update_Module), displayName);
			}
		}
		LogHelper.Info("Add module:" + Name);
	}

	protected void InitBase()
	{
		IsActive = true;
		UserData.Parent = this;
		InnerUserData.Parent = this;
		Params.Parent = this;
		Params.TimeOut = 3000u;
		string strModuleName = StrModuleName;
		if (strModuleName != null)
		{
			Params.XmlPath = ((IVmModule)this).ModuleDir + "\\" + strModuleName + "AlgorithmTab.xml";
		}
		ParamSubManager = new VmParamSubManager(this);
	}

	internal virtual void UpdateContinusRunStatus(bool isRun)
	{
	}

	/// <summary>
	/// 订阅
	/// </summary>
	/// <param name="source">订阅方</param>
	/// <param name="target">被订阅方</param>
	internal virtual void Subscribe(VmIO source, VmIO target)
	{
		if (!IsSuitable(target.TypeName, source.TypeName))
		{
			return;
		}
		if (target.IsLeafNode && source.IsLeafNode)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO subInfo = GetSubInfo(source);
			ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO pubInfo = GetPubInfo(target, source.RelateIndex);
			ServerSDKManager.serverSDKManager.mModuleManager.SubscribeResult(subInfo, pubInfo);
			return;
		}
		if (source.Childs.Count == target.Childs.Count)
		{
			for (int i = 0; i < target.Childs.Count; i++)
			{
				source.Childs[i].RelateIO = target.Childs[i];
			}
			return;
		}
		string lang = AppLocalizationService.GetLang("SubscriptionsNotAligned");
		throw new Exception(lang);
	}

	/// <summary>
	/// 解订阅
	/// </summary>
	/// <param name="source">订阅方</param>
	/// <param name="target">被订阅方</param>
	internal virtual void UnSubscribe(VmIO source, VmIO target)
	{
		try
		{
			if (!IsSuitable(target.TypeName, source.TypeName))
			{
				return;
			}
			if (target.IsLeafNode && source.IsLeafNode)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO subInfo = GetSubInfo(source);
				ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO pubInfo = GetPubInfo(target, source.RelateIndex);
				ServerSDKManager.serverSDKManager.mModuleManager.UnSubscribeResult(subInfo, pubInfo);
			}
			else
			{
				if (source.Childs.Count != target.Childs.Count)
				{
					return;
				}
				for (int i = 0; i < target.Childs.Count; i++)
				{
					if (source.Childs[i].RelateIO == target.Childs[i])
					{
						source.Childs[i].RelateIO = null;
					}
				}
			}
		}
		catch (Exception)
		{
			LogHelper.Error("UnSubscribe error:" + source.Name + ":" + target.Name);
		}
	}

	/// <summary>
	/// 获取能够订阅该模块的所有模块，一个模块IO只可能被本层和下一层和父节点订阅
	/// 增加参数isGlobalModule全局变量模块可被所有模块订阅 2021-05-08 zrw
	/// </summary>
	/// <returns></returns>
	internal List<VmModule> GetSubScribeVisible(bool isGlobalModule = false)
	{
		if (!isGlobalModule)
		{
			IEnumerable<VmModule> enumerable = (Parent as VmModuleSet).Modules.Concat(new VmModule[1] { Parent as VmModule }).OfType<VmModule>();
			if (this is VmModuleSet vmModuleSet)
			{
				enumerable = enumerable.Concat(vmModuleSet.Modules);
			}
			return enumerable.ToList();
		}
		List<VmModule> list = new List<VmModule>();
		(Parent as VmModuleSet).GetAllModule(list);
		return list;
	}

	/// <summary>
	/// 获取被订阅io信息
	/// </summary>
	/// <returns></returns>
	private static ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO GetPubInfo(VmIO target, VmIO relateIndex)
	{
		ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO result = default;
		if (target.Root == null)
		{
			result.nPubModuleID = 990000u;
		}
		else
		{
			result.nPubModuleID = target.Root.ID;
		}
		result.strParamName = target.Name;
		if (relateIndex != null)
		{
			result.strIndexContent = relateIndex.Name;
			if (relateIndex is VmConstantIO)
			{
				result.nIsIndexConstant = 1u;
			}
			else
			{
				result.nIndexModuleID = relateIndex.Root.ID;
			}
		}
		else
		{
			result.nIsIndexConstant = 1u;
			result.strIndexContent = "All";
		}
		if (target is VmConstantIO)
		{
			result.nIsPubConstant = 1u;
			result.nPubModuleID = 0u;
		}
		return result;
	}

	/// <summary>
	/// 获取订阅IO信息
	/// </summary>
	/// <param name="source"></param>
	/// <returns></returns>
	private static ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO GetSubInfo(VmIO source)
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO
		{
			nSubModuleID = source.Root.ID,
			strParamName = source.Name
		};
	}

	/// <summary>
	/// 是否可订阅，如果主动订阅IO类型为string或者两者类型相同，返回true,否则返回false// 增加允许情况，主动订阅IO类型为float,被动订阅IO类型为int---20211214，暂时只有结果显示位置XY使用
	/// </summary>
	/// <param name="targetType">被动订阅IO类型</param>
	/// <param name="sourceType">主动订阅IO类型</param>
	/// <returns></returns>
	internal virtual bool IsSuitable(string targetType, string sourceType)
	{
		if (sourceType == "string" || targetType == sourceType || (sourceType == "float" && targetType == "int"))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 获取所有前序模块，不包括父模块
	/// </summary>
	private List<VmModule> GetAllPreModule(List<VmModule> ls = null)
	{
		if (ls == null)
		{
			ls = new List<VmModule>();
		}
		PreModules.ToList().ForEach((VmModule preModule) =>
		{
			if (!ls.Contains(preModule))
			{
				ls.Add(preModule);
				preModule.GetAllPreModule(ls);
			}
		});
		return ls;
	}

	void IVmModule.InitDynamicIO()
	{
		InitCurrentIO();
	}

	internal void InitCurrentIO()
	{
		if (!inputs_IsLoaded || !outputs_IsLoaded)
		{
			VmIOCollection inputs = Inputs;
			VmIOCollection outputs = Outputs;
		}
	}

	/// <summary>
	/// 解订阅前项
	/// </summary>
	internal void UnSubPreModule(List<VmModule> checkedModules)
	{
		if (checkedModules != null)
		{
			if (checkedModules.Contains(this))
			{
				return;
			}
			checkedModules.Add(this);
		}
		List<VmModule> preModules = GetAllPreModule();
		InitCurrentIO();
		if (this is VmModuleSet)
		{
			Inputs.ToList().ForEach((VmIO io) =>
			{
				if (io.RelateIO != null && "TRIGGER_STRING" != io.RelateIO.Name && !(io.RelateIO is VmConstantIO) && !preModules.Contains(io.RelateIO.Root))
				{
					VmModule vmModule = io.RelateIO.Root;
					if ((vmModule == null || vmModule.ID != 13000) && Parent != io.RelateIO.Root && !(io.RelateIO.Root is IVarModule) && this != io.RelateIO.Root)
					{
						io.RelateIO = null;
					}
				}
			});
			return;
		}
		allIos.Values.ToList().ForEach((VmIO io) =>
		{
			if (io.RelateIO != null && "TRIGGER_STRING" != io.RelateIO.Name && !(io.RelateIO is VmConstantIO) && !preModules.Contains(io.RelateIO.Root))
			{
				VmModule vmModule = io.RelateIO.Root;
				if (vmModule == null || vmModule.ID != 13000)
				{
					VmModule vmModule2 = io.RelateIO.Root;
					if (vmModule2 == null || vmModule2.ID >= 24000)
					{
						VmModule vmModule3 = io.RelateIO.Root;
						if (vmModule3 == null || vmModule3.ID <= 25999)
						{
							return;
						}
					}
					if (Parent != io.RelateIO.Root && this != io.RelateIO.Root)
					{
						io.RelateIO = null;
					}
				}
			}
		});
	}

	/// <summary>
	/// 解订阅后项
	/// </summary>
	/// <param name="module"></param>
	internal void UnSubNextModule(List<VmModule> checkedModules)
	{
		foreach (VmModule nextModule in NextModules)
		{
			if (!checkedModules.Contains(nextModule))
			{
				nextModule.UnSubModule(checkedModules);
			}
		}
	}

	/// <summary>
	/// 解订阅
	/// </summary>
	internal void UnSubModule(List<VmModule> checkedModules = null)
	{
		if (checkedModules == null)
		{
			checkedModules = new List<VmModule>();
		}
		UnSubPreModule(checkedModules);
		UnSubNextModule(checkedModules);
	}

	/// <summary>
	/// 模块已经存在的情况下,重新获取io参数，用于导入流程覆盖全局模块使用
	/// add by zrw 20210513
	/// </summary>
	protected virtual void ReloadModuleData()
	{
	}

	internal void ReloadModule()
	{
		ReloadModuleData();
	}

	/// <summary>
	/// 通知父节点，名称已修改
	/// </summary>
	private void NotifyNameChangedToParent(string oldName)
	{
		(Parent as VmModuleSet)?.ReFlashReadyInfoOfName(this, oldName);
	}

	/// <summary>
	/// 加载后序或者前序模块
	/// </summary>
	protected virtual void LoadNextAndPreModules()
	{
		List<VmModule> list = (Parent as VmModuleSet).Modules.Where((VmModule x) => !x.nextAndPreModules_IsLoaded).ToList();
		list.Add(this);
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = Enumerable.Count(list),
			anModuleId = new uint[2064]
		};
		int num = 0;
		foreach (VmModule item in list)
		{
			stModuleId.anModuleId[num] = item.ID;
			num++;
			item.nextAndPreModules_IsLoaded = true;
		}
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST multiModuleConnect = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleConnect(stModuleId);
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST iMVS_MODULE_CONNECT_INFO_LIST = multiModuleConnect;
		if (1 == 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO[] pstModuleConnectInfo = iMVS_MODULE_CONNECT_INFO_LIST.pstModuleConnectInfo;
		for (int num2 = 0; num2 < iMVS_MODULE_CONNECT_INFO_LIST.nNum; num2++)
		{
			ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO connectionInfo = pstModuleConnectInfo[num2];
			VmModule vmModule = list[num2];
			int j;
			for (j = 0; j < connectionInfo.nNextModuNum; j++)
			{
				VmModule vmModule2 = (Parent as VmModuleSet).Modules.FirstOrDefault((VmModule p) => p.ID == connectionInfo.anNextModuleId[j]);
				if (!vmModule._NextModules.Contains(vmModule2))
				{
					vmModule._NextModules.Add(vmModule2);
				}
				if (!vmModule2._PreModules.Contains(vmModule))
				{
					vmModule2._PreModules.Add(vmModule);
				}
			}
			vmModule._NextModules.CollectionChanged += vmModule.NextModules_CollectionChanged;
		}
	}

	/// <summary>
	/// 自动连接
	/// </summary>
	private void RefreshNextRelation(IVmModule source)
	{
		foreach (VmModule nextModule in NextModules)
		{
			nextModule.ReAutoLinkData(source);
		}
	}

	/// <summary>
	/// 自动订阅
	/// </summary>
	/// <param name="source"></param>
	/// <param name="needCheckPre">是否需要往前查</param>
	/// <param name="lowerlevel">降低要求的等级</param>
	private void AutoLinkData(IVmModule source, int lowerlevel = 0)
	{
		if (!(source is VmModule vmModule))
		{
			return;
		}
		bool flag = Parent == vmModule;
		VmIOCollection vmIOCollection = (flag ? vmModule.Inputs : vmModule.Outputs);
		Func<VmIO, bool> predicate = (VmIO p) => !p.IsLeafNode && (p.IsForce || p.IsPrefer) && !p.GetAllLeafIO().Any((VmIO pt) => pt.RelateIO != null) && p.AutoSubscribe;
		List<VmIO> list = (from p in vmIOCollection.GetCombinationIO()
			where p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther
			select p).ToList();
		IEnumerable<VmIO> enumerable = list.Where((VmIO p) => p.IsPrefer);
		IEnumerable<VmIO> enumerable2 = Inputs.Where(predicate);
		List<VmIO> list2 = enumerable2.ToList();
		if (enumerable.Count() > 0)
		{
			foreach (VmIO outIO in enumerable)
			{
				list2.AddRange(Inputs.Where((VmIO p) => p.TypeName == outIO.TypeName && p.RelateIO == null));
			}
		}
		foreach (VmIO io in list2)
		{
			if (io.AutoSubscribe)
			{
				VmIO vmIO;
				VmIO vmIO2;
				if (!string.IsNullOrEmpty(io.autoSubscribeName) && (vmIO = list.FirstOrDefault((VmIO p) => p.Name == io.autoSubscribeName)) != null)
				{
					list.Remove(vmIO);
					io.RelateIO = vmIO;
				}
				else if ((vmIO2 = list.FirstOrDefault((VmIO p) => p.TypeName == io.TypeName)) != null)
				{
					list.Remove(vmIO2);
					io.RelateIO = vmIO2;
				}
			}
		}
		Func<VmIO, bool> predicate2 = (VmIO p) => p.IsLeafNode && (p.IsForce || p.IsPrefer) && p.AutoSubscribe && p.RelateIO == null;
		IEnumerable<VmIO> enumerable3 = Inputs.Where(predicate2);
		list2 = enumerable3.ToList();
		if (list2.Count > 0)
		{
			list = vmIOCollection.Where((VmIO p) => p.IsLeafNode && p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther).ToList();
		}
		foreach (VmIO io2 in list2)
		{
			List<VmIO> list3 = list.Where((VmIO p) => p.TypeName == io2.TypeName).ToList();
			VmIO vmIO3;
			if ((vmIO3 = list3.FirstOrDefault((VmIO p) => p.Name == io2.Name || (lowerlevel == 1 && io2.IsForce))) != null)
			{
				list.Remove(vmIO3);
				list3.Remove(vmIO3);
				io2.RelateIO = vmIO3;
			}
		}
		Func<VmIO, bool> predicate3 = (VmIO p) => p.IsLeafNode && (p.IsForce || p.IsPrefer) && IsAngle(p) && p.AutoSubscribe && p.RelateIO == null;
		IEnumerable<VmIO> enumerable4 = Inputs.Where(predicate3);
		list2 = enumerable4.ToList();
		if (list2.Count > 0)
		{
			list = (from p in vmIOCollection.GetAllLeafIO()
				where p.IsLeafNode && IsAngle(p) && p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther
				select p).ToList();
		}
		foreach (VmIO item in list2)
		{
			VmIO vmIO4;
			if (item.AutoSubscribe && (vmIO4 = list.FirstOrDefault()) != null)
			{
				list.Remove(vmIO4);
				item.RelateIO = vmIO4;
			}
		}
		if (flag)
		{
			return;
		}
		list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
		if (Enumerable.Count(list2) > 0)
		{
			foreach (VmModule preModule in vmModule.PreModules)
			{
				AutoLinkData(preModule, lowerlevel);
				list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
				if (Enumerable.Count(list2) == 0)
				{
					break;
				}
			}
			if (Parent is IVmModuleSet vmModuleSet && Enumerable.Count(list2) != 0)
			{
				AutoLinkData(vmModuleSet as IVmModule, lowerlevel);
			}
		}
		if (lowerlevel == 0)
		{
			list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
			if (Enumerable.Count(list2) > 0)
			{
				AutoLinkData(vmModule, 1);
			}
		}
	}

	/// <summary>
	/// 判断参数是否为角度意义
	/// </summary>
	/// <returns></returns>
	private bool IsAngle(VmIO param)
	{
		if (param == null)
		{
			return false;
		}
		if (param.Name == "DetectAngle" || param.Name.Contains("Start") || param.Name.Contains("End") || param.Name.Contains("Extend") || param.Name.Contains("Line"))
		{
			return false;
		}
		if (param.Name.Contains("Angle"))
		{
			return true;
		}
		if (param.Name.Contains("angle"))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 创建模块
	/// </summary>
	/// <param name="vmModuleSet"></param>
	/// <param name="typeName"></param>
	/// <param name="SetNodeType"></param>
	/// <param name="mID"></param>
	protected virtual void CreateToModuleSet(ModelBase vmModuleSet, string typeName, uint SetNodeType, uint mID)
	{
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO stSyncAddModuInput = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeType = SetNodeType,
			nParentNodeID = mID
		};
		_StrModuleName = typeName ?? GetType().Name;
		string strModuleName = _StrModuleName;
		stSyncAddModuInput.strModuleDllName = Hik.Util.StringUtil.UTF8GetFixLenBytes(strModuleName, 64);
		string lang = AppLocalizationService.GetLang(strModuleName);
		stSyncAddModuInput.strDisplayName = Hik.Util.StringUtil.UTF8GetFixLenBytes(lang, 256);
		stSyncAddModuInput.nWaitTime = 5000u;
		Init(ServerSDKManager.serverSDKManager.mModuleManager.SyncAddOneModule(stSyncAddModuInput), vmModuleSet);
	}

	private bool InnerParseToBool(string value, string defaultValue = "true")
	{
		return bool.Parse(string.IsNullOrWhiteSpace(value) ? defaultValue : value);
	}

	private bool InnerAnalysisIOInfo(string subinfo, VmIO dynamicVmIO, string value)
	{
		switch (subinfo)
		{
		case "CanSubscribe":
			dynamicVmIO.CanSubscribeA = InnerParseToBool(value);
			break;
		case "IsPrefer":
			dynamicVmIO.IsPrefer = InnerParseToBool(value, "false");
			break;
		case "Visible":
			dynamicVmIO.Visible = InnerParseToBool(value);
			break;
		case "VisibleInResultTree":
			dynamicVmIO.VisibleInResultTree = InnerParseToBool(value);
			break;
		case "AutoSubscribeName":
			dynamicVmIO.autoSubscribeName = value;
			break;
		default:
			return false;
		}
		return true;
	}

	/// <summary>
	/// 解析IO信息
	/// </summary>
	/// <param name="info">sdk提供的IO信息相关结构体</param>
	/// <param name="vmIOCollection">父节点</param>
	protected void AnalysisIOInfo(ImvsSdkDefine.IMVS_MODULE_IO_INFO info, VmIOCollection vmIOCollection)
	{
		string name = Encoding.UTF8.GetString(info.szParamName).TrimEnd(default(char));
		VmIO vmIO = null;
		vmIO = ((!name.StartsWith("%") || !name.EndsWith("%")) ? new VmIO
		{
			Root = this,
			Parent = vmIOCollection.Parent
		} : new DynamicVmIO
		{
			Root = this,
			Parent = vmIOCollection.Parent,
			IsLoading = true
		});
		if (vmIOCollection.FirstOrDefault((VmIO p) => p.Name == name) != null)
		{
			return;
		}
		vmIO.Name = name;
		vmIOCollection.Add(vmIO);
		vmIO.typeName = Encoding.UTF8.GetString(info.szParamType).TrimEnd(default(char));
		char[] array = new char[0];
		string text = Encoding.UTF8.GetString(info.szExtraData).TrimEnd(default(char)).Trim();
		array = ((text.IndexOf(';') <= -1) ? new char[1] { ' ' } : new char[1] { ';' });
		string[] array2 = text.Trim(array).Split(array);
		if (info.nDataType == 1)
		{
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				int num2 = -1;
				if ((num2 = text2.IndexOf("=")) <= 0)
				{
					continue;
				}
				string text3 = text2.Substring(0, num2).Trim();
				string value = ((text2.Split('=').Count() == 2) ? text2.Split('=')[1] : string.Empty).Trim();
				if (!InnerAnalysisIOInfo(text3, vmIO, value))
				{
					switch (text3)
					{
					case "CustomVisible":
						vmIO.CustomVisibleA = InnerParseToBool(value);
						break;
					case "IsForce":
						vmIO.IsForce = InnerParseToBool(value, "false");
						break;
					case "IsPrivate":
						vmIO.IsPrivate = InnerParseToBool(value, "false");
						break;
					case "IsReturnRelateValue":
						vmIO.IsReturnRelateValue = InnerParseToBool(value);
						break;
					case "AllowAutoSubscribe":
						vmIO.AutoSubscribe = InnerParseToBool(value);
						break;
					case "AllowAutoSubscribeByOther":
						vmIO.AutoSubscribeByOther = InnerParseToBool(value);
						break;
					case "IsResultShow":
						vmIO.IsResultShow = InnerParseToBool(value, "false");
						break;
					}
				}
			}
		}
		else if (info.nDataType == 2)
		{
			string[] array4 = array2;
			foreach (string text4 in array4)
			{
				int num4 = -1;
				if ((num4 = text4.IndexOf("=")) > 0)
				{
					string subinfo = text4.Substring(0, num4).Trim();
					string value2 = ((text4.Split('=').Count() == 2) ? text4.Split('=')[1] : string.Empty).Trim();
					InnerAnalysisIOInfo(subinfo, vmIO, value2);
				}
			}
			int nNum = info.nNum;
			if (nNum > 0 && IntPtr.Zero != info.pstCombInfo)
			{
				for (int num5 = 0; num5 < nNum; num5++)
				{
					ImvsSdkDefine.IMVS_MODULE_IO_INFO info2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(info.pstCombInfo + num5 * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
					AnalysisIOInfo(info2, vmIO.Children);
				}
			}
		}
		if (vmIO is DynamicVmIO dynamicVmIO)
		{
			dynamicVmIO.IsLoading = false;
		}
	}

	/// <summary>
	/// 后继模块改变事件
	/// </summary>
	protected void NextModules_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		try
		{
			if (e.OldItems != null)
			{
				foreach (object oldItem in e.OldItems)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.DisConnectOneModule(ID, (oldItem as VmModule).ID);
					if (!IsGlobalModu && !(oldItem as VmModule).IsGlobalModu)
					{
						string displayName = AppLocalizationService.GetLang("Lang_Delet") + AppLocalizationService.GetLang("Lang_Connect") + ":" + FullName.Substring(name.LastIndexOf('.') + 1) + ", " + (oldItem as VmModule).FullName.Substring(name.LastIndexOf('.') + 1);
						Ioc.Get<IUnRedoService>()?.Register(new ConnectionUnRedoAction(DeleteConnection, AddConnection, new UnRedo_ConnectionData
						{
							SourceModuleFullName = FullName,
							TargetModuleFullName = (oldItem as VmModule).FullName
						}), displayName);
					}
					(oldItem as VmModule).PreModules.Remove(this);
					(oldItem as VmModule).UnSubModule();
					ModuleOperate(null);
				}
			}
			if (e.NewItems != null)
			{
				foreach (object newItem in e.NewItems)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.ConnectOneModule(ID, (newItem as VmModule).ID);
					if (!(newItem as VmModule).PreModules.Contains(this))
					{
						(newItem as VmModule).PreModules.Add(this);
					}
					ModuleOperate(null);
				}
			}
			if (e.Action == NotifyCollectionChangedAction.Add)
			{
				VmModule vmModule = (VmModule)e.NewItems[e.NewItems.Count - 1];
				if (!IsGlobalModu && !vmModule.IsGlobalModu)
				{
					string displayName2 = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("Lang_Connect") + ":" + FullName.Substring(name.LastIndexOf('.') + 1) + ", " + vmModule.FullName.Substring(name.LastIndexOf('.') + 1);
					Ioc.Get<IUnRedoService>()?.Register(new ConnectionUnRedoAction(AddConnection, DeleteConnection, new UnRedo_ConnectionData
					{
						SourceModuleFullName = FullName,
						TargetModuleFullName = vmModule.FullName
					}), displayName2);
				}
			}
		}
		catch (VmException ex)
		{
			LogHelper.Error(ex.errorMessage);
			throw ex;
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message);
		}
	}

	/// <summary>
	/// 移除所有模块
	/// </summary>
	protected void RemoveFromAllModules()
	{
		VmSolution.Instance.AllModules.TryRemove(ID, out var _);
		if (!(this is VmModuleSet vmModuleSet))
		{
			return;
		}
		foreach (VmModule module in vmModuleSet.Modules)
		{
			module.RemoveFromAllModules();
		}
	}

	protected void GetAllModulesIDFroVar(ref Dictionary<uint, List<uint?>> nModuleIDList)
	{
		if (nModuleIDList == null)
		{
			nModuleIDList = new Dictionary<uint, List<uint?>>();
		}
		if (this is VmModuleSet vmModuleSet)
		{
			if (Parent != null && Parent is VmModuleSet vmModuleSet2 && nModuleIDList.ContainsKey(vmModuleSet2.ID))
			{
				nModuleIDList[vmModuleSet2.ID].Add(ID);
			}
			if (!nModuleIDList.ContainsKey(ID))
			{
				nModuleIDList.Add(ID, new List<uint?>());
			}
			nModuleIDList[ID].Add(((IVmModuleSet)vmModuleSet).LocalVariablModule?.ID);
			{
				foreach (VmModule module in vmModuleSet.Modules)
				{
					module.GetAllModulesIDFroVar(ref nModuleIDList);
				}
				return;
			}
		}
		if (Parent != null && Parent is IVmModule vmModule && nModuleIDList.ContainsKey(vmModule.ID))
		{
			nModuleIDList[vmModule.ID].Add(ID);
		}
	}

	/// <summary>
	/// 向上汇报模块状态
	/// </summary>
	internal void NotifyReadyStateToParent()
	{
		(Parent as VmModuleSet)?.ReFlashReadyState(this);
	}

	/// <summary>
	/// 同步创建流程
	/// </summary>
	/// <returns></returns>
	internal ImvsSdkDefine.IMVS_PROCESS_INFO CreateToProcessInfo()
	{
		return ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process"));
	}

	/// <summary>
	/// 主动获取模块结果
	/// </summary>
	internal virtual void RefreshResult()
	{
		if (Root == null)
		{
			return;
		}
		if (Root.ExecuteCount == 0 && (IsRunOK.HasValue || VmSolution.IsTakeOver))
		{
			Root.UpdateProcedureExecuteCount();
		}
		if (IsForbidden || ExecuteCount >= Root.ExecuteCount)
		{
			return;
		}
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST_Class iMVS_QUERY_MODULE_RES_INFO_LIST_Class = null;
		try
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleRecentlyResult(ID, Root.ExecuteCount);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST_Class == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX[] array = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.pastModuResultList();
			uint nExecuteCount = Root.ExecuteCount;
			if (!((IVmSolution)VmSolution.Instance).IsClearLastExecuteResult && iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum > 0)
			{
				nExecuteCount = array[0].nExecuteCount;
			}
			if (nExecuteCount != ExecuteCount)
			{
				int num = 0;
				for (int num2 = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum - 1; num2 >= 0; num2--)
				{
					if (array[num2].nExecuteCount == nExecuteCount && (array[num2].bIsSelfExecute != 1 || num2 == 0))
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(array[num2]);
						VmSolution.MModuleManager_OnModuleResultCallBack(ref result, isCallBack: false);
						num++;
					}
				}
				if (num > 1)
				{
					List<VmIO> list = Outputs.leafIOsWithoutTimeStamp.Values.ToList();
					foreach (VmIO item in list)
					{
						if (!item.RaiseValueChanged)
						{
							item.RaiseValueChanged = true;
							if (item.GetCurValueCount() > 0)
							{
								item.InvokeValueChangedEvent();
							}
						}
					}
				}
			}
			ExecuteCount = Root.ExecuteCount;
			Inputs.SetExecuteCount(Root.ExecuteCount);
			Outputs.SetExecuteCount(Root.ExecuteCount);
		}
		catch (VmException ex)
		{
			LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
		finally
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class?.Release();
		}
	}

	private void DeleteModuleParamBind(VmModule delModu, VmModule curModu)
	{
		if (delModu == null || curModu == null || curModu.NextModules == null || curModu.NextModules.Count <= 0)
		{
			return;
		}
		foreach (VmModule modu in curModu.NextModules)
		{
			if (modu.Params.Data is IUpdateItemRoot updateItemRoot)
			{
				Expression<Action<object>> expression = (object obj) => modu.RegisterSubParamFunc(obj);
				updateItemRoot.DeleteRunParamBind(delModu, modu, expression);
			}
			DeleteModuleParamBind(delModu, modu);
		}
	}

	/// <summary>
	/// 删除模块
	/// </summary>
	protected virtual void CloseModuleInterface()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.CloseOneModule(ID);
	}

	/// <summary>
	/// 通用释放
	/// </summary>
	protected void CommonDispose()
	{
		for (int num = NextModules.Count - 1; num >= 0; num--)
		{
			NextModules.RemoveAt(num);
		}
		if (Parent is VmModuleSet vmModuleSet)
		{
			vmModuleSet.UnSubInnerModule(this);
		}
		for (int num2 = Inputs.Count - 1; num2 >= 0; num2--)
		{
			Inputs[num2].Dispose();
		}
		for (int num3 = Outputs.Count - 1; num3 >= 0; num3--)
		{
			Outputs[num3].Dispose();
		}
	}

	/// <summary>
	/// 复制粘贴后操作
	/// </summary>
	protected virtual void PasteFinish(VmModule oldMode, object moduMap)
	{
	}

	internal void ToPasteFinish(VmModule oldMode, object moduMap)
	{
		PasteFinish(oldMode, moduMap);
	}

	internal void ModulePasteFinish(object moduMap)
	{
		if (moduMap != null)
		{
			Dictionary<object, object> source = moduMap as Dictionary<object, object>;
			object key = source.Where((KeyValuePair<object, object> p) => p.Value == this).FirstOrDefault().Key;
			if (key != null)
			{
				PasteFinish((VmModule)key, moduMap);
			}
		}
	}

	/// <summary>
	/// 复制粘贴
	/// </summary>
	protected virtual void Paste(VmModule oldMode, object moduMap)
	{
	}

	internal void ToPaste(VmModule oldMode, object moduMap)
	{
		Paste(oldMode, moduMap);
	}

	/// <summary>
	/// 模块粘贴
	/// </summary>
	internal void ModulePaste(object moduMap)
	{
		if (moduMap == null)
		{
			return;
		}
		Dictionary<object, object> dictionary = moduMap as Dictionary<object, object>;
		object key = dictionary.Where((KeyValuePair<object, object> p) => p.Value == this).FirstOrDefault().Key;
		if (key == null)
		{
			return;
		}
		VmModule vmModule = key as VmModule;
		foreach (VmModule oldSource in vmModule.PreModules)
		{
			object value = dictionary.Where((KeyValuePair<object, object> p) => p.Key == oldSource).FirstOrDefault().Value;
			if (value == null)
			{
				if (oldSource.Parent == Parent && oldSource.SpModuleCheck(false))
				{
					int num = 2;
					byte[] array = oldSource.UserData["SourceIndex" + vmModule.Name];
					if (array != null)
					{
						num = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
					}
					oldSource.UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num);
					int num2 = 0;
					byte[] array2 = oldSource.UserData["TargetIndex" + vmModule.Name];
					if (array2 != null)
					{
						num2 = ExternalCallHelper.BytesToStruct<int>(array2, 0, array2.Length);
					}
					oldSource.UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num2);
					if (!oldSource.NextModules.Contains(this))
					{
						oldSource.NextModules.Add(this);
					}
				}
			}
			else
			{
				int num3 = 2;
				byte[] array3 = oldSource.UserData["SourceIndex" + vmModule.Name];
				if (array3 != null)
				{
					num3 = ExternalCallHelper.BytesToStruct<int>(array3, 0, array3.Length);
				}
				(value as VmModule).UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num3);
				int num4 = 0;
				byte[] array4 = oldSource.UserData["TargetIndex" + vmModule.Name];
				if (array4 != null)
				{
					num4 = ExternalCallHelper.BytesToStruct<int>(array4, 0, array4.Length);
				}
				(value as VmModule).UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num4);
				if (!(value as VmModule).NextModules.Contains(this))
				{
					(value as VmModule).NextModules.Add(this);
				}
			}
		}
		Expression<Func<object>> oldValue = () => GetAllUserData();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_USERDATA";
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData.UserData_Redo, UserData.UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = FullName,
			IsAllUserData = true,
			PropertyKey = "ALL_USERDATA",
			OldValue = oldValue,
			NewValue = null
		}, UserData.UserData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => UserData.CanRegisterUserData(builder, operation));
		object moduleAllParams = GetModuleAllParams();
		string displayName2 = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("Tab_Params");
		Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
		{
			ModuleFullName = FullName,
			OldParamList = moduleAllParams,
			NewParamList = null
		}, IsGression), displayName2);
		if (IsContainsModel)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.IsNeedCache())
			{
				byte[] oldModel = null;
				try
				{
					oldModel = GetModel();
				}
				catch
				{
				}
				string displayName3 = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("模型");
				Ioc.Get<IUnRedoService>()?.Register(new ModelUnRedoOperation(Model_Redo, Model_Undo, Model_Update, new UnRedo_ModelData
				{
					ModuleFullName = FullName,
					OldModel = oldModel,
					NewModel = null
				}), displayName3);
			}
		}
		if (IsForbidden)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.EnableModule(ID, 0u);
			string text = string.Format("{0}:{1}, {2}", AppLocalizationService.GetLang("Lang_Forbidden"), Name, true);
			Ioc.Get<IUnRedoService>()?.Register(new ForbidSetUnRedoOperation(SetNewForbid, SetOldForbid, new UnRedo_ForbidData(FullName, oldValue: false, newValue: true)), displayName2);
		}
		IList<VmIO> list = new List<VmIO>();
		List<VmModule> frontParamItems = GetFrontParamItems();
		foreach (VmIO input in vmModule.Inputs)
		{
			if (input.RelateIO?.Root?.IsGlobalModu ?? false)
			{
				list.Add(input);
				continue;
			}
			VmModule vmModule2 = input.RelateIO?.Root;
			if (vmModule2 == null)
			{
				list.Add(input);
				continue;
			}
			if ((MathHelper.IsNumber(input.SubscriptionInfo) || MathHelper.IsConst(input.SubscriptionInfo)) && input.SubscriptionInfo != "TRIGGER_STRING" && input.SubscriptionInfo != "TRIGGER_STRING[]")
			{
				list.Add(input);
				continue;
			}
			if (!frontParamItems.Contains(vmModule2))
			{
				Dictionary<object, object>.KeyCollection keys = dictionary.Keys;
				if (keys == null || !keys.Contains(vmModule2) || !frontParamItems.Contains(dictionary[vmModule2]))
				{
					list.Add(input);
					continue;
				}
			}
			if (input.RelateIO?.Root != Parent || Parent == vmModule.Parent)
			{
				list.Add(input);
			}
		}
		PasteIO(list, Inputs, dictionary);
		PasteIO(vmModule.Outputs, Outputs, dictionary);
		if (!(this is IMVSGroup))
		{
			ReflashReadyStateToServer();
		}
		if (vmModule.Params.Data != null)
		{
			(vmModule.Params.Data as IUpdateItemRoot)?.UpdateRunParamBind(FullName, dictionary);
		}
		Paste(vmModule, dictionary);
		if (VmSolution.Instance[((IVmFullPath)this).FullPath + ".[Display]"] is IVmExternPath vmExternPath)
		{
			vmExternPath.PasteNode(dictionary);
		}
	}

	private void SetOldForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as IVmModule).IsForbidden = data.OldValue;
		}
	}

	private void SetNewForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as IVmModule).IsForbidden = data.NewValue;
		}
	}

	/// <summary>
	/// 模块导出
	/// </summary>
	protected internal virtual object Export()
	{
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO? moduleExportData = ServerSDKManager.serverSDKManager.mModuleManager.GetModuleExportData(ID, Name);
		if (moduleExportData.HasValue)
		{
			VmModuleDataInfo vmModuleDataInfo = new VmModuleDataInfo();
			if (Parent is VmSolution)
			{
				vmModuleDataInfo.nParentNodeID = 10999u;
				vmModuleDataInfo.strParentName = "VmSolution";
			}
			else
			{
				vmModuleDataInfo.nParentNodeID = (Parent as VmModule).ID;
				vmModuleDataInfo.strParentName = (Parent as VmModule).Name;
			}
			vmModuleDataInfo.nModuleID = ID;
			vmModuleDataInfo.strModuleFullName = FullName;
			vmModuleDataInfo.strModuDisplayName = Name;
			vmModuleDataInfo.strModuTypeName = StrModuleName;
			vmModuleDataInfo.nWaitTime = 5000u;
			vmModuleDataInfo.pData = moduleExportData.Value.pData;
			vmModuleDataInfo.nDataLen = moduleExportData.Value.nDataLen;
			return vmModuleDataInfo;
		}
		return null;
	}

	/// <summary>
	/// 设置模块状态
	/// </summary>
	/// <param name="info"></param>
	internal void SetModuleState(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO info)
	{
		switch (info.nModuProcessStatus)
		{
		case 0u:
		case 5u:
			IsRunOK = info.nModuleStatus == 1;
			break;
		case 1u:
			IsRunOK = false;
			break;
		case 2u:
		case 3u:
			IsRunOK = null;
			break;
		}
		AlgorithmTime = info.fAlgorithmTime;
		ModuleTime = info.fModuleTime;
		ProcessTime = info.fProcessTime;
	}

	/// <summary>
	/// 连线更改时操作
	/// </summary>
	protected internal virtual void ModuleOperate(object objPram)
	{
	}

	/// <summary>
	/// 复制粘贴前模块检验
	/// </summary>
	/// <param name="objParam"></param>
	/// <returns></returns>
	protected internal virtual bool SpModuleCheck(object objParam)
	{
		return true;
	}

	/// <summary>
	/// 解除模块输出与全局变量的绑定关系
	/// </summary>
	protected void ClearVarBindResultRelation(Dictionary<uint, List<uint?>> nModuleIdList)
	{
		VmModule vmModule = VmSolution.Instance.Modules.FirstOrDefault((VmModule x) => x.ID == 13000);
		if (vmModule != null)
		{
			List<uint?> list = new List<uint?>();
			foreach (KeyValuePair<uint, List<uint?>> nModuleId in nModuleIdList)
			{
				list.Add(nModuleId.Key);
				list.AddRange(nModuleId.Value);
			}
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindAllVarParam(13000u, list);
		}
		foreach (KeyValuePair<uint, List<uint?>> nModuleId2 in nModuleIdList)
		{
			uint num = 0u;
			if (nModuleId2.Value.Count > 0 && nModuleId2.Value[0].HasValue)
			{
				num = nModuleId2.Value[0].Value;
				if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)num))
				{
					List<uint?> list2 = new List<uint?>();
					list2.Add(nModuleId2.Key);
					list2.AddRange(nModuleId2.Value);
					ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindAllVarParam(num, list2);
				}
			}
		}
	}

	internal object GetModuleAllSubscribe()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = 1,
			anModuleId = new uint[2064]
		};
		stModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST multiModuleSubscribe = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleSubscribe(stModuleId);
		return multiModuleSubscribe.Clone();
	}

	internal object GetModuleAllParams()
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetParamList(ID).Value;
		return value;
	}

	private void ClearAllSubscribe()
	{
		foreach (VmIO input in Inputs)
		{
			input.ClearSubscribe();
		}
	}

	internal void SetAllSubscribe(object subList)
	{
		if (this is VmProcedure vmProcedure)
		{
			ClearAllSubscribe();
			if (subList is ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST procedureRelateIO)
			{
				vmProcedure.SetProcedureRelateIO(procedureRelateIO);
			}
			return;
		}
		ClearAllSubscribe();
		if (!(subList is ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST))
		{
			return;
		}
		Dictionary<VmIO, VmIO> dictionary = new Dictionary<VmIO, VmIO>();
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
		for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			string text = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			VmModule vmModule = (Parent as VmModuleSet).Modules.FirstOrDefault((VmModule p) => p.ID == subScribeInfo.nPubModuleID);
			if (vmModule == null && Parent is IMVSGroup iMVSGroup && iMVSGroup.ID == subScribeInfo.nPubModuleID)
			{
				vmModule = iMVSGroup;
			}
			if (vmModule == null && this is IMVSGroup)
			{
				vmModule = (this as VmModuleSet).Modules.FirstOrDefault((VmModule p) => p.ID == subScribeInfo.nPubModuleID);
			}
			if (vmModule == null && subScribeInfo.nPubModuleID >= 10000)
			{
				vmModule = VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == subScribeInfo.nPubModuleID);
			}
			VmIO leafIO = GetLeafIO(text);
			VmIO vmIO = null;
			if (subScribeInfo.nIsPubConstant == 1)
			{
				VmConstantIO relateIO = new VmConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.RelateIO = relateIO;
			}
			else if (vmModule == null && text2.Contains("TRIGGER_STRING"))
			{
				VmIO relateIO2 = new VmIO
				{
					Name = "TRIGGER_STRING",
					TypeName = "string"
				};
				leafIO.RelateIO = relateIO2;
			}
			else
			{
				vmIO = vmModule.GetLeafIO(text2);
				VmIO combinRoot = leafIO.CombinRoot;
				VmIO combinRoot2 = vmIO.CombinRoot;
				leafIO.RelateIO = vmIO;
			}
		}
		foreach (KeyValuePair<VmIO, VmIO> item in dictionary)
		{
			item.Key.RelateIO = item.Value;
		}
	}

	internal void SetAllParams(object paramList)
	{
		if (paramList is ImvsSdkDefine.IMVS_MODULE_PARAM_LIST stParamList && true && stParamList.nParamNum != 0)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetParamList(ID, stParamList);
			if (this is IMVSGroup)
			{
				OnPropertyChanged("IsEnableLoop");
			}
		}
	}

	internal void SetUserData(string property, object value, bool isEnd)
	{
		if (property == "ALL_USERDATA")
		{
			if (this is VmProcedure)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.DeleteAllUIParamValue(ID);
				ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST iMVS_UI_OBJECT_PARAM_INFO_LIST = (ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST)value;
				if (iMVS_UI_OBJECT_PARAM_INFO_LIST == null)
				{
					return;
				}
				ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO[] array = iMVS_UI_OBJECT_PARAM_INFO_LIST.pUIObjParamInfo();
				for (int i = 0; i < iMVS_UI_OBJECT_PARAM_INFO_LIST.nParamNum; i++)
				{
					string text = Hik.Util.StringUtil.UTF8GetString(array[i].strParamName);
					if (!(text == "IsForbidden"))
					{
						if (array[i].pData == null)
						{
							UserData[text] = null;
						}
						else
						{
							UserData[text] = array[i].pData;
						}
					}
				}
				try
				{
					ReloadFuncChild(this)?.UpdateRootItem(property);
				}
				catch
				{
				}
				OnPropertyChanged("Position");
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(ID, "");
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
			ServerSDKManager.serverSDKManager.mModuleManager.DeleteAllUIParamValue(ID);
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST iMVS_UI_OBJECT_PARAM_INFO_LIST2 = (ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST)value;
			if (iMVS_UI_OBJECT_PARAM_INFO_LIST2 == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO[] array2 = iMVS_UI_OBJECT_PARAM_INFO_LIST2.pUIObjParamInfo();
			for (int j = 0; j < iMVS_UI_OBJECT_PARAM_INFO_LIST2.nParamNum; j++)
			{
				string key = Hik.Util.StringUtil.UTF8GetString(array2[j].strParamName);
				if (array2[j].pData == null)
				{
					UserData[key] = null;
				}
				else
				{
					UserData[key] = array2[j].pData;
				}
			}
			try
			{
				ReloadFunc(this)?.UpdateRootItem(property);
			}
			catch
			{
			}
			Position = null;
			OnPropertyChanged("Position");
			return;
		}
		UserData[property] = (byte[])value;
		if (property.Contains("TargetIndex"))
		{
			string text2 = property.Substring("TargetIndex".Length);
			string sub = FullName.Substring(0, FullName.LastIndexOf('.') + 1) + text2;
			((VmModule)VmSolution.Instance[sub])?.OnPropertyChanged("TargetIndex");
		}
		else if (property.Contains("SourceIndex"))
		{
			string text3 = property.Substring("SourceIndex".Length);
			string sub2 = FullName.Substring(0, FullName.LastIndexOf('.') + 1) + text3;
			((VmModule)VmSolution.Instance[sub2])?.OnPropertyChanged("SourceIndex");
		}
		else if (property.Contains("[ParamRoot]"))
		{
			if (isEnd && ExternPathStartNodes.ContainsKey("[Display]"))
			{
				ReloadFunc(this)?.UpdateRootItem(property);
			}
		}
		else if (property.Contains("Position"))
		{
			Position = null;
			OnPropertyChanged("Position");
		}
		else if (property.Contains("IsForbidden"))
		{
			if (value != null)
			{
				byte[] array3 = (byte[])value;
				IsForbidden = ExternalCallHelper.BytesToStruct<bool>(array3, 0, array3.Length);
			}
		}
		else
		{
			OnPropertyChanged(property);
		}
	}

	internal void RecoverSubscribe(ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST m_list)
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = m_list.pstSubscribeInfo();
		for (int i = 0; i < m_list.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			List<VmModule> subScribeVisible = GetSubScribeVisible();
			VmModule vmModule = subScribeVisible.Single((VmModule p) => p.ID == subScribeInfo.nSubModuleID);
			string text = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			string text3 = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strIndex);
			uint nIndexModuleID = subScribeInfo.nIndexModuleID;
			uint nIsIndexConstant = subScribeInfo.nIsIndexConstant;
			VmIO leafIO = GetLeafIO(text2);
			VmModule vmModule2 = VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == 13000);
			if (vmModule2 != null)
			{
				subScribeVisible.Add(vmModule2);
			}
			VmIO vmIO = null;
			vmIO = vmModule.GetLeafIO(text);
			if (vmIO != null)
			{
				if (vmIO.RelateIO != null)
				{
					continue;
				}
				vmIO.RelateIO = leafIO;
			}
			if (string.IsNullOrEmpty(text3) || !(text3 != "All"))
			{
				continue;
			}
			if (nIsIndexConstant == 1)
			{
				VmConstantIO vmIO2 = new VmConstantIO
				{
					Name = text3
				};
				vmIO.InitRelateIndexIO(vmIO2);
				continue;
			}
			VmModule vmModule3 = subScribeVisible.FirstOrDefault((VmModule p) => p.ID == nIndexModuleID);
			VmIO leafIO2 = vmModule3.GetLeafIO(text3);
			if (leafIO2 == null && vmModule3.ID == 13000)
			{
				vmModule3.InitGlobalIo();
				leafIO2 = vmModule3.GetLeafIO(text3);
			}
			vmIO.InitRelateIndexIO(leafIO2);
		}
	}

	/// <summary>
	/// io初始化
	/// </summary>
	protected internal virtual void InitIO()
	{
		string[] array = fTimeStamp;
		foreach (string text in array)
		{
			if (_Outputs.GetIO(text) == null)
			{
				VmIO item = new VmIO
				{
					Name = text,
					Root = this,
					Parent = this,
					TypeName = "float",
					CustomVisibleA = false,
					CanSubscribeA = false,
					Visible = false,
					VisibleInResultTree = false
				};
				_Outputs.Add(item);
			}
		}
	}

	protected internal virtual int InitOutputDynamicIO()
	{
		int result = 0;
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduOutputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(ID);
			if (moduOutputIOInfo != null)
			{
				InitDynamicIO(moduOutputIOInfo, _Outputs);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get output IO fail:{ex.Message},ID={ID}.");
			LogHelper.Error(ex.ToString());
			if (ex.InnerException != null)
			{
				LogHelper.Error($"Get output IO fail:{ex.InnerException.Message},ID={ID}.");
			}
			result = 1;
		}
		Outputs.OfType<DynamicVmIO>().ToList().ForEach((DynamicVmIO p) =>
		{
			p.SetIsReturnRelateValueProperty(value: false);
		});
		return result;
	}

	protected internal virtual int InitInputDynamicIO()
	{
		int result = 0;
		try
		{
			if (!(this is VmSolution))
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduInputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(ID);
				if (moduInputIOInfo != null)
				{
					InitDynamicIO(moduInputIOInfo, _Inputs);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get input IO fail:{ex.Message},ID={ID}.");
			LogHelper.Error(ex.ToString());
			if (ex.InnerException != null)
			{
				LogHelper.Error($"Get input IO fail:{ex.InnerException.Message},ID={ID}.");
			}
			result = 1;
		}
		return result;
	}

	/// <summary>
	/// 动态io初始化
	/// </summary>
	protected internal virtual void InitDynamicIO()
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduInputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(ID);
			if (moduInputIOInfo != null)
			{
				InitDynamicIO(moduInputIOInfo, _Inputs);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get input IO fail:{ex.Message},ID={ID}.");
		}
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduOutputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(ID);
			if (moduOutputIOInfo != null)
			{
				InitDynamicIO(moduOutputIOInfo, _Outputs);
			}
		}
		catch (Exception ex2)
		{
			LogHelper.Error($"Get output IO fail:{ex2.Message},ID={ID}.");
		}
		_Outputs.OfType<DynamicVmIO>().ToList().ForEach((DynamicVmIO p) =>
		{
			p.SetIsReturnRelateValueProperty(value: false);
		});
	}

	/// <summary>
	/// 重建叶子IO字典（内部使用）
	/// </summary>
	void IVmModule.RebuildLeafIODictionary()
	{
		if (this is IVmModuleSet)
		{
			leafIOs = leafIOs.ToList().ToDictionary((KeyValuePair<int, VmIO> p) => p.Key, (KeyValuePair<int, VmIO> p) => p.Value);
			leafIOsWithoutTimeStamp = leafIOsWithoutTimeStamp.ToList().ToDictionary((KeyValuePair<int, VmIO> p) => p.Key, (KeyValuePair<int, VmIO> p) => p.Value);
		}
		else
		{
			Outputs.leafIOs = Outputs.leafIOs.ToList().ToDictionary((KeyValuePair<int, VmIO> p) => p.Key, (KeyValuePair<int, VmIO> p) => p.Value);
			Outputs.leafIOsWithoutTimeStamp = Outputs.leafIOsWithoutTimeStamp.ToList().ToDictionary((KeyValuePair<int, VmIO> p) => p.Key, (KeyValuePair<int, VmIO> p) => p.Value);
		}
	}

	/// <summary>
	/// 添加io
	/// </summary>
	/// <param name="allIO"></param>
	internal void AddAllIO(VmIO allIO)
	{
		allIos.Add(allIO.Name.GetHashCode(), allIO);
		allIO.PropertyChanged += AllIO_PropertyChanged;
	}

	/// <summary>
	/// 移除io
	/// </summary>
	/// <param name="allIO"></param>
	internal void RemoveAllIO(VmIO allIO)
	{
		allIos.Remove(allIO.Name.GetHashCode());
		allIO.PropertyChanged -= AllIO_PropertyChanged;
	}

	/// <summary>
	/// io变化事件
	/// </summary>
	private void AllIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			KeyValuePair<int, VmIO> keyValuePair = allIos.First((KeyValuePair<int, VmIO> p) => p.Value == sender);
			int key = keyValuePair.Key;
			string text = keyValuePair.Value.Name;
			int hashCode = text.GetHashCode();
			allIos.Remove(key);
			allIos.Add(hashCode, keyValuePair.Value);
			if (leafIOsWithoutTimeStamp.TryGetValue(key, out var _))
			{
				leafIOsWithoutTimeStamp.Remove(key);
				leafIOsWithoutTimeStamp.Add(hashCode, keyValuePair.Value);
			}
			if (leafIOs.TryGetValue(key, out var _))
			{
				leafIOs.Remove(key);
				leafIOs.Add(hashCode, keyValuePair.Value);
			}
		}
	}

	internal void AddLeafIO(VmIO leafIO)
	{
		if (!leafIOs.ContainsKey(leafIO.Name.GetHashCode()))
		{
			leafIOs.Add(leafIO.Name.GetHashCode(), leafIO);
			if (!fTimeStamp.Contains(leafIO.Name))
			{
				leafIOsWithoutTimeStamp.Add(leafIO.Name.GetHashCode(), leafIO);
			}
		}
	}

	internal void RemoveLeafIO(VmIO leafIO)
	{
		leafIOs.Remove(leafIO.Name.GetHashCode());
		if (!fTimeStamp.Contains(leafIO.Name))
		{
			leafIOsWithoutTimeStamp.Remove(leafIO.Name.GetHashCode());
		}
	}

	internal virtual void InitDynamicIO(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST list, VmIOCollection vmIOCollection)
	{
		if (list != null && list.nNum != 0)
		{
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO info = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(list.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				AnalysisIOInfo(info, vmIOCollection);
			}
		}
	}

	private void RemoveDynamicIO(VmIOCollection vmIOCollection)
	{
		for (int num = vmIOCollection.Count; num > 0; num--)
		{
			if (vmIOCollection[num - 1] is DynamicVmIO dynamicVmIO)
			{
				dynamicVmIO.RemoveSelf();
			}
		}
	}

	internal void RemoveDynamicIn()
	{
		RemoveDynamicIO(Inputs);
	}

	internal void RemoveDynamicOut()
	{
		RemoveDynamicIO(Outputs);
	}

	private VmIO GetInput(string name)
	{
		return Inputs[name];
	}

	private VmIO GetOutput(string name)
	{
		return Outputs[name];
	}

	/// <summary>
	/// 复制粘贴io数据
	/// </summary>
	internal void PasteIO(IList<VmIO> oldIo, IList<VmIO> newIo, Dictionary<object, object> modu_map)
	{
		foreach (VmIO oldIoChild in oldIo)
		{
			VmIO vmIO = newIo.FirstOrDefault((VmIO p) => p.Name == oldIoChild.Name);
			if (vmIO == null)
			{
				continue;
			}
			if (oldIoChild.RelateIO != null)
			{
				if (oldIoChild.RelateIO is VmConstantIO)
				{
					VmConstantIO relateIO = new VmConstantIO
					{
						Name = oldIoChild.RelateIO.Name,
						TypeName = oldIoChild.RelateIO.TypeName,
						Root = vmIO.Root
					};
					vmIO.RelateIO = relateIO;
					continue;
				}
				VmModule vmModule = oldIoChild.RelateIO.Root;
				if (vmModule != null && vmModule.ID == 13000)
				{
					vmIO.RelateIO = oldIoChild.RelateIO;
					continue;
				}
				object value = modu_map.Where((KeyValuePair<object, object> p) => p.Key == oldIoChild.RelateIO.Root).FirstOrDefault().Value;
				if (value == null)
				{
					if (oldIoChild.RelateIO.Name.Contains("TRIGGER_STRING"))
					{
						VmIO relateIO2 = new VmIO
						{
							Name = "TRIGGER_STRING",
							TypeName = "string"
						};
						vmIO.RelateIO = relateIO2;
					}
					else if (oldIoChild.RelateIO.Root.Parent == oldIoChild.Root)
					{
						string fullName = oldIoChild.RelateIO.FullName;
						string text = fullName.Substring(fullName.LastIndexOf(oldIoChild.RelateIO.Root.Name));
						string sub = FullName + "." + text;
						VmIO vmIO2 = (VmIO)VmSolution.Instance[sub];
						if (vmIO2 != null)
						{
							vmIO.RelateIO = vmIO2;
						}
					}
					else if (oldIoChild.RelateIO.Root.Parent == vmIO.Root.Parent)
					{
						if (oldIoChild.RelateIO.Root != oldIoChild.Root.Parent)
						{
							vmIO.RelateIO = oldIoChild.RelateIO;
							vmIO.RelateIndex = oldIoChild.RelateIndex;
						}
					}
					else if (oldIoChild.RelateIO.Root == vmIO.Root.Parent)
					{
						vmIO.RelateIO = oldIoChild.RelateIO;
						vmIO.RelateIndex = oldIoChild.RelateIndex;
					}
				}
				else
				{
					vmIO.RelateIO = (value as VmModule).GetIO(oldIoChild.RelateIO.Name);
					if (oldIoChild.RelateIndex == null)
					{
						vmIO.RelateIndex = null;
					}
					else if (oldIoChild.RelateIndex is VmConstantIO)
					{
						VmConstantIO relateIndex = new VmConstantIO
						{
							Name = oldIoChild.RelateIndex.Name,
							TypeName = oldIoChild.RelateIndex.TypeName
						};
						vmIO.RelateIndex = relateIndex;
					}
					else
					{
						vmIO.RelateIndex = (value as VmModule).GetIO(oldIoChild.RelateIndex.Name);
					}
				}
			}
			else
			{
				PasteIO(oldIoChild.Childs, vmIO.Childs, modu_map);
			}
		}
		relateIO_IsLoaded = true;
	}

	internal VmIO GetLeafIO(string name)
	{
		VmIO leafIO = Outputs.GetLeafIO(name);
		if (leafIO == null)
		{
			leafIO = Inputs.GetLeafIO(name);
		}
		return leafIO;
	}

	private VmIO GetIoByPath(string str)
	{
		if (string.IsNullOrEmpty(str) || !str.Contains('.'))
		{
			return null;
		}
		int num = str.IndexOf(' ', 0);
		if (num < 0)
		{
			return null;
		}
		string s = str.Substring(0, num);
		int result = -1;
		if (!int.TryParse(s, out result))
		{
			return null;
		}
		VmModule aroundModule = GetAroundModule(result);
		if (aroundModule == null)
		{
			return null;
		}
		string[] source = str.Split('.');
		string sub = source.Last();
		return aroundModule[sub] as VmIO;
	}

	private VmModule GetAroundModule(int id)
	{
		if (id == 13000)
		{
			return VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == id);
		}
		if (Parent is VmModuleSet vmModuleSet)
		{
			if (vmModuleSet.ID == id)
			{
				return vmModuleSet;
			}
			return vmModuleSet.Modules.FirstOrDefault((VmModule p) => p.ID == id);
		}
		return null;
	}

	/// <summary>
	/// 根据名称获取io
	/// </summary>
	private VmIO GetInputIOWithLeafByName(IList<VmIO> inputs, string inputName)
	{
		foreach (VmIO item in inputs.Where((VmIO p) => !p.IsLeafNode))
		{
			if (item.Name == inputName)
			{
				return item;
			}
			VmIO inputIOWithLeafByName = GetInputIOWithLeafByName(item.Childs, inputName);
			if (inputIOWithLeafByName != null)
			{
				return inputIOWithLeafByName;
			}
		}
		return null;
	}

	/// <summary>
	/// 获得本模块指定类型的组合输出
	/// </summary>
	private IEnumerable<VmIO> GetAllCombinationByType(string typeName, VmIOCollection vmIOCollection)
	{
		List<VmIO> list = new List<VmIO>();
		GetAllCombinationByType(vmIOCollection, typeName, list);
		return list;
	}

	/// <summary>
	/// 获得本模块指定类型的组合输入
	/// </summary>
	private void GetAllCombinationByType(IList<VmIO> inputs, string typeName, IList<VmIO> vmIOs)
	{
		foreach (VmIO item in inputs.Where((VmIO p) => !p.IsLeafNode))
		{
			if (item.TypeName == typeName)
			{
				vmIOs.Add(item);
			}
			GetAllCombinationByType(item.Childs, typeName, vmIOs);
		}
	}

	internal void OnModuleResultCallBack(object result, uint excuteCount)
	{
		ModuleResultCallBackArrived?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	internal void OnAsyncModuleResultCallBackArrived(ValueEventArgs args)
	{
		asyncModuleResultCallBackArrived?.Invoke(this, args);
	}

	/// <summary>
	/// 参数变化
	/// </summary>
	/// <param name="key"></param>
	internal virtual void OnModuleParamChanged(string key)
	{
		ModuleParamChanged?.Invoke(this, new ValueEventArgs
		{
			Value = key
		});
	}

	/// <summary>
	/// 模块执行
	/// </summary>
	public virtual void Run()
	{
		if (!((IVmSolution)VmSolution.Instance).IsContinuousSelfExecute)
		{
			((IVmProcedure)Root)?.SetInnerModuleIsSelfRuning(true);
			IsRunning = true;
		}
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SelfRun(moduleInfo.nNodeID);
		}
		catch (VmException ex)
		{
			((IVmProcedure)Root)?.SetInnerModuleIsSelfRuning(false);
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// 刷新配置状态
	/// </summary>
	public virtual void ReFlashReadyState()
	{
		IsReady = Inputs.IsReady;
	}

	/// <summary>
	/// 强刷状态用于userdata与isready不同步的情况
	/// </summary>
	private void ReflashReadyStateToServer()
	{
		ReFlashReadyState();
		UserData["IsReady"] = ((!IsReady.Value) ? new byte[1] : new byte[1] { 1 });
	}

	/// <summary>
	/// 获取io节点
	/// </summary>
	public override object GetNode(string key)
	{
		if (!(key == "Outputs"))
		{
			if (key == "Inputs")
			{
				return Inputs;
			}
			return GetIO(key);
		}
		return Outputs;
	}

	/// <summary>
	/// 移除输入输出io
	/// </summary>
	public void RemoveIo(string ioName, VmIO io)
	{
		if (ioName == "Input")
		{
			io.RelateIO = null;
			Inputs.Remove(io);
		}
		else if (ioName == "Output")
		{
			Outputs.Remove(io);
		}
	}

	/// <summary>
	/// 强制刷新结果
	/// </summary>
	public void RefreshResultForce()
	{
		if (Root != null && !ReportResultEnable)
		{
			RefreshResult();
		}
	}

	/// <summary>
	/// 初始化全局变量模块的io
	/// </summary>
	public virtual void InitGlobalIo()
	{
	}

	/// <summary>
	/// 获取可订阅模块信息
	/// </summary>
	/// <returns></returns>
	public IEnumerable<VmModule> GetSubscribleModules(bool isOutput)
	{
		IEnumerable<VmModule> enumerable = null;
		if (isOutput)
		{
			enumerable = ((!(this is VmModuleSet)) ? new object[1] { Parent }.Concat((Parent as VmModuleSet).Modules).OfType<VmModule>() : (this as VmModuleSet).Modules);
		}
		else
		{
			enumerable = new object[1] { Parent }.Concat((Parent as VmModuleSet).Modules).OfType<VmModule>();
			if (this is IMVSGroup { IsEnableLoop: not false } iMVSGroup)
			{
				enumerable = enumerable.Concat(iMVSGroup.Modules);
			}
		}
		return enumerable.Concat(VmSolution.Instance.Modules.Where((VmModule p) => p.ID == 13000));
	}

	/// <summary>
	/// 获取所有userdata
	/// </summary>
	/// <returns></returns>
	public object GetAllUserData()
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetUIParamValueByObject(ID)?.Clone();
	}

	/// <summary>
	/// 获取模型
	/// </summary>
	/// <returns></returns>
	public virtual byte[] GetModel()
	{
		return null;
	}

	/// <summary>
	/// 导入模型
	/// </summary>
	/// <param name="model"></param>
	public virtual void ImportModel(object model)
	{
	}

	/// <summary>
	/// 导入流程或Group时做特殊处理
	/// </summary>
	public virtual void ImportProcess()
	{
	}

	/// <summary>
	/// 获取订阅模块列表
	/// </summary>
	/// <returns></returns>
	public List<VmModule> GetRelatedModules()
	{
		List<VmModule> list = new List<VmModule>();
		foreach (VmIO input in Inputs)
		{
			VmModule vmModule = input.RelateIO?.Root;
			if (vmModule != null && !list.Contains(vmModule))
			{
				list.Add(vmModule);
			}
		}
		return list;
	}

	/// <summary>
	/// 从输入和输入中查找一个名为name的IO对象，输入输出默认不同名
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	public VmIO GetIO(string name)
	{
		if (!string.IsNullOrEmpty(name) && name[0] == '(' && name[name.Length - 1] == ')')
		{
			name = name.Substring(1, name.Length - 2);
		}
		VmIO output = GetOutput(name);
		if (output != null)
		{
			return output;
		}
		return GetInput(name);
	}

	/// <summary>
	/// 根据名称获得组合输入
	/// </summary>
	/// <returns></returns>
	public VmIO GetInputIOWithLeafByName(string inputName)
	{
		return GetInputIOWithLeafByName(Inputs, inputName);
	}

	/// <summary>
	/// 根据名称获得组合输出
	/// </summary>
	/// <returns></returns>
	public VmIO GetOutputIOWithLeafByName(string inputName)
	{
		return GetInputIOWithLeafByName(Outputs, inputName);
	}

	/// <summary>
	/// 获取连接到本模块的连线
	/// </summary>
	/// <returns></returns>
	public IList GetPreModules()
	{
		return PreModules;
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	public void DeGetFrontOutputItems(IList allInputDiagramItem)
	{
		IList preModules = GetPreModules();
		foreach (VmModule item in preModules)
		{
			if (!allInputDiagramItem.Contains(item))
			{
				allInputDiagramItem.Add(item);
				item.DeGetFrontOutputItems(allInputDiagramItem);
			}
		}
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	public void GetFrontOutputItems(IList allInputDiagramItem)
	{
		DeGetFrontOutputItems(allInputDiagramItem);
		if (Parent != null && !(Parent is VmSolution))
		{
			allInputDiagramItem.Add(Parent);
		}
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	/// <param name="predicate"></param>
	/// <returns></returns>
	public List<VmModule> GetFrontParamItems()
	{
		List<VmModule> list = new List<VmModule>();
		GetFrontOutputItems(list);
		return list;
	}

	/// <summary>
	/// 获取本模块后续的连线
	/// </summary>
	/// <returns></returns>
	public IList GetNextModules()
	{
		return NextModules;
	}

	/// <summary>
	/// 获取后置模块
	/// </summary>
	public void DeGetBackOutputItems(IList allInputDiagramItem)
	{
		IList nextModules = GetNextModules();
		foreach (VmModule item in nextModules)
		{
			if (!allInputDiagramItem.Contains(item))
			{
				allInputDiagramItem.Add(item);
				item.DeGetBackOutputItems(allInputDiagramItem);
			}
		}
	}

	/// <summary>
	/// 获取前模块与当前模块之间的所有路径上模块(包括起始自身)
	/// </summary>
	/// <param name="startModule"> 起始模块</param>
	/// <returns></returns>
	public List<VmModule> GetFrontToCurParamItems(VmModule startModule)
	{
		List<VmModule> list = new List<VmModule>();
		List<VmModule> list2 = new List<VmModule>();
		startModule.DeGetBackOutputItems(list2);
		list2.Add(startModule);
		foreach (object frontModule in FrontModules)
		{
			if (list2.Contains(frontModule) && !list.Contains(frontModule) && frontModule is VmModule item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	/// <summary>
	/// 获得前项模块中对应类型的组合输出
	/// </summary>
	/// <param name="typeName"></param>
	/// <returns></returns>
	public IList GetFrontIOWithLeafItemsByName(string typeName)
	{
		List<VmIO> list = new List<VmIO>();
		List<VmModule> frontParamItems = GetFrontParamItems();
		if (VmSolution.Instance.AllModules.ContainsKey(13000u))
		{
			frontParamItems.Add(VmSolution.Instance.AllModules[13000u]);
		}
		IVmModule vmModule = ((this is IVmModuleSet) ? (this as IVmModuleSet).LocalVariablModule : (Parent as IVmModuleSet).LocalVariablModule);
		if (vmModule != null)
		{
			frontParamItems.Add(vmModule as VmModule);
		}
		foreach (VmModule item in frontParamItems)
		{
			if (item == Parent)
			{
				list.AddRange(item.GetAllCombinationByType(typeName, item.Inputs));
			}
			else
			{
				list.AddRange(item.GetAllCombinationByType(typeName, item.Outputs));
			}
		}
		return (from p in list
			where p.CanSubscribeA && p.Visible
			select p.ModulePathName.ToString()).ToList();
	}

	/// <summary>
	/// 导入模块
	/// </summary>
	/// <returns></returns>
	public virtual object Import(ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info, ModelBase moduset)
	{
		IList children = (moduset as IChildren).Children;
		Init(ServerSDKManager.serverSDKManager.mModuleManager.ImportModuleDataEx(info), moduset);
		VmSolution.Instance.AllModules.AddOrUpdate(ID, this, (uint oldKey, VmModule oldValue) => this);
		return null;
	}

	/// <summary>
	/// 复制参数
	/// </summary>
	/// <returns></returns>
	public bool PasteParam(object copyInfo)
	{
		try
		{
			string sub = (string)copyInfo;
			object obj = VmSolution.Instance[sub];
			if (obj is VmModule vmModule)
			{
				if (vmModule.StrModuleName != StrModuleName)
				{
					return false;
				}
				if (vmModule == this)
				{
					return false;
				}
				object moduleAllParams = GetModuleAllParams();
				string displayName = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("Tab_Params");
				Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
				{
					ModuleFullName = FullName,
					OldParamList = moduleAllParams,
					NewParamList = null
				}), displayName);
				ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleAlgParam(vmModule.ID, ID);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				dictionary.Add(vmModule, this);
				if (vmModule.Params.Data != null)
				{
					(vmModule.Params.Data as IUpdateItemRoot)?.UpdateSingleParamBind(vmModule, this);
				}
				return true;
			}
		}
		catch (VmException)
		{
		}
		return false;
	}

	/// <summary>
	/// 重置算法参数
	/// </summary>
	/// <returns></returns>
	public void ResetParam()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetDefaultParamList(ID);
		}
		catch (VmException ex)
		{
			throw new Exception(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
	}

	/// <summary>
	/// 释放 dispose
	/// </summary>
	public virtual void Dispose()
	{
		InnerDispose();
	}

	private void InnerDispose()
	{
		try
		{
			IsOnDispose = true;
			if (disposedValue)
			{
				return;
			}
			Dictionary<uint, List<uint?>> nModuleIDList = new Dictionary<uint, List<uint?>>();
			IVmModule vmModule;
			if (this is IVMGroup)
			{
				GetAllModulesIDFroVar(ref nModuleIDList);
			}
			else if ((vmModule = this) != null && vmModule.Parent is VmModuleSet vmModuleSet)
			{
				nModuleIDList.Add(vmModuleSet.ID, new List<uint?>
				{
					(vmModule.Parent as IVmModuleSet).LocalVariablModule?.ID,
					ID
				});
			}
			ClearVarBindResultRelation(nModuleIDList);
			object obj = null;
			if (!IsGlobalModu)
			{
				IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
				if (unRedoService != null && unRedoService.IsNeedExport())
				{
					obj = Export();
				}
			}
			if (this is VmModuleSet vmModuleSet2)
			{
				vmModuleSet2.DeleteInnerModules();
			}
			VmModuleSet vmModuleSet3 = Parent as VmModuleSet;
			for (int num = PreModules.Count - 1; num >= 0; num--)
			{
				PreModules[num].NextModules.Remove(this);
			}
			DeleteModuleParamBind(this, this);
			if (Params.Data is IUpdateItemRoot)
			{
				RegisterSubParamFunc(this);
			}
			CommonDispose();
			vmModuleSet3.Modules.Remove(this);
			VmSolution.Instance.AllModules.TryRemove(ID, out var _);
			CloseModuleInterface();
			IsReady = null;
			disposedValue = true;
			if (obj != null)
			{
				string displayName = AppLocalizationService.GetLang("Lang_Delet") + AppLocalizationService.GetLang("Lang_Modu") + ":" + FullName.Substring(FullName.LastIndexOf('.') + 1);
				Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(Delete_Module, Import_Module, obj as VmModuleDataInfo), displayName);
			}
			LogHelper.Info("Delete module:" + Name);
			((IVmSolution)VmSolution.Instance).OnModuleActionChanged("DeleteModule", FullName, string.Empty);
			if (isLoadFailed != false)
			{
				vmModuleSet3.ReFlashLoadFailed();
			}
		}
		catch (Exception ex)
		{
			IsOnDispose = false;
			throw VmSolution.GetVmException(ex);
		}
	}

	/// <summary>
	/// 重写tostring
	/// </summary>
	/// <returns></returns>
	public override string ToString()
	{
		return UniqueName;
	}

	/// <summary>
	/// 懒加载订阅关系，如果一个模块的其中一个输入需要加载，则加载整个模块的订阅，因为只有以模块为单位的订阅加载
	/// </summary>
	public void LoadModuleRelateIO()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = 1,
			anModuleId = new uint[2064]
		};
		stModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST multiModuleSubscribe = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleSubscribe(stModuleId);
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST;
		if ((iMVS_MODULE_SUBSCRIBE_INFO_LIST = multiModuleSubscribe) == null)
		{
			return;
		}
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
		for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			string text = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			string text3 = Hik.Util.StringUtil.UTF8GetString(subScribeInfo.strIndex);
			uint nIndexModuleID = subScribeInfo.nIndexModuleID;
			uint nIsIndexConstant = subScribeInfo.nIsIndexConstant;
			VmIO leafIO = GetLeafIO(text);
			if (leafIO == null)
			{
				continue;
			}
			IEnumerable<VmModule> subscribleModules = GetSubscribleModules(leafIO.IsOutput);
			VmModule vmModule = subscribleModules.FirstOrDefault((VmModule p) => p.ID == subScribeInfo.nPubModuleID);
			VmIO vmIO = null;
			if (subScribeInfo.nIsPubConstant == 1)
			{
				VmConstantIO vmIO2 = new VmConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.InitRelateIO(vmIO2);
				continue;
			}
			if (subScribeInfo.nPubModuleID == 990000)
			{
				vmIO = new VmIO
				{
					Name = "TRIGGER_STRING",
					TypeName = "string"
				};
			}
			else if (subScribeInfo.nPubModuleID == 13000)
			{
				vmIO = vmModule.GetLeafIO(text2);
				if (vmIO == null)
				{
					vmModule.InitGlobalIo();
					vmIO = vmModule.GetLeafIO(text2);
				}
			}
			else if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)subScribeInfo.nPubModuleID))
			{
				IVmModule vmModule2 = null;
				if (!(this is IVMGroup) || leafIO.IsOutput)
				{
					vmModule2 = ((this is IVmModuleSet) ? (this as IVmModuleSet).LocalVariablModule : (Parent as IVmModuleSet).LocalVariablModule);
				}
				else
				{
					vmModule2 = (Parent as IVmModuleSet)?.LocalVariablModule;
				}
				if (vmModule2 != null && vmModule2 is VmModule vmModule3 && vmModule3.ID == subScribeInfo.nPubModuleID)
				{
					vmModule = vmModule3;
					vmModule.InitGlobalIo();
					vmIO = vmModule.GetLeafIO(text2);
				}
			}
			else if (subScribeInfo.nPubModuleID >= 26000 && subScribeInfo.nPubModuleID <= 27999)
			{
				object obj = ((this is VmModuleSet) ? (this as VmModuleSet).ProcedureCommunicaitonModule : (Parent as VmModuleSet).ProcedureCommunicaitonModule);
				if (obj != null && obj is VmModule vmModule4 && vmModule4.ID == subScribeInfo.nPubModuleID)
				{
					vmModule = vmModule4;
					vmIO = vmModule.GetLeafIO(text2);
				}
			}
			else
			{
				vmIO = vmModule?.GetLeafIO(text2);
			}
			if (leafIO.RelateIO != null)
			{
				continue;
			}
			leafIO.InitRelateIO(vmIO);
			if (string.IsNullOrEmpty(text3) || !(text3 != "All"))
			{
				continue;
			}
			if (nIsIndexConstant == 1)
			{
				VmConstantIO vmIO3 = new VmConstantIO
				{
					Name = text3
				};
				leafIO.InitRelateIndexIO(vmIO3);
				continue;
			}
			VmModule vmModule5 = subscribleModules.FirstOrDefault((VmModule p) => p.ID == nIndexModuleID);
			VmIO leafIO2 = vmModule5.GetLeafIO(text3);
			if (leafIO2 == null && vmModule5.ID == 13000)
			{
				vmModule5.InitGlobalIo();
				leafIO2 = vmModule5.GetLeafIO(text3);
			}
			leafIO.InitRelateIndexIO(leafIO2);
		}
	}

	/// <summary>
	/// 设置图像缓存节点数量
	/// </summary>
	/// <param name="nBufferNodeNum">节点数量</param>
	public void SetBufferNodeNum(uint nBufferNodeNum)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SetImageBufferNodeNum(ID, nBufferNodeNum);
	}

	/// <summary>
	/// 保持模块上次结果
	/// </summary>
	/// <param name="bIsUnchanged">是否保持</param>
	public void KeepModuleLastResult(bool bIsUnchanged)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.KeepModuleLastResult(ID, bIsUnchanged);
	}

	/// <summary>
	/// 二次开发使用，开启模块结果回调
	/// </summary>
	public void EnableResultCallback()
	{
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_PART, ID, bIsEnable: true);
		isSetCallBack = 1;
	}

	private VmException ThrowTypeOfIOError()
	{
		return new VmException(-536870911, "The IO With UnMatched Type");
	}

	private VmException ThrowNotFindIOError()
	{
		return new VmException(-536870911, "Cannot Find IO From Name");
	}

	/// <summary>
	/// 获取IO整型值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public int?[] GetVmIOIntValue(string vmIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(vmIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "INT".ToLower())
			{
				return value.Value as int?[];
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO单精度值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public float?[] GetVmIOFloatValue(string vmIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(vmIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "FLOAT".ToLower())
			{
				return value.Value as float?[];
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO字符串值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public string[] GetVmIOStringValue(string vmIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(vmIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "STRING".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array)
				{
					string[] array2 = new string[array.Length];
					int num = 0;
					ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array3 = array;
					for (int i = 0; i < array3.Length; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX = array3[i];
						array2[num] = iMVS_MODULE_STRING_VALUE_EX.strValue;
						num++;
					}
					return array2;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	private unsafe VmDataType.VmLevelPoint[] GetLevelPointFromData(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data strs)
	{
		int num = Marshal.SizeOf<IMVS_PATMATCH_POINT_INFO>();
		byte[] data = strs.GetData();
		fixed (byte* ptr = data)
		{
			IMVS_PATMATCH_POINT_INFO* tempExternPoint_Bufferptr = (IMVS_PATMATCH_POINT_INFO*)ptr;
			int num2 = data.Length / num;
			VmDataType.VmLevelPoint[] res = new VmDataType.VmLevelPoint[num2];
			Parallel.For(0, num2, (int i) =>
			{
				IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = tempExternPoint_Bufferptr[i];
				VmDataType.VmLevelPoint vmLevelPoint = new VmDataType.VmLevelPoint
				{
					point = new VmDataType.VmPoint
					{
						x = iMVS_PATMATCH_POINT_INFO.MatchOutlineX,
						y = iMVS_PATMATCH_POINT_INFO.MatchOutlineY
					},
					vmLevelEnum = ((iMVS_PATMATCH_POINT_INFO.MatchOutlineScore == 0f) ? VmLevelEnum.NORMAL : ((iMVS_PATMATCH_POINT_INFO.MatchOutlineScore == 1f) ? VmLevelEnum.BELOWNORMAL : VmLevelEnum.BED))
				};
				res[i] = vmLevelPoint;
			});
			return res;
		}
	}

	/// <summary>
	/// 获取IO点集值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmLevelPoint[][] GetVmIOPointSetValue(string vmIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(vmIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "pointset".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] array)
				{
					VmDataType.VmLevelPoint[][] array2 = new VmDataType.VmLevelPoint[array.Length][];
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							array2[i] = GetLevelPointFromData(array[i]);
						}
					}
					return array2;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO图像缓存
	/// </summary>
	/// <param name="vmIOName"></param>
	/// <returns></returns>
	public byte[] GetVmIOImageBufferValue(string vmIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(vmIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "image".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] source)
				{
					return source.First().GetData();
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 通过名称获取对应IO(动态IO的名称存在%号)
	/// </summary>
	/// <param name="vmIOName"></param>
	public bool GetIOByName(string vmIOName, out VmIO io)
	{
		InitCurrentIO();
		if (allIos.TryGetValue(vmIOName.GetHashCode(), out io))
		{
			return true;
		}
		vmIOName = "%" + vmIOName + "%";
		return allIos.TryGetValue(vmIOName.GetHashCode(), out io);
	}

	/// <summary>
	/// 通过名称获取对应输出IO(动态IO的名称存在%号)
	/// </summary>
	/// <param name="vmIOName"></param>
	public bool GetOutputIOByName(string vmIOName, out VmIO io)
	{
		InitCurrentIO();
		if (allIos.TryGetValue(vmIOName.GetHashCode(), out io))
		{
			VmIO obj = io;
			if (obj != null && obj.IsOutput)
			{
				return true;
			}
		}
		else
		{
			vmIOName = "%" + vmIOName + "%";
			if (allIos.TryGetValue(vmIOName.GetHashCode(), out io))
			{
				VmIO obj2 = io;
				if (obj2 != null && obj2.IsOutput)
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 获取IO图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmImageData GetVmIOImageValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				VmDataType.VmImageData vmImageData = new VmDataType.VmImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					vmImageData.data = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					vmImageData.dataLenth = lenth;
					vmImageData.width = (int)(io.Childs[1].Value as Array).GetValue(0);
					vmImageData.height = (int)(io.Childs[2].Value as Array).GetValue(0);
					vmImageData.imageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					return vmImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	public IVmImageData GetImageByteData(string vmIOName, ref byte[] imageByteData, ref string sharedMemAddress)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				VmDataType.VmImageData vmImageData = new VmDataType.VmImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == ModuResultMemType)
					{
						if (iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType == 0 || 2 == iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType)
						{
							sharedMemAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress;
						}
					}
					else
					{
						imageByteData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(bUseMemPool: false);
					}
					vmImageData.data = IntPtr.Zero;
					vmImageData.dataLenth = 0;
					vmImageData.width = (int)(io.Childs[1].Value as Array).GetValue(0);
					vmImageData.height = (int)(io.Childs[2].Value as Array).GetValue(0);
					vmImageData.imageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					return vmImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO像素图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmPixelImageData GetVmIOPixelImageValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "PIXELIMAGE")
			{
				VmDataType.VmPixelImageData vmPixelImageData = new VmDataType.VmPixelImageData();
				object obj = (io.Childs[0].Children[0].Value as Array)?.GetValue(0);
				int?[] array = io.Childs[1].Childs[1].Value as int?[];
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					vmPixelImageData.imageData = new VmDataType.VmImageData();
					vmPixelImageData.imageData.data = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					vmPixelImageData.imageData.dataLenth = lenth;
					vmPixelImageData.imageData.width = (int)(io.Childs[0].Childs[1].Value as Array).GetValue(0);
					vmPixelImageData.imageData.height = (int)(io.Childs[0].Childs[2].Value as Array).GetValue(0);
					vmPixelImageData.imageData.imageFormat = (int)(io.Childs[0].Childs[3].Value as Array).GetValue(0);
					if (array != null)
					{
						vmPixelImageData.classInfo = new VmDataType.VmClassInfo[array.Length];
						for (int i = 0; i < vmPixelImageData.classInfo.Length; i++)
						{
							VmDataType.VmClassInfo vmClassInfo = new VmDataType.VmClassInfo();
							vmClassInfo.className = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)(io.Childs[1].Childs[0].Value as Array).GetValue(i)).strValue;
							vmClassInfo.grayValue = (int)(io.Childs[1].Childs[1].Value as Array).GetValue(i);
							vmPixelImageData.classInfo[i] = vmClassInfo;
						}
					}
					return vmPixelImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	public IVmPixelImageData GetPixelImageByteData(string vmIOName, ref byte[] imageByteData, ref string sharedMemAddress)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "PIXELIMAGE")
			{
				VmDataType.VmPixelImageData vmPixelImageData = new VmDataType.VmPixelImageData();
				object obj = (io.Childs[0].Children[0].Value as Array)?.GetValue(0);
				int?[] array = io.Childs[1].Childs[1].Value as int?[];
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					vmPixelImageData.imageData = new VmDataType.VmImageData();
					if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == ModuResultMemType)
					{
						if (iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType == 0 || 2 == iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType)
						{
							sharedMemAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress;
						}
					}
					else
					{
						imageByteData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(bUseMemPool: false);
					}
					vmPixelImageData.imageData.data = IntPtr.Zero;
					vmPixelImageData.imageData.dataLenth = 0;
					vmPixelImageData.imageData.width = (int)(io.Childs[0].Childs[1].Value as Array).GetValue(0);
					vmPixelImageData.imageData.height = (int)(io.Childs[0].Childs[2].Value as Array).GetValue(0);
					vmPixelImageData.imageData.imageFormat = (int)(io.Childs[0].Childs[3].Value as Array).GetValue(0);
					if (array != null)
					{
						vmPixelImageData.classInfo = new VmDataType.VmClassInfo[array.Length];
						for (int i = 0; i < vmPixelImageData.classInfo.Length; i++)
						{
							VmDataType.VmClassInfo vmClassInfo = new VmDataType.VmClassInfo();
							vmClassInfo.className = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)(io.Childs[1].Childs[0].Value as Array).GetValue(i)).strValue;
							vmClassInfo.grayValue = (int)(io.Childs[1].Childs[1].Value as Array).GetValue(i);
							vmPixelImageData.classInfo[i] = vmClassInfo;
						}
					}
					return vmPixelImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROI值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmROIBox[] GetVmIORoiBoxValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "ROIBOX")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					VmDataType.VmROIBox[] array6 = new VmDataType.VmROIBox[array.Length];
					for (int i = 0; i < array6.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmROIBox vmROIBox = new VmDataType.VmROIBox();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							vmROIBox.centerPoint = vmPoint;
							vmROIBox.width = array3[i].Value;
							vmROIBox.height = array4[i].Value;
							vmROIBox.angle = array5[i].Value;
							array6[i] = vmROIBox;
						}
					}
					return array6;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Point值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmPoint[] GetVmIOPointValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "POINT")
			{
				if (io.Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[1].Value as float?[];
					VmDataType.VmPoint[] array3 = new VmDataType.VmPoint[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							array3[i] = vmPoint;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Line值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmLine[] GetVmIOLineValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "LINE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array4 = io.Childs[1].Childs[1].Value as float?[];
					VmDataType.VmLine[] array5 = new VmDataType.VmLine[array.Length];
					for (int i = 0; i < array5.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmLine vmLine = new VmDataType.VmLine();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							VmDataType.VmPoint vmPoint2 = new VmDataType.VmPoint();
							vmPoint2.x = array3[i].Value;
							vmPoint2.y = array4[i].Value;
							vmLine.startPoint = vmPoint;
							vmLine.endPoint = vmPoint2;
							array5[i] = vmLine;
						}
					}
					return array5;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Line值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmCircle[] GetVmIOCircleValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "CIRCLE")
			{
				if (io.Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[1].Value as float?[];
					VmDataType.VmCircle[] array4 = new VmDataType.VmCircle[array.Length];
					for (int i = 0; i < array4.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmCircle vmCircle = new VmDataType.VmCircle();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array2[i].Value;
							vmPoint.y = array3[i].Value;
							vmCircle.centerPoint = vmPoint;
							vmCircle.radius = array[i].Value;
							array4[i] = vmCircle;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Ellipse值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmEllipse[] GetVmIOEllipseValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "ELLIPSE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					VmDataType.VmEllipse[] array6 = new VmDataType.VmEllipse[array.Length];
					for (int i = 0; i < array6.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmEllipse vmEllipse = new VmDataType.VmEllipse();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							vmEllipse.centerPoint = vmPoint;
							vmEllipse.majorradius = array3[i].Value;
							vmEllipse.minorradius = array4[i].Value;
							vmEllipse.angle = array5[i].Value;
							array6[i] = vmEllipse;
						}
					}
					return array6;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的位置修正值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmFixture[] GetVmIOFixtureValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "FIXTURE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					float?[] array6 = io.Childs[4].Childs[0].Value as float?[];
					float?[] array7 = io.Childs[4].Childs[1].Value as float?[];
					float?[] array8 = io.Childs[5].Value as float?[];
					float?[] array9 = io.Childs[6].Value as float?[];
					float?[] array10 = io.Childs[7].Value as float?[];
					VmDataType.VmFixture[] array11 = new VmDataType.VmFixture[array.Length];
					for (int i = 0; i < array11.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmFixture vmFixture = new VmDataType.VmFixture();
							VmDataType.VmFixturePointInfo vmFixturePointInfo = new VmDataType.VmFixturePointInfo();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							vmFixturePointInfo.point = vmPoint;
							vmFixturePointInfo.angle = array3[i].Value;
							vmFixturePointInfo.scaleX = array4[i].Value;
							vmFixturePointInfo.scaleY = array5[i].Value;
							vmFixture.fixtureInfo = vmFixturePointInfo;
							VmDataType.VmFixturePointInfo vmFixturePointInfo2 = new VmDataType.VmFixturePointInfo();
							VmDataType.VmPoint vmPoint2 = new VmDataType.VmPoint();
							vmPoint2.x = array6[i].Value;
							vmPoint2.y = array7[i].Value;
							vmFixturePointInfo2.point = vmPoint2;
							vmFixturePointInfo2.angle = array8[i].Value;
							vmFixturePointInfo2.scaleX = array9[i].Value;
							vmFixturePointInfo2.scaleY = array10[i].Value;
							vmFixture.unFixtureInfo = vmFixturePointInfo2;
							array11[i] = vmFixture;
						}
					}
					return array11;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIAnnulus值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmROIAnnulus[] GetVmIOROIAnnulusValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "ROIANNULUS")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					float?[] array6 = io.Childs[4].Value as float?[];
					VmDataType.VmROIAnnulus[] array7 = new VmDataType.VmROIAnnulus[array.Length];
					for (int i = 0; i < array7.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmROIAnnulus vmROIAnnulus = new VmDataType.VmROIAnnulus();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							vmROIAnnulus.centerPoint = vmPoint;
							vmROIAnnulus.innerRadius = array3[i].Value;
							vmROIAnnulus.outerRadius = array4[i].Value;
							vmROIAnnulus.startAngle = array5[i].Value;
							vmROIAnnulus.angleExtend = array6[i].Value;
							array7[i] = vmROIAnnulus;
						}
					}
					return array7;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ContourPoints值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmContourPoints[] GetVmIOContourPointsValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "CONTOURPOINTS")
			{
				if (io.Childs[1].Value is int?[] array)
				{
					ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] array2 = io.Childs[0].Value as ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[];
					VmDataType.VmContourPoints[] array3 = new VmDataType.VmContourPoints[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmLevelPoint[] levelPointFromData = GetLevelPointFromData(array2[i]);
							VmDataType.VmContourPoints vmContourPoints = new VmDataType.VmContourPoints();
							IVmLevelPoint[] levelPoint = levelPointFromData;
							vmContourPoints.levelPoint = levelPoint;
							vmContourPoints.num = array[i].Value;
							array3[i] = vmContourPoints;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Rect值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmRect[] GetVmIORectValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "Rect")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					VmDataType.VmRect[] array5 = new VmDataType.VmRect[array.Length];
					for (int i = 0; i < array5.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmRect vmRect = new VmDataType.VmRect();
							VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
							vmPoint.x = array[i].Value;
							vmPoint.y = array2[i].Value;
							vmRect.centerPoint = vmPoint;
							vmRect.width = array3[i].Value;
							vmRect.height = array4[i].Value;
							array5[i] = vmRect;
						}
					}
					return array5;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIAnnulus值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmClassInfo[] GetVmIOClassInfoValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "CLASSINFO")
			{
				if (io.Childs[1].Value is int?[] array)
				{
					ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array2 = io.Childs[0].Value as ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[];
					VmDataType.VmClassInfo[] array3 = new VmDataType.VmClassInfo[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmClassInfo vmClassInfo = new VmDataType.VmClassInfo();
							vmClassInfo.className = array2[i].strValue;
							vmClassInfo.grayValue = array[i].Value;
							array3[i] = vmClassInfo;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIPolygon值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmROIPolygon[] GetVmIOROIPolygonValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "ROIPOLYGON")
			{
				if (io.Childs[0].Value is int?[] array)
				{
					float?[] array2 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[1].Value as float?[];
					VmDataType.VmROIPolygon[] array4 = new VmDataType.VmROIPolygon[array.Length];
					int num = 0;
					for (int i = 0; i < array4.Length; i++)
					{
						if (array[i].HasValue)
						{
							VmDataType.VmROIPolygon vmROIPolygon = new VmDataType.VmROIPolygon();
							vmROIPolygon.num = array[i].Value;
							IVmPoint[] points = new VmDataType.VmPoint[vmROIPolygon.num];
							vmROIPolygon.points = points;
							int num2 = vmROIPolygon.num + num;
							int num3 = 0;
							for (int j = num; j < num2; j++)
							{
								VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
								vmPoint.x = array2[j].Value;
								vmPoint.y = array3[j].Value;
								vmROIPolygon.points[num3] = vmPoint;
								num3++;
							}
							array4[i] = vmROIPolygon;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Posture值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public IVmPosture[] GetVmIOPostureValue(string vmIOName)
	{
		if (GetOutputIOByName(vmIOName, out var io))
		{
			if (io.TypeName == "POSTURE")
			{
				float?[] array = io.Childs[1].Value as float?[];
				float?[] array2 = io.Childs[0].Childs[0].Value as float?[];
				float?[] array3 = io.Childs[0].Childs[1].Value as float?[];
				if (array != null && array2 != null && array3 != null)
				{
					int num = array2.Length;
					int num2 = array3.Length;
					int num3 = array.Length;
					int num4 = ((num > num2) ? num : num2);
					num4 = ((num4 > num3) ? num4 : num3);
					VmDataType.VmPosture[] array4 = new VmDataType.VmPosture[num4];
					VmDataType.VmPosture vmPosture = new VmDataType.VmPosture();
					VmDataType.VmPoint vmPoint = new VmDataType.VmPoint();
					for (int i = 0; i < num4; i++)
					{
						if ((i < num && array2[i].HasValue) || (i < num2 && array3[i].HasValue) || (i < num3 && array[i].HasValue))
						{
							vmPosture = new VmDataType.VmPosture();
							vmPoint = new VmDataType.VmPoint();
							if (i < num && array2[i].HasValue)
							{
								vmPoint.x = array2[i].Value;
							}
							if (i < num2 && array3[i].HasValue)
							{
								vmPoint.y = array3[i].Value;
							}
							vmPosture.point = vmPoint;
							if (i < num3 && array[i].HasValue)
							{
								vmPosture.r = array[i].Value;
							}
							array4[i] = vmPosture;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new VmException(-536870881, "Cannot Find IO " + vmIOName.ToString() + " From Name");
	}

	/// <summary>
	/// io名称修改回调处理方法
	/// </summary>
	public virtual void InvokeOnModuleIONameChanged(string oldName, string newName)
	{
	}

	/// <summary>
	/// 显示名称修改回调处理方法
	/// </summary>
	public virtual void InvokeOnModuleDisplayParamNameChanged(string oldName, string newName)
	{
	}

	internal void DeleteConnection(UnRedo_ConnectionData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			string sourceModuleFullName = data.SourceModuleFullName;
			string targetModuleFullName = data.TargetModuleFullName;
			VmModule item = VmSolution.Instance[targetModuleFullName] as VmModule;
			(VmSolution.Instance[sourceModuleFullName] as VmModule)?.NextModules.Remove(item);
		});
	}

	internal void AddConnection(UnRedo_ConnectionData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			string sourceModuleFullName = data.SourceModuleFullName;
			string targetModuleFullName = data.TargetModuleFullName;
			VmModule item = VmSolution.Instance[targetModuleFullName] as VmModule;
			(VmSolution.Instance[sourceModuleFullName] as VmModule)?.NextModules.Add(item);
		});
	}

	internal void Import_Module(VmModuleDataInfo data, IUnRedoParams unRedoParams)
	{
		string strModuleFullName = data.strModuleFullName;
		string sub = strModuleFullName.Substring(0, strModuleFullName.LastIndexOf('.'));
		object obj = VmSolution.Instance[sub];
		if (obj != null)
		{
			(obj as VmModuleSet).ImportModule(data, unRedoParams.Dispatcher);
		}
	}

	internal void Delete_Module(VmModuleDataInfo data, IUnRedoParams unRedoParams)
	{
		string strModuleFullName = data.strModuleFullName;
		VmProcedure parent = (VmSolution.Instance[strModuleFullName] as IVmFrameBase).GetParent<VmProcedure>();
		(VmSolution.Instance[strModuleFullName] as VmModule)?.Dispose();
		parent?.OnPropertyChanged("WrokState");
	}

	internal void Update_Module(VmModuleDataInfo data)
	{
		string strModuleFullName = data.strModuleFullName;
		object obj = VmSolution.Instance[strModuleFullName];
		if (obj != null)
		{
			VmModuleDataInfo vmModuleDataInfo = (obj as VmModule).Export() as VmModuleDataInfo;
			data.strModuleFullName = vmModuleDataInfo.strModuleFullName;
			data.nDataLen = vmModuleDataInfo.nDataLen;
			data.nModuleID = vmModuleDataInfo.nModuleID;
			data.nParentNodeID = vmModuleDataInfo.nParentNodeID;
			data.nWaitTime = vmModuleDataInfo.nWaitTime;
			data.pData = vmModuleDataInfo.pData;
			data.strModuDisplayName = vmModuleDataInfo.strModuDisplayName;
			data.strModuTypeName = vmModuleDataInfo.strModuTypeName;
			data.strParentName = vmModuleDataInfo.strParentName;
			data.strPath = vmModuleDataInfo.strPath;
		}
	}

	internal void RegisterInputIOToIoc()
	{
		Expression<Func<object>> oldValue = () => GetModuInputIOInfoClone(ID);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_IO";
		Ioc.Get<IUnRedoService>()?.Register(new DynamicIOUnRedoOperation(IOData_Redo, IOData_Undo, new UnRedo_DynamicIOData
		{
			ModuleID = ID,
			IsAllIO = true,
			IsInput = true,
			FullName = FullName,
			OldValue = oldValue,
			NewValue = null
		}, IOData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterDynamicIOData(builder, operation));
	}

	internal void RegisterOutputIOToIoc()
	{
		Expression<Func<object>> oldValue = () => GetModuOutputIOInfoClone(ID);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_IO";
		Ioc.Get<IUnRedoService>()?.Register(new DynamicIOUnRedoOperation(IOData_Redo, IOData_Undo, new UnRedo_DynamicIOData
		{
			ModuleID = ID,
			IsAllIO = true,
			IsInput = false,
			FullName = FullName,
			OldValue = oldValue,
			NewValue = null
		}, IOData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterDynamicIOData(builder, operation));
	}

	private object GetModuOutputIOInfoClone(uint id)
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(id);
	}

	private object GetModuInputIOInfoClone(uint id)
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(id);
	}

	private ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST ConvertIODataToStruct(object obj)
	{
		if (obj == null)
		{
			return new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST_EX iMVS_MODULE_IO_INFO_LIST_EX = obj as ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST_EX;
		return iMVS_MODULE_IO_INFO_LIST_EX.GetSourceValue();
	}

	private bool CanRegisterDynamicIOData(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_DynamicIOData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_DynamicIOData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData> unRedoDataDone && unRedoDataDone.Data.IsAllIO && unRedoDataDone.Data.ModuleID == unRedoDone.Data.ModuleID && unRedoDataDone.Data.IsInput == unRedoDone.Data.IsInput) != null)
		{
			return false;
		}
		IRootParam rootParam = builder as IRootParam;
		if (rootParam.RootOperType != "ModifyConfig" && rootParam.RootOperType != "DeleteModule" && rootParam.RootOperType != "CopyModule")
		{
			return false;
		}
		if (unRedoDone.Data.OldValue is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldValue = expression.Compile()();
		}
		return true;
	}

	private void IOData_Undo(UnRedo_DynamicIOData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (VmSolution.Instance[data.FullName] is VmModule vmModule)
			{
				if (data.IsInput)
				{
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(vmModule.ID, "");
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
					vmModule.RemoveDynamicIn();
					ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = ((data.OldValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.OldValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
					iMVS_MODULE_IO_INFO_LIST.nIoClass = 1;
					ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST);
					vmModule.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST, vmModule.Inputs);
					Done_IOData(vmModule, isInput: true, cloneList, data.IsReloadEnd);
				}
				else
				{
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(vmModule.ID, "");
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST2.Clone();
					vmModule.RemoveDynamicOut();
					ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = ((data.OldValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.OldValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
					iMVS_MODULE_IO_INFO_LIST2.nIoClass = 2;
					ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST2);
					vmModule.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST2, vmModule.Outputs);
					Done_IOData(vmModule, isInput: false, cloneList2, data.IsReloadEnd);
				}
			}
		});
	}

	private void IOData_Redo(UnRedo_DynamicIOData data, IUnRedoParams unRedoParams)
	{
		VmModule module = VmSolution.Instance[data.FullName] as VmModule;
		if (module == null)
		{
			return;
		}
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (data.IsInput)
			{
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(module.ID, "");
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
				module.RemoveDynamicIn();
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = ((data.NewValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.NewValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
				iMVS_MODULE_IO_INFO_LIST.nIoClass = 1;
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST);
				module.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST, module.Inputs);
				Done_IOData(module, isInput: true, cloneList, data.IsReloadEnd);
			}
			else
			{
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(module.ID, "");
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST2.Clone();
				module.RemoveDynamicOut();
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = ((data.NewValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.NewValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
				iMVS_MODULE_IO_INFO_LIST2.nIoClass = 2;
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST2);
				module.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST2, module.Outputs);
				Done_IOData(module, isInput: false, cloneList2, data.IsReloadEnd);
			}
		});
	}

	private void IOData_Update(UnRedo_DynamicIOData data)
	{
		if (VmSolution.Instance[data.FullName] is VmModule)
		{
			if (data.IsInput)
			{
				data.NewValue = GetModuInputIOInfoClone(data.ModuleID);
			}
			else
			{
				data.NewValue = GetModuOutputIOInfoClone(data.ModuleID);
			}
		}
	}

	internal void Set_SubParams(SubscribeParamData data, IUnRedoParams unRedoParams)
	{
		try
		{
			string moduleName = data.ModuleName;
			VmModule module = VmSolution.Instance[moduleName] as VmModule;
			IList<ISubParam> obj = data.ParamData as IList<ISubParam>;
			if (obj != null)
			{
				obj.ToList().ForEach((ISubParam x) =>
				{
					module.SetRunParamBind(x);
				});
			}
			IUpdateItemRoot obj2 = module.Params.Data as IUpdateItemRoot;
			if (obj2 != null)
			{
				IList<ISubParam> obj3 = data.ParamData as IList<ISubParam>;
				obj2.UpdateRunParamStatus((obj3 != null) ? obj3.Select((ISubParam x) => x.ParamName).ToList() : null);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void Delete_SubParams(SubscribeParamData data, IUnRedoParams unRedoParams)
	{
		try
		{
			string moduleName = data.ModuleName;
			object obj = VmSolution.Instance[moduleName];
		}
		catch (Exception)
		{
		}
	}

	internal bool CanRegisterSubParam(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<SubscribeParamData> subData = unRedoOperation as IUnRedoDataDone<SubscribeParamData>;
		IEnumerable<IUnRedoActionOperation> source = builder.Actions.Where((IUnRedoActionOperation p) => p is IUnRedoDataDone<SubscribeParamData> { Data: var data } && data?.ModuleName == subData.Data?.ModuleName);
		if (source.Count() != 0)
		{
			return false;
		}
		if (subData.Data.ParamData is Expression<Func<object>> expression)
		{
			subData.Data.ParamData = expression.Compile()();
			if (subData.Data.ParamData is IList<ISubParam> { Count: 0 })
			{
				return false;
			}
		}
		return true;
	}

	private void Param_Undo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		try
		{
			object obj = VmSolution.Instance[data.ModuleFullName];
			(obj as VmModule)?.SetAllParams(data.OldParamList);
		}
		catch
		{
		}
	}

	private void Param_Redo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		try
		{
			object obj = VmSolution.Instance[data.ModuleFullName];
			(obj as VmModule)?.SetAllParams(data.NewParamList);
		}
		catch
		{
		}
	}

	private void Param_Update(UnRedo_ParamsData data)
	{
		object newParamList = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetModuleAllParams();
		data.NewParamList = newParamList;
	}

	private void Model_Undo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		(obj as VmModule)?.ImportModel(data.OldModel);
	}

	private void Model_Redo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		(obj as VmModule)?.ImportModel(data.NewModel);
	}

	private void Model_Update(UnRedo_ModelData data)
	{
		byte[] newModel = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetModel();
		data.NewModel = newModel;
	}

	private void Done_IOData(VmModule module, bool isInput, ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = null, bool isReloadEnd = true)
	{
		if (module is IVMGroup iVMGroup)
		{
			iVMGroup.SetIoParams();
		}
		if (module is IVmProcedure vmProcedure)
		{
			vmProcedure.SetIoParams();
		}
		if (cloneList != null)
		{
			module.RecoverSubscribe(cloneList);
		}
		IUpdateItemRoot updateItemRoot = ReloadFunc(module, isReloadEnd);
		string text = (isInput ? "DynamicInputParam" : "DynamicOutputParam");
		updateItemRoot?.UpdatDynamicIO(text);
	}

	private IUpdateItemRoot ReloadFunc(VmModule module, bool isReloadEnd = true)
	{
		IUpdateItemRoot updateItemRoot = ReloadFuncChild(module, isReloadEnd);
		updateItemRoot?.UpdatDynamicIO("DynamicDisplayParam");
		return updateItemRoot;
	}

	private IUpdateItemRoot ReloadFuncChild(VmModule module, bool isReloadEnd = true)
	{
		if (isReloadEnd && module.ExternPathStartNodes.ContainsKey("[Display]"))
		{
			object obj = module.ExternPathStartNodes["[Display]"];
			(obj as IReload)?.Reload();
		}
		return module.Params.Data as IUpdateItemRoot;
	}

	private void RegisterSubParamFunc(object module)
	{
		VmModule curModule = module as VmModule;
		Expression<Func<object>> paramData = () => (curModule.Params.Data as IUpdateItemRoot).GetAllRunParamBind(curModule.FullName);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + curModule.FullName + AppLocalizationService.GetLang("Tab_Params");
		Ioc.Get<IUnRedoService>()?.Register(new SubParamUnRedoOperation(curModule.Delete_SubParams, curModule.Set_SubParams, new SubscribeParamData
		{
			ModuleName = curModule.FullName,
			ParamData = paramData
		}), displayName, (IBuilder builder, IUnRedoOperation operation) => curModule.CanRegisterSubParam(builder, operation));
	}

	private void SetRunParamBind(ISubParam subParam)
	{
		if (subParam.ParamName.Length <= 0 || subParam.CurValue == null)
		{
			return;
		}
		if ((MathHelper.IsNumber(subParam.CurValue) || MathHelper.IsConst(subParam.CurValue)) && subParam.CurValue != "TRIGGER_STRING" && subParam.CurValue != "TRIGGER_STRING[]")
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_CONSTANT, subParam.CurValue);
			return;
		}
		if (subParam.CurValue.Equals(VmSolution.ExternIO.Name + "[]") || subParam.CurValue == VmSolution.ExternIO.Name)
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_GLOBAL, "", 0u, VmSolution.ExternIO.Name);
			return;
		}
		string text = "";
		int num = subParam.CurValue.IndexOf('[', 0);
		if (num > 0)
		{
			text = subParam.CurValue.Substring(num);
			text = text.Replace("[", "").Replace("]", "");
			subParam.CurValue = subParam.CurValue.Remove(subParam.CurValue.IndexOf('[', 0));
		}
		VmIO vmIO = GetIoByPath(subParam.CurValue);
		if (vmIO == null)
		{
			vmIO = VmSolution.Instance[subParam.CurValue] as VmIO;
		}
		if (vmIO == null)
		{
			return;
		}
		if (text.Contains('.'))
		{
			VmIO ioByPath = GetIoByPath(text);
			if (ioByPath != null)
			{
				ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", vmIO.Root.ID, vmIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_VARIABLE, "", ioByPath.Root.ID, ioByPath.Name);
			}
		}
		else if (MathHelper.IsNumber(text))
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", vmIO.Root.ID, vmIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_CONSTANT, text);
		}
		else
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", vmIO.Root.ID, vmIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL, "All");
		}
	}

	/// <summary>
	/// 导出数据到文件
	/// </summary>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public virtual string ExportFile(string path = null, string passWord = null, bool isExportAs = false, string initDir = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// 保存方案，与ExportFile功能一致
	/// </summary>
	/// <returns></returns>
	public virtual string Save()
	{
		return ExportFile();
	}

	/// <summary>
	/// 数据另存为
	/// </summary>
	/// <param name="path">存储路径</param>
	/// <param name="passWord">存储密码</param>
	/// <returns></returns>
	public virtual string SaveAs(string path, string passWord = null)
	{
		return ExportFile(path, (passWord == null) ? ModuleFilePassword : passWord);
	}

	bool ICatchCoreInfo.IsModelTrigger()
	{
		return VmSolution.IsParamModifyExecute && VmSolution.IsModelModifyExecute;
	}

	void IParamsOperator.GetParamsForConfig()
	{
		((IParamsOperator)this).ParamsDictionary = new Dictionary<string, byte[]>();
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetParamList(ID).Value;
		for (int i = 0; i < value.nParamNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_PARAM iMVS_MODULE_PARAM = value.stModuleParamList[i];
			((IParamsOperator)this).ParamsDictionary.Add(Hik.Util.StringUtil.UTF8GetString(iMVS_MODULE_PARAM.strParamName), iMVS_MODULE_PARAM.strParamValue);
		}
	}

	void IParamsOperator.DisposeParamsDict()
	{
		((IParamsOperator)this).ParamsDictionary = null;
	}
}
/// <summary>
/// 点云数据获取参数
/// </summary>
public class GetIOPointCloudDataParam
{
	/// <summary>
	/// 3D 点云
	/// </summary>
	public string PcdInputImageData { get; set; }

	/// <summary>
	/// 法向量+曲率
	/// </summary>
	public string NormalsInputImageData { get; set; }

	/// <summary>
	/// rgb 数据
	/// </summary>
	public string ColorsInputImageData { get; set; }

	/// <summary>
	/// 扩展信息
	/// </summary>
	public string ExtInfo { get; set; }

	/// <summary>
	/// 点云扩展信息
	/// </summary>
	public PcdExtinfoF32 PcdExtInfo { get; set; }

	/// <summary>
	/// 点云指针
	/// </summary>
	public IntPtr PointMemoryPtr { get; set; }

	/// <summary>
	///
	/// </summary>
	public IntPtr NormalMemoryPtr { get; set; }
}
/// <summary>
/// VmProcedure3D
/// </summary>
/// <summary>
/// CH: 流程参数类 | EN: Procedure Param Class
/// </summary>
public class ProcedureParam : CModuleParamBase
{
	private DynamicInput dynamicInput;

	private VmModule moduTool;

	/// <summary>
	/// 设置动态输入深度图像数据
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData3D"></param>
	public void SetRangeImageData(string strParamName, RangeImageBaseData_V2 stImageData3D)
	{
		dynamicInput?.SetRangeImageData("%" + strParamName + "%", stImageData3D);
	}

	/// <summary>
	/// 设置动态输入3D图像数据
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData3D"></param>
	public void SetImageData3D(string strParamName, ImageBaseData3D_V2 stImageData3D)
	{
		dynamicInput?.SetImageData3D("%" + strParamName + "%", stImageData3D);
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureParam(uint moduleID)
		: base(moduleID)
	{
		dynamicInput = new DynamicInput(moduleID);
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureParam(uint moduleID, VmModule ModuTool)
		: base(moduleID)
	{
		if (ModuTool != null)
		{
			moduTool = ModuTool;
			dynamicInput = new DynamicInput(moduleID);
		}
	}

	/// <summary>
	/// 设置动态输入图像数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData"></param>
	public void SetInputImage_V2(string strParamName, ImageBaseData stImageData)
	{
		dynamicInput?.SetInputImage_V2(strParamName, stImageData);
	}

	/// <summary>
	/// 设置动态输入矩形框数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stRoiBox"></param>
	public void SetInputBox(string strParamName, List<RectBox> stRoiBox)
	{
		dynamicInput?.SetInputBox(strParamName, stRoiBox);
	}

	/// <summary>
	/// 设置动态输入圆环ROI数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stAnnulus"></param>
	public void SetInputAnnulus(string strParamName, List<Annulus> stAnnulus)
	{
		dynamicInput?.SetInputAnnulus(strParamName, stAnnulus);
	}

	/// <summary>
	/// 设置动态输入圆形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stCircle"></param>
	public void SetInputCircle(string strParamName, List<Circle> stCircle)
	{
		dynamicInput?.SetInputCircle(strParamName, stCircle);
	}

	/// <summary>
	/// 设置动态输入椭圆形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stEllipse"></param>
	public void SetInputEllipse(string strParamName, List<Ellipse> stEllipse)
	{
		dynamicInput?.SetInputEllipse(strParamName, stEllipse);
	}

	/// <summary>
	/// 设置动态输入线型数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stLine"></param>
	public void SetInputLine(string strParamName, List<Line> stLine)
	{
		dynamicInput?.SetInputLine(strParamName, stLine);
	}

	/// <summary>
	/// 设置动态输入点型数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPointF"></param>
	public void SetInputPoint(string strParamName, List<PointF> stPointF)
	{
		dynamicInput?.SetInputPoint(strParamName, stPointF);
	}

	/// <summary>
	/// 设置动态输入位置修正数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stFixture"></param>
	public void SetInputFixture(string strParamName, Fixture stFixture)
	{
		dynamicInput?.SetInputFixture(strParamName, stFixture);
	}

	/// <summary>
	/// 设置动态输入矩形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stRectF"></param>
	public void SetInputRect(string strParamName, List<RectF> stRectF)
	{
		dynamicInput?.SetInputRect(strParamName, stRectF);
	}

	/// <summary>
	/// 设置动态输入类别信息数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stClassInfo"></param>
	public void SetInputClassInfo(string strParamName, List<ClassInfo> stClassInfo)
	{
		dynamicInput?.SetInputClassInfo(strParamName, stClassInfo);
	}

	/// <summary>
	/// 设置动态输入像素图像数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPixelImage"></param>
	public void SetInputPixelImage(string strParamName, PixelImage stPixelImage)
	{
		dynamicInput?.SetInputPixelImage(strParamName, stPixelImage);
	}

	/// <summary>
	/// 设置动态输入多边形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPolygon"></param>
	public void SetInputPolygon(string strParamName, List<Polygon> stPolygon)
	{
		dynamicInput?.SetInputPolygon(strParamName, stPolygon);
	}

	/// <summary>
	/// 设置动态输入位姿数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPosture"></param>
	public void SetInputPosture(string strParamName, List<Posture> stPosture)
	{
		dynamicInput?.SetInputPosture(strParamName, stPosture);
	}

	/// <summary>
	/// 获取所有输入名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<VmDynamicIODefine.IoNameInfo> GetAllInputNameInfo()
	{
		return dynamicInput?.GetAllInputNameInfo();
	}
}
/// <summary>
/// CH: 流程结果类 | EN: Procedure Result Class
/// </summary>
public class ProcedureResult : CModuleResultBase
{
	/// <summary>
	/// 流程ID
	/// </summary>
	private uint m_nModuleId;

	private VmModule moduTool;

	private DynamicOutput dynamicOutput;

	/// <summary>
	/// CH: 错误码 | EN: Error Code
	/// </summary>
	public override uint ErrorCode
	{
		get
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				return iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nErrorCode;
			}
			return 0u;
		}
	}

	/// <summary>
	/// CH: 模块执行耗时 | EN: Module Run Time
	/// </summary>
	public override float ModuRunTime
	{
		get
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				return iMVS_MODULE_RESULT_INFO_LIST_EX.Value.fModuleTime;
			}
			return 0f;
		}
	}

	/// <summary>
	/// 获取深度图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public RangeImageBaseData_V2 GetOutputRangeImage(string strParam)
	{
		return dynamicOutput?.GetOutputRangeImage(strParam);
	}

	/// <summary>
	/// 获取深度图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public ImageBaseData3D_V2 GetOutputImageBaseData3D(string strParam)
	{
		return dynamicOutput?.GetOutputImageBaseData3D(strParam);
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult()
	{
		m_nModuleId = 0u;
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult(uint nModuId)
	{
		m_nModuleId = nModuId;
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult(uint nModuId, VmModule ModuTool)
	{
		m_nModuleId = nModuId;
		moduTool = ModuTool;
		dynamicOutput = new DynamicOutput(ModuTool);
	}

	/// <summary>
	/// 获取整型输出(结果为空时nValueNum为0且pIntVal和nReserved为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public IntDataArray GetOutputInt(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputInt(strParam) : default(IntDataArray);
	}

	/// <summary>
	/// 获取浮点型输出(结果为空时nValueNum为0且pFloatVal和nReserved为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public FloatDataArray GetOutputFloat(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputFloat(strParam) : default(FloatDataArray);
	}

	public StringDataArray GetOutputString(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputString(strParam) : default(StringDataArray);
	}

	/// <summary>
	/// 获取二进制数据型输出(结果为空时strValue为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public StringData GetOutputByteArray(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputByteArray(strParam) : default(StringData);
	}

	/// <summary>
	/// 获取图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public ImageBaseData GetOutputImageV2(string strParam)
	{
		return dynamicOutput?.GetOutputImageV2(strParam);
	}

	/// <summary>
	/// 获取椭圆输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Ellipse> GetOutputEllipseArray(string strParam)
	{
		return dynamicOutput?.GetOutputEllipseArray(strParam);
	}

	/// <summary>
	/// 获取点输出集合
	/// <param name="strParam">参数名称</param>
	/// </summary>
	public List<PointF> GetOutputPointArray(string strParam)
	{
		return dynamicOutput?.GetOutputPointArray(strParam);
	}

	/// <summary>
	/// 获取直线输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Line> GetOutputLineArray(string strParam)
	{
		return dynamicOutput?.GetOutputLineArray(strParam);
	}

	/// <summary>
	/// 获取圆输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Circle> GetOutputCircleArray(string strParam)
	{
		return dynamicOutput?.GetOutputCircleArray(strParam);
	}

	/// <summary>
	/// 获取带角度矩形输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<RectBox> GetOutputBoxArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectBoxArray(strParam);
	}

	/// <summary>
	/// 获取无角度矩形(浮点型)输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<RectF> GetOutputRectArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectFArray(strParam);
	}

	/// <summary>
	/// 获取位置修正输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Fixture> GetOutputFixtureArray(string strParam)
	{
		return dynamicOutput?.GetOutputFixtureArray(strParam);
	}

	/// <summary>
	/// 获取圆环输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Annulus> GetOutputAnnulusArray(string strParam)
	{
		return dynamicOutput?.GetOutputAnnulusArray(strParam);
	}

	/// <summary>
	/// 获取类别信息输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<ClassInfo> GetOutputClassInfoArray(string strParam)
	{
		return dynamicOutput?.GetOutputClassInfoArray(strParam);
	}

	/// <summary>
	/// 获取带类别信息的图(界面可根据类别信息将灰度图显示成彩图)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public PixelImage GetOutputPixelImage(string strParam)
	{
		return dynamicOutput?.GetOutputPixelImage(strParam);
	}

	/// <summary>
	/// 获取位姿集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Posture> GetOutputPostureArray(string strParam)
	{
		return dynamicOutput?.GetOutputIoPostureArray(strParam);
	}

	/// <summary>
	/// 获取多边形输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Polygon> GetOutputPolygonArray(string strParam)
	{
		return dynamicOutput?.GetOutputPolygonArray(strParam);
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	/// <returns></returns>
	public List<VmDynamicIODefine.IoNameInfo> GetAllOutputNameInfo()
	{
		return dynamicOutput?.GetAllOutputNameInfo();
	}
}
public class RootOperation : DisplayNotify, IUnRedoOperation, IDisposable, IRootParam
{
	public bool IsPart { get; set; } = false;

	public bool ForbidBuild { get; set; }

	public string RootOperType { get; set; }

	public void Redo()
	{
	}

	public void Undo()
	{
	}

	public void Dispose()
	{
	}
}
public class UnRedo_ProcessData
{
	/// <summary>
	/// 流程路径
	/// </summary>
	public string Path;

	/// <summary>
	/// 流程对象名称
	/// </summary>
	public string FullName;

	/// <summary>
	/// 流程位置
	/// </summary>
	public object Point;

	/// <summary>
	/// 一键标定相关流程的标定文件
	/// </summary>
	public object Calib;
}
public class ProcessUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ProcessData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ProcessData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ProcessData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ProcessData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ProcessData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ProcessUnRedoOperation(Action<UnRedo_ProcessData, IUnRedoParams> redoAction, Action<UnRedo_ProcessData, IUnRedoParams> undoAction, UnRedo_ProcessData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public ProcessUnRedoOperation(Action<UnRedo_ProcessData, IUnRedoParams> redoAction, Action<UnRedo_ProcessData, IUnRedoParams> undoAction, UnRedo_ProcessData data, Action<UnRedo_ProcessData> updateAction)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		IsDataComplete = false;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		if (Data.Path != null && Data.Path.Contains("TempFiles") && File.Exists(Data.Path))
		{
			File.Delete(Data.Path);
		}
		Data = null;
	}
}
public class ConnectionUnRedoAction : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ConnectionData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ConnectionData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ConnectionData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ConnectionData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ConnectionData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ConnectionUnRedoAction(Action<UnRedo_ConnectionData, IUnRedoParams> redoAction, Action<UnRedo_ConnectionData, IUnRedoParams> undoAction, UnRedo_ConnectionData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class SubParamUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<SubscribeParamData>
{
	public bool IsPart { get; set; } = true;

	public SubscribeParamData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<SubscribeParamData, IUnRedoParams> RedoAction { get; set; }

	public Action<SubscribeParamData, IUnRedoParams> UndoAction { get; set; }

	public Action<SubscribeParamData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public SubParamUnRedoOperation(Action<SubscribeParamData, IUnRedoParams> redoAction, Action<SubscribeParamData, IUnRedoParams> undoAction, SubscribeParamData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class ModuleUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<VmModuleDataInfo>
{
	public bool IsPart { get; set; } = true;

	public VmModuleDataInfo Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<VmModuleDataInfo, IUnRedoParams> RedoAction { get; set; }

	public Action<VmModuleDataInfo, IUnRedoParams> UndoAction { get; set; }

	public Action<VmModuleDataInfo> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ModuleUnRedoOperation(Action<VmModuleDataInfo, IUnRedoParams> redoAction, Action<VmModuleDataInfo, IUnRedoParams> undoAction, VmModuleDataInfo data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public ModuleUnRedoOperation(Action<VmModuleDataInfo, IUnRedoParams> redoAction, Action<VmModuleDataInfo, IUnRedoParams> undoAction, VmModuleDataInfo data, Action<VmModuleDataInfo> updateAction)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
		IsDataComplete = false;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		if (Data.strPath != null && Data.strPath.Contains("TempFiles") && File.Exists(Data.strPath))
		{
			File.Delete(Data.strPath);
		}
		Data = null;
	}
}
public class UserDataUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_UserData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_UserData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_UserData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_UserData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_UserData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; } = ExecutePriority.Default;

	public UserDataUnRedoOperation(Action<UnRedo_UserData, IUnRedoParams> redoAction, Action<UnRedo_UserData, IUnRedoParams> undoAction, UnRedo_UserData data, Action<UnRedo_UserData> updateAction = null)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
		if (Data.PropertyKey.Contains("CheckItemParamReady"))
		{
			ExecutePriority = ExecutePriority.Heigher;
		}
		IsDataComplete = !Data.IsAllUserData;
		UpdateAction = updateAction;
	}

	public void Redo()
	{
		if (Data.PropertyKey.Contains("[ParamRoot]"))
		{
			bool isEnd = ParentNode.Actions.Last((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.PropertyKey.Contains("[ParamRoot]")) == this;
			Data.IsEnd = isEnd;
		}
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		if (Data.PropertyKey.Contains("[ParamRoot]"))
		{
			bool isEnd = ParentNode.Actions.First((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.PropertyKey.Contains("[ParamRoot]")) == this;
			Data.IsEnd = isEnd;
		}
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class ParamUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ParamsData>
{
	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public bool IsPart { get; set; } = true;

	public UnRedo_ParamsData Data { get; set; }

	public Action<UnRedo_ParamsData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ParamsData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ParamsData> UpdateAction { get; set; }

	public ParamUnRedoOperation(Action<UnRedo_ParamsData, IUnRedoParams> redoAction, Action<UnRedo_ParamsData, IUnRedoParams> undoAction, Action<UnRedo_ParamsData> updateAction, UnRedo_ParamsData data, bool isLower = false)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
		ExecutePriority = (isLower ? ExecutePriority.Lower : ExecutePriority.Default);
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class ModelUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ModelData>
{
	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public bool IsPart { get; set; } = true;

	public UnRedo_ModelData Data { get; set; }

	public Action<UnRedo_ModelData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ModelData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ModelData> UpdateAction { get; set; }

	public ModelUnRedoOperation(Action<UnRedo_ModelData, IUnRedoParams> redoAction, Action<UnRedo_ModelData, IUnRedoParams> undoAction, Action<UnRedo_ModelData> updateAction, UnRedo_ModelData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class CopyModuleParamOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<AllModuleParamData>
{
	public bool IsPart { get; set; } = true;

	public AllModuleParamData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<AllModuleParamData, IUnRedoParams> RedoAction { get; set; }

	public Action<AllModuleParamData, IUnRedoParams> UndoAction { get; set; }

	public Action<AllModuleParamData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public CopyModuleParamOperation(Action<AllModuleParamData, IUnRedoParams> redoAction, Action<AllModuleParamData, IUnRedoParams> undoAction, AllModuleParamData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class AllModuleParamData
{
	public uint SourceModuleID { get; set; }

	public uint TargetMoudleID { get; set; }
}
public class UnRedo_ConnectionData
{
	/// <summary>
	/// 连接源头模块全路径
	/// </summary>
	public string SourceModuleFullName;

	/// <summary>
	/// 连接目标模块全路径
	/// </summary>
	public string TargetModuleFullName;
}
public class UnRedo_UserData
{
	/// <summary>
	/// UserData所属模块全路径
	/// </summary>
	public string ModuleFullName;

	/// <summary>
	/// 动态IO界面数据标记，因为有动态数据，动态数据先于订阅数据处理
	/// </summary>
	public bool IsAllUserData;

	/// <summary>
	/// UserData KEY
	/// </summary>
	public string PropertyKey;

	/// <summary>
	/// UserData原值
	/// </summary>
	public object OldValue;

	/// <summary>
	/// UserData新值
	/// </summary>
	public object NewValue;

	/// <summary>
	/// 是否是最后一个撤销的ParamRoot
	/// </summary>
	public bool IsEnd;
}
public class UnRedo_ParamsData
{
	/// <summary>
	/// 参数所属模块全路径
	/// </summary>
	public string ModuleFullName;

	/// <summary>
	/// 原参数列表
	/// </summary>
	public object OldParamList;

	/// <summary>
	/// 新参数列表
	/// </summary>
	public object NewParamList;
}
public class UnRedo_ModelData
{
	/// <summary>
	/// 模型所属模块全路径
	/// </summary>
	public string ModuleFullName;

	/// <summary>
	/// 原模型列表
	/// </summary>
	public object OldModel;

	/// <summary>
	/// 新模型列表
	/// </summary>
	public object NewModel;
}
public class SubscribeParamData
{
	public string ModuleName { get; set; }

	public object ParamData { get; set; }
}
public class DynamicIOUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_DynamicIOData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_DynamicIOData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_DynamicIOData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_DynamicIOData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_DynamicIOData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public DynamicIOUnRedoOperation(Action<UnRedo_DynamicIOData, IUnRedoParams> redoAction, Action<UnRedo_DynamicIOData, IUnRedoParams> undoAction, UnRedo_DynamicIOData data, Action<UnRedo_DynamicIOData> updateAction = null)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
		ExecutePriority = (Data.IsAllIO ? ExecutePriority.Heigher : ExecutePriority.Default);
		UpdateAction = updateAction;
	}

	public void Undo()
	{
		bool isReloadEnd = ParentNode.Actions.Last((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData>) == this;
		Data.IsReloadEnd = isReloadEnd;
		UndoAction(Data, Params);
	}

	public void Redo()
	{
		bool isReloadEnd = ParentNode.Actions.First((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData>) == this;
		Data.IsReloadEnd = isReloadEnd;
		RedoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class UnRedo_DynamicIOData
{
	public uint ModuleID;

	public bool IsAllIO;

	public object OldValue;

	public object NewValue;

	public bool IsInput;

	public string FullName;

	public bool IsReloadEnd;
}
public class UnRedo_SubscribeData
{
	/// <summary>
	/// 订阅模块全路径
	/// </summary>
	public string ModuleFullName;

	/// <summary>
	/// 原订阅列表
	/// </summary>
	public object OldSubList;

	/// <summary>
	/// 新订阅列表
	/// </summary>
	public object NewSubList;
}
public class SubscribeUnRedoAction : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_SubscribeData>
{
	public bool IsPart { get; set; } = true;

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public UnRedo_SubscribeData Data { get; set; }

	public Action<UnRedo_SubscribeData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_SubscribeData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_SubscribeData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public SubscribeUnRedoAction(Action<UnRedo_SubscribeData, IUnRedoParams> redoAction, Action<UnRedo_SubscribeData, IUnRedoParams> undoAction, Action<UnRedo_SubscribeData> updateAction, UnRedo_SubscribeData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public class UnRedo_ForbidData
{
	public string ModuleName;

	public bool OldValue;

	public bool NewValue;

	public UnRedo_ForbidData(string moduleName, bool oldValue, bool newValue)
	{
		ModuleName = moduleName;
		OldValue = oldValue;
		NewValue = newValue;
	}
}
public class ForbidSetUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ForbidData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ForbidData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ForbidData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ForbidData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ForbidData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ForbidSetUnRedoOperation(Action<UnRedo_ForbidData, IUnRedoParams> redoAction, Action<UnRedo_ForbidData, IUnRedoParams> undoAction, UnRedo_ForbidData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
public abstract class VmFrameTreeBase : ModelBase, IVmFrameBase, IParent, IVmFullPath
{
	protected string name = "";

	protected string guid = "";

	protected const string USER_VAR = "[UserVar]";

	public virtual object Parent { get; set; }

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			this.SetProperty(ref name, value, "Name");
		}
	}

	public virtual string GUID
	{
		get
		{
			return guid;
		}
		set
		{
			this.SetProperty(ref guid, value, "GUID");
		}
	}

	public virtual string UniqueName { get; }

	public virtual string FullName
	{
		get
		{
			string text = "";
			VmFrameTreeBase vmFrameTreeBase = this;
			while (vmFrameTreeBase != null && !string.IsNullOrEmpty(vmFrameTreeBase.Name))
			{
				if (vmFrameTreeBase is VmIO)
				{
					text = ((vmFrameTreeBase.Parent != null) ? ("(" + vmFrameTreeBase.UniqueName + ")." + text) : (vmFrameTreeBase.UniqueName + "." + text));
					vmFrameTreeBase = (vmFrameTreeBase as VmIO).Root;
				}
				else
				{
					text = ((!(vmFrameTreeBase is IVmModule { ModuleType: 25u })) ? (vmFrameTreeBase.UniqueName + "." + text) : ("[UserVar]." + text));
					vmFrameTreeBase = vmFrameTreeBase.Parent as VmFrameTreeBase;
				}
			}
			if (text.Contains('.'))
			{
				text = text.Remove(text.LastIndexOf('.'));
			}
			return text;
		}
	}

	public virtual string UniqueGUID { get; }

	public virtual string FullGUID
	{
		get
		{
			string text = "";
			VmFrameTreeBase vmFrameTreeBase = this;
			while (vmFrameTreeBase != null && !string.IsNullOrEmpty(vmFrameTreeBase.guid))
			{
				if (vmFrameTreeBase is VmIO)
				{
					text = ((vmFrameTreeBase.Parent != null) ? ("(" + vmFrameTreeBase.UniqueGUID + ")." + text) : (vmFrameTreeBase.UniqueGUID + "." + text));
					vmFrameTreeBase = (vmFrameTreeBase as VmIO).Root;
				}
				else
				{
					text = vmFrameTreeBase.UniqueGUID + "." + text;
					vmFrameTreeBase = vmFrameTreeBase.Parent as VmFrameTreeBase;
				}
			}
			if (text.Contains('.'))
			{
				text = text.Remove(text.LastIndexOf('.'));
			}
			return text;
		}
	}

	string IVmFullPath.FullPath => FullName;

	public virtual object this[string sub]
	{
		get
		{
			if (sub == null || sub.Length == 0)
			{
				return this;
			}
			string[] array = sub.Split('.');
			object obj = null;
			if (array[0].First() == '[' && array[0].Last() == ']' && this is IVmExternPath vmExternPath)
			{
				return vmExternPath.GetExternNode(sub);
			}
			obj = GetNode(array[0]);
			if (obj == null)
			{
				obj = GetNode("%" + array[0] + "%");
			}
			int num = sub.IndexOf('.') + 1;
			if (num != 0)
			{
				string text = sub.Substring(num);
				string[] nextSplit = text.Split('.');
				string sub2 = ((nextSplit.Length > 1) ? nextSplit[1] : null);
				if (obj is VmFrameTreeBase vmFrameTreeBase)
				{
					return vmFrameTreeBase[text];
				}
				if (obj is VmIOCollection vmIOCollection)
				{
					return vmIOCollection.GetIO(nextSplit[0])?[sub2];
				}
				if (obj is IList source)
				{
					return source.Cast<VmFrameTreeBase>().FirstOrDefault((VmFrameTreeBase p) => p.Name == nextSplit[0])?[sub2];
				}
			}
			return obj;
		}
	}

	/// <summary>
	/// 通过GUID路径获取对象,IO还是名字
	/// </summary>
	/// <returns></returns>
	public virtual object GetObjectByGUIDPath(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		string[] array = sub.Split('.');
		object obj = null;
		if (array[0].First() == '[' && array[0].Last() == ']' && this is IVmExternPath vmExternPath)
		{
			return vmExternPath.GetExternNode(sub);
		}
		obj = GetNode(array[0]);
		if (obj == null)
		{
			obj = GetNode("%" + array[0] + "%");
		}
		int num = sub.IndexOf('.') + 1;
		if (num != 0)
		{
			string text = sub.Substring(num);
			string[] nextSplit = text.Split('.');
			string sub2 = ((nextSplit.Length > 1) ? nextSplit[1] : null);
			if (obj is VmFrameTreeBase vmFrameTreeBase)
			{
				return vmFrameTreeBase.GetObjectByGUIDPath(text);
			}
			if (obj is VmIOCollection vmIOCollection)
			{
				return vmIOCollection.GetIO(nextSplit[0])?[sub2];
			}
			if (obj is IList source)
			{
				return source.Cast<VmFrameTreeBase>().FirstOrDefault((VmFrameTreeBase p) => p.Name == nextSplit[0]).GetObjectByGUIDPath(sub2);
			}
		}
		return obj;
	}

	public abstract object GetNode(string key);

	T IVmFrameBase.GetParent<T>()
	{
		if (!(this is T result))
		{
			if (Parent != null)
			{
				return (Parent as IVmFrameBase).GetParent<T>();
			}
			return null;
		}
		return result;
	}
}
public static class ModelBaseExtern
{
	public static bool SetProperty<T>(this ModelBase modelBasem, ref T storage, T value, [CallerMemberName] string propertyName = null)
	{
		if (object.Equals(storage, value))
		{
			return false;
		}
		storage = value;
		modelBasem.OnPropertyChanged(propertyName);
		return true;
	}
}
public class ModelBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
internal class VmIndependentUserData : UserData
{
	public override byte[] this[string key]
	{
		get
		{
			return new byte[0];
		}
		set
		{
		}
	}
}
/// <summary>
/// 独立Group的容器类
/// </summary>
internal class VmIndependentProcedure : VmProcedure
{
	/// <summary>
	/// 用户数据，UserData[KeyName] = null时，删除该key
	/// </summary>
	public override UserData UserData { get; } = new VmIndependentUserData();

	/// <summary>
	/// 是否虚拟流程
	/// </summary>
	public override bool IsVirtual => true;

	/// <summary>
	/// 流程禁用/启用
	/// </summary>
	public override bool IsForbidden
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	/// <summary>
	/// 模块订阅是否已完成
	/// </summary>
	public override bool? IsReady
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	/// <summary>
	/// 用于独立group的父流程
	/// </summary>
	/// <param name="id"></param>
	/// <param name="str"></param>
	internal VmIndependentProcedure(uint id, string str)
		: base(id, str)
	{
	}
}
/// <summary>
/// 叶子节点IO类型
/// </summary>
public enum LeafIOTypeEnum
{
	INT,
	FLOAT,
	STRING,
	BYTE,
	pointset,
	image,
	DOUBLE
}
/// <summary>
/// 组合类型
/// </summary>
public enum CombinationIOTypeEnum
{
	IMAGE,
	PIXELIMAGE,
	[Display(Name = "BOX")]
	ROIBOX,
	POINT,
	LINE,
	CIRCLE,
	FIXTURE,
	ANNULUS,
	[Display(Name = "ANNULUS")]
	ROIANNULUS,
	CONTOURPOINTS,
	[Display(Name = "RECT")]
	Rect,
	CLASSINFO,
	[Display(Name = "POLYGON")]
	ROIPOLYGON,
	POSTURE,
	ELLIPSE
}
public enum CombinationIOTypeEnumEx
{
	STEREOIMAGE,
	POINT3D,
	PLANE3D,
	FIXTURE3D,
	[Display(Name = "PATHPOINT3D")]
	PathPoint3D,
	PARACOE,
	[Display(Name = "MATRIX3")]
	Matrix3,
	LINE3D,
	[Display(Name = "RANGEATTRIBUTE")]
	RANGE_ATTRIBUTE,
	[Display(Name = "MATRIX4")]
	Matrix4,
	[Display(Name = "ARRAY5")]
	Array5,
	[Display(Name = "RGBDINNERPARAM")]
	RGBD_InnerParam,
	POINTCLOUD,
	PCDEXTINFO,
	[Display(Name = "EXTINFODATA")]
	ExtInfoData,
	NORM4,
	BOX3D,
	ROBOTVISION,
	POSEINFO
}
public class VmIO : VmFrameTreeBase, IDisposable, IVmIO, IVmFrameBase, IParent, ITypeName, IVmOwner
{
	public const int MaxNameLenth = 31;

	public VmModule _root;

	private VmIO _relateIO;

	private VmIO _relateIndex;

	internal uint _ExecuteCount;

	internal bool isNull = true;

	internal IEnumerable _value;

	internal List<object> _valueList = new List<object>();

	private bool needMergeIOLoopValue = false;

	internal bool RaiseValueChanged = true;

	private VmIO _CombinRoot;

	internal string typeName;

	public VmIOCollection Childs = new VmIOCollection();

	private bool disposedValue = false;

	public string customName = "";

	private bool customVisible = true;

	/// <summary>
	/// 是否在界面可见
	/// </summary>
	internal bool visible = true;

	/// <summary>
	/// 是否在模块结果树中显示
	/// </summary>
	internal bool visibleInResultTree = true;

	private bool isReturnRelateValue = true;

	private bool? isForce;

	private bool? isPrefer;

	internal string autoSubscribeName;

	private bool? autoSubscribe;

	private bool? autoSubscribeByOther;

	private bool canSubscribe = true;

	internal bool IsImageIOParent;

	public object _Parent;

	private Action<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>[] setValueDic = new Action<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>[7];

	internal bool isResultShow = false;

	public VmModule Root
	{
		get
		{
			return _root;
		}
		set
		{
			if (_root != value)
			{
				_root = value;
				customName = Name + _root.ID;
			}
		}
	}

	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			string oldName = name;
			this.SetProperty(ref name, value, "Name");
			Root?.InvokeOnModuleIONameChanged(oldName, name);
		}
	}

	/// <summary>
	/// 是否准备好
	/// </summary>
	public bool IsReady => !IsForce || GetReadyState();

	/// <summary>
	/// 列表容器
	/// </summary>
	internal VmIOCollection CollectionParent { get; set; }

	public VmIO RelateIO
	{
		get
		{
			LazyLoadRelateIO();
			if (!IsLeafNode)
			{
				List<VmIO> list = new List<VmIO>();
				List<VmIO> list2 = new List<VmIO>();
				foreach (VmIO child in Childs)
				{
					VmIO relateIO = child.RelateIO;
					if (relateIO == null)
					{
						return null;
					}
					if (relateIO.Parent == null)
					{
						return null;
					}
					if (!list.Contains(relateIO.Parent))
					{
						list.Add(relateIO.Parent as VmIO);
					}
					if (!list2.Contains(relateIO))
					{
						list2.Add(relateIO);
					}
				}
				if (list.Count == 1 && Childs.Count == list2.Count)
				{
					return IsSuitable(TypeName, list[0].TypeName) ? list[0] : null;
				}
				return null;
			}
			return _relateIO;
		}
		set
		{
			try
			{
				LazyLoadRelateIO();
				if (value == _relateIO && IsLeafNode)
				{
					return;
				}
				Expression<Func<object>> oldSubList = () => Root.GetModuleAllSubscribe();
				string displayName = AppLocalizationService.GetLang("Lang_Edit") + Root.FullName + AppLocalizationService.GetLang("RunParam_Subscribe");
				Ioc.Get<IUnRedoService>()?.Register(new SubscribeUnRedoAction(Subscribe_Redo, Subscribe_Undo, Subscribe_Update, new UnRedo_SubscribeData
				{
					ModuleFullName = Root.FullName,
					OldSubList = oldSubList,
					NewSubList = null
				}), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterSubscribe(builder, operation));
				VmIO relateIO = RelateIO;
				if (relateIO != null)
				{
					Root.UnSubscribe(this, relateIO);
				}
				else
				{
					foreach (VmIO child in Childs)
					{
						child.RelateIO = null;
					}
				}
				_relateIO = value;
				if (_relateIO != null)
				{
					try
					{
						Root.Subscribe(this, _relateIO);
					}
					catch (Exception ex)
					{
						_relateIO = null;
						throw ex;
					}
				}
				RelatedIOChanged?.Invoke(this, new ValueEventArgs
				{
					Value = _relateIO
				});
				if (!Root.IsOnDispose)
				{
					Root.ReFlashReadyState();
				}
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
		}
	}

	public int ValueTypeIndex
	{
		get
		{
			switch (TypeName)
			{
			case "int":
			case "pixelformat":
				return 1;
			case "float":
				return 2;
			case "string":
				return 3;
			case "image":
				return 4;
			case "pointset":
			case "chunk":
				return 5;
			case "byte":
				return 6;
			case "double":
				return 7;
			default:
				return 0;
			}
		}
	}

	/// <summary>
	/// 订阅信息
	/// </summary>
	/// <returns></returns>
	public string SubscriptionInfo
	{
		get
		{
			if (RelateIO != null)
			{
				if (RelateIndex != null)
				{
					return RelateIO.ModulePathName + "[" + RelateIndex.ModulePathName + "]";
				}
				if (RelateIO is VmConstantIO)
				{
					return RelateIO.Name;
				}
				return RelateIO.ModulePathName + "[]";
			}
			return "";
		}
	}

	public VmIO RelateIndex
	{
		get
		{
			LazyLoadRelateIO();
			if (!IsLeafNode)
			{
				foreach (VmIO child in Children)
				{
					if (child.RelateIndex != null)
					{
						return child.RelateIndex;
					}
				}
			}
			return _relateIndex;
		}
		set
		{
			LazyLoadRelateIO();
			try
			{
				VmIO relateIO = RelateIO;
				if (relateIO != null)
				{
					Root.UnSubscribe(this, relateIO);
				}
				SetRelateIndex(value);
				if (relateIO != null)
				{
					try
					{
						Root.Subscribe(this, relateIO);
						return;
					}
					catch (Exception ex)
					{
						_relateIO = null;
						_relateIndex = null;
						throw ex;
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

	public uint ExecuteCount
	{
		get
		{
			return _ExecuteCount;
		}
		set
		{
			_ExecuteCount = value;
		}
	}

	public virtual IEnumerable Value
	{
		get
		{
			if (RelateIO != null && IsReturnRelateValue)
			{
				VmModule root = Root;
				if (root != null && root.Inputs?.leafIOs?.ContainsKey(Name.GetHashCode()) == true)
				{
					return RelateIO.Value;
				}
			}
			VmModule vmModule = ((Root is VmProcedure) ? Root : Root?.Root);
			if (Root != null && Root.isSetCallBack != 1 && vmModule?.ExecuteCount != ExecuteCount)
			{
				Root.RefreshResult();
			}
			MergeIOLoopValue();
			return _value;
		}
		set
		{
			if (value != _value)
			{
				_value = value;
				_valueList.Clear();
				if (_value != null)
				{
					_valueList.Add(_value);
				}
			}
		}
	}

	string IVmIO.DisplayValue
	{
		get
		{
			MergeIOLoopValue();
			if (_value != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (TypeName == "int" || TypeName == "float" || TypeName == "double")
				{
					foreach (object item in _value)
					{
						if (item != null)
						{
							stringBuilder.Append(item.ToString()).Append(";");
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					return stringBuilder.ToString();
				}
				if (TypeName == "string")
				{
					foreach (object item2 in _value)
					{
						if (item2 is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX)
						{
							stringBuilder.Append(iMVS_MODULE_STRING_VALUE_EX.strValue).Append(";");
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					return stringBuilder.ToString();
				}
				if (TypeName == "byte")
				{
					foreach (object item3 in _value)
					{
						if (item3 is ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data iMVS_MODULE_BYTEDATA_VALUE_EX_Data)
						{
							stringBuilder.Append(iMVS_MODULE_BYTEDATA_VALUE_EX_Data.strValue).Append(";");
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					return stringBuilder.ToString();
				}
			}
			return null;
		}
	}

	public VmIO CombinRoot
	{
		get
		{
			if (_CombinRoot == null)
			{
				_CombinRoot = (Parent as IVmFrameBase).GetParent<VmIO>();
			}
			return _CombinRoot;
		}
	}

	IVmModule IVmOwner.Owner => Root;

	public virtual string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			typeName = value;
		}
	}

	public VmIOCollection Children => Childs;

	public bool IsLeafNode => Childs.Count == 0;

	public override string UniqueName => Name;

	/// <summary>
	/// 输出配置自定义名称
	/// </summary>
	public string CustomName
	{
		get
		{
			return customName;
		}
		set
		{
			if (value != CustomName)
			{
				customName = value;
				OnPropertyChanged("CustomName");
			}
		}
	}

	public virtual bool CustomVisibleA
	{
		get
		{
			return customVisible;
		}
		set
		{
			if (customVisible != value)
			{
				customVisible = value;
				OnPropertyChanged("CustomVisibleA");
			}
		}
	}

	public virtual bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			if (visible != value)
			{
				visible = value;
				OnPropertyChanged("Visible");
			}
		}
	}

	public virtual bool VisibleInResultTree
	{
		get
		{
			return visibleInResultTree;
		}
		set
		{
			if (visibleInResultTree != value)
			{
				visibleInResultTree = value;
				OnPropertyChanged("VisibleInResultTree");
			}
		}
	}

	/// <summary>
	/// 是否为私有IO，比如group的LoopIndex为私有IO，只能内部模块订阅
	/// </summary>
	public bool IsPrivate { get; set; }

	/// <summary>
	/// 是否优先返回RelateIO的值
	/// </summary>
	public virtual bool IsReturnRelateValue
	{
		get
		{
			if (Root is VmModuleSet)
			{
				return false;
			}
			return isReturnRelateValue;
		}
		set
		{
			if (isReturnRelateValue != value)
			{
				isReturnRelateValue = value;
			}
		}
	}

	public int Index { get; set; }

	/// <summary>
	/// 是否需要强制订阅
	/// </summary>
	public bool IsForce
	{
		get
		{
			if (!isForce.HasValue && !IsLeafNode)
			{
				isForce = Childs.Any((VmIO p) => p.IsForce);
			}
			return isForce ?? false;
		}
		internal set
		{
			isForce = value;
		}
	}

	/// <summary>
	/// 是否建议订阅
	/// </summary>
	public bool IsPrefer
	{
		get
		{
			if (!isPrefer.HasValue && !IsLeafNode)
			{
				isPrefer = Childs.Any((VmIO p) => p.IsPrefer);
			}
			return isPrefer ?? false;
		}
		internal set
		{
			isPrefer = value;
		}
	}

	public string AutoSubscribeName
	{
		get
		{
			return autoSubscribeName;
		}
		set
		{
			if (autoSubscribeName != value)
			{
				autoSubscribeName = value;
			}
		}
	}

	/// <summary>
	/// 是否允许自动订阅
	/// </summary>
	public bool AutoSubscribe
	{
		get
		{
			if (!autoSubscribe.HasValue && !IsLeafNode)
			{
				autoSubscribe = Childs.Any((VmIO p) => p.AutoSubscribe);
			}
			return autoSubscribe ?? true;
		}
		set
		{
			autoSubscribe = value;
		}
	}

	/// <summary>
	/// 是否允许被自动订阅
	/// </summary>
	public bool AutoSubscribeByOther
	{
		get
		{
			if (!autoSubscribeByOther.HasValue && !IsLeafNode)
			{
				autoSubscribeByOther = Childs.Any((VmIO p) => p.AutoSubscribeByOther);
			}
			return autoSubscribeByOther ?? true;
		}
		set
		{
			autoSubscribeByOther = value;
		}
	}

	/// <summary>
	/// 是否允许订阅
	/// </summary>
	public bool CanSubscribeA
	{
		get
		{
			return canSubscribe;
		}
		set
		{
			canSubscribe = value;
		}
	}

	public object Tag { get; set; }

	/// <summary>
	///             id+ 模块名+参数名
	/// </summary>
	public string ModulePathName
	{
		get
		{
			string text = "";
			if (this is VmConstantIO)
			{
				return UniqueName;
			}
			if (Root == null)
			{
				return AppLocalizationService.GetLang(UniqueName);
			}
			return Root.ID + " " + Root.UniqueName + "." + AppLocalizationService.GetLang(UniqueName);
		}
	}

	/// <summary>
	/// 是否为输出IO
	/// </summary>
	public bool IsOutput => Root.Outputs.GetAllIO().Contains(this);

	public override object Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (_Parent is VmIO { TypeName: "IMAGE" })
			{
				IsImageIOParent = true;
			}
		}
	}

	/// <summary>
	/// 是否结果显示IO,如果是，模块底层需要在执行时输出
	/// </summary>
	public bool IsResultShow
	{
		get
		{
			return isResultShow;
		}
		set
		{
			if (IsResultShow != value)
			{
				isResultShow = value;
				OnPropertyChanged("IsResultShow");
			}
		}
	}

	public event VmIOEventHandler ValueChanged;

	public event EventHandler RelatedIOChanged;

	private bool GetReadyState()
	{
		return RelateIO != null || (!IsLeafNode && !Childs.Any((VmIO p) => p != null && !p.IsReady));
	}

	/// <summary>
	/// 删除自身
	/// </summary>
	public void RemoveSelf()
	{
		ClearRelation();
		CollectionParent.Remove(this);
	}

	public bool CanRegisterSubscribe(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_SubscribeData> unRedoDataDone = unRedoOperation as IUnRedoDataDone<UnRedo_SubscribeData>;
		IEnumerable<IUnRedoActionOperation> enumerable = builder.Actions.Where((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_SubscribeData>);
		foreach (IUnRedoActionOperation item in enumerable)
		{
			if ((item as IUnRedoDataDone<UnRedo_SubscribeData>).Data.ModuleFullName == unRedoDataDone.Data.ModuleFullName)
			{
				return false;
			}
		}
		if (unRedoDataDone.Data.OldSubList is Expression<Func<object>> expression)
		{
			unRedoDataDone.Data.OldSubList = expression.Compile()();
		}
		return true;
	}

	protected void Subscribe_Undo(UnRedo_SubscribeData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (VmSolution.Instance[data.ModuleFullName] is VmModule vmModule)
			{
				vmModule.SetAllSubscribe(data.OldSubList);
			}
		});
	}

	protected void Subscribe_Redo(UnRedo_SubscribeData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (VmSolution.Instance[data.ModuleFullName] is VmModule vmModule)
			{
				vmModule.SetAllSubscribe(data.NewSubList);
			}
		});
	}

	protected void Subscribe_Update(UnRedo_SubscribeData data)
	{
		object newSubList = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetModuleAllSubscribe();
		data.NewSubList = newSubList;
	}

	internal virtual bool IsSuitable(string targetType, string sourceType)
	{
		if (sourceType == "string" || targetType == sourceType)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 获取订阅信息
	/// </summary>
	/// <returns></returns>
	public string GetSubscriptionInfo()
	{
		StringBuilder stringBuilder = new StringBuilder("(");
		bool flag = true;
		List<VmIO> list = new List<VmIO>();
		GetAllIo(list);
		foreach (VmIO item in list)
		{
			if (item.IsLeafNode)
			{
				if (item.RelateIO != null)
				{
					stringBuilder.Append(item.RelateIO.ModulePathName);
					flag = false;
				}
				else
				{
					stringBuilder.Append(" ");
				}
				if (Children.IndexOf(item) != Children.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
		}
		stringBuilder.Append(")");
		return flag ? "" : stringBuilder.ToString();
	}

	/// <summary>
	/// 迭代设置_relateIndex
	/// </summary>
	/// <param name="value"></param>
	private void SetRelateIndex(VmIO value)
	{
		_relateIndex = value;
		foreach (VmIO child in Children)
		{
			child.SetRelateIndex(value);
		}
	}

	private void LazyLoadRelateIO()
	{
		if (!Root.relateIO_IsLoaded)
		{
			Root.relateIO_IsLoaded = true;
			Root.LoadModuleRelateIO();
		}
	}

	/// <summary>
	/// 初始化RelateIndexIO，懒加载用
	/// </summary>
	/// <param name="vmIO"></param>
	public void InitRelateIndexIO(VmIO vmIO)
	{
		_relateIndex = vmIO;
	}

	/// <summary>
	/// 初始化IO，懒加载用
	/// </summary>
	/// <param name="vmIO"></param>
	public void InitRelateIO(VmIO vmIO)
	{
		_relateIO = vmIO;
	}

	internal void InvokeValueChangedEvent()
	{
		if (RaiseValueChanged)
		{
			VmSolution instance = VmSolution.Instance;
			if (instance != null && ((IVmSolution)instance).IsOpenSetValueToDisplay)
			{
				MergeIOLoopValue();
				ValueEventArgs e = new ValueEventArgs();
				e.Value = _value;
				e.ExecuteCount = ExecuteCount;
				e.ValueType = TypeName;
				Tuple<VmIO, ValueEventArgs> data = new Tuple<VmIO, ValueEventArgs>(this, e);
				VmSolution.Instance.EnqueueForCallBack(data);
			}
		}
	}

	private void MergeIOLoopValue()
	{
		if (!needMergeIOLoopValue)
		{
			return;
		}
		needMergeIOLoopValue = false;
		int num = 0;
		foreach (object value in _valueList)
		{
			if (value is Array array)
			{
				num += array.Length;
			}
		}
		object[] array2 = null;
		if (num <= 0)
		{
			return;
		}
		array2 = new object[num];
		int num2 = 0;
		foreach (object value2 in _valueList)
		{
			if (!(value2 is Array array3) || num2 >= num)
			{
				continue;
			}
			for (int i = 0; i < array3.Length; i++)
			{
				array2[num2] = array3.GetValue(i);
				num2++;
				if (num2 == num)
				{
					break;
				}
			}
		}
		_valueList.Clear();
		_value = array2;
	}

	internal void OnValueChanged(ValueEventArgs args)
	{
		ValueChanged?.Invoke(this, args);
	}

	void IVmIO.OnVarIOChanged(ValueEventArgs args)
	{
		ValueChanged?.Invoke(this, args);
	}

	internal void SetNoneValueWithoutRaiseEvent()
	{
		if (_value != null)
		{
			_value = null;
		}
	}

	public override object GetNode(string key)
	{
		if (key == "Value")
		{
			return Value;
		}
		return Value;
	}

	public void ClearSubscribe()
	{
		RelateIO = null;
		foreach (VmIO child in Childs)
		{
			child.ClearSubscribe();
		}
	}

	public virtual void Dispose()
	{
		if (disposedValue)
		{
			return;
		}
		foreach (VmIO item in Childs.ToList())
		{
			item.Dispose();
		}
		CollectionParent.Remove(this);
		RelateIO = null;
		disposedValue = true;
	}

	public object GetValue(uint excuteCount, int index, Dictionary<string, string> customConfig = null)
	{
		if (excuteCount != uint.MaxValue && excuteCount != ExecuteCount && excuteCount != RelateIO?.ExecuteCount && !(RelateIO is VmConstantIO))
		{
			Value = null;
			return null;
		}
		MergeIOLoopValue();
		if (Value is Array array && index >= 0)
		{
			if (array == null || array.Length == 0)
			{
				return null;
			}
			index = ((index < GetValueCount()) ? index : 0);
			object obj = (Value as Array)?.GetValue(index);
			if (obj is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX)
			{
				return iMVS_MODULE_STRING_VALUE_EX.strValue;
			}
			if (obj is ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data iMVS_MODULE_BYTEDATA_VALUE_EX_Data)
			{
				return iMVS_MODULE_BYTEDATA_VALUE_EX_Data.hexValue;
			}
			return obj;
		}
		return Value;
	}

	public int GetValueCount()
	{
		if (Value is Array)
		{
			if (isNull)
			{
				return 0;
			}
			return (Value as Array)?.Length ?? 0;
		}
		return 0;
	}

	public int GetCurValueCount()
	{
		MergeIOLoopValue();
		if (_value is Array)
		{
			if (isNull)
			{
				return 0;
			}
			return (_value as Array)?.Length ?? 0;
		}
		return 0;
	}

	public override string ToString()
	{
		return Root?.ToString() + "." + Name;
	}

	/// <summary>
	/// 获取叶子IO
	/// </summary>
	/// <param name="ls"></param>
	/// <returns></returns>
	public List<VmIO> GetAllLeafIO(List<VmIO> ls = null)
	{
		if (ls == null)
		{
			ls = new List<VmIO>();
		}
		if (IsLeafNode)
		{
			ls.Add(this);
		}
		else
		{
			Childs.ToList().ForEach((VmIO p) =>
			{
				p.GetAllLeafIO(ls);
			});
		}
		return ls;
	}

	public List<VmIO> GetAllIO(List<VmIO> ls = null)
	{
		if (ls == null)
		{
			ls = new List<VmIO>();
		}
		ls.Add(this);
		if (!IsLeafNode)
		{
			Childs.ToList().ForEach((VmIO p) =>
			{
				p.GetAllIO(ls);
			});
		}
		return ls;
	}

	public void GetAllIo(IList<VmIO> ios)
	{
		if (IsLeafNode)
		{
			ios.Add(this);
			return;
		}
		ios.Add(this);
		foreach (VmIO child in Childs)
		{
			if (child.IsLeafNode)
			{
				ios.Add(child);
			}
			else
			{
				child.GetAllIo(ios);
			}
		}
	}

	public void RemovePubIO()
	{
	}

	internal virtual void OnAddCollection(VmIOCollection vmIOCollection)
	{
		CollectionParent = vmIOCollection;
	}

	internal virtual void OnRemoveCollection()
	{
		Dispose();
	}

	/// <summary>
	/// 清除订阅
	/// </summary>
	protected List<Tuple<int, VmIO, VmIO>> ClearRelation(List<Tuple<int, VmIO, VmIO>> nextSubIO = null)
	{
		if (nextSubIO == null)
		{
			nextSubIO = new List<Tuple<int, VmIO, VmIO>>();
		}
		foreach (VmIO child in Children)
		{
			nextSubIO.AddRange(child.ClearRelation());
		}
		RelateIndex = null;
		RelateIO = null;
		if (IsLeafNode)
		{
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(Root.ID, Name);
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
			for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
				List<VmModule> subScribeVisible = Root.GetSubScribeVisible(Root.ID == 13000);
				VmModule vmModule = subScribeVisible.Single((VmModule p) => p.ID == subScribeInfo.nSubModuleID);
				string text = VM.PlatformSDKCS.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
				string text2 = VM.PlatformSDKCS.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
				string text3 = VM.PlatformSDKCS.StringUtil.UTF8GetString(subScribeInfo.strIndex);
				uint nIndexModuleID = subScribeInfo.nIndexModuleID;
				uint nIsIndexConstant = subScribeInfo.nIsIndexConstant;
				int item = 0;
				if (Name == text3 && nIndexModuleID == Root.ID)
				{
					item = 1;
					if (Name == text2)
					{
						item = 2;
					}
				}
				VmIO leafIO = vmModule.GetLeafIO(text);
				nextSubIO.Add(new Tuple<int, VmIO, VmIO>(item, leafIO, leafIO.RelateIndex));
			}
			foreach (Tuple<int, VmIO, VmIO> item4 in nextSubIO)
			{
				int item2 = item4.Item1;
				VmIO item3 = item4.Item2;
				switch (item2)
				{
				case 0:
					item3.RelateIndex = null;
					item3.RelateIO = null;
					break;
				case 1:
					item3.RelateIndex = null;
					break;
				case 2:
					item3.RelateIndex = null;
					item3.RelateIO = null;
					break;
				}
			}
		}
		return nextSubIO;
	}

	private void SetValue<T>(IEnumerable<T> newValue, bool needRaiseEvent = true)
	{
		if (newValue is IEnumerable<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data> enumerable && TypeName != "image")
		{
			foreach (ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data item in enumerable)
			{
				item.FillData();
			}
		}
		_value = newValue;
		needMergeIOLoopValue = false;
		if (_valueList.Count == 0)
		{
			_valueList.Add(newValue);
		}
		else if (IsImageIOParent)
		{
			_valueList[0] = newValue;
		}
		else
		{
			_valueList.Add(newValue);
			needMergeIOLoopValue = true;
		}
		if (needRaiseEvent)
		{
			InvokeValueChangedEvent();
		}
	}

	internal void SetValueFromServer(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data struResultInfo)
	{
		switch (struResultInfo.nParamType)
		{
		case 1:
			SetValue(Array.ConvertAll(struResultInfo.pIntValue, (Converter<int, int?>)((int s) => s)));
			break;
		case 2:
			SetValue(Array.ConvertAll(struResultInfo.pFloatValue, (Converter<float, float?>)((float s) => s)));
			break;
		case 3:
			SetValue(struResultInfo.pStringValue);
			break;
		case 4:
			SetValue(struResultInfo.pImageValue);
			break;
		case 5:
			SetValue(struResultInfo.pChunkValue);
			break;
		case 6:
			SetValue(struResultInfo.pByteValue);
			break;
		case 7:
			SetValue(struResultInfo.pDoubleValue);
			break;
		}
	}

	/// <summary>
	/// 添加默认值null
	/// </summary>
	internal void SetValueFromDefault()
	{
		switch (TypeName.ToLower())
		{
		case "int":
			SetValue(new int?[1], needRaiseEvent: false);
			break;
		case "float":
			SetValue(new float?[1], needRaiseEvent: false);
			break;
		case "string":
			SetValue(new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[1]
			{
				new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
				{
					strValue = null
				}
			}, needRaiseEvent: false);
			break;
		case "double":
			SetValue(new double?[1], needRaiseEvent: false);
			break;
		}
	}

	internal void SetIsReturnRelateValueProperty(bool value)
	{
		IsReturnRelateValue = value;
		if (Children.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < Children.Count; i++)
		{
			if (Children[i].isReturnRelateValue != value)
			{
				Children[i].SetIsReturnRelateValueProperty(value);
			}
		}
	}

	public VmIO()
	{
		Childs.Parent = this;
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data struResultInfo = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data
		{
			nParamType = 1
		};
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 2;
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 3;
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 4;
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 5;
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 6;
		SetValueFromServer(this, ref struResultInfo);
		struResultInfo.nParamType = 7;
		SetValueFromServer(this, ref struResultInfo);
		_value = null;
	}

	internal static void SetValueFromServer(VmIO io, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data struResultInfo, bool needRaiseEvent = false)
	{
		if (io.TypeName == null)
		{
			return;
		}
		switch ((ModuleManager.ParamTypeEnum)struResultInfo.nParamType)
		{
		case ModuleManager.ParamTypeEnum.IntType:
			io.SetValue(Array.ConvertAll(struResultInfo.pIntValue, (Converter<int, int?>)((int s) => s)), needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.FloatType:
			io.SetValue(Array.ConvertAll(struResultInfo.pFloatValue, (Converter<float, float?>)((float s) => s)), needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.StringType:
			io.SetValue(struResultInfo.pStringValue, needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.ImageType:
			io.SetValue(struResultInfo.pImageValue, needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.ChunkType:
			io.SetValue(struResultInfo.pChunkValue, needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.ByteType:
			io.SetValue(struResultInfo.pByteValue, needRaiseEvent);
			break;
		case ModuleManager.ParamTypeEnum.DoubleType:
			io.SetValue(struResultInfo.pDoubleValue, needRaiseEvent);
			break;
		}
	}

	private void GetUnBindInfo(VmIO pubIO, VmIO subIO, ref List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO> UnbindList)
	{
		if (pubIO.IsLeafNode && subIO.IsLeafNode)
		{
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO item = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO
			{
				nModuleId = ((IVmOwner)pubIO).Owner.ID,
				strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(pubIO.Name, 128),
				stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
				{
					eVarType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE,
					stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
					{
						eIndexType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL,
						strIndexConstant = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("All", 256),
						stModuleParam = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
						{
							nModuleId = (int)((IVmOwner)subIO).Owner.ID,
							byParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(subIO.Name, 128)
						}
					}
				}
			};
			switch (pubIO.TypeName)
			{
			case "int":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_INT;
				break;
			case "float":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_FLOAT;
				break;
			case "string":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING;
				break;
			case "pointset":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_CHUNK;
				break;
			case "image":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_IMAGE;
				break;
			case "byte":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_BYTEARRAY;
				break;
			case "double":
				item.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_DOUBLE;
				break;
			}
			UnbindList.Add(item);
		}
		else
		{
			for (int i = 0; i < pubIO.Childs.Count; i++)
			{
				GetUnBindInfo(pubIO.Childs[i], subIO.Children[i], ref UnbindList);
			}
		}
	}

	/// <summary>
	/// 解绑与变量的绑定关系，不考虑IO的情况，适用于名称修改
	/// </summary>
	/// <returns></returns>
	public string UnBindingVariableWithNoIo(string varName, string varTypeName, VmModule varModule)
	{
		LogHelper.Info("输出参数" + ((IVmFrameBase)this).FullName + " try UnBinding Variable " + varName);
		if (varModule != null && ((IVmOwner)this).Owner != null)
		{
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST
			{
				astBindGlobalVarList = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO[128]
			};
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO iMVS_UNBIND_GLOBALVAR_PARAM_INFO = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO
			{
				nModuleId = varModule.ID,
				strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(varName, 128),
				stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
				{
					eVarType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE,
					stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
					{
						eIndexType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL,
						strIndexConstant = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("All", 256),
						stModuleParam = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
						{
							nModuleId = (int)((IVmOwner)this).Owner.ID,
							byParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(((IVmFrameBase)this).Name, 128)
						}
					}
				}
			};
			switch (varTypeName)
			{
			case "int":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_INT;
				break;
			case "float":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_FLOAT;
				break;
			case "string":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING;
				break;
			case "pointset":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_CHUNK;
				break;
			case "image":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_IMAGE;
				break;
			case "byte":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_BYTEARRAY;
				break;
			case "double":
				iMVS_UNBIND_GLOBALVAR_PARAM_INFO.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_DOUBLE;
				break;
			}
			stGlobalVarInfo.astBindGlobalVarList[0] = iMVS_UNBIND_GLOBALVAR_PARAM_INFO;
			stGlobalVarInfo.nNum = 1u;
			try
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindGlobalVarParam(stGlobalVarInfo);
				((IVmIO)this).Tag = null;
				(this as ModelBase).OnPropertyChanged("Tag");
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return varName;
		}
		throw new Exception(AppLocalizationService.GetLang("Lang_GlobalVariableGetModuleListERR"));
	}

	public void UnBindingGlobalVariable(string varName, VmModule varModule)
	{
		LogHelper.Info("输出参数" + ((IVmFrameBase)this).FullName + " try UnBinding GlobalVariable " + varName);
		if (varModule != null && ((IVmOwner)this).Owner != null)
		{
			int iD = (int)varModule.ID;
			VmIO vmIO = varModule.Outputs.FirstOrDefault((VmIO x) => x.Name == varName);
			if (vmIO == null)
			{
				LogHelper.Error("UnBindingVariableWithNoIo is error:io name is not exit:" + varName);
				UnBindingVariableWithNoIo(varName, ((ITypeName)this).TypeName, varModule);
			}
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST
			{
				astBindGlobalVarList = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO[128]
			};
			List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO> UnbindList = new List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO>();
			GetUnBindInfo(vmIO, this, ref UnbindList);
			for (int num = 0; num < UnbindList.Count; num++)
			{
				stGlobalVarInfo.astBindGlobalVarList[num] = UnbindList[num];
			}
			stGlobalVarInfo.nNum = (uint)UnbindList.Count;
			try
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindGlobalVarParam(stGlobalVarInfo);
				((IVmIO)this).Tag = null;
				(this as ModelBase).OnPropertyChanged("Tag");
				return;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		throw new Exception(AppLocalizationService.GetLang("Lang_GlobalVariableGetModuleListERR"));
	}

	/// <summary>
	/// 解除与全局变量的绑定关系
	/// </summary>
	public string UnBindingGlobalVariable()
	{
		string globalVarName = null;
		if (((IVmIO)this).Tag != null)
		{
			IVariable variable = ((IVmIO)this).Tag as IVariable;
			globalVarName = variable?.Name;
			LogHelper.Info("输出参数" + ((IVmFrameBase)this).FullName + " try UnBinding GlobalVariable " + globalVarName);
			if (!(variable.Owner is VmModule vmModule) || ((IVmOwner)this).Owner == null)
			{
				throw new Exception(AppLocalizationService.GetLang("Lang_GlobalVariableGetModuleListERR"));
			}
			int iD = (int)vmModule.ID;
			VmIO vmIO = vmModule.Outputs.FirstOrDefault((VmIO x) => x.Name == globalVarName);
			if (vmIO == null)
			{
				LogHelper.Error("UnBindingVariableWithNoIo is error:io name is not exit:" + globalVarName);
				UnBindingVariableWithNoIo(globalVarName, ((ITypeName)this).TypeName, vmModule);
				return globalVarName;
			}
			ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST
			{
				astBindGlobalVarList = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO[128]
			};
			List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO> UnbindList = new List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO>();
			GetUnBindInfo(vmIO, this, ref UnbindList);
			for (int num = 0; num < UnbindList.Count; num++)
			{
				stGlobalVarInfo.astBindGlobalVarList[num] = UnbindList[num];
			}
			stGlobalVarInfo.nNum = (uint)UnbindList.Count;
			try
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindGlobalVarParam(stGlobalVarInfo);
				((IVmIO)this).Tag = null;
				(this as ModelBase).OnPropertyChanged("Tag");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		return globalVarName;
	}
}
public class VmIOCollection : ObservableCollection<VmIO>
{
	internal Dictionary<int, VmIO> allIos = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOsWithoutTimeStamp = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOs = new Dictionary<int, VmIO>();

	public object Parent { get; internal set; }

	public bool IsReady => !this.Any((VmIO p) => !p.IsReady);

	public VmIO this[string name] => GetIO(name);

	public VmIOCollection()
	{
		Dictionary<int, VmIO>.ValueCollection values = leafIOsWithoutTimeStamp.Values;
	}

	public VmIOCollection(IEnumerable<VmIO> collection)
		: base(collection)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (VmIO item in e.NewItems.OfType<VmIO>())
			{
				item.OnAddCollection(this);
				if (item.IsLeafNode)
				{
					AddLeafIO(item);
				}
				AddAllIO(item);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (VmIO item2 in e.OldItems.OfType<VmIO>())
			{
				item2.OnRemoveCollection();
				RemoveLeafIO(item2);
				RemoveAllIO(item2);
			}
			break;
		}
		default:
			throw new Exception("未实现");
		}
	}

	public VmIO GetIO(string name)
	{
		if (name != null && name != "NULL")
		{
			VmIO value = null;
			if (allIos.TryGetValue(name.GetHashCode(), out value))
			{
				return value;
			}
			string text = string.Empty;
			if (allIos.Count > 0)
			{
				text = AppLocalizationService.UnDoTranslate(name);
				if (allIos.TryGetValue(text.GetHashCode(), out value))
				{
					return value;
				}
			}
			return CheckIosTrans(name, text);
		}
		return null;
	}

	private VmIO CheckIosTrans(string name, string str)
	{
		for (int i = 0; i <= Count - 1; i++)
		{
			if (base[i].Name == name || base[i].Name == str || AppLocalizationService.GetLang(base[i].Name) == name)
			{
				return base[i];
			}
			VmIO vmIO = base[i].Childs.CheckIosTrans(name, str);
			if (vmIO != null)
			{
				return vmIO;
			}
		}
		return null;
	}

	public void SetParent(object parent)
	{
		using IEnumerator<VmIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			VmIO current = enumerator.Current;
			current.Parent = parent;
			current.Childs.SetParent(current);
		}
	}

	public void SetRoot(VmModule root)
	{
		using IEnumerator<VmIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			VmIO current = enumerator.Current;
			current.Root = root;
			current.Childs.SetRoot(root);
		}
	}

	public void SetExecuteCount(uint executeTime)
	{
		foreach (VmIO value in allIos.Values)
		{
			value._ExecuteCount = executeTime;
		}
	}

	/// <summary>
	/// 获得叶子节点
	/// </summary>
	/// <param name="name">名称</param>
	/// <returns></returns>
	public VmIO GetLeafIO(string name)
	{
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (current.IsLeafNode)
				{
					if (current.Name == name)
					{
						return current;
					}
					continue;
				}
				VmIO leafIO = current.Childs.GetLeafIO(name);
				if (leafIO == null)
				{
					continue;
				}
				return leafIO;
			}
		}
		return null;
	}

	/// <summary>
	/// 获取非叶子节点IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetAllTrunkIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (!current.IsLeafNode)
				{
					ios.Add(current);
					current.Childs.GetAllTrunkIO(ios);
				}
			}
		}
		return ios;
	}

	/// <summary>
	/// 获取所有节点IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetAllIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				ios.Add(current);
				current.Childs.GetAllIO(ios);
			}
		}
		return ios;
	}

	public List<VmIO> GetAllLeafIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (current.IsLeafNode)
				{
					ios.Add(current);
				}
				else
				{
					current.Childs.GetAllLeafIO(ios);
				}
			}
		}
		return ios;
	}

	/// <summary>
	/// 获取所有组合IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetCombinationIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (!current.IsLeafNode)
				{
					ios.Add(current);
					current.Childs.GetCombinationIO(ios);
				}
			}
		}
		return ios;
	}

	internal void AddAllIO(VmIO allIO)
	{
		allIos.Add(allIO.Name.GetHashCode(), allIO);
		allIO.PropertyChanged += AllIO_PropertyChanged;
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.AddAllIO(allIO);
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.AddAllIO(allIO);
		}
	}

	private void AllIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			KeyValuePair<int, VmIO> keyValuePair = allIos.First((KeyValuePair<int, VmIO> p) => p.Value == sender);
			int key = keyValuePair.Key;
			string name = keyValuePair.Value.Name;
			int hashCode = name.GetHashCode();
			allIos.Remove(key);
			allIos.Add(hashCode, keyValuePair.Value);
			if (leafIOsWithoutTimeStamp.TryGetValue(key, out var _))
			{
				leafIOsWithoutTimeStamp.Remove(key);
				leafIOsWithoutTimeStamp.Add(hashCode, keyValuePair.Value);
			}
			if (leafIOs.TryGetValue(key, out var _))
			{
				leafIOs.Remove(key);
				leafIOs.Add(hashCode, keyValuePair.Value);
			}
		}
	}

	internal void RemoveAllIO(VmIO allIO)
	{
		allIos.Remove(allIO.Name.GetHashCode());
		allIO.PropertyChanged -= AllIO_PropertyChanged;
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.RemoveAllIO(allIO);
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.RemoveAllIO(allIO);
		}
	}

	internal void AddLeafIO(VmIO leafIO)
	{
		if (!leafIOs.ContainsKey(leafIO.Name.GetHashCode()))
		{
			leafIOs.Add(leafIO.Name.GetHashCode(), leafIO);
			if (!VmModule.fTimeStamp.Contains(leafIO.Name))
			{
				leafIOsWithoutTimeStamp.Add(leafIO.Name.GetHashCode(), leafIO);
			}
			if (Parent is VmIO vmIO)
			{
				vmIO.CollectionParent.AddLeafIO(leafIO);
				vmIO.CollectionParent.RemoveLeafIO(vmIO);
			}
			else if (Parent is VmModule vmModule)
			{
				vmModule.AddLeafIO(leafIO);
			}
		}
	}

	internal void RemoveLeafIO(VmIO leafIO)
	{
		leafIOs.Remove(leafIO.Name.GetHashCode());
		if (!VmModule.fTimeStamp.Contains(leafIO.Name))
		{
			leafIOsWithoutTimeStamp.Remove(leafIO.Name.GetHashCode());
		}
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.RemoveLeafIO(leafIO);
			if (vmIO.IsLeafNode)
			{
				vmIO.CollectionParent.AddLeafIO(vmIO);
			}
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.RemoveLeafIO(leafIO);
		}
	}
}
public class VmConstantIO : VmIO
{
	public override IEnumerable Value
	{
		get
		{
			return TypeName switch
			{
				"int" => (IEnumerable)new int[1] { Convert.ToInt32(name) }, 
				"float" => new float[1] { Convert.ToSingle(name) }, 
				"string" => new string[1] { name }, 
				"byte" => new byte[1] { Convert.ToByte(name) }, 
				"double" => new double[1] { (int)Convert.ToByte(name) }, 
				_ => null, 
			};
		}
		set
		{
		}
	}
}
/// <summary>
/// 矩形数据接口
/// </summary>
public interface IVmRect
{
	/// <summary>
	/// 坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 宽度
	/// </summary>
	float Width { get; }

	/// <summary>
	/// 高度
	/// </summary>
	float Height { get; }
}
/// <summary>
/// 轮廓点集接口
/// </summary>
public interface IVmContourPoints
{
	/// <summary>
	/// 等级点集
	/// </summary>
	IVmLevelPoint[] LevelPoint { get; }

	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }
}
/// <summary>
/// 圆环信息接口
/// </summary>
public interface IVmROIAnnulus
{
	/// <summary>
	/// 中心坐标
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 内圆半径
	/// </summary>
	float InnerRadius { get; }

	/// <summary>
	/// 外圆半径
	/// </summary>
	float OuterRadius { get; }

	/// <summary>
	/// 起始角度
	/// </summary>
	float StartAngle { get; }

	/// <summary>
	/// 角度范围
	/// </summary>
	float AngleExtend { get; }
}
/// <summary>
/// 基准信息接口
/// </summary>
public interface IVmFixturePointInfo
{
	/// <summary>
	/// 点
	/// </summary>
	IVmPoint Point { get; }

	/// <summary>
	/// 角度
	/// </summary>
	float Angle { get; }

	/// <summary>
	/// 尺度X
	/// </summary>
	float ScaleX { get; }

	/// <summary>
	/// 尺度Y
	/// </summary>
	float ScaleY { get; }
}
/// <summary>
/// 位置修正接口
/// </summary>
public interface IVmFixture
{
	/// <summary>
	/// 基准点信息
	/// </summary>
	IVmFixturePointInfo FixtureInfo { get; }

	/// <summary>
	/// 运行点信息
	/// </summary>
	IVmFixturePointInfo UnFixtureInfo { get; }
}
/// <summary>
/// 圆信息接口
/// </summary>
public interface IVmCircle
{
	/// <summary>
	/// 圆心坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 半径
	/// </summary>
	float Radius { get; }
}
/// <summary>
/// 椭圆信息接口
/// </summary>
public interface IVmEllipse
{
	/// <summary>
	/// 椭圆心坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// 长半轴
	/// </summary>
	float MajorRadius { get; }

	/// <summary>
	/// 短半轴
	/// </summary>
	float MinorRadius { get; }

	/// <summary>
	/// 角度
	/// </summary>
	float Angle { get; }
}
/// <summary>
/// 线信息接口
/// </summary>
public interface IVmLine
{
	/// <summary>
	/// 线起点
	/// </summary>
	IVmPoint StartPoint { get; }

	/// <summary>
	/// 线终点
	/// </summary>
	IVmPoint EndPoint { get; }
}
/// <summary>
/// 等级
/// </summary>
public enum VmLevelEnum
{
	/// <summary>
	/// 差
	/// </summary>
	BED,
	/// <summary>
	/// 次级
	/// </summary>
	BELOWNORMAL,
	/// <summary>
	/// 正常
	/// </summary>
	NORMAL
}
/// <summary>
/// 等级点
/// </summary>
public interface IVmLevelPoint
{
	/// <summary>
	/// 位置
	/// </summary>
	IVmPoint Point { get; }

	/// <summary>
	/// 等级
	/// </summary>
	VmLevelEnum VmLevelEnum { get; }
}
/// <summary>
/// 点信息接口
/// </summary>
public interface IVmPoint
{
	/// <summary>
	/// 点X值
	/// </summary>
	float X { get; }

	/// <summary>
	/// 点Y值
	/// </summary>
	float Y { get; }
}
/// <summary>
/// ROI信息接口
/// </summary>
public interface IVmROIBox
{
	/// <summary>
	/// 坐标信息
	/// </summary>
	IVmPoint CenterPoint { get; }

	/// <summary>
	/// ROI宽度
	/// </summary>
	float Width { get; }

	/// <summary>
	/// ROI高度
	/// </summary>
	float Height { get; }

	/// <summary>
	/// ROI角度
	/// </summary>
	float Angle { get; }
}
/// <summary>
/// 姿态位置信息接口
/// </summary>
public interface IVmPosture
{
	/// <summary>
	/// 平面坐标
	/// </summary>
	IVmPoint Point { get; }

	/// <summary>
	/// R坐标
	/// </summary>
	float R { get; }
}
/// <summary>
/// 多边形ROI信息接口
/// </summary>
public interface IVmROIPolygon
{
	/// <summary>
	/// 数量
	/// </summary>
	int Num { get; }

	/// <summary>
	/// 点集
	/// </summary>
	IVmPoint[] Points { get; }
}
/// <summary>
/// 类别信息接口
/// </summary>
public interface IVmClassInfo
{
	/// <summary>
	/// 分类名称
	/// </summary>
	string ClassName { get; }

	/// <summary>
	/// 灰度值
	/// </summary>
	int GrayValue { get; }
}
/// <summary>
/// 图像数据接口
/// </summary>
public interface IVmImageData
{
	/// <summary>
	/// 图像宽度
	/// </summary>
	int Width { get; }

	/// <summary>
	/// 图像高度
	/// </summary>
	int Height { get; }

	/// <summary>
	/// 图像数据
	/// </summary>
	IntPtr Data { get; }

	/// <summary>
	/// 图像数据长度
	/// </summary>
	int DataLenth { get; }

	/// <summary>
	/// 图像像素格式
	/// </summary>
	int ImageFormat { get; }
}
/// <summary>
/// 像素分类信息接口
/// </summary>
public interface IVmPixelImageData
{
	/// <summary>
	/// 像素信息
	/// </summary>
	IVmImageData ImageData { get; }

	/// <summary>
	/// 分类信息
	/// </summary>
	IVmClassInfo[] ClassInfo { get; }
}
public class VmDynamicIODefine
{
	public struct IoNameInfo(string aName, IMVS_MODULE_BASE_DATA_TYPE aTypeName)
	{
		public string Name = aName;

		public IMVS_MODULE_BASE_DATA_TYPE TypeName = aTypeName;
	}
}
/// <summary>
/// 数据给到服务
/// </summary>
public class UserData : IUserData
{
	public VmModule Parent;

	public bool isUsedForDynamicUIParam;

	public const string SplitStr = "&?;?";

	private static string[] SplitStrs = new string[1] { "&?;?" };

	public virtual byte[] this[string key]
	{
		get
		{
			if (!Parent.IsActive || Parent.IsOnDispose)
			{
				return null;
			}
			try
			{
				LogHelper.Info($"获取userdata模块ID名为{Parent.ID} {Parent.Name},key为{key}");
				return GetUIParamValue(key);
			}
			catch (VmException ex)
			{
				LogHelper.Error(ex.errorMessage);
				throw ex;
			}
			catch (Exception ex2)
			{
				LogHelper.Error(ex2.Message);
				throw VmSolution.GetVmException(ex2);
			}
		}
		set
		{
			if (Parent == null || Parent.IsOnDispose)
			{
				return;
			}
			if (Parent.IsGlobalModu || key == "CheckedImages" || key == "DESIGNERBUFFER" || key == "ConfigAvailable")
			{
				SetUIParamValue(key, value);
			}
			else if (Parent.IsDynamicModu)
			{
				IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
				if (unRedoService != null && unRedoService.ValiteType("ModifyConfig"))
				{
					RecordAllUserData();
					SetUIParamValue(key, value);
					return;
				}
				IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
				if (unRedoService2 == null || !unRedoService2.ValiteType("DeleteModule"))
				{
					IUnRedoService unRedoService3 = Ioc.Get<IUnRedoService>();
					if (unRedoService3 == null || !unRedoService3.ValiteType("CopyModule"))
					{
						if (key.Contains("DynamicIO"))
						{
							SetUIParamValue(key, value);
							return;
						}
						byte[] uIParamValue = GetUIParamValue(key);
						SetUIParamValue(key, value);
						RecordSingleData(uIParamValue, value, key);
						return;
					}
				}
				if (key.Contains("SourceIndex") || key.Contains("TargetIndex") || key.Contains("Position"))
				{
					byte[] uIParamValue2 = GetUIParamValue(key);
					RecordSingleData(uIParamValue2, value, key);
				}
				else
				{
					RecordAllUserData();
				}
				SetUIParamValue(key, value);
			}
			else
			{
				byte[] uIParamValue3 = GetUIParamValue(key);
				SetUIParamValue(key, value);
				if (uIParamValue3 != value && (!(key == "CheckItemParamReady") || (uIParamValue3 != null && (uIParamValue3 == null || value == null || !(Hik.Util.StringUtil.UTF8GetString(uIParamValue3) == Hik.Util.StringUtil.UTF8GetString(value))))))
				{
					RecordSingleData(uIParamValue3, value, key);
				}
			}
		}
	}

	private void RecordAllUserData()
	{
		Expression<Func<object>> oldValue = () => Parent.GetAllUserData();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + Parent.FullName.Substring(Parent.FullName.LastIndexOf(',') + 1) + "ALL_USERDATA";
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData_Redo, UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = Parent.FullName,
			IsAllUserData = true,
			PropertyKey = "ALL_USERDATA",
			OldValue = oldValue,
			NewValue = null
		}, UserData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterUserData(builder, operation));
	}

	private void RecordSingleData(object oldValue, object newValue, string key)
	{
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + Parent.FullName.Substring(Parent.FullName.LastIndexOf(',') + 1) + key;
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData_Redo, UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = Parent.FullName,
			IsAllUserData = false,
			PropertyKey = key,
			OldValue = oldValue,
			NewValue = newValue
		}), displayName);
	}

	private byte[] GetUIParamValue(string key)
	{
		if (isUsedForDynamicUIParam)
		{
			string[] array = key.Split(SplitStrs, StringSplitOptions.None);
			return ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicUIParamValue(Parent.ID, array[0], (array.Count() > 1) ? array[1] : "");
		}
		return ServerSDKManager.serverSDKManager.mModuleManager.GetUIParamValueByKey(Parent.ID, key);
	}

	private void SetUIParamValue(string key, byte[] value)
	{
		if (isUsedForDynamicUIParam)
		{
			string[] array = key.Split(SplitStrs, StringSplitOptions.None);
			ServerSDKManager.serverSDKManager.mModuleManager.SetDynamicUIParamValue(Parent.ID, array[0], value, (array.Count() > 1) ? array[1] : "");
		}
		else
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetUIParamValue(Parent.ID, key, value);
		}
	}

	internal bool CanRegisterUserData(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_UserData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_UserData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.IsAllUserData && unRedoDataDone.Data.ModuleFullName == unRedoDone.Data.ModuleFullName) != null)
		{
			return false;
		}
		IRootParam rootParam = builder as IRootParam;
		if (rootParam.RootOperType != "ModifyConfig" && rootParam.RootOperType != "DeleteModule" && rootParam.RootOperType != "CopyModule")
		{
			return false;
		}
		if (unRedoDone.Data.OldValue is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldValue = expression.Compile()();
		}
		return true;
	}

	internal void UserData_Undo(UnRedo_UserData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			UnRedo_UserData unRedo_UserData = data;
			object obj = VmSolution.Instance[unRedo_UserData.ModuleFullName];
			if (obj != null)
			{
				(obj as VmModule).SetUserData(unRedo_UserData.PropertyKey, unRedo_UserData.OldValue, data.IsEnd);
			}
		});
	}

	internal void UserData_Redo(UnRedo_UserData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			UnRedo_UserData unRedo_UserData = data;
			object obj = VmSolution.Instance[unRedo_UserData.ModuleFullName];
			if (obj != null)
			{
				(obj as VmModule).SetUserData(unRedo_UserData.PropertyKey, unRedo_UserData.NewValue, data.IsEnd);
			}
		});
	}

	internal void UserData_Update(UnRedo_UserData data)
	{
		object newValue = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetAllUserData();
		data.NewValue = newValue;
	}
}
/// <summary>
/// 数据设置到底层模块，包括算法参数和二进制数据
/// </summary>
public class ModuleParam : IParamsConfig, IUserStringData, IUserBytesData, IParent, IData
{
	public VmModule Parent;

	public uint TimeOut { get; set; }

	public virtual string this[string key]
	{
		get
		{
			string strValue = "";
			if (!Parent.IsOnDispose)
			{
				if (Parent is VmModuleSet && key.StartsWith("%"))
				{
					string[] array = key.Split(',');
					ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicRunParamValue(Parent.ID, array[0], ref strValue, bThrowException: true, (array.Count() > 1) ? array[1] : "");
				}
				else
				{
					ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(Parent.ID, key, ref strValue, bThrowException: true);
				}
			}
			return strValue;
		}
		set
		{
			if (!Parent.IsOnDispose)
			{
				if (Parent.IsGlobalModu)
				{
					SetValueBySDK(key, value);
					return;
				}
				RecordParamUnRedo(key);
				SetValueBySDK(key, value);
				Parent.OnModuleParamChanged(key);
			}
		}
	}

	byte[] IUserBytesData.this[string key]
	{
		get
		{
			byte[] data = null;
			if (!Parent.IsOnDispose)
			{
				if (Parent is VmModuleSet && key.StartsWith("%"))
				{
					string[] array = key.Split(',');
					ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicBinaryParamValue(Parent.ID, array[0], ref data, (array.Count() > 1) ? array[1] : "");
				}
				else
				{
					int binaryData = ServerSDKManager.serverSDKManager.mModuleManager.GetBinaryData(Parent.ID, key, ref data, TimeOut);
					if (binaryData != 0)
					{
						throw new Exception($"{binaryData:X000}");
					}
				}
			}
			return data;
		}
		set
		{
			if (Parent.IsOnDispose)
			{
				return;
			}
			if (Parent.IsContainsModel)
			{
				Expression<Func<object>> oldModel = () => Parent.GetModel();
				string displayName = AppLocalizationService.GetLang("Lang_Edit") + Parent.FullName + AppLocalizationService.GetLang("模型");
				Ioc.Get<IUnRedoService>()?.Register(new ModelUnRedoOperation(Model_Redo, Model_Undo, Model_Update, new UnRedo_ModelData
				{
					ModuleFullName = Parent.FullName,
					OldModel = oldModel,
					NewModel = null
				}), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterModel(builder, operation));
			}
			int num = -536870657;
			if (Parent is VmModuleSet && key.StartsWith("%"))
			{
				string[] array = key.Split(',');
				num = ServerSDKManager.serverSDKManager.mModuleManager.SetDynamicBinaryParamValue(Parent.ID, array[0], value, (array.Count() > 1) ? array[1] : "");
			}
			else
			{
				num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(Parent.ID, key, value, TimeOut);
			}
			if (num != 0)
			{
				throw new Exception($"{num:X000}");
			}
		}
	}

	public string XmlPath { get; set; }

	object IParent.Parent
	{
		get
		{
			return Parent;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public object Data { get; set; }

	private void RecordParamUnRedo(string key)
	{
		if (Parent is VmModuleSet && key.StartsWith("%"))
		{
			return;
		}
		Expression<Func<object>> oldParamList = () => Parent.GetModuleAllParams();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + Parent.FullName + AppLocalizationService.GetLang("Tab_Params");
		Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
		{
			ModuleFullName = Parent.FullName,
			OldParamList = oldParamList,
			NewParamList = null
		}, Parent.IsGression), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterParam(builder, operation));
		if (Parent.IsContainsModel && Parent.IsConfigTriggerSaveModel)
		{
			Expression<Func<object>> oldModel = () => Parent.GetModel();
			string displayName2 = AppLocalizationService.GetLang("Lang_Edit") + Parent.FullName + AppLocalizationService.GetLang("模型");
			Ioc.Get<IUnRedoService>()?.Register(new ModelUnRedoOperation(Model_Redo, Model_Undo, Model_Update, new UnRedo_ModelData
			{
				ModuleFullName = Parent.FullName,
				OldModel = oldModel,
				NewModel = null
			}), displayName2, (IBuilder builder, IUnRedoOperation operation) => CanRegisterModel(builder, operation));
		}
	}

	private void SetValueBySDK(string key, string value)
	{
		if (Parent is VmModuleSet && key.StartsWith("%"))
		{
			string[] array = key.Split(',');
			ServerSDKManager.serverSDKManager.mModuleManager.SetDynamicRunParamValue(Parent.ID, array[0], value, bThrowException: true, (array.Count() > 1) ? array[1] : "");
		}
		else
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(Parent.ID, key, value, bThrowException: true);
		}
	}

	private bool CanRegisterModel(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_ModelData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_ModelData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_ModelData> unRedoDataDone && unRedoDataDone.Data.ModuleFullName == unRedoDone.Data.ModuleFullName) != null)
		{
			return false;
		}
		if ((builder as IRootParam).RootOperType != "ModifyConfig")
		{
			return false;
		}
		if (unRedoDone.Data.OldModel is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldModel = expression.Compile()();
		}
		return true;
	}

	private void Model_Undo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		(obj as VmModule)?.ImportModel(data.OldModel);
	}

	private void Model_Redo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		(obj as VmModule)?.ImportModel(data.NewModel);
	}

	private void Model_Update(UnRedo_ModelData data)
	{
		byte[] newModel = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetModel();
		data.NewModel = newModel;
	}

	private bool CanRegisterParam(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_ParamsData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_ParamsData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_ParamsData> unRedoDataDone && unRedoDataDone.Data.ModuleFullName == unRedoDone.Data.ModuleFullName) != null)
		{
			return false;
		}
		if ((builder as IRootParam).RootOperType != "ModifyConfig")
		{
			return false;
		}
		if (VmSolution.Instance[unRedoDone.Data.ModuleFullName] is IVmProcedure)
		{
			return false;
		}
		if (unRedoDone.Data.OldParamList is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldParamList = expression.Compile()();
		}
		return true;
	}

	private void Param_Undo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		try
		{
			(obj as VmModule)?.SetAllParams(data.OldParamList);
		}
		catch (Exception)
		{
		}
		if (!(obj is IMVSGroup))
		{
			(obj as VmModule)?.ReFlashReadyState();
		}
	}

	private void Param_Redo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.ModuleFullName];
		try
		{
			(obj as VmModule)?.SetAllParams(data.NewParamList);
		}
		catch (Exception)
		{
		}
		if (!(obj is IMVSGroup))
		{
			(obj as VmModule)?.ReFlashReadyState();
		}
	}

	private void Param_Update(UnRedo_ParamsData data)
	{
		object newParamList = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetModuleAllParams();
		data.NewParamList = newParamList;
	}
}
public class VmModuleCommon : VmModule
{
	public VmModuleCommon(ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo)
		: base(moduleInfo)
	{
	}
}
public class VmModuleCollection<T> : ObservableCollection<T>
{
	public T this[string key]
	{
		get
		{
			T val = this.FirstOrDefault((T p) => (p as VmModule)?.ID.ToString() == key);
			if (val == null)
			{
				val = this.FirstOrDefault((T p) => (p as VmModule)?.Name == key);
			}
			return val;
		}
	}

	public VmModuleCollection()
	{
	}

	public VmModuleCollection(List<T> list)
		: base(list)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			VmModule vmModule;
			VmProcedure root;
			if ((vmModule = this.OfType<VmModule>().First()) != null && (root = vmModule.Root) != null)
			{
				root.canModuleSelfExecute = false;
			}
			if (!e.NewItems.OfType<VmModule>().Any((VmModule p) => this.OfType<VmModule>().Count((VmModule pt) => pt == p) > 1))
			{
			}
		}
	}
}
public class VmModuleDataInfo
{
	public uint nParentNodeID;

	public uint nModuleID;

	public string strParentName;

	public string strModuleFullName;

	public string strModuDisplayName;

	public string strModuTypeName;

	public uint nWaitTime;

	public byte[] pData;

	public uint nDataLen;

	public string strPath;
}
public class IndexData : IIndexData
{
	public string strParamKey;

	public bool bIsLoad;

	public byte[] pParamValue;

	string IIndexData.ParamKey => strParamKey;

	byte[] IIndexData.ParamValue => pParamValue;

	bool IIndexData.IsLoad
	{
		get
		{
			return bIsLoad;
		}
		set
		{
			if (bIsLoad != value)
			{
				bIsLoad = value;
			}
		}
	}
}
public class IMVSGroup : VmModuleSet, IVMGroup, IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable, IVmModule
{
	private bool isEnableLoop;

	private int MaxStackLenth = 500;

	/// <summary>
	/// 循环使能
	/// </summary>
	public bool IsEnableLoop
	{
		get
		{
			if (VmSolution.IsLoading)
			{
				Task.Run(() =>
				{
					while (VmSolution.IsLoading)
					{
						Thread.Sleep(100);
					}
					OnPropertyChanged("IsEnableLoop");
				});
				isEnableLoop = false;
				return isEnableLoop;
			}
			if (IsOnDispose)
			{
				return isEnableLoop;
			}
			isEnableLoop = bool.Parse(Params["EnableLoop"]);
			return isEnableLoop;
		}
		set
		{
			if (value != bool.Parse(Params["EnableLoop"]))
			{
				Params["EnableLoop"] = value.ToString();
				isEnableLoop = value;
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override bool IsDynamicModu => true;

	/// <summary>
	/// IO重命名事件
	/// </summary>
	public event RenameDelegate OnModuleIONameChanged;

	/// <summary>
	/// 显示IO重命名事件
	/// </summary>
	public event RenameDelegate OnModuleDisplayParamNameChanged;

	/// <summary>
	/// 默认构造
	/// </summary>
	public IMVSGroup()
	{
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public IMVSGroup(object param)
		: base(param, "IMVSGroup")
	{
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public IMVSGroup(ImvsSdkDefine.IMVS_MODULE_INFO module)
		: base(module)
	{
	}

	internal override void OnModuleParamChanged(string key)
	{
		if (key == "EnableLoop")
		{
			OnPropertyChanged("IsEnableLoop");
		}
	}

	/// <summary>
	/// 导出Group(内部使用)
	/// </summary>
	protected internal override object Export()
	{
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (!Directory.Exists(baseDirectory + "\\TempFiles"))
		{
			Directory.CreateDirectory(baseDirectory + "\\TempFiles");
		}
		string text = baseDirectory + "TempFiles\\0." + AppFileExtension.Group;
		string text2 = "." + AppFileExtension.Group;
		string directoryName = Path.GetDirectoryName(text);
		string text3 = text;
		string text4 = null;
		if (File.Exists(text3))
		{
			for (uint num = 1u; num < 800; num++)
			{
				text3 = directoryName + "\\" + num + text2;
				if (!File.Exists(text3))
				{
					text4 = text3;
					break;
				}
			}
		}
		else
		{
			text4 = text3;
		}
		string strPath = text4;
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportGroupModule(ID, GetDeepLevel(), strPath, "");
		VmModuleDataInfo vmModuleDataInfo = new VmModuleDataInfo();
		if (Parent is VmSolution)
		{
			vmModuleDataInfo.nParentNodeID = 10999u;
			vmModuleDataInfo.strParentName = "VmSolution";
		}
		else if (Parent != null)
		{
			vmModuleDataInfo.nParentNodeID = (Parent as VmModule).ID;
			vmModuleDataInfo.strParentName = (Parent as VmModule).Name;
		}
		vmModuleDataInfo.nModuleID = ID;
		vmModuleDataInfo.strModuleFullName = FullName;
		vmModuleDataInfo.strModuDisplayName = Name;
		vmModuleDataInfo.strModuTypeName = StrModuleName;
		vmModuleDataInfo.nWaitTime = 5000u;
		vmModuleDataInfo.strPath = strPath;
		return vmModuleDataInfo;
	}

	/// <summary>
	/// 循环结束后，Group内普通模块发出ValueChanged事件
	/// </summary>
	internal void RaiseGroupSubModuleValueChanged()
	{
		List<VmModule> list = VmSolution.Instance.AllModules.Values?.Where((VmModule p) => p.Parent == this)?.ToList();
		if (list == null)
		{
			return;
		}
		foreach (VmModule item in list)
		{
			if (item.ReportResultEnable)
			{
				List<VmIO> list2 = item.Outputs.leafIOsWithoutTimeStamp.Values.ToList();
				foreach (VmIO item2 in list2)
				{
					if (!item2.RaiseValueChanged)
					{
						item2.RaiseValueChanged = true;
						if (item2.GetCurValueCount() > 0)
						{
							item2.InvokeValueChangedEvent();
						}
					}
				}
			}
			if (item is IMVSGroup iMVSGroup)
			{
				iMVSGroup.RaiseGroupSubModuleValueChanged();
			}
		}
	}

	/// <summary>
	/// 设置IO参数到底层（内部使用）
	/// </summary>
	void IVMGroup.SetIoParams()
	{
		ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST groupIO = new ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST
		{
			nGroupId = ID,
			stGroupInput = new ImvsSdkDefine.IMVS_GROUP_IO_INFO[1024],
			stGroupOutput = new ImvsSdkDefine.IMVS_GROUP_IO_INFO[1024]
		};
		uint inputNum = 0u;
		uint inputNum2 = 0u;
		GetGroupIoList(Inputs, groupIO.stGroupInput, ref inputNum);
		groupIO.nInputNum = inputNum;
		GetGroupIoList(Outputs, groupIO.stGroupOutput, ref inputNum2);
		groupIO.nOutputNum = inputNum2;
		ServerSDKManager.serverSDKManager.mModuleManager.SetGroupIO(groupIO);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void GetGroupIoList(VmIOCollection inputs, ImvsSdkDefine.IMVS_GROUP_IO_INFO[] stGroupInput, ref uint inputNum)
	{
		IEnumerable<DynamicVmIO> enumerable = inputs.GetAllLeafIO().OfType<DynamicVmIO>();
		foreach (DynamicVmIO item in enumerable)
		{
			if (inputNum >= 1024)
			{
				throw new VmException(0, "输入输出数量超出最大限制！");
			}
			AddFilterToList(ref stGroupInput[inputNum], item);
			inputNum++;
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void AddFilterToList(ref ImvsSdkDefine.IMVS_GROUP_IO_INFO iMVS_GROUP_IO_INFO, VmIO item)
	{
		switch (item.TypeName)
		{
		case "int":
			iMVS_GROUP_IO_INFO.nValueType = 1u;
			break;
		case "float":
			iMVS_GROUP_IO_INFO.nValueType = 2u;
			break;
		case "string":
			iMVS_GROUP_IO_INFO.nValueType = 3u;
			break;
		case "image":
			iMVS_GROUP_IO_INFO.nValueType = 4u;
			break;
		case "pointset":
			iMVS_GROUP_IO_INFO.nValueType = 5u;
			break;
		case "byte":
			iMVS_GROUP_IO_INFO.nValueType = 6u;
			break;
		case "double":
			iMVS_GROUP_IO_INFO.nValueType = 7u;
			break;
		default:
			throw new Exception();
		}
		iMVS_GROUP_IO_INFO.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(item.Name, 128);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private uint GetDeepLevel()
	{
		return 0u;
	}

	/// <summary>
	/// 去除百分号，动态io名称
	/// </summary>
	/// <returns></returns>
	private string RemovePercentSign(string name)
	{
		string text = name;
		if (!string.IsNullOrEmpty(text) && text.First() == '%' && text.Last() == '%' && text.Length > 1)
		{
			text = text.Substring(1, text.Length - 2);
		}
		return text;
	}

	/// <summary>
	/// 加载模块，内部使用，懒加载
	/// </summary>
	protected override void LoadModules()
	{
		LoadModules(20u);
	}

	/// <summary>
	/// 删除group,内部使用
	/// </summary>
	protected override void CloseModuleInterface()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.DeleteGroupModule(ID);
	}

	/// <summary>
	/// 加载Group模块库（独立使用时调用）
	/// </summary>
	public static void LoadAssemblies()
	{
		string moduleName = "IMVSGroup";
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduleName + "Cs"));
		string text = string.Empty;
		if (VmSolution.ModulePathList.Keys.Contains(moduleName))
		{
			text = VmSolution.ModulePathList[moduleName];
		}
		else
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				if ((from p in directoryInfo2.GetDirectories()
					select p.Name).Contains(moduleName))
				{
					text = directoryInfo2.FullName + "\\" + moduleName;
					VmSolution.ModulePathList.TryAdd(moduleName, text);
					break;
				}
			}
		}
		if (File.Exists(text + "\\" + moduleName + "Cs.dll"))
		{
			ActivatorWrap.LoadAssembly(text + "\\" + moduleName + "Cs.dll");
			if (assembly == null)
			{
				assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduleName + "Cs"));
			}
		}
		if (File.Exists(text + "\\" + moduleName + "Control.dll"))
		{
			ActivatorWrap.LoadAssembly(text + "\\" + moduleName + "Control.dll");
		}
		string text2 = Path.Combine(CurrentPathHelper.Instance.GetCurrentPath(), "Module(sp)\\x64\\.CommonControl\\DynamicObjectConfigControl.dll");
		if (File.Exists(text2))
		{
			ActivatorWrap.LoadAssembly(text2);
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override object GetNode(string key)
	{
		return base.GetNode(key);
	}

	/// <summary>
	/// 模块配置状态
	/// </summary>
	public override void ReFlashReadyState()
	{
	}

	/// <summary>
	///  CH: 导出*.gro文件 | EN:Save *.gro File
	/// </summary>
	/// <param name="path">CH: 文件路径 | EN:File Path</param>
	/// <param name="password">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public override string ExportFile(string path = null, string password = null, bool isExportAs = false, string initDir = null)
	{
		string text = "";
		if (password == null)
		{
			if (ModuleFilePassword != null)
			{
				text = ModuleFilePassword;
			}
		}
		else
		{
			text = password;
		}
		if (path == null)
		{
			path = ((isExportAs || ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Group文件", "|*." + AppFileExtension.Group, initDir) : ModuleFilePath);
		}
		if (path != null)
		{
			LogHelper.Info("Export group path: " + path);
			try
			{
				ServerSDKManager.serverSDKManager.mCollectionManager.ExportGroup(ID, GetDeepLevel(), path, text);
				if (string.IsNullOrEmpty(ModuleFilePath))
				{
					ModuleFilePassword = text;
					ModuleFilePath = path;
				}
				return path;
			}
			catch (VmException ex)
			{
				string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("Export group error:" + text2);
				if (ex.errorCode == 0 || ex.errorCode != -536870093)
				{
					throw ex;
				}
				HikMessageBox.Show(text2, MessageIcons.Error);
			}
		}
		LogHelper.Error("Export group path is empty.");
		return null;
	}

	/// <summary>
	/// 重命名
	/// </summary>
	/// <param name="oldName">旧名称</param>
	/// <param name="newName">新名称</param>
	public override void InvokeOnModuleIONameChanged(string oldName, string newName)
	{
		oldName = RemovePercentSign(oldName);
		newName = RemovePercentSign(newName);
		OnModuleIONameChanged?.Invoke(oldName, newName);
	}

	public override void InvokeOnModuleDisplayParamNameChanged(string oldName, string newName)
	{
		oldName = RemovePercentSign(oldName);
		newName = RemovePercentSign(newName);
		OnModuleDisplayParamNameChanged?.Invoke(oldName, newName);
	}

	/// <summary>
	/// 保存Group至文件 (不支持导出方案中Group相关的连接订阅信息)
	/// </summary>
	/// <param name="strGroPath">路径</param>
	/// <param name="strPassword">密码</param>
	/// <returns></returns>
	public override string SaveAs(string strGroPath, string strPassword = null)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncExportGroupModule(ID, 0u, strGroPath, strPassword);
		return null;
	}
}
public class VmModuleResultBase
{
}
/// <summary>
/// CH: 单个相机信息结构 | EN: Camera information structure
/// </summary>
[Serializable]
public struct CameraInformation
{
	/// <param name="strCameraName">CH: 相机名称 | EN: Camera Name</param>
	public string strCameraName;

	/// <param name="strCameraSN">CH: 相机SN | EN: Camera SN</param>
	public string strCameraSN;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: 相机列表信息结构 | EN: Camera information list structure
/// </summary>
[Serializable]
public struct CameraInfoList
{
	/// <param name="nNum">CH: 相机数量 | EN: Camera Number</param>
	public uint nNum;

	/// <param name="astCameraInfo">CH: 相机信息 | EN: Camera Info</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	public CameraInformation[] astCameraInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: 单个模块信息结构 | EN: Module information structure
/// </summary>
[Serializable]
public struct ModuInfo
{
	/// <param name="nModuleID">CH: 模块ID | EN: Module ID</param>
	public uint nModuleID;

	/// <param name="nProcessID">CH: 流程ID | EN: Process ID</param>
	public uint nProcessID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	internal byte[] pDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	internal byte[] pModuleName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public uint[] nReserved;

	/// <param name="strDisplayName">CH: 界面显示名称 | EN: Displayed module name</param>
	public string strDisplayName
	{
		get
		{
			string result = null;
			if (pDisplayName != null)
			{
				result = Encoding.UTF8.GetString(pDisplayName).TrimEnd(default(char));
			}
			return result;
		}
	}

	/// <param name="strModuleName">CH: 模块名称 | EN: Module name</param>
	public string strModuleName
	{
		get
		{
			string result = null;
			if (pModuleName != null)
			{
				result = Encoding.UTF8.GetString(pModuleName).TrimEnd(default(char));
			}
			return result;
		}
	}
}
/// <summary>
/// 包含模块全路径的结构体
/// </summary>
public struct FullMoudleInfo
{
	public uint ID;

	public uint ProcessID;

	public uint ParentID;

	public string FullName;

	public string Name;

	public string ModuleName;
}
public struct LinkModuleInfo
{
	public uint RootID;

	public uint ID;

	public uint ParentID;

	public List<ImvsSdkDefine.IMVS_MODULE_INFO> astStackModuleInfo;
}
/// <summary>
/// CH: 模块信息列表结构 | EN: Module information list structure
/// </summary>
[Serializable]
public struct ModuleInfoList
{
	/// <param name="nNum">CH: 模块个数 | EN: Number of modules in list</param>
	public uint nNum;

	/// <param name="astModuleInfo">CH: 模块信息列表 | EN: Information details of a module</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
	public ModuInfo[] astModuleInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: Group模块信息结构 | EN: Group module information structure
/// </summary>
[Serializable]
public struct GroupModuInfo
{
	/// <param name="nModuleID">CH: 模块ID | EN: Module ID</param>
	public uint nModuleID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	public string strDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public string strModuleName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public uint[] nReserved;
}
/// <summary>
/// CH: Group模块信息列表结构 | EN: Group module information list structure
/// </summary>
[Serializable]
public struct GroupModuInfoList
{
	/// <param name="nNum">CH: 模块个数 | EN: Number of modules in list</param>
	public uint nNum;

	/// <param name="astModuleInfo">CH: 模块信息列表 | EN: Information details of a module</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
	public GroupModuInfo[] astModuleInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: 整型结果数据信息结构 | EN: Int type data structure
/// </summary>
[Serializable]
public struct IntResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pIntValue">CH: 整型数据 | EN: Integer data</param>
	public int[] pIntValue;
}
/// <summary>
/// CH: 浮点型结果数据信息结构 | EN: Float type data structure
/// </summary>
[Serializable]
public struct FloatResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pFloatValue">CH: 浮点型数据 | EN: Float data</param>
	public float[] pFloatValue;
}
/// <summary>
/// CH: 字符串数据 | EN: String data
/// </summary>
[Serializable]
public struct StringValueInfo
{
	/// <param name="strValue">CH: 字符串数据类型 | EN: String data structure</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
	public string strValue;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: 字符串型结果数据信息结构 | EN: Float type data structure
/// </summary>
[Serializable]
public struct StringResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstStringValue">CH: 字符串型数据 | EN: String data</param>
	public StringValueInfo[] astStringValue;
}
/// <summary>
/// CH: 基本数据类型 | EN: Base data structure
/// </summary>
[Serializable]
public struct BaseDataInfo
{
	/// <param name="pData">CH: 实际数据 | EN: Actual data</param>
	public byte[] pData;

	/// <param name="nLen">CH: 实际数据长度 | EN: Actual data size</param>
	public uint nLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
	private byte[] btReserved;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;

	/// <param name="strReserved">CH: 保留字段 | EN: Reserved</param>
	public string strReserved
	{
		get
		{
			string result = null;
			if (btReserved != null)
			{
				result = Encoding.UTF8.GetString(btReserved).TrimEnd(default(char));
			}
			return result;
		}
	}
}
/// <summary>
/// CH: 图像类型结果数据信息结构 | EN: Image type data structure (Read share memory data)
/// </summary>
[Serializable]
public struct ImageResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstImageValue">CH: 图像数据 | EN: Image data</param>
	public BaseDataInfo[] pstImageValue;
}
/// <summary>
/// CH: 点集类型结果数据信息结构 | EN: Pointset type data structure (Read share memory data)
/// </summary>
[Serializable]
public struct PointsetResultInfo
{
	/// <param name="nValueStatus">CH: 单个输出参数的状态 1成功，其他值失败 | EN: Status of a single module, 1-succeeded, other values-error codes</param>
	public int nValueStatus;

	/// <param name="nValueNum">CH: 模块值个数 | EN: Number of module values</param>
	public int nValueNum;

	/// <param name="pstChunkValue">CH: 点集数据 | EN: Pointset data</param>
	public BaseDataInfo[] pstChunkValue;
}
/// <summary>
/// CH: 流程信息结构 | EN: Process information structure
/// </summary>
[Serializable]
public struct ProcessInfo
{
	/// <param name="nProcessID">CH: 流程ID | EN: Process ID</param>
	public uint nProcessID;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	internal byte[] pProcessName;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;

	/// <param name="strProcessName">CH: 流程名称 | EN: Process name</param>
	public string strProcessName
	{
		get
		{
			string result = null;
			if (pProcessName != null)
			{
				result = Encoding.UTF8.GetString(pProcessName).TrimEnd(default(char));
			}
			return result;
		}
	}
}
/// <summary>
/// CH: 流程信息列表结构 | EN: Process information list structure
/// </summary>
[Serializable]
public struct ProcessInfoList
{
	/// <param name="nNum">CH: 流程个数 | EN: The number of processes in the list</param>
	public uint nNum;

	/// <param name="astProcessInfo">CH: 流程信息列表 | EN: Process information</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public ProcessInfo[] astProcessInfo;

	/// <param name="nReserved">CH: 保留字段 | EN: Reserved</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public uint[] nReserved;
}
/// <summary>
/// 用户自定义流程运行策略信息结构
/// </summary>
public struct ProcedureRunPolicy
{
	/// <param name="nThreadNum">指定流程其执行线程数目</param>
	public int nThreadNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
	public byte[] chCpuCore;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
/// <summary>
/// CH: IO数据类型 | EN: IO Data Type
/// </summary>
public enum ObjectIODataType
{
	/// <summary>
	/// CH: 无效类型 | EN: Invalid Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_INVALID,
	/// <summary>
	/// CH: Int类型 | EN: Int Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_INT,
	/// <summary>
	/// CH: Float类型 | EN: Float Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_FLOAT,
	/// <summary>
	/// CH: String类型 | EN: String Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_STRING,
	/// <summary>
	/// CH: Image类型 | EN: Image Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_IMAGE,
	/// <summary>
	/// CH: Chunk类型 | EN: Chunk Type
	/// </summary>
	OBJECT_IO_DATA_TYPE_CHUNK
}
/// <summary>
/// CH: 单个动态IO信息结构 | EN: Dynamic IO Information Item
/// </summary>
[Serializable]
public struct DynamicIOInfoItem
{
	/// <param name="nIOType">CH: 动态IO类型 | EN: Dynamic IO Type</param>
	public ObjectIODataType nIOType;

	/// <param name="strIOName">CH: 动态IO名称 | EN: Dynamic IO Name</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public string strIOName;
}
/// <summary>
/// 数据类型枚举
/// </summary>
public enum DataType
{
	DATA_TYPE_INVALID,
	DATA_TYPE_INT,
	DATA_TYPE_FLOAT,
	DATA_TYPE_STRING,
	DATA_TYPE_BYTE,
	DATA_TYPE_POINTSET,
	DATA_TYPE_IMAGEDATA,
	DATA_TYPE_IMAGE,
	DATA_TYPE_PIXELIMAGE,
	DATA_TYPE_ROIBOX,
	DATA_TYPE_POINT,
	DATA_TYPE_LINE,
	DATA_TYPE_CIRCLE,
	DATA_TYPE_FIXTURE,
	DATA_TYPE_ANNULUS,
	DATA_TYPE_ROIANNULUS,
	DATA_TYPE_CONTOURPOINTS,
	DATA_TYPE_RECT,
	DATA_TYPE_CLASSINFO,
	DATA_TYPE_DEBUG,
	DATA_TYPE_POLYGON
}
/// <summary>
/// 输入输出基本参数信息结构
/// </summary>
public struct InOutParamInfo
{
	/// <param name="strParamName">CH: 参数名称 | EN: Parameter name</param>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string strParamName;

	/// <param name="eDataType">CH: 数据类型 | EN: Data type</param>
	public DataType eDataType;
}
/// <summary>
/// 所有输入输出参数信息结构列表
/// </summary>
public class AllInOutParamList
{
	/// <param name="strParamName">CH: 参数名称 | EN: Parameter name</param>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string strParamName;

	/// <param name="eDataType">CH: 数据类型 | EN: Data type</param>
	public DataType eDataType;

	/// <param name="listParam">CH: 所有参数列表 | EN: All parameter list</param>
	public List<InOutParamInfo> listAllParam;

	/// <summary>
	/// 构造函数
	/// </summary>
	public AllInOutParamList()
	{
		listAllParam = new List<InOutParamInfo>();
		eDataType = DataType.DATA_TYPE_INVALID;
		strParamName = "";
	}
}
/// <summary>
/// CH: 模块运行错误信息 | EN: Module Run Error Info
/// </summary>
public struct ModuRunErrorInfo
{
	public uint nModuleID;

	public int nErrorCode;

	public string strModuleName;

	public string strDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] bReserve;
}
public abstract class VmModuleSet : VmModule, IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable
{
	public static string IndexListName = "RunParamIndexListName";

	public static string HeadValuePre = "RunParamValueList_";

	public static string HeadPathPre = "RunParamPathList_";

	public static string GroupIDPre = "RunParamGroupID_";

	private List<string> _unReadyModuleNames;

	private readonly object syncObject = new object();

	private Dictionary<uint, VmModule> _preGenerateModules = new Dictionary<uint, VmModule>();

	private VmModuleCollection<VmModule> _Modules = new VmModuleCollection<VmModule>();

	private const string PreCommentKeyName = "DynamicComment_Items";

	private bool _isCommentLoaded = false;

	private VMCommentCollection<VMCommentInfo> _originCommentSource = new VMCommentCollection<VMCommentInfo>();

	private bool modules_IsLoaded = false;

	private IVmModule localVariablModule = null;

	private bool isLazyVarModule = true;

	private IVmModule procedureCommunicaitonModule = null;

	public override bool IsRunning
	{
		get
		{
			return isRunning;
		}
		internal set
		{
			base.IsRunning = value;
		}
	}

	private List<string> UnReadyModuleNames
	{
		get
		{
			if (_unReadyModuleNames == null)
			{
				initUnReadyModuleNames();
			}
			return _unReadyModuleNames;
		}
	}

	uint IVmModuleSet.UnReadyModuleID
	{
		get
		{
			string unReadyModuleName = ((IVmModuleSet)this).UnReadyModuleName;
			if (!string.IsNullOrEmpty(unReadyModuleName))
			{
				return Modules.FirstOrDefault((VmModule p) => p.Name == unReadyModuleName)?.ID ?? 0;
			}
			return 0u;
		}
	}

	string IVmModuleSet.UnReadyModuleName => UnReadyModuleNames?.FirstOrDefault();

	public VmModuleCollection<VmModule> Modules
	{
		get
		{
			if (!modules_IsLoaded)
			{
				lock (syncObject)
				{
					if (modules_IsLoaded)
					{
						return _Modules;
					}
					Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
					LoadModules();
				}
				LoadConnections(_Modules);
				foreach (VmModule module in _Modules)
				{
					if (module.IsImportProcess)
					{
						module.ImportProcess();
					}
				}
				Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
			}
			return _Modules;
		}
		set
		{
			if (_Modules != value)
			{
				_Modules = value;
				modules_IsLoaded = true;
				OnPropertyChanged("Modules");
				OnPropertyChanged("Children");
			}
		}
	}

	IList IChildren.Children => Modules;

	IList IVmModuleSet.CommentSource => OriginCommentSource;

	public VMCommentCollection<VMCommentInfo> OriginCommentSource
	{
		get
		{
			if (!_isCommentLoaded)
			{
				_isCommentLoaded = true;
				LoadCommentData();
			}
			return _originCommentSource;
		}
		set
		{
			if (_originCommentSource != value)
			{
				_originCommentSource = value;
				OnPropertyChanged("CommentSource");
			}
		}
	}

	/// <summary>
	/// 二次开发对外局部变量
	/// </summary>
	public IVarModule LocalVariable => ((IVmModuleSet)this).LocalVariablModule as IVarModule;

	/// <summary>
	/// 局部变量模块
	/// </summary>
	IVmModule IVmModuleSet.LocalVariablModule
	{
		get
		{
			if (localVariablModule == null && isLazyVarModule)
			{
				localVariablModule = AddOrGetLocalVariableModule();
				isLazyVarModule = false;
			}
			return localVariablModule;
		}
	}

	/// <summary>
	/// 流程通信模块
	/// </summary>
	public object ProcedureCommunicaitonModule
	{
		get
		{
			if (procedureCommunicaitonModule == null)
			{
				procedureCommunicaitonModule = AddOrGetProcedureCommunicaitonModule();
			}
			return procedureCommunicaitonModule;
		}
		set
		{
			procedureCommunicaitonModule = (IVmModule)value;
		}
	}

	public VmModuleSet()
	{
	}

	public VmModuleSet(object param, string typeName)
		: base(param, typeName)
	{
	}

	protected VmModuleSet(ImvsSdkDefine.IMVS_MODULE_INFO module)
		: base(module)
	{
	}

	public override void ReFlashReadyState()
	{
	}

	private void initUnReadyModuleNames()
	{
		if (_unReadyModuleNames == null)
		{
			byte[] array = UserData["UnReadyModuleNames"];
			if (array == null)
			{
				_unReadyModuleNames = new List<string>();
				return;
			}
			_unReadyModuleNames = VM.PlatformSDKCS.StringUtil.UTF8GetString(array).Split(';').Except(new string[1] { "" })
				.ToList();
		}
	}

	internal void ReFlashReadyInfoOfName(VmModule node, string oldName)
	{
		initUnReadyModuleNames();
		if ((!node.IsReady) ?? false)
		{
			int num = -1;
			if ((num = UnReadyModuleNames.IndexOf(oldName)) >= 0)
			{
				UnReadyModuleNames[num] = node.Name;
				UserData["UnReadyModuleNames"] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
	}

	internal void ReFlashReadyState(VmModule node)
	{
		RecordToUnReady(node);
	}

	internal void ReFlashLoadFailed()
	{
		initLoadState = false;
		OnPropertyChanged("IsLoadFailed");
	}

	private void RecordToUnReady(VmModule node)
	{
		initUnReadyModuleNames();
		bool? isReady = node.IsReady;
		if (!isReady.HasValue || isReady == true || node.IsOnDispose || node.IsForbidden)
		{
			if (UnReadyModuleNames.Contains(node.Name))
			{
				UnReadyModuleNames.Remove(node.Name);
				UserData["UnReadyModuleNames"] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
		else if (!UnReadyModuleNames.Contains(node.Name))
		{
			UnReadyModuleNames.Add(node.Name);
			UserData["UnReadyModuleNames"] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
			OnPropertyChanged("UnReadyModuleName");
		}
		if (Enumerable.Count(Modules, (VmModule p) => !p.IsOnDispose) == 0)
		{
			IsReady = null;
			return;
		}
		IsReady = !Modules.Any((VmModule p) => !p.IsOnDispose && !p.IsForbidden && p.IsReady == false);
	}

	internal void ResetLazyBuilder()
	{
		_Modules = new VmModuleCollection<VmModule>();
		modules_IsLoaded = false;
		OnPropertyChanged("Modules");
		OnPropertyChanged("Children");
		isLazyVarModule = false;
	}

	void IVmModuleSet.AddCommentSource(object source)
	{
		if (source is VMCommentInfo vMCommentInfo)
		{
			vMCommentInfo.Name = GenerateKeyName();
			OriginCommentSource.Add(vMCommentInfo);
			UserData[vMCommentInfo.Name] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{vMCommentInfo.OriginPoint.X},{vMCommentInfo.OriginPoint.Y}#CommentData#{vMCommentInfo.Width}#CommentData#{vMCommentInfo.Height}#CommentData#{vMCommentInfo.Text}#CommentData#{vMCommentInfo.ZIndex}");
		}
	}

	void IVmModuleSet.UpdateCommentSource(object source)
	{
		VMCommentInfo info;
		if ((info = source as VMCommentInfo) != null)
		{
			VMCommentInfo vMCommentInfo = OriginCommentSource.FirstOrDefault((VMCommentInfo x) => x.Name == info.Name);
			vMCommentInfo.OriginPoint = info.OriginPoint;
			vMCommentInfo.Text = info.Text;
			vMCommentInfo.Width = info.Width;
			vMCommentInfo.Height = info.Height;
			vMCommentInfo.ZIndex = info.ZIndex;
			UserData[info.Name] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}#CommentData#{info.ZIndex}");
		}
	}

	void IVmModuleSet.DeleteCommentSource(string name = null)
	{
		if (name == null)
		{
			foreach (VMCommentInfo item2 in OriginCommentSource)
			{
				UserData[item2.Name] = null;
			}
			OriginCommentSource = new VMCommentCollection<VMCommentInfo>();
		}
		else
		{
			VMCommentInfo item = OriginCommentSource.FirstOrDefault((VMCommentInfo x) => x.Name == name);
			OriginCommentSource.Remove(item);
			UserData[name] = null;
		}
	}

	private string GenerateKeyName()
	{
		int num = 0;
		if (_originCommentSource.Count > 0)
		{
			num = _originCommentSource.Select((VMCommentInfo x) => int.Parse(x.Name.Replace("DynamicComment_Items", ""))).Max();
		}
		return string.Format("{0}{1}", "DynamicComment_Items", num + 1);
	}

	private void LoadCommentData()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		astModuleId.nNum = 1;
		astModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "DynamicComment_Items", bIsFuzzyQuery: true);
		if (iMVS_UIPARAM_INFO_LIST.nNum <= 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_UIPARAM_INFO iMVS_UIPARAM_INFO = iMVS_UIPARAM_INFO_LIST.astUiParamInfo[0];
		if (iMVS_UIPARAM_INFO.nValNum <= 0)
		{
			return;
		}
		VMCommentCollection<VMCommentInfo> vMCommentCollection = new VMCommentCollection<VMCommentInfo>();
		for (int i = 0; i < iMVS_UIPARAM_INFO.nValNum; i++)
		{
			ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = iMVS_UIPARAM_INFO.astParamVal[i];
			VMCommentInfo vMCommentInfo = new VMCommentInfo();
			vMCommentInfo.Name = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
			string[] array = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.pParamData).Split(new string[1] { "#CommentData#" }, StringSplitOptions.None);
			if (array.Length == 5)
			{
				string[] array2 = array[0].Split(',');
				vMCommentInfo.OriginPoint = new Point(double.Parse(array2[0]), double.Parse(array2[1]));
				vMCommentInfo.Width = double.Parse(array[1]);
				vMCommentInfo.Height = double.Parse(array[2]);
				vMCommentInfo.Text = array[3];
				vMCommentInfo.ZIndex = int.Parse(array[4]);
				vMCommentCollection.Add(vMCommentInfo);
			}
		}
		OriginCommentSource = vMCommentCollection;
	}

	private void SaveCommentData(VMCommentInfo info)
	{
		string str = $"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}";
		UserData[info.Name] = VM.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(str);
	}

	public void DeleteInnerModules()
	{
		foreach (VmModule module in Modules)
		{
			VmSolution.Instance.AllModules.TryRemove(module.ID, out var _);
			if (module is VmModuleSet vmModuleSet)
			{
				vmModuleSet.DeleteInnerModules();
			}
		}
	}

	/// <summary>
	/// 加载模块
	/// </summary>
	protected virtual void LoadModules()
	{
		LoadModules(1u);
	}

	protected void LoadModules(uint parentCode)
	{
		try
		{
			LogHelper.Info("GetFirstLayerModuleTree获取前");
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(ID, parentCode);
			LogHelper.Info("GetFirstLayerModuleTree获取后");
			VmModuleCollection<VmModule> vmModuleCollection = new VmModuleCollection<VmModule>();
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (!iMVS_NODE_TREE_INFO.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO proInfo = valueOrDefault.astChildNodeInfo[i];
				try
				{
					bool flag = _preGenerateModules.ContainsKey(proInfo.nNodeID);
					VmModule vmModule = (flag ? _preGenerateModules[proInfo.nNodeID] : CreatModuleByInfo(proInfo));
					if (!flag)
					{
						vmModule.PreAddModuleTo(this);
					}
					vmModuleCollection.Add(vmModule);
				}
				catch (Exception ex)
				{
					string text = proInfo.nNodeID + " " + Hik.Util.StringUtil.UTF8GetString(proInfo.strDisplayName) + ", " + ex.Message;
					text = text + "\r\n" + ex.StackTrace;
					LogHelper.Error("Create module error: " + text);
				}
			}
			if (_preGenerateModules.Count > 0)
			{
				_preGenerateModules = new Dictionary<uint, VmModule>();
			}
			if (!VmSolution.IsLoading && vmModuleCollection.Count > 0)
			{
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST = ServerSDKManager.serverSDKManager.mProcessManager.QueryModuleRunningState(vmModuleCollection.Select((VmModule p) => p.ID).ToArray());
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST;
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST valueOrDefault2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST2.GetValueOrDefault();
				if (iMVS_REPORT_MODULE_STATUS_INFO_LIST2.HasValue)
				{
					ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO[] pstModuleStatuInfo = valueOrDefault2.pstModuleStatuInfo;
					for (int num = 0; num < valueOrDefault2.nNum; num++)
					{
						ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO moduleState = pstModuleStatuInfo[num];
						vmModuleCollection[num].SetModuleState(moduleState);
					}
				}
			}
			Modules = vmModuleCollection;
		}
		catch (VmException ex2)
		{
			string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex2.errorCode:X}" + "\r\n";
			text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex2.errorCode);
			LogHelper.Error("GetFirstLayerModuleTree error: " + text2);
		}
	}

	protected void LoadConnections(VmModuleCollection<VmModule> modules)
	{
		if (modules == null || modules.Count == 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		astModuleId.nNum = modules.Count;
		int num = 0;
		foreach (VmModule module in modules)
		{
			astModuleId.anModuleId[num++] = module.ID;
		}
		try
		{
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "SourceIndex", bIsFuzzyQuery: true);
			for (int i = 0; i < iMVS_UIPARAM_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo = iMVS_UIPARAM_INFO_LIST.astUiParamInfo[i];
				VmModule vmModule = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo.nObjectId);
				if (vmModule != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal = paramInfo.astParamVal;
					for (int num2 = 0; num2 < paramInfo.nValNum; num2++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = astParamVal[num2];
						IndexData indexData = new IndexData
						{
							bIsLoad = true
						};
						indexData.strParamKey = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
						indexData.pParamValue = iMVS_UIPARAM_VALUE.pParamData;
						vmModule.SourceIndexList.Add(indexData);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "TargetIndex", bIsFuzzyQuery: true);
			for (int num3 = 0; num3 < iMVS_UIPARAM_INFO_LIST2.nNum; num3++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo2 = iMVS_UIPARAM_INFO_LIST2.astUiParamInfo[num3];
				VmModule vmModule2 = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo2.nObjectId);
				if (vmModule2 != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal2 = paramInfo2.astParamVal;
					for (int num4 = 0; num4 < paramInfo2.nValNum; num4++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE2 = astParamVal2[num4];
						IndexData indexData2 = new IndexData
						{
							bIsLoad = true
						};
						indexData2.strParamKey = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE2.strParamName);
						indexData2.pParamValue = iMVS_UIPARAM_VALUE2.pParamData;
						vmModule2.TargetIndexList.Add(indexData2);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST3 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "Position", bIsFuzzyQuery: false);
			for (int num5 = 0; num5 < iMVS_UIPARAM_INFO_LIST3.nNum; num5++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo3 = iMVS_UIPARAM_INFO_LIST3.astUiParamInfo[num5];
				VmModule vmModule3 = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo3.nObjectId);
				ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal3 = paramInfo3.astParamVal;
				if (vmModule3 != null && paramInfo3.nValNum > 0)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE3 = astParamVal3[0];
					vmModule3.Position = ExternalCallHelper.BytesToStruct<Point>(iMVS_UIPARAM_VALUE3.pParamData, 0, iMVS_UIPARAM_VALUE3.pParamData.Length);
				}
			}
			ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
			{
				anModuleId = new uint[2064],
				nReserved = new uint[4]
			};
			int num6 = 0;
			foreach (VmModule item in modules.Where((VmModule p) => !(p is IVmProcedure)))
			{
				stModuleId.anModuleId[num6++] = item.ID;
			}
			stModuleId.nNum = num6;
			if (num6 <= 0)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_STATE_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuEnableState(stModuleId).Value;
			for (int num7 = 0; num7 < value.nNum; num7++)
			{
				ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo = value.astModuState[num7];
				VmModule vmModule4 = modules.FirstOrDefault((VmModule p) => p.ID == stateInfo.nModuleId);
				if (vmModule4 != null)
				{
					vmModule4.isForbidden = stateInfo.nEnable == 0;
					vmModule4.bInitForbidden = false;
				}
			}
			LogHelper.Info("加载方案后失败状态 ---VmModuleSet---begin");
			if (!VmSolution.IsLoading && VmSolution._failReflashFlag)
			{
				lock (VmSolution._failFlagObject)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_LIST value2 = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiObjectLoadState(stModuleId).Value;
					for (int num8 = 0; num8 < value2.nNum; num8++)
					{
						ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo2 = value2.astModuState[num8];
						VmModule vmModule5 = modules.FirstOrDefault((VmModule p) => p.ID == stateInfo2.nModuleId);
						if (vmModule5 != null)
						{
							switch (stateInfo2.nEnable)
							{
							case 1u:
								vmModule5.isLoadFailed = false;
								break;
							case 0u:
								vmModule5.isLoadFailed = true;
								break;
							case 2u:
								vmModule5.isLoadFailed = null;
								break;
							}
							vmModule5.initLoadState = true;
						}
					}
				}
			}
			LogHelper.Info("加载方案后失败状态 ---VmModuleSet---end");
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("LoadConnections error:" + text);
		}
	}

	protected static VmModule CreatModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo)
	{
		string text = "ProcedureModule";
		VmModule vmModule = CreateModuleToolRe(text, proInfo);
		if (vmModule != null)
		{
			vmModule.StrModuleName = text;
		}
		return vmModule;
	}

	internal static VmModule CreatModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		string text = VM.PlatformSDKCS.StringUtil.UTF8GetString(proInfo.strModuleName);
		VmModule vmModule = CreateModuleToolRe(text, proInfo);
		vmModule.StrModuleName = text;
		return vmModule;
	}

	internal VmProcedure AddModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo, object calibData = null)
	{
		List<VmModule> source = Modules.ToList();
		VmModule vmModule = source.FirstOrDefault((VmModule x) => x.Name == Hik.Util.StringUtil.UTF8GetString(proInfo.strProcName) && x.ID == proInfo.nProcID);
		if (vmModule != null)
		{
			return vmModule as VmProcedure;
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
		VmModule module = CreatModuleByInfo(proInfo);
		if (calibData != null && module is IVmProcedure vmProcedure)
		{
			vmProcedure.CalibrationData = calibData;
			vmProcedure.IsBootMode = true;
			if (calibData is IParent parent)
			{
				parent.Parent = vmProcedure;
			}
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
		List<VmModule> source2 = Modules.ToList();
		VmModule vmModule2 = source2.FirstOrDefault((VmModule x) => x.Name == module.Name && x.ID == module.ID);
		if (vmModule2 == null)
		{
			Modules.Add(module);
		}
		Ioc.Get<IUnRedoService>()?.SetCopyStatus("true");
		return module as VmProcedure;
	}

	internal VmModule AddModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		VmModule module = CreatModuleByInfo(proInfo);
		List<VmModule> list = Modules.ToList();
		VmModule vmModule = list.FirstOrDefault((VmModule x) => x.Name == module.Name && x.ID == module.ID);
		if (vmModule == null)
		{
			list.Add(module);
		}
		else
		{
			module = vmModule;
		}
		Modules = new VmModuleCollection<VmModule>(list);
		return module;
	}

	/// <summary>
	/// 根据模块类型，加载模块dll
	/// </summary>
	/// <param name="moduleName"></param>
	public static Assembly LoadModuleDLL(string moduleName)
	{
		string dirPath = string.Empty;
		Assembly assembly = null;
		Assembly assembly2 = null;
		if (VmSolution.ModulePathList.Keys.Contains(moduleName))
		{
			assembly = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
			assembly2 = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Control.dll");
		}
		if (assembly == null || assembly2 == null)
		{
			if (VmSolution.ModulePathList.Keys.Contains(moduleName))
			{
				dirPath = VmSolution.ModulePathList[moduleName];
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					if ((from p in directoryInfo2.GetDirectories()
						select p.Name).Contains(moduleName))
					{
						dirPath = directoryInfo2.FullName + "\\" + moduleName;
						VmSolution.ModulePathList.TryAdd(moduleName, dirPath);
						break;
					}
				}
			}
			if (assembly == null && File.Exists(dirPath + "\\" + moduleName + "Cs.dll"))
			{
				ActivatorWrap.LoadAssembly(dirPath + "\\" + moduleName + "Cs.dll");
				if (assembly == null)
				{
					assembly = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
				}
			}
			if (assembly2 == null)
			{
				string text = dirPath + "\\Librarys.Config";
				if (File.Exists(text))
				{
					string[] libs = GetLibs(text);
					libs.ToList().ForEach((string p) =>
					{
						string text2 = dirPath + "\\" + p;
						if (File.Exists(text2))
						{
							ActivatorWrap.LoadAssembly(text2);
						}
					});
				}
				if (File.Exists(dirPath + "\\" + moduleName + "Control.dll"))
				{
					ActivatorWrap.LoadAssembly(dirPath + "\\" + moduleName + "Control.dll");
				}
			}
		}
		return assembly;
	}

	private static VmModule CreateFaceModule(string moduleName, object proInfo)
	{
		return ActivatorWrap.CreateInstance("VM.Core.VmProxyModule", new object[2] { proInfo, moduleName }) as VmModule;
	}

	private static VmModule CreateModuleToolRe(string moduleName, object proInfo)
	{
		Assembly assembly = LoadModuleDLL(moduleName);
		if (assembly == null)
		{
			return ActivatorWrap.CreateInstance("VM.Core.VmModule", new object[2] { proInfo, moduleName }) as VmModule;
		}
		Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(VmModule).IsAssignableFrom(p));
		return ActivatorWrap.CreateInstance(type, new object[1] { proInfo }) as VmModule;
	}

	/// <summary>
	/// 获取公共外部库路径
	/// </summary>
	/// <param name="libPath">Librarys.Config路径</param>
	/// <returns></returns>
	internal static string[] GetLibs(string libPath)
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(libPath);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw new Exception("加载动态库配置文件异常:" + ex.Message + "\r\n配置文件:" + libPath);
		}
		finally
		{
			textReader?.Close();
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r');
	}

	/// <summary>
	/// (输出)解订阅内部模块
	/// </summary>
	internal void UnSubInnerModule(VmModule preModule)
	{
		Outputs.GetAllLeafIO().ToList().ForEach((VmIO io) =>
		{
			if (io.RelateIO != null && preModule == io.RelateIO.Root)
			{
				io.RelateIO = null;
			}
		});
	}

	protected internal override object Export()
	{
		return null;
	}

	public override object Import(ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info, ModelBase moduset)
	{
		return null;
	}

	public void ImportModule(VmModuleDataInfo moduDataInfo, object dispatcher)
	{
		if (moduDataInfo.strModuTypeName == "IMVSGroup")
		{
			VmSolution.ImportFile(this, moduDataInfo.strPath, null, 1u);
			return;
		}
		(dispatcher as Dispatcher).Invoke(() =>
		{
			ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info = new ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO
			{
				nParentNodeID = moduDataInfo.nParentNodeID,
				nModuleID = moduDataInfo.nModuleID,
				strModuDisplayName = Hik.Util.StringUtil.UTF8GetFixLenBytes(moduDataInfo.strModuDisplayName, 256),
				nWaitTime = moduDataInfo.nWaitTime,
				pData = Marshal.AllocHGlobal((int)moduDataInfo.nDataLen)
			};
			Marshal.Copy(moduDataInfo.pData, 0, info.pData, (int)moduDataInfo.nDataLen);
			info.nDataLen = moduDataInfo.nDataLen;
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduDataInfo.strModuTypeName + "Cs"));
			if (assembly == null)
			{
				throw new Exception("未加载DLL");
			}
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(IVmModule).IsAssignableFrom(p));
			object obj = ActivatorWrap.CreateInstance(type, new object[0]);
			try
			{
				(obj as VmModule).Import(info, this);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				Marshal.FreeHGlobal(info.pData);
			}
			(obj as VmModule).ReFlashReadyState();
		});
	}

	public override object GetNode(string key)
	{
		object obj = null;
		if (!string.IsNullOrEmpty(key) && key.First() == '(' && key.Last() == ')')
		{
			obj = base.GetNode(key);
		}
		else
		{
			obj = GetModuleByProtocol(key);
			if (obj == null)
			{
				obj = base.GetNode(key);
			}
		}
		return obj;
	}

	protected VmModule GetModuleByProtocol(string moduleInfo)
	{
		if (string.IsNullOrEmpty(moduleInfo))
		{
			return null;
		}
		return Modules.FirstOrDefault((VmModule p) => p != null && p.Name == moduleInfo);
	}

	/// <summary>
	/// 根据模块类型查找当前集合中的目标模块(注：若要查询全局类型模块，请直接使用VmSolution.Instance.Modules查询)
	/// </summary>
	/// <param name="allModules">待填充模块列表</param>
	/// <param name="type">模块类型</param>
	/// <param name="isCurrentLevel">是否本层级查询</param>
	public void GetAllModuleByType(List<VmModule> allModules, string type, bool isCurrentLevel = false)
	{
		if (string.IsNullOrEmpty(type))
		{
			return;
		}
		List<LinkModuleInfo> linkStack = GetLinkStack(type, isCurrentLevel);
		linkStack.ForEach((LinkModuleInfo x) =>
		{
			VmModule vmModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (vmModule != null)
			{
				allModules.Add(vmModule);
			}
		});
	}

	/// <summary>
	/// 根据ID全方案搜索目标模块
	/// </summary>
	/// <param name="id">传入id</param>
	/// <returns>目标模块</returns>
	public VmModule GetModuleByID(uint id)
	{
		VmModule vmModule = VmSolution.Instance.Modules.FirstOrDefault((VmModule x) => x.ID == id);
		if (vmModule != null)
		{
			return vmModule;
		}
		vmModule = VmSolution.Instance.AllModules.Values?.FirstOrDefault((VmModule x) => x.ID == id);
		if (vmModule != null)
		{
			return vmModule;
		}
		LinkModuleInfo targetModuleInfo = GetLinkStack(id);
		if (targetModuleInfo.astStackModuleInfo == null || Enumerable.Count(targetModuleInfo.astStackModuleInfo) == 0)
		{
			return null;
		}
		VmModule vmModule2 = VmSolution.Instance.Modules.FirstOrDefault((VmModule x) => x.ID == targetModuleInfo.RootID);
		if (vmModule2 == null && VmSolution.VirtualPro != null && targetModuleInfo.RootID == VmSolution.VirtualPro.ID)
		{
			vmModule2 = VmSolution.VirtualPro;
			return ((vmModule2 as VmModuleSet).Modules.FirstOrDefault((VmModule x) => x.ID == targetModuleInfo.ParentID) is VmModuleSet vmModuleSet) ? vmModuleSet.CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1) : null;
		}
		return (vmModule2 as VmModuleSet).CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1);
	}

	public void GetAllModuleByIDs(List<VmModule> allModules, int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		List<LinkModuleInfo> allLinkStack = GetAllLinkStack();
		List<LinkModuleInfo> list = new List<LinkModuleInfo>();
		foreach (int item in ids)
		{
			LinkModuleInfo item2 = allLinkStack.FirstOrDefault((LinkModuleInfo x) => x.ID == item);
			if (item2.RootID != 0)
			{
				list.Add(item2);
			}
		}
		list.ForEach((LinkModuleInfo x) =>
		{
			VmModule vmModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (vmModule != null)
			{
				allModules.Add(vmModule);
			}
		});
	}

	protected virtual VmModule CreateLinkModuleTrans(LinkModuleInfo moduleInfo, int index)
	{
		return CreateLinkModule(moduleInfo, index);
	}

	internal VmModule CreateLinkModule(LinkModuleInfo moduleInfo, int index)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO proInfo = moduleInfo.astStackModuleInfo[index];
		VmSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out var value);
		if (value == null)
		{
			lock (syncObject)
			{
				VmSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out value);
				if (value == null)
				{
					Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: true);
					value = CreatModuleByInfo(proInfo);
					value.PreAddModuleTo(this);
					_preGenerateModules.Add(value.ID, value);
					Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: false);
				}
			}
		}
		if (index == 0)
		{
			return value;
		}
		return (value as VmModuleSet).CreateLinkModule(moduleInfo, index - 1);
	}

	protected virtual List<LinkModuleInfo> GetLinkStack(string type, bool isCurrentLevel)
	{
		List<LinkModuleInfo> returnInfos = new List<LinkModuleInfo>();
		List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, ID, (this is VmProcedure) ? 1u : 20u, isCurrentLevel);
		linkStackInner.ForEach((LinkModuleInfo x) =>
		{
			x.RootID = ID;
			returnInfos.Add(x);
		});
		return returnInfos;
	}

	private List<LinkModuleInfo> GetAllLinkStack()
	{
		List<LinkModuleInfo> linkInfos = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST proList = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				int i;
				for (i = 0; i < proList.nNum; i++)
				{
					List<LinkModuleInfo> allLinkStackInner = GetAllLinkStackInner(proList.astProcessInfo[i].nProcID, 1u);
					allLinkStackInner.ForEach((LinkModuleInfo x) =>
					{
						x.RootID = proList.astProcessInfo[i].nProcID;
						linkInfos.Add(x);
					});
				}
			}
		}
		if (VmSolution.VirtualPro != null)
		{
			VmModuleCollection<VmModule> modules = VmSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (VmModule item in VmSolution.VirtualPro.Modules)
				{
					List<LinkModuleInfo> allLinkStackInner2 = GetAllLinkStackInner(item.ID, 20u);
					allLinkStackInner2.ForEach((LinkModuleInfo x) =>
					{
						x.ParentID = item.ID;
						x.RootID = VmSolution.VirtualPro.ID;
						linkInfos.Add(x);
					});
				}
			}
		}
		return linkInfos;
	}

	private List<LinkModuleInfo> GetAllLinkStackInner(uint nodeID, uint nObjectType)
	{
		List<LinkModuleInfo> listInfo = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO node = valueOrDefault.astChildNodeInfo[i];
					if (node.nModuleType == 20)
					{
						List<LinkModuleInfo> allLinkStackInner = GetAllLinkStackInner(node.nNodeID, 20u);
						allLinkStackInner.ForEach((LinkModuleInfo x) =>
						{
							x.astStackModuleInfo.Add(node);
							listInfo.Add(x);
						});
					}
					LinkModuleInfo item = default;
					item.astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>();
					item.ID = node.nNodeID;
					item.astStackModuleInfo.Add(node);
					listInfo.Add(item);
				}
			}
		}
		return listInfo;
	}

	protected List<LinkModuleInfo> GetLinkStackInner(string type, uint nodeID, uint nObjectType, bool isCurrentLevel)
	{
		List<LinkModuleInfo> listInfo = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO node = valueOrDefault.astChildNodeInfo[i];
					string text = Hik.Util.StringUtil.UTF8GetString(node.strModuleName);
					if (text == "IMVSGroup" && !isCurrentLevel)
					{
						List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, node.nNodeID, 20u, isCurrentLevel: false);
						linkStackInner.ForEach((LinkModuleInfo x) =>
						{
							x.astStackModuleInfo.Add(node);
							listInfo.Add(x);
						});
					}
					if (!(text != type))
					{
						LinkModuleInfo item = default;
						item.astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>();
						item.ID = node.nNodeID;
						item.astStackModuleInfo.Add(node);
						listInfo.Add(item);
					}
				}
			}
		}
		return listInfo;
	}

	private LinkModuleInfo GetLinkStack(uint id)
	{
		LinkModuleInfo result = new LinkModuleInfo
		{
			astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>()
		};
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nNum; i++)
				{
					if (GetLinkStackInner(ref result, id, valueOrDefault.astProcessInfo[i].nProcID, 1u))
					{
						result.RootID = valueOrDefault.astProcessInfo[i].nProcID;
						result.ID = id;
						return result;
					}
				}
			}
		}
		if (VmSolution.VirtualPro != null)
		{
			VmModuleCollection<VmModule> modules = VmSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (VmModule module in VmSolution.VirtualPro.Modules)
				{
					if (GetLinkStackInner(ref result, id, module.ID, 20u))
					{
						result.ParentID = module.ID;
						result.RootID = VmSolution.VirtualPro.ID;
						result.ID = id;
						return result;
					}
				}
			}
		}
		return result;
	}

	private bool GetLinkStackInner(ref LinkModuleInfo moduleInfo, uint id, uint nodeID, uint nObjectType)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				IEnumerable<ImvsSdkDefine.IMVS_MODULE_INFO> source = valueOrDefault.astChildNodeInfo.Where((ImvsSdkDefine.IMVS_MODULE_INFO x) => x.nNodeID == id);
				if (source.Count() > 0)
				{
					moduleInfo.astStackModuleInfo.Add(source.First());
					return true;
				}
				for (int num = 0; num < valueOrDefault.nChildNodeNum; num++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO item = valueOrDefault.astChildNodeInfo[num];
					string text = VM.PlatformSDKCS.StringUtil.UTF8GetString(item.strModuleName);
					if (text == "IMVSGroup" && GetLinkStackInner(ref moduleInfo, id, item.nNodeID, 20u))
					{
						moduleInfo.astStackModuleInfo.Add(item);
						return true;
					}
				}
			}
		}
		return false;
	}

	[Obsolete("CH: 弃用，使用会产生严重性能问题) | EN: Obsolete)", false)]
	public void GetAllModule(List<VmModule> allModules)
	{
		foreach (VmModule module in Modules)
		{
			if (module is VmModuleSet)
			{
				allModules.Add(module);
				(module as VmModuleSet).GetAllModule(allModules);
			}
			else
			{
				allModules.Add(module);
			}
		}
		if (this is VmSolution && VmSolution.VirtualPro?.Modules != null)
		{
			VmSolution.VirtualPro?.GetAllModule(allModules);
		}
	}

	/// <summary>
	/// 获取订阅全局变量的模块
	/// </summary>
	/// <param name="FullName">模块全名称</param>
	/// <param name="ModuleId">模块ID</param>
	/// <returns></returns>
	public string GetGlobalVariabelInputModule(int ModuleId, string ioName, ref Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> allList)
	{
		if (allList == null || allList.Count <= 0)
		{
			allList = GetAllModuleList();
		}
		List<string> list = new List<string>();
		GetInputModuleFullName(ModuleId, allList, list);
		list.Reverse();
		string text = string.Join(".", list.ToArray());
		if (VmSolution.Instance.AllModules.ContainsKey((uint)ModuleId))
		{
			VmModule vmModule = VmSolution.Instance.AllModules[(uint)ModuleId];
			if (vmModule.GetIO(ioName) == null)
			{
				return "";
			}
		}
		return string.IsNullOrEmpty(text) ? "" : (text + "." + ioName);
	}

	public void GetInputModuleFullName(int ModuleId, Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> AllList, List<string> NameList)
	{
		if (AllList.ContainsKey((uint)ModuleId))
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = AllList[(uint)ModuleId];
			string item = Hik.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strDisplayName);
			string item2 = Hik.Util.StringUtil.UTF8GetString(AllList[iMVS_MODULE_INFO.nProcessID].strModuleName);
			NameList.Add(item);
			if (iMVS_MODULE_INFO.nProcessID < 20000)
			{
				NameList.Add(item2);
			}
			if (iMVS_MODULE_INFO.nProcessID >= 20000)
			{
				GetInputModuleFullName((int)iMVS_MODULE_INFO.nProcessID, AllList, NameList);
			}
		}
	}

	private static Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> GetAllModuleList(object param = null)
	{
		Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> dictionary = new Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nNum; i++)
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO = valueOrDefault.astProcessInfo[i];
					ImvsSdkDefine.IMVS_MODULE_INFO value = new ImvsSdkDefine.IMVS_MODULE_INFO
					{
						nNodeID = iMVS_PROCESS_INFO.nProcID,
						strModuleName = iMVS_PROCESS_INFO.strProcName
					};
					dictionary.Add(iMVS_PROCESS_INFO.nProcID, value);
					GetSolAllModule(iMVS_PROCESS_INFO.nProcID, 1u, dictionary);
				}
			}
		}
		else
		{
			dictionary = null;
		}
		return dictionary;
	}

	private static void GetSolAllModule(uint nObjectID, uint nObjectType, Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> moduleList)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nObjectID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (!iMVS_NODE_TREE_INFO.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO value = valueOrDefault.astChildNodeInfo[i];
				string text = Hik.Util.StringUtil.UTF8GetString(value.strModuleName);
				value.nProcessID = nObjectID;
				if (text == "IMVSGroup")
				{
					moduleList.Add(value.nNodeID, value);
					GetSolAllModule(value.nNodeID, 20u, moduleList);
				}
				else
				{
					moduleList.Add(value.nNodeID, value);
				}
			}
		}
		else
		{
			moduleList = null;
		}
	}

	public object ProcedurePaste(object copyInfos)
	{
		if (copyInfos != null)
		{
			IList list = copyInfos as IList;
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			foreach (object item2 in list)
			{
				string sub = (string)item2;
				object obj = VmSolution.Instance[sub];
				if (obj == null)
				{
					continue;
				}
				if (obj is IMVSGroup iMVSGroup)
				{
					VmModuleDataInfo vmModuleDataInfo = (VmModuleDataInfo)iMVSGroup.Export();
					IVMGroup iVMGroup = VmSolution.LoadGroup(this, vmModuleDataInfo.strPath, null, isFromCopy: true);
					try
					{
						if (File.Exists(vmModuleDataInfo.strPath))
						{
							File.Delete(vmModuleDataInfo.strPath);
						}
					}
					catch
					{
					}
					if (iVMGroup == null)
					{
						throw new Exception(AppLocalizationService.GetLang("Lang_CopyFailed"));
					}
					dictionary[obj] = iVMGroup;
					string displayName = "复制所有模块参数:" + iMVSGroup.FullName + ", " + iVMGroup.FullName;
					Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
					{
						SourceModuleID = iMVSGroup.ID,
						TargetMoudleID = iVMGroup.ID
					}), displayName);
					ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam(iMVSGroup.ID, iVMGroup.ID);
					((IVmModuleSet)iVMGroup).IsForbidden = ((IVmModuleSet)iMVSGroup).IsForbidden;
					(iVMGroup as VmModule).InitDynamicIO();
					continue;
				}
				if (obj is VmIO vmIO)
				{
					VmModule vmModule = (vmIO.Parent as VmModuleSet)?.GetModuleByProtocol(vmIO.Name.Replace("%", ""));
					obj = ((vmModule == null) ? obj : vmModule);
				}
				object obj3 = null;
				try
				{
					object[] args = ((!(obj is ISubjectModel)) ? new object[1] { this } : new object[2]
					{
						this,
						(obj as VmModule).StrModuleName
					});
					obj3 = ActivatorWrap.CreateInstance(obj.GetType(), args);
				}
				catch (VmException ex)
				{
					if (ex.errorCode == -536870143)
					{
						foreach (object value in dictionary.Values)
						{
							if (value != null)
							{
								(value as VmModule).ModulePaste(dictionary);
							}
						}
					}
					throw ex;
				}
				dictionary[obj] = obj3;
				for (int num = (obj3 as VmModule).Outputs.OfType<DynamicVmIO>().ToList().Count; num >= 1; num--)
				{
					DynamicVmIO item = (obj3 as VmModule).Outputs.OfType<DynamicVmIO>().ToList()[num - 1];
					(obj3 as VmModule).Outputs.Remove(item);
				}
				string displayName2 = "复制所有模块参数:" + (obj as VmModule).FullName + ", " + (obj as VmModule).FullName;
				Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
				{
					SourceModuleID = (obj as VmModule).ID,
					TargetMoudleID = (obj3 as VmModule).ID
				}), displayName2);
				ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam((obj as VmModule).ID, (obj3 as VmModule).ID);
				(obj3 as VmModule).IsForbidden = (obj as VmModule).IsForbidden;
				if (!(obj3 is IMVSGroup))
				{
					(obj3 as VmModule).RegisterInputIOToIoc();
					(obj3 as VmModule).RegisterOutputIOToIoc();
				}
				(obj3 as VmModule).InitDynamicIO();
			}
			foreach (object value2 in dictionary.Values)
			{
				if (value2 != null)
				{
					(value2 as VmModule).ModulePaste(dictionary);
				}
			}
			foreach (object value3 in dictionary.Values)
			{
				if (value3 != null)
				{
					(value3 as VmModule).ModulePasteFinish(dictionary);
				}
			}
			return dictionary;
		}
		return null;
	}

	internal void AllParamData_Undo(AllModuleParamData data, IUnRedoParams unRedoParams)
	{
	}

	internal void AllParamData_Redo(AllModuleParamData data, IUnRedoParams unRedoParams)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam(data.SourceModuleID, data.TargetMoudleID);
	}

	public virtual void CopyProcedure()
	{
	}

	/// <summary>
	/// 设置子节点运行状态
	/// </summary>
	internal void SetChildRunState(bool isRuning)
	{
		(from p in VmSolution.Instance.AllModules.Values.ToList()
			where p.Parent == this
			select p).ToList().ForEach((VmModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	/// <summary>
	/// 设置全局模块运行状态
	/// </summary>
	internal void SetGlobalRunState(bool isRuning)
	{
		(from p in VmSolution.Instance.AllModules.Values.ToList()
			where p.IsGlobalModu && p.Parent == VmSolution.Instance
			select p).ToList().ForEach((VmModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	List<string> IVmModuleSet.GetAllDynamicParam()
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST? allDynamicParam = ServerSDKManager.serverSDKManager.mModuleManager.GetAllDynamicParam(ID);
		List<string> list = new List<string>();
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST? iMVS_MODULE_PARAM_LIST = allDynamicParam;
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST valueOrDefault = iMVS_MODULE_PARAM_LIST.GetValueOrDefault();
		if (iMVS_MODULE_PARAM_LIST.HasValue)
		{
			for (int i = 0; i < valueOrDefault.nParamNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_PARAM iMVS_MODULE_PARAM = valueOrDefault.stModuleParamList[i];
				string item = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_PARAM.strParamName);
				list.Add(item);
			}
		}
		return list;
	}

	protected override object GetSelfExternNode(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		if (sub.StartsWith("[UserVar]"))
		{
			if (sub.Contains('.'))
			{
				return (((IVmModuleSet)this).LocalVariablModule as VmModule)?[sub.Remove(0, "[UserVar]".Length + 1)];
			}
			return ((IVmModuleSet)this).LocalVariablModule;
		}
		return base.GetSelfExternNode(sub);
	}

	IVmModule IVmModuleSet.AddLocalVariableModule()
	{
		if (((IVmModuleSet)this).LocalVariablModule != null)
		{
			return localVariablModule;
		}
		localVariablModule = AddOrGetLocalVariableModule(isAdd: true);
		(localVariablModule as VmModule).isSetCallBack = 1;
		return localVariablModule;
	}

	/// <summary>
	/// 获取局部变量模块
	/// </summary>
	/// <returns></returns>
	internal IVmModule AddOrGetLocalVariableModule(bool isAdd = false)
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is IVmProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		else if (this is IVMGroup)
		{
			pstRelateModuleInfo.nContainerModuleType = 20;
		}
		pstRelateModuleInfo.nRelateModuleType = 25;
		pstRelateModuleInfo.strRelateModuleDefaultName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 256);
		pstRelateModuleInfo.strRelateModuleName = new byte[256];
		int num = 0;
		num = ((!isAdd) ? ServerSDKManager.serverSDKManager.mProcessManager.GetContainerRelateModule(ref pstRelateModuleInfo) : ServerSDKManager.serverSDKManager.mProcessManager.AddContainerRelateModule(ref pstRelateModuleInfo));
		switch (num)
		{
		case -536870142:
			return null;
		default:
			throw new VmException(num);
		case 0:
		{
			VmModule vmModule = CreateModuleToolRe("GlobalVariableModule", new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = (uint)pstRelateModuleInfo.nRelateModuleId,
				strModuleName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 64),
				strDisplayName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(AppLocalizationService.GetLang(VM.PlatformSDKCS.StringUtil.UTF8GetString(pstRelateModuleInfo.strRelateModuleName)), 256),
				nModuleType = 25u
			});
			vmModule.Parent = this;
			if (this is IVmProcedure)
			{
				vmModule.StrModuleName = "ProcessLocalVariableModule";
				vmModule.Name = AppLocalizationService.GetLang("ProcessLocalVariableModule");
			}
			else if (this is IVMGroup)
			{
				vmModule.StrModuleName = "GroupLocalVariableModule";
				vmModule.Name = AppLocalizationService.GetLang("GroupLocalVariableModule");
			}
			return vmModule;
		}
		}
	}

	/// <summary>
	/// 获取流程通信模块
	/// </summary>
	/// <returns></returns>
	internal IVmModule AddOrGetProcedureCommunicaitonModule()
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is IVmProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		pstRelateModuleInfo.nRelateModuleType = 26;
		string lang = AppLocalizationService.GetLang("ProcedureComm");
		pstRelateModuleInfo.strRelateModuleDefaultName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 256);
		pstRelateModuleInfo.strRelateModuleName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 256);
		int num = 0;
		num = ServerSDKManager.serverSDKManager.mProcessManager.GetContainerRelateModule(ref pstRelateModuleInfo);
		if (num != 0)
		{
			num = ServerSDKManager.serverSDKManager.mProcessManager.AddContainerRelateModule(ref pstRelateModuleInfo);
		}
		switch (num)
		{
		case -536870142:
			return null;
		default:
			throw new VmException(num);
		case 0:
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = (uint)pstRelateModuleInfo.nRelateModuleId,
				strModuleName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 64),
				strDisplayName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 64)
			};
			VmModule vmModule = CreateModuleToolRe(VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName), iMVS_MODULE_INFO);
			if (vmModule != null)
			{
				vmModule.StrModuleName = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
				vmModule.Parent = this;
			}
			return vmModule;
		}
		}
	}
}
public class VMCommentInfo
{
	public string Name { get; set; }

	public Point OriginPoint { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public string Text { get; set; }

	public int ZIndex { get; set; }
}
public class VMCommentCollection<T> : ObservableCollection<T>
{
	public VMCommentCollection()
	{
	}

	public VMCommentCollection(List<T> list)
		: base(list)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		switch (e.Action)
		{
		}
	}
}
/// <summary>
/// 模块运行参数订阅管理
/// </summary>
public class VmParamSubManager
{
	private VmModule Owner;

	public VmParamSubManager(VmModule module)
	{
		Owner = module;
	}

	/// <summary>
	/// 关联订阅
	/// </summary>
	/// <param name="paramName"></param>
	/// <param name="paramType"></param>
	/// <param name="subType"></param>
	/// <param name="constantValue"></param>
	/// <param name="targetModuleId"></param>
	/// <param name="targetParamName"></param>
	/// <param name="indexType"></param>
	/// <param name="indexConstantValue"></param>
	/// <param name="indexModuleId"></param>
	/// <param name="indexParamName"></param>
	/// <returns></returns>
	public bool SetModuleParamBinding(string paramName, string paramType, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE subType, string constantValue = "", uint targetModuleId = 0u, string targetParamName = "", ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE indexType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_INVALID, string indexConstantValue = "", uint indexModuleId = 0u, string indexParamName = "")
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO stBindValue = default;
		stBindValue.eVarType = subType;
		stBindValue.strConstantValue = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(constantValue, 256);
		stBindValue.stVariableValue.stModuleParam.nModuleId = (int)targetModuleId;
		stBindValue.stVariableValue.stModuleParam.byParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(targetParamName, 128);
		stBindValue.stVariableValue.eIndexType = indexType;
		stBindValue.stVariableValue.strIndexConstant = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(indexConstantValue, 256);
		stBindValue.stVariableValue.stIndexVariable.nModuleId = (int)indexModuleId;
		stBindValue.stVariableValue.stIndexVariable.byParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(indexParamName, 128);
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST moduleParamBinding = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST
		{
			nNum = 1u,
			astBindModuVarList = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[128]
		};
		moduleParamBinding.astBindModuVarList[0].nModuleId = Owner.ID;
		moduleParamBinding.astBindModuVarList[0].eVarType = GetVarType(paramType);
		moduleParamBinding.astBindModuVarList[0].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(paramName, 128);
		moduleParamBinding.astBindModuVarList[0].stBindValue = stBindValue;
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetModuleParamBinding(moduleParamBinding);
			return true;
		}
		catch (VmException ex)
		{
			LogHelper.Error(ex.errorCode + ex.errorMessage);
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message);
		}
		return false;
	}

	/// <summary>
	/// 获取订阅
	/// </summary>
	/// <param name="paramName"></param>
	/// <returns></returns>
	public string GetModuleParamBinding(string paramName)
	{
		try
		{
			ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST? moduleParamBindingList = ServerSDKManager.serverSDKManager.mModuleManager.GetModuleParamBindingList(Owner.ID, 0, 100);
			if (moduleParamBindingList.HasValue)
			{
				ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO item = moduleParamBindingList.GetValueOrDefault().astBindModuVarList.FirstOrDefault((ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO p) => VM.PlatformSDKCS.StringUtil.UTF8GetString(p.strParamName) == paramName);
				switch (item.stBindValue.eVarType)
				{
				case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_CONSTANT:
					return VM.PlatformSDKCS.StringUtil.UTF8GetString(item.stBindValue.strConstantValue);
				case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE:
				{
					int targetModuleId = item.stBindValue.stVariableValue.stModuleParam.nModuleId;
					string sub = VM.PlatformSDKCS.StringUtil.UTF8GetString(item.stBindValue.stVariableValue.stModuleParam.byParamName);
					VmModule vmModule = Owner.FrontModules.OfType<VmModule>().FirstOrDefault((VmModule p) => p.ID == targetModuleId);
					if (vmModule == null)
					{
						vmModule = VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == targetModuleId);
						if (vmModule == null && ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule(targetModuleId))
						{
							vmModule = (VmModule)((Owner is IVmModuleSet) ? (Owner as IVmModuleSet).LocalVariablModule : (Owner.Parent as IVmModuleSet).LocalVariablModule);
						}
					}
					VmIO vmIO = null;
					if (vmModule != null)
					{
						vmIO = (VmIO)vmModule[sub];
						if (vmIO == null && vmModule.ID == 13000)
						{
							vmModule.InitGlobalIo();
							vmIO = (VmIO)vmModule[sub];
						}
					}
					if (vmIO == null)
					{
						LogHelper.Error("Get target io error.");
						return "";
					}
					string text = "";
					switch (item.stBindValue.stVariableValue.eIndexType)
					{
					case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL:
						text = "[]";
						break;
					case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_CONSTANT:
					{
						string text2 = VM.PlatformSDKCS.StringUtil.UTF8GetString(item.stBindValue.stVariableValue.strIndexConstant);
						text = "[" + text2 + "]";
						break;
					}
					case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_VARIABLE:
					{
						VmModule vmModule2 = Owner.FrontModules.OfType<VmModule>().FirstOrDefault((VmModule p) => p.ID == item.stBindValue.stVariableValue.stIndexVariable.nModuleId);
						if (vmModule2 == null)
						{
							vmModule2 = VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == item.stBindValue.stVariableValue.stIndexVariable.nModuleId);
						}
						string sub2 = VM.PlatformSDKCS.StringUtil.UTF8GetString(item.stBindValue.stVariableValue.stIndexVariable.byParamName);
						VmIO vmIO2 = (VmIO)vmModule2[sub2];
						text = "[" + vmIO2.ModulePathName + "]";
						break;
					}
					}
					return vmIO.ModulePathName + text;
				}
				case ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_GLOBAL:
					return VM.PlatformSDKCS.StringUtil.UTF8GetString(item.stBindValue.stVariableValue.stModuleParam.byParamName);
				}
			}
		}
		catch (VmException ex)
		{
			LogHelper.Error(ex.errorCode + ex.errorMessage);
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message);
		}
		return "";
	}

	/// <summary>
	/// 删除订阅
	/// </summary>
	/// <param name="paramName"></param>
	/// <param name="type"></param>
	/// <returns></returns>
	public bool DelModuleParamBinding(string paramName, string type)
	{
		ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST stModuleVarInfo = new ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST
		{
			nNum = 1u,
			astBindModuVarList = new ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO[128]
		};
		stModuleVarInfo.astBindModuVarList[0].nModuleId = Owner.ID;
		stModuleVarInfo.astBindModuVarList[0].strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(paramName, 128);
		stModuleVarInfo.astBindModuVarList[0].eVarType = GetVarType(type);
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.DelModuleParamBinding(stModuleVarInfo);
			return true;
		}
		catch (VmException ex)
		{
			LogHelper.Error(ex.errorCode + ex.errorMessage);
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message);
		}
		return false;
	}

	/// <summary>
	/// 类型转换
	/// </summary>
	/// <param name="type"></param>
	/// <returns></returns>
	private ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE GetVarType(string type)
	{
		return type switch
		{
			"int" => ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_INT, 
			"float" => ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_FLOAT, 
			"string" => ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING, 
			"double" => ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_DOUBLE, 
			_ => ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_INVALID, 
		};
	}
}
public class VmProcedure : VmModuleSet, IVMRun, IVmProcedure, IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable
{
	public delegate void UpdateCalibResult(string data);

	public delegate void SaveCalibrationData();

	private ImvsSdkDefine.IMVS_PROCESS_INFO procInfo;

	private float processTime;

	internal bool canModuleSelfExecute;

	private bool continousRunEnable = false;

	private bool isGlobalRuning = false;

	private bool isInnerModuleSelfRuning = false;

	private bool _IsProcessRunStop = false;

	internal ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST forReceiveStore;

	internal List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] forSelfExcuteReceiveStore = new List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[VmSolution.MaxModuleCount];

	private int startIndex = 0;

	private int loopCount = 0;

	private readonly object _lockModuleStatus = new object();

	internal bool dataNumForReceiveStore = false;

	internal bool dataNumForSelfStore = false;

	internal int activeCount = 0;

	internal object selfOutLock = new object();

	private bool isBootMode;

	private object calibrationData = null;

	private bool needGetAllModulesCallBack;

	public UpdateCalibResult UpdateResult;

	public SaveCalibrationData SaveCalibDataToUserData;

	/// <summary>
	/// 内部使用
	/// </summary>
	public VmModule SelectedModule { get; set; }

	/// <summary>
	/// 动态io模块标识
	/// </summary>
	public override bool IsDynamicModu => true;

	/// <summary>
	/// 是否虚拟流程
	/// </summary>
	public virtual bool IsVirtual => false;

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = "ProcedureModule";
			}
			return _StrModuleName;
		}
		set
		{
			this.SetProperty(ref _StrModuleName, value, "StrModuleName");
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				ServerSDKManager.serverSDKManager.mProcessManager.SetProcessName(ID, value);
				string moduleName = name;
				name = value;
				OnPropertyChanged("Name");
				((IVmSolution)VmSolution.Instance).OnModuleActionChanged("ReName", moduleName, name);
			}
		}
	}

	/// <summary>
	/// 流程ID
	/// </summary>
	public override uint ID
	{
		get
		{
			return procInfo.nProcID;
		}
		set
		{
			if (value != procInfo.nProcID)
			{
				procInfo.nProcID = value;
			}
		}
	}

	/// <summary>
	/// 流程执行耗时
	/// </summary>
	public override float ProcessTime
	{
		get
		{
			return processTime;
		}
		internal set
		{
			if (processTime != value)
			{
				processTime = value;
			}
		}
	}

	public override uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			if (executeCount != value)
			{
				executeCount = value;
			}
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public override bool ContinuousRunEnable
	{
		get
		{
			return continousRunEnable;
		}
		set
		{
			LogHelper.Info($"进入ContinuousRunEnable初始阶段--校验值外，当前的value为{value},当前的continousRunEnable值为{continousRunEnable}");
			if (value)
			{
				ServerSDKManager.serverSDKManager.mProcessManager.ContinousRunStart(ID);
			}
			else
			{
				ServerSDKManager.serverSDKManager.mProcessManager.RefreshUIStopExecute(ID);
			}
			if (continousRunEnable != value)
			{
				this.SetProperty(ref continousRunEnable, value, "ContinuousRunEnable");
				(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
			}
		}
	}

	/// <summary>
	/// 只是为了令流程按钮变灰(内部使用)
	/// </summary>
	public bool IsGlobalRuning
	{
		get
		{
			return isGlobalRuning;
		}
		set
		{
			if (isGlobalRuning != value)
			{
				this.SetProperty(ref isGlobalRuning, value, "IsGlobalRuning");
				OnPropertyChanged("IsRunning");
			}
		}
	}

	public override bool IsRunning
	{
		get
		{
			return isRunning || isInnerModuleSelfRuning;
		}
		internal set
		{
			base.IsRunning = value;
		}
	}

	/// <summary>
	/// 是否受全局流程控制
	/// </summary>
	public override bool IsForbidden
	{
		get
		{
			if (bInitForbidden)
			{
				try
				{
					uint nShieldFlag = 0u;
					ServerSDKManager.serverSDKManager.mProcessManager.GetProcedureShieldGlobalCtrl(ID, ref nShieldFlag);
					isForbidden = nShieldFlag != 0;
				}
				catch (VmException ex)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex2.Message);
				}
				bInitForbidden = false;
			}
			return isForbidden;
		}
		set
		{
			if (isForbidden == value)
			{
				return;
			}
			try
			{
				ServerSDKManager.serverSDKManager.mProcessManager.ShieldProcess(ID, value ? 1u : 0u);
				isForbidden = value;
				if (value)
				{
					ServerSDKManager.serverSDKManager.mProcessManager.StopExecute(ID);
				}
				OnPropertyChanged("IsForbidden");
				OnPropertyChanged("IsEnabled");
			}
			catch (VmException ex)
			{
				LogHelper.Error(FullName + " Set IsForbidden Error: " + ex.errorMessage);
			}
			catch (Exception ex2)
			{
				LogHelper.Error(FullName + " Set IsForbidden Error: " + ex2.Message);
			}
		}
	}

	/// <summary>
	/// 流程禁用/启用
	/// </summary>
	public bool IsEnabled
	{
		get
		{
			return !IsForbidden;
		}
		set
		{
			IsForbidden = !value;
		}
	}

	/// <summary>
	/// 流程ng停止运行标识
	/// </summary>
	public bool IsProcessRunStop
	{
		get
		{
			uint nStopAction = 0u;
			ServerSDKManager.serverSDKManager.mProcessManager.GetProcRunParam(ID, ref nStopAction);
			_IsProcessRunStop = nStopAction == 1;
			return _IsProcessRunStop;
		}
		set
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SetProcRunParam(ID, value ? 1u : 0u);
			this.SetProperty(ref _IsProcessRunStop, value, "IsProcessRunStop");
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string UniqueName => Name;

	/// <summary>
	/// 流程内模块是否可自执行，若为false则需流程先执行一次
	/// </summary>
	bool IVmProcedure.CanModuleSelfExecute => canModuleSelfExecute;

	bool IVMRun.IsRunning => IsRunning || ((IVmSolution)VmSolution.Instance).IsContinuousSelfExecute;

	/// <summary>
	/// 实际标志
	/// </summary>
	bool IVMRun.ContinuousRunEnable
	{
		get
		{
			return ContinuousRunEnable;
		}
		set
		{
			if (ContinuousRunEnable != value)
			{
				ContinuousRunEnable = value;
			}
		}
	}

	/// <summary>
	/// CH: 模块结果对象 | EN: Module Result Object
	/// </summary>
	public ProcedureResult ModuResult { get; internal set; }

	/// <summary>
	/// CH: 模块参数对象 | EN: Module Param Object
	/// </summary>
	public ProcedureParam ModuParams { get; internal set; }

	bool IVmProcedure.IsBootMode
	{
		get
		{
			return isBootMode;
		}
		set
		{
			if (isBootMode != value)
			{
				isBootMode = value;
				OnPropertyChanged("IsBootMode");
			}
		}
	}

	object IVmProcedure.CalibrationData
	{
		get
		{
			return calibrationData;
		}
		set
		{
			if (calibrationData != value)
			{
				calibrationData = value;
				OnPropertyChanged("CalibrationData");
			}
		}
	}

	bool IVmProcedure.NeedGetAllModulesCallBack
	{
		get
		{
			return needGetAllModulesCallBack;
		}
		set
		{
			if (needGetAllModulesCallBack != value)
			{
				needGetAllModulesCallBack = value;
				OnModuleParamChanged("NeedGetAllModulesCallBack");
				((IVmSolution)VmSolution.Instance).ResetAllModulesCallBackStatus();
			}
		}
	}

	/// <summary>
	/// 流程开始执行状态回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为流程状态结构体ImvsSdkDefine.IMVS_MODULE_WORK_STAUS）
	/// </summary>
	public event EventHandler OnWorkBeginStatusCallBack;

	/// <summary>
	/// 流程执行结束状态回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为流程状态结构体ImvsSdkDefine.IMVS_MODULE_WORK_STAUS）
	/// </summary>
	public event EventHandler OnWorkEndStatusCallBack;

	private event EventHandler asyncWorkStatusCallBack;

	/// <summary>
	/// 异步回调，VM内部渲染使用
	/// </summary>
	event EventHandler IVmProcedure.AsyncWorkStatusCallBack
	{
		add
		{
			asyncWorkStatusCallBack += value;
		}
		remove
		{
			asyncWorkStatusCallBack -= value;
		}
	}

	[Obsolete("CH: 弃用) | EN: Obsolete)", false)]
	public VmProcedure()
	{
	}

	/// <summary>
	/// 用于独立group的父流程
	/// </summary>
	/// <param name="id"></param>
	/// <param name="str"></param>
	internal VmProcedure(uint id, string str)
	{
		procInfo.nProcID = id;
		name = str;
		ModuParams = new ProcedureParam(ID, this);
		ModuResult = new ProcedureResult(ID, this);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public VmProcedure(object param)
		: base(param, "VmProcedure")
	{
		ModuParams = new ProcedureParam(ID, this);
		ModuResult = new ProcedureResult(ID, this);
		VmSolution.Instance.reportModuleStatusCallBack += VmSolution_reportModuleStatusCallBack;
	}

	/// <summary>
	/// 是否有内部模块在自执行
	/// </summary>
	void IVmProcedure.SetInnerModuleIsSelfRuning(bool state)
	{
		if (isInnerModuleSelfRuning != state)
		{
			isInnerModuleSelfRuning = state;
			OnPropertyChanged("IsRunning");
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	void IVmProcedure.SetIoParams()
	{
		ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST groupIO = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST
		{
			nProcedureId = ID,
			stProcInput = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[1024],
			stProcOutput = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[1024]
		};
		uint inputNum = 0u;
		uint inputNum2 = 0u;
		GetGroupIoList(Inputs, groupIO.stProcInput, ref inputNum);
		groupIO.nInputNum = inputNum;
		GetGroupIoList(Outputs, groupIO.stProcOutput, ref inputNum2);
		groupIO.nOutputNum = inputNum2;
		ServerSDKManager.serverSDKManager.mProcessManager.SetGroupIO(groupIO);
	}

	/// <summary>
	/// 删除流程
	/// </summary>
	void IVmProcedure.DeleteSelf()
	{
		try
		{
			VmModuleSet vmModuleSet;
			if ((vmModuleSet = this) == null)
			{
				return;
			}
			VmSolution.Instance.reportModuleStatusCallBack -= VmSolution_reportModuleStatusCallBack;
			foreach (VmModule module in vmModuleSet.Modules)
			{
				VmSolution.Instance.AllModules.TryRemove(module.ID, out var _);
			}
			VmSolution.Instance.Modules.Remove(this);
			VmSolution.Instance.AllModules.TryRemove(ID, out var _);
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	void IVmProcedure.DeleteRefrence()
	{
		VmSolution.Instance.reportModuleStatusCallBack -= VmSolution_reportModuleStatusCallBack;
	}

	internal void VmSolution_reportModuleStatusCallBack(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		if (dataNumForReceiveStore)
		{
			ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo2;
			lock (VmSolution.refreshParamthread)
			{
				dataNumForReceiveStore = false;
				reportModuleStatusInfo2 = forReceiveStore;
			}
			DoReportModuleStatus(reportModuleStatusInfo2);
		}
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> list = null;
		int num = -1;
		lock (_lockModuleStatus)
		{
			if (loopCount > 0)
			{
				num = loopCount;
			}
		}
		if (num <= 0)
		{
			return;
		}
		int curStartIndex = startIndex;
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] curLoopData = GetCurLoopData(curStartIndex, num);
		list = new List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>();
		if (curLoopData != null)
		{
			List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] array = curLoopData;
			foreach (List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> list2 in array)
			{
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
		}
		DoReportModuleStatus(list);
		int num2 = startIndex + num;
		if (num2 >= VmSolution.MaxModuleCount)
		{
			startIndex = num2 - VmSolution.MaxModuleCount;
		}
		else
		{
			startIndex = num2;
		}
		lock (_lockModuleStatus)
		{
			loopCount -= num;
		}
	}

	internal void AddSelfExcuteReceiveData(List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> iMVS_REPORT_MODULE_STATUS_INFO)
	{
		lock (_lockModuleStatus)
		{
			int num = startIndex + loopCount - 1;
			int num2 = num + 1;
			if (num2 >= VmSolution.MaxModuleCount)
			{
				forSelfExcuteReceiveStore[num2 - VmSolution.MaxModuleCount] = iMVS_REPORT_MODULE_STATUS_INFO;
			}
			else
			{
				forSelfExcuteReceiveStore[num2] = iMVS_REPORT_MODULE_STATUS_INFO;
			}
			loopCount++;
		}
	}

	private List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] GetCurLoopData(int curStartIndex, int curLoopCount)
	{
		if (curStartIndex + curLoopCount > VmSolution.MaxModuleCount)
		{
			int num = VmSolution.MaxModuleCount - curStartIndex;
			int num2 = curLoopCount - num;
			List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] result = forSelfExcuteReceiveStore.Skip(curStartIndex).Take(num).Concat(forSelfExcuteReceiveStore.Take(num2))
				.ToArray();
			for (int i = curStartIndex; i < curStartIndex + num; i++)
			{
				forSelfExcuteReceiveStore[i] = null;
			}
			for (int j = 0; j < num2; j++)
			{
				forSelfExcuteReceiveStore[j] = null;
			}
			return result;
		}
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] result2 = forSelfExcuteReceiveStore.Skip(curStartIndex).Take(curLoopCount).ToArray();
		for (int k = curStartIndex; k < curStartIndex + curLoopCount; k++)
		{
			forSelfExcuteReceiveStore[k] = null;
		}
		return result2;
	}

	private void DoReportModuleStatus(IEnumerable<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> iMVS_REPORT_MODULE_STATUS_INFOs)
	{
		if (!(Parent is VmSolution instance))
		{
			return;
		}
		if (this is VmIndependentProcedure)
		{
			instance = VmSolution.Instance;
		}
		foreach (ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO iMVS_REPORT_MODULE_STATUS_INFO in iMVS_REPORT_MODULE_STATUS_INFOs)
		{
			if (instance.AllModules.TryGetValue(iMVS_REPORT_MODULE_STATUS_INFO.nModuleID, out var value))
			{
				value.SetModuleState(iMVS_REPORT_MODULE_STATUS_INFO);
			}
		}
	}

	private void DoReportModuleStatus(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		if (!(Parent is VmSolution instance))
		{
			return;
		}
		if (this is VmIndependentProcedure)
		{
			instance = VmSolution.Instance;
		}
		for (int i = 0; i < reportModuleStatusInfo.nNum; i++)
		{
			ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO moduleState = reportModuleStatusInfo.pstModuleStatuInfo[i];
			if (instance.AllModules.TryGetValue(moduleState.nModuleID, out var value))
			{
				value.SetModuleState(moduleState);
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	internal void Init(ImvsSdkDefine.IMVS_PROCESS_INFO proc)
	{
		procInfo = proc;
		name = Hik.Util.StringUtil.UTF8GetString(proc.strProcName);
		Parent = VmSolution.Instance;
		IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
		if (unRedoService != null && !unRedoService.ValiteType("SolutionCreate"))
		{
			IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
			if (unRedoService2 != null && unRedoService2.IsNeedExport())
			{
				try
				{
					string displayName = AppLocalizationService.GetLang("增加") + ":" + FullName;
					Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Import_Process, Delete_Process, new UnRedo_ProcessData
					{
						FullName = FullName,
						Point = null,
						Calib = null
					}, Update_Process), displayName);
				}
				finally
				{
				}
			}
		}
		try
		{
			byte[] array = UserData["CalibData"];
			if (array == null)
			{
				calibrationData = null;
				return;
			}
			calibrationData = array;
			isBootMode = true;
		}
		catch
		{
		}
	}

	/// <summary>
	/// 流程忙碌
	/// </summary>
	internal void InvokeOnWorkBeginStatusCallBack(object result, uint excuteCount)
	{
		OnWorkBeginStatusCallBack?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	/// <summary>
	/// 流程空闲
	/// </summary>
	internal void InvokeOnWorkEndStatusCallBack(object result, uint excuteCount)
	{
		OnWorkEndStatusCallBack?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	/// <summary>
	/// 流程状态异步回调
	/// </summary>
	internal void OnAsyncWorkStatusCallBack(ValueEventArgs args)
	{
		asyncWorkStatusCallBack?.Invoke(this, args);
	}

	/// <summary>
	/// 更新执行一次按钮状态 回调更新
	/// </summary>
	internal void UpdateRunStatus(bool isRun)
	{
		IsRunning = isRun;
		OnPropertyChanged("IsRunning");
	}

	/// <summary>
	/// 更新全局连续执行按钮状态，连续运行接管 回调更新 zrw 220105
	/// </summary>
	internal void UpdateGlobalRunStatus(bool isRun)
	{
		IsGlobalRuning = isRun;
		IsRunning = isRun;
		if (isRun)
		{
			continousRunEnable = false;
			OnPropertyChanged("ContinuousRunEnable");
			(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
		}
	}

	/// <summary>
	/// 更新流程连续执行按钮
	/// </summary>
	internal void UpdateContinusRunStatusSync(bool isRun)
	{
		IsRunning = isRun;
		OnPropertyChanged("ContinuousRunEnable");
		(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
	}

	internal override void UpdateContinusRunStatus(bool isRun)
	{
		continousRunEnable = isRun;
	}

	/// <summary>
	/// 流程Export为同步方法，里面加了等待（内部使用）
	/// </summary>
	/// <returns></returns>
	protected internal override object Export()
	{
		return VmSolution.Export_Procedure(this);
	}

	/// <summary>
	/// 设置流程IO
	/// </summary>
	internal void SetProcedureRelateIO(ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST m_list)
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = m_list.pstSubscribeInfo();
		for (int i = 0; i < m_list.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO iMVS_SUBSCRIBE_INFO = array[i];
			string text = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_SUBSCRIBE_INFO.strSubInput);
			string text2 = VM.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_SUBSCRIBE_INFO.strPubOutput);
			uint nPubModuleID = iMVS_SUBSCRIBE_INFO.nPubModuleID;
			VmIO leafIO = GetLeafIO(text);
			IEnumerable<VmModule> enumerable = null;
			if (Outputs.GetAllLeafIO().Contains(leafIO))
			{
				enumerable = Modules;
				enumerable = enumerable.Concat(VmSolution.Instance.Modules.Where((VmModule p) => p.ID == 13000));
			}
			else
			{
				enumerable = Modules.Concat(new object[1] { Parent }).Concat((Parent as VmModuleSet).Modules).OfType<VmModule>();
				enumerable = enumerable.Concat(VmSolution.Instance.Modules.Where((VmModule p) => p.ID == 13000));
			}
			if (iMVS_SUBSCRIBE_INFO.nIsPubConstant == 1)
			{
				VmConstantIO relateIO = new VmConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.RelateIO = relateIO;
				continue;
			}
			VmModule vmModule = enumerable.FirstOrDefault((VmModule p) => p.ID == nPubModuleID);
			VmIO vmIO = null;
			vmIO = vmModule.GetLeafIO(text2);
			if (vmIO == null && vmModule.ID == 13000)
			{
				vmModule.InitGlobalIo();
				vmIO = vmModule.GetLeafIO(text2);
			}
			leafIO.RelateIO = vmIO;
		}
	}

	/// <summary>
	/// 流程订阅逻辑:走流程结果配置接口
	/// </summary>
	/// <param name="vmIO"></param>
	/// <param name="relateIO"></param>
	internal void SubscribeForProcedure(VmIO source, VmIO target)
	{
		Subscribe(source, target, IfDelete: false);
	}

	/// <summary>
	/// 流程订阅逻辑:走流程结果配置接口
	/// </summary>
	/// <param name="vmIO"></param>
	/// <param name="relateIO"></param>
	internal void UnSubscribeForProcedure(VmIO source, VmIO target)
	{
		Subscribe(source, target, IfDelete: true);
	}

	/// <summary>
	/// 主动获取流程结果
	/// </summary>
	internal override void RefreshResult()
	{
		if (ExecuteCount == 0)
		{
			UpdateProcedureExecuteCount();
		}
		uint num = 0u;
		IEnumerable<uint> enumerable = leafIOsWithoutTimeStamp.Values?.Select((VmIO p) => p.ExecuteCount);
		if (enumerable != null && enumerable.Count() > 0)
		{
			num = enumerable.Max();
		}
		if ((ReportResultEnable && isRunning) || IsForbidden || num == ExecuteCount)
		{
			return;
		}
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST_Class iMVS_QUERY_MODULE_RES_INFO_LIST_Class = null;
		try
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleRecentlyResult(ID, ExecuteCount);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST_Class == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX[] array = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.pastModuResultList();
			uint num2 = ((iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum > 0) ? array[0].nExecuteCount : 0u);
			if (num2 == 0)
			{
				return;
			}
			int num3 = 0;
			for (int num4 = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum - 1; num4 >= 0; num4--)
			{
				if (array[num4].nExecuteCount == num2 && (array[num4].bIsSelfExecute != 1 || num4 == 0))
				{
					ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(array[num4]);
					VmSolution.MModuleManager_OnModuleResultCallBack(ref result, isCallBack: false);
					num3++;
				}
			}
			ExecuteCount = num2;
			Inputs.SetExecuteCount(num2);
			Outputs.SetExecuteCount(num2);
		}
		catch (VmException ex)
		{
			LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
		finally
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class?.Release();
		}
	}

	internal void UpdateProcedureExecuteCount()
	{
		IntPtr pstModuleResBuff = IntPtr.Zero;
		try
		{
			ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST? iMVS_QUERY_MODULE_RES_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleHistoryResult(ID, 0, 1u, ref pstModuleResBuff);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST.HasValue)
			{
				ExecuteCount = ((iMVS_QUERY_MODULE_RES_INFO_LIST.Value.nNum > 0) ? iMVS_QUERY_MODULE_RES_INFO_LIST.Value.pastModuResultList()[0].nExecuteCount : 0u);
			}
		}
		catch (VmException ex)
		{
			LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
		finally
		{
			if (IntPtr.Zero != pstModuleResBuff)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.ReleaseModuleHistoryResult(ref pstModuleResBuff);
			}
		}
	}

	/// <summary>
	/// 删除流程（撤销重做）
	/// </summary>
	private void Delete_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		object obj = VmSolution.Instance[data.FullName];
		if (obj != null)
		{
			(obj as VmProcedure).Dispose();
		}
	}

	/// <summary>
	/// 导入流程（撤销重做）
	/// </summary>
	private void Import_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		if (data.Path != null)
		{
			VmSolution.ImportProFile(ref data.Path, null, isForceIgnoreGlobal: true, 1u);
		}
		else
		{
			((IVmSolution)VmSolution.Instance).CreateProcedure();
		}
	}

	private void Update_Process(UnRedo_ProcessData data)
	{
		object obj = VmSolution.Instance[data.FullName];
		if (obj != null)
		{
			data.Path = (string)(obj as VmProcedure).Export();
		}
	}

	/// <summary>
	/// 流程复制
	/// </summary>
	private void procedureInfoCopy(VmProcedure oldProcedure)
	{
		foreach (VmModule preModule in oldProcedure.PreModules)
		{
			int num = 2;
			byte[] array = preModule.UserData["SourceIndex" + oldProcedure.Name];
			if (array != null)
			{
				num = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
			}
			preModule.UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num);
			int num2 = 0;
			byte[] array2 = preModule.UserData["TargetIndex" + oldProcedure.Name];
			if (array2 != null)
			{
				num2 = ExternalCallHelper.BytesToStruct<int>(array2, 0, array2.Length);
			}
			preModule.UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num2);
			if (!preModule.NextModules.Contains(this))
			{
				preModule.NextModules.Add(this);
			}
		}
		InitDynamicIO();
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		dictionary[oldProcedure] = this;
		PasteIO(oldProcedure.Inputs, Inputs, dictionary);
		PasteIO(oldProcedure.Outputs, Outputs, dictionary);
	}

	/// <summary>
	/// 流程配置解订阅
	/// </summary>
	private void Subscribe(VmIO source, VmIO target, bool IfDelete)
	{
		if (!IsSuitable(target.TypeName, source.TypeName))
		{
			return;
		}
		if (target.IsLeafNode && source.IsLeafNode)
		{
			ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO customOutputSubscribeInfo = new ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO
			{
				strInputParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(source.Name, 256),
				strOutputParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(target.Name, 256),
				nIfDelete = (IfDelete ? 1 : 0),
				nOutputType = source.ValueTypeIndex,
				nSubProcessID = (int)ID,
				nPubModuleID = (int)target.Root.ID
			};
			ServerSDKManager.serverSDKManager.mVmInterfaceManager.SetCustomOutputSubscribeInfo(customOutputSubscribeInfo);
			return;
		}
		if (source.Childs.Count == target.Childs.Count)
		{
			if (IfDelete)
			{
				for (int i = 0; i < target.Childs.Count; i++)
				{
					if (source.Childs[i].RelateIO == target.Childs[i])
					{
						source.Childs[i].RelateIO = null;
					}
				}
			}
			else
			{
				for (int j = 0; j < target.Childs.Count; j++)
				{
					source.Childs[j].RelateIO = target.Childs[j];
				}
			}
			return;
		}
		string lang = AppLocalizationService.GetLang("SubscriptionsNotAligned");
		throw new Exception(lang);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void GetGroupIoList(VmIOCollection inputs, ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[] stGroupInput, ref uint inputNum)
	{
		IEnumerable<DynamicVmIO> enumerable = inputs.GetAllLeafIO().OfType<DynamicVmIO>();
		foreach (DynamicVmIO item in enumerable)
		{
			if (inputNum >= 1024)
			{
				throw new VmException(0, "输入输出数量超出最大限制！");
			}
			AddFilterToList(ref stGroupInput[inputNum], item);
			inputNum++;
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void AddFilterToList(ref ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO iMVS_GROUP_IO_INFO, VmIO item)
	{
		switch (item.TypeName)
		{
		case "int":
			iMVS_GROUP_IO_INFO.nValueType = 1u;
			break;
		case "float":
			iMVS_GROUP_IO_INFO.nValueType = 2u;
			break;
		case "string":
			iMVS_GROUP_IO_INFO.nValueType = 3u;
			break;
		case "image":
			iMVS_GROUP_IO_INFO.nValueType = 4u;
			break;
		case "pointset":
			iMVS_GROUP_IO_INFO.nValueType = 5u;
			break;
		case "byte":
			iMVS_GROUP_IO_INFO.nValueType = 6u;
			break;
		case "double":
			iMVS_GROUP_IO_INFO.nValueType = 7u;
			break;
		default:
			throw new Exception();
		}
		iMVS_GROUP_IO_INFO.strParamName = VM.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(item.Name, 128);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	protected override void CreateToModuleSet(ModelBase vmModuleSet, string typeName, uint SetNodeType, uint mID)
	{
		InitBase();
		Init(ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process")));
		InitIO();
		VmSolution.Instance.Modules.Add(this);
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	public override void Run()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID);
		}
		catch (VmException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(bool bIsRespondToUI)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID, null, bIsWait: true, bIsRespondToUI);
		}
		catch (VmException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	/// <param name="strCommand">触发字符串</param>
	/// <param name="bIsWait">是否等待执行结束</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(string strCommand, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		if (!CVmObjectBase.GetIsSDKMode())
		{
			IsRunning = true;
		}
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID, strCommand, bIsWait, bIsRespondToUI);
		}
		catch (VmException ex)
		{
			LogHelper.Info($"调用流程执行接口异常，当前流程ID为{ID}，设置流程isRunning状态为false");
			IsRunning = false;
			throw ex;
		}
		finally
		{
		}
	}

	/// <summary>
	/// CH: 执行一次带执行次数 | EN: run once with execute count
	/// </summary>
	/// <param name="strCommand">触发字符串</param>
	/// <param name="nExecuteCount">执行次数</param>
	/// <param name="bIsWait">是否等待执行结束</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(string strCommand, ref uint nExecuteCount, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceEX(ID, strCommand, ref nExecuteCount, bIsWait, bIsRespondToUI);
		}
		catch (Exception ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次点对点模式 | EN: run once in point to point model
	/// </summary>
	/// <param name="nTimeout">超时时间</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void RunP2P(uint nTimeout, bool bIsRespondToUI = true)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceP2P(ID, nTimeout, bIsRespondToUI);
		}
		catch (VmException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 同步执行一次 | EN: run once synchronize
	/// </summary>
	public void SyncRun()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceGetEx(ID);
		}
		catch (VmException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// 拷贝流程
	/// </summary>
	public override void CopyProcedure()
	{
		VmSolution.mbExportProcedureEndFlag = false;
		string strPath = (string)Export();
		if (strPath != null)
		{
			object obj = VmSolution.ImportProFile(ref strPath, null, isForceIgnoreGlobal: false, 0u, isFromCopy: true);
			if (obj != null)
			{
				VmProcedure vmProcedure = obj as VmProcedure;
				vmProcedure.procedureInfoCopy(this);
			}
		}
		else
		{
			((IVmSolution)VmSolution.Instance).CreateProcedure();
		}
	}

	/// <summary>
	///  CH: 导出*.prc文件 | EN:Save *.prc File
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public override string ExportFile(string path = null, string password = null, bool isExportAs = false, string initDir = null)
	{
		string text = "";
		bool flag = false;
		if (password == null)
		{
			if (ModuleFilePassword != null)
			{
				text = ModuleFilePassword;
			}
		}
		else
		{
			text = password;
		}
		if (path == null)
		{
			path = ((isExportAs || ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Lang_ProcessFile", "|*." + AppFileExtension.Process, initDir) : ModuleFilePath);
		}
		if (path != null)
		{
			LogHelper.Info("Export procedure path: " + path);
			try
			{
				ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, path, text);
				if (string.IsNullOrEmpty(ModuleFilePath))
				{
					ModuleFilePassword = text;
					ModuleFilePath = path;
				}
				if (flag)
				{
					string directoryName = Path.GetDirectoryName(path);
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
					string text2 = directoryName + "\\" + fileNameWithoutExtension + "\\";
					if (Directory.Exists(text2))
					{
						Directory.Delete(text2, recursive: true);
					}
					Directory.CreateDirectory(text2);
					foreach (VmModule module in Modules)
					{
						FileUtil.DeepCopy(((IVmModule)module).ModuleDir, text2 + ((IVmModule)module).ModuleTypeName + "\\", overwrite: true);
					}
					CompressUtil.ZipFiles(text2, directoryName + "\\" + fileNameWithoutExtension + ".modules", zipFinishRemoved: true);
				}
				return path;
			}
			catch (VmException ex)
			{
				string text3 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text3 = text3 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("Export procedure error:" + text3);
				throw ex;
			}
		}
		LogHelper.Error("Export procedure path is empty.");
		return null;
	}

	/// <summary>
	/// CH: 释放 | EN: Dispose
	/// </summary>
	public override void Dispose()
	{
		if (disposedValue)
		{
			return;
		}
		VmSolution.Instance.reportModuleStatusCallBack -= VmSolution_reportModuleStatusCallBack;
		string path = "";
		IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
		if (unRedoService != null && unRedoService.IsNeedExport())
		{
			try
			{
				Ioc.Get<IUnRedoService>()?.GetExportMessage("lang_DeleteProcess");
				path = (string)Export();
			}
			finally
			{
				Ioc.Get<IUnRedoService>()?.GetExportMessage("");
			}
		}
		LogHelper.Info("Delete Procedure:" + ID);
		((IVmSolution)VmSolution.Instance).OnModuleActionChanged("DeleteProcedure", FullName, string.Empty);
		RemoveFromAllModules();
		Dictionary<uint, List<uint?>> nModuleIDList = new Dictionary<uint, List<uint?>>();
		GetAllModulesIDFroVar(ref nModuleIDList);
		ClearVarBindResultRelation(nModuleIDList);
		for (int num = PreModules.Count - 1; num >= 0; num--)
		{
			PreModules[num].NextModules.Remove(this);
		}
		CommonDispose();
		VmSolution.Instance.Modules.Remove(this);
		ServerSDKManager.serverSDKManager.mProcessManager.DeleteOneProcess(ID);
		string displayName = AppLocalizationService.GetLang("Lang_Delet") + ":" + FullName;
		Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Delete_Process, Import_Process, new UnRedo_ProcessData
		{
			Path = path,
			FullName = FullName,
			Point = null,
			Calib = null
		}), displayName);
		disposedValue = true;
	}

	/// <summary>
	/// CH: 设置流程时间间隔 | EN: Set procedure continuous run interval
	/// </summary>
	/// <param name="nInterval">时间间隔(ms)</param>
	public void SetContinousRunInterval(uint nInterval)
	{
		ServerSDKManager.serverSDKManager.mProcessManager.SetContinousRunInterval(ID, nInterval);
	}

	/// <summary>
	/// CH: 获取当前流程中所有模块列表 | EN: Get All Module list in this Procedure
	/// </summary>
	public ModuleInfoList GetAllModuleList()
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST value = ServerSDKManager.serverSDKManager.mProcessManager.GetModuleListInProcess(ID).Value;
			ModuleInfoList result = new ModuleInfoList
			{
				nNum = value.nNum,
				astModuleInfo = new ModuInfo[2064]
			};
			for (int i = 0; i < value.nNum; i++)
			{
				result.astModuleInfo[i].nModuleID = value.astModuleInfo[i].nNodeID;
				result.astModuleInfo[i].nProcessID = value.astModuleInfo[i].nProcessID;
				result.astModuleInfo[i].pDisplayName = value.astModuleInfo[i].strDisplayName;
				result.astModuleInfo[i].pModuleName = value.astModuleInfo[i].strModuleName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	/// <summary>
	/// CH: 获取流程第一层级模块列表（不包含Group内部模块） | EN: Get first layer Module list in Procedure (Module in Group is not included)
	/// </summary>
	public ModuleInfoList GetProcedureModuleList()
	{
		try
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO value = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(ID, 1u).Value;
			ModuleInfoList result = new ModuleInfoList
			{
				nNum = (uint)value.nChildNodeNum,
				astModuleInfo = new ModuInfo[2064]
			};
			for (int i = 0; i < value.nChildNodeNum; i++)
			{
				value.astChildNodeInfo[i].nProcessID = ID;
				result.astModuleInfo[i].nModuleID = value.astChildNodeInfo[i].nNodeID;
				result.astModuleInfo[i].nProcessID = value.astChildNodeInfo[i].nProcessID;
				result.astModuleInfo[i].pDisplayName = value.astChildNodeInfo[i].strDisplayName;
				result.astModuleInfo[i].pModuleName = value.astChildNodeInfo[i].strModuleName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	/// <summary>
	/// CH: 获取流程内模块是否全部执行正常 | EN: Is all modules execute normally
	/// </summary>
	/// <returns>是否正常 1正常 0异常 默认为1</returns>
	public uint GetIsExecuteNormal()
	{
		int num = (int)(ID - 10000);
		if (num < 0 || num >= 1000)
		{
			VmException ex = new VmException(-536870911);
			throw ex;
		}
		return ServerSDKManager.serverSDKManager.mProcessManager.mProcedureNormalFlag[num];
	}

	/// <summary>
	/// CH: 获取流程内模块运行错误信息 | EN: Get Module Run Error Info In Procedure
	/// </summary>
	/// <returns>错误信息数组，数量上限16个</returns>
	public ModuRunErrorInfo[] GetModuErrorInfoList()
	{
		ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST pstErrorInfoList = default;
		ServerSDKManager.serverSDKManager.mModuleManager.GetModuErrorInfoList(ID, ref pstErrorInfoList);
		ModuRunErrorInfo[] array = new ModuRunErrorInfo[pstErrorInfoList.nNum];
		for (int i = 0; i < pstErrorInfoList.nNum; i++)
		{
			array[i].nModuleID = pstErrorInfoList.stModuErrorInfo[i].nModuleID;
			array[i].nErrorCode = pstErrorInfoList.stModuErrorInfo[i].nErrorCode;
			array[i].strModuleName = VM.PlatformSDKCS.StringUtil.UTF8GetString(pstErrorInfoList.stModuErrorInfo[i].strModuleName);
			array[i].strDisplayName = VM.PlatformSDKCS.StringUtil.UTF8GetString(pstErrorInfoList.stModuErrorInfo[i].strDisplayName);
		}
		return array;
	}

	/// <summary>
	/// CH: 设置流程运行策略 | EN: Set procedure run policy
	/// </summary>
	/// <param name="stPrcRunPolicy">运行策略信息</param>
	public void SetProcedureRunPolicy(ProcedureRunPolicy stPrcRunPolicy)
	{
		try
		{
			List<VmProcedure> list = VmSolution.Instance.Modules.OfType<VmProcedure>().ToList();
			int num = list.Count;
			while (num > 0)
			{
				ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY iMVS_PROCEDURE_RUN_POLICY = new ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY
				{
					nCustomIndex = list.Count - num
				};
				iMVS_PROCEDURE_RUN_POLICY = ServerSDKManager.serverSDKManager.mVmInterfaceManager.GetProcedureRunPolicy().Value;
				num -= 32;
				for (int i = 0; i < iMVS_PROCEDURE_RUN_POLICY.stCustomRunPolicy.nNum; i++)
				{
					ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY iMVS_PROCEDURE_CUSTOM_RUN_POLICY = iMVS_PROCEDURE_RUN_POLICY.stCustomRunPolicy.stPolicyList[i];
					if (iMVS_PROCEDURE_CUSTOM_RUN_POLICY.nProcessID == ID)
					{
						iMVS_PROCEDURE_CUSTOM_RUN_POLICY.nThreadNum = stPrcRunPolicy.nThreadNum;
						iMVS_PROCEDURE_CUSTOM_RUN_POLICY.chCpuCore = stPrcRunPolicy.chCpuCore;
					}
				}
				ServerSDKManager.serverSDKManager.mVmInterfaceManager.SetProcedureRunPolicy(iMVS_PROCEDURE_RUN_POLICY);
			}
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	/// <summary>
	/// 导入流程
	/// </summary>
	/// <param name="strPath">路径</param>
	/// <param name="strPassword">密码(预留)</param>
	/// <param name="bIsOverrideGlobal">是否覆盖全局模块，true:覆盖全局模块,false:忽略全局模块</param>
	/// <returns></returns>
	public static VmProcedure Load(string strPath, string strPassword = "", bool bIsOverrideGlobal = true)
	{
		try
		{
			TempVmSolution.Init();
			ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO? stInfo = ServerSDKManager.serverSDKManager.mProcessManager.SyncImportProcess(strPath, strPassword, bIsOverrideGlobal, 0u);
			return (VmProcedure)VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == stInfo.Value.nProcID);
		}
		catch (Exception ex)
		{
			throw VmExceptionTool.GetVmException(ex);
		}
	}

	/// <summary>
	/// 导出流程
	/// </summary>
	/// <param name="strPath">路径</param>
	/// <param name="strPassword">密码(预留)</param>
	/// <returns></returns>
	public override string SaveAs(string strPath, string strPassword = null)
	{
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, strPath, strPassword);
		return null;
	}

	[Obsolete("CH: 弃用,推荐(Load(string strPath, string strPassword = \"\", bool bIsOverrideGlobal = true)) | EN: Obsolete,recommend(Load(string strPath, string strPassword = \"\", bool bIsOverrideGlobal = true))", false)]
	public static VmProcedure ImportProcess(string strPath, string strPassword = "")
	{
		if (VmSolution.Instance.IsRunning)
		{
			int errCode = -536870127;
			VmException ex = new VmException(errCode);
			throw ex;
		}
		ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO? stInfo = ServerSDKManager.serverSDKManager.mProcessManager.SyncImportProcess(strPath, strPassword, bIsOverrideGlobal: true, 0u);
		return (VmProcedure)VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == stInfo.Value.nProcID);
	}

	/// <summary>
	/// 导出流程
	/// </summary>
	/// <param name="strPath">流程路径</param>
	/// <param name="strPassword">流程密码</param>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public void ExportProcess(string strPath, string strPassword = "")
	{
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, strPath, strPassword);
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputInt(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputInt(string strParam))", false)]
	public IntResultInfo GetIntOutputResult(string strParam)
	{
		try
		{
			IntResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 1)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pIntValue = new int[result.nValueNum];
								result.pIntValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pIntValue;
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputFloat(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputFloat(string strParam))", false)]
	public FloatResultInfo GetFloatOutputResult(string strParam)
	{
		try
		{
			FloatResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 2)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pFloatValue = new float[result.nValueNum];
								result.pFloatValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pFloatValue;
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputString(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputString(string strParam))", false)]
	public StringResultInfo GetStringOutputResult(string strParam)
	{
		try
		{
			StringResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 3)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.astStringValue = new StringValueInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									result.astStringValue[j].strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pStringValue[j].strValue;
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	[Obsolete("CH: 弃用 | EN: Obsolete", false)]
	public ImageResultInfo GetImageOutputResult(string strParam)
	{
		try
		{
			ImageResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 4)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pstImageValue = new BaseDataInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									byte[] data = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pImageValue[j].GetData(bUseMemPool: false);
									result.pstImageValue[j].nLen = (uint)(data?.Length ?? 0);
									result.pstImageValue[j].pData = data;
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	[Obsolete("CH: 弃用 | EN: Obsolete", false)]
	public PointsetResultInfo GetPointsetOutputResult(string strParam)
	{
		try
		{
			PointsetResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 5)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pstChunkValue = new BaseDataInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									result.pstChunkValue[j].nLen = (uint)(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pChunkValue[j].GetData()?.Length).Value;
									result.pstChunkValue[j].pData = new byte[result.pstChunkValue[j].nLen];
									result.pstChunkValue[j].pData = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pChunkValue[j].GetData();
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw VmSolution.GetVmException(ex);
		}
	}

	/// <summary>
	/// 把一键标定引导数据存储到userdata
	/// </summary>
	void IVmProcedure.SaveCalibData()
	{
		if (calibrationData == null)
		{
			UserData["CalibData"] = null;
		}
		else
		{
			SaveCalibDataToUserData?.Invoke();
		}
	}
}
public class VmProxyModule : VmModule, ISubjectModel
{
	private bool isSubLoaded = false;

	private VmModule _depositModule;

	public IVmModule DepositModule
	{
		get
		{
			if (!isSubLoaded)
			{
				isSubLoaded = true;
				Assembly assembly = VmModuleSet.LoadModuleDLL(StrModuleName);
				Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(VmModule).IsAssignableFrom(p));
				_depositModule = ActivatorWrap.CreateInstance(type, new object[1] { this }) as VmModule;
			}
			return _depositModule;
		}
	}

	private VmModule _targetModule => DepositModule as VmModule;

	public override VmIOCollection Outputs
	{
		get
		{
			IVmModule depositModule = DepositModule;
			return base.Outputs;
		}
	}

	public override VmIOCollection Inputs
	{
		get
		{
			IVmModule depositModule = DepositModule;
			return base.Inputs;
		}
	}

	public override bool IsContainsModel => _targetModule.IsContainsModel;

	public override bool IsDynamicModu => _targetModule.IsDynamicModu;

	public override bool IsConfigTriggerSaveModel => _targetModule.IsConfigTriggerSaveModel;

	public override bool NeedConfirm => _targetModule.NeedConfirm;

	public override bool NeedMergeValueInLoop => _targetModule.NeedMergeValueInLoop;

	public override bool ConfigCheck => _targetModule.ConfigCheck;

	protected internal override bool IsGression => _targetModule.IsGression;

	void ISubjectModel.InitLoad()
	{
		IVmModule depositModule = DepositModule;
	}

	public VmProxyModule(object param, string typeName = null)
		: base(param, typeName)
	{
	}

	protected override void ReloadModuleData()
	{
		_targetModule.ReloadModule();
	}

	protected override void PasteFinish(VmModule oldMode, object moduMap)
	{
		_targetModule.ToPasteFinish(oldMode, moduMap);
	}

	protected override void Paste(VmModule oldMode, object moduMap)
	{
		_targetModule.ToPaste(oldMode, moduMap);
	}

	protected internal override object Export()
	{
		return _targetModule.Export();
	}

	protected internal override void ModuleOperate(object objPram)
	{
		_targetModule.ModuleOperate(objPram);
	}

	protected internal override bool SpModuleCheck(object objPram)
	{
		return _targetModule.SpModuleCheck(objPram);
	}

	public override void ReFlashReadyState()
	{
		_targetModule.ReFlashReadyState();
	}

	public override void InitGlobalIo()
	{
		_targetModule.InitGlobalIo();
	}

	public override byte[] GetModel()
	{
		return _targetModule.GetModel();
	}

	public override void ImportModel(object model)
	{
		_targetModule.ImportModel(model);
	}

	public override void Dispose()
	{
		_targetModule.Dispose();
	}
}
public interface ISubjectModel
{
	IVmModule DepositModule { get; }

	void InitLoad();
}
public class TempVmSolution
{
	static TempVmSolution()
	{
		UIVersionControlManagerCS.VersionControlManager = new VMVersionControlManager(ServerSDKManager.serverSDKManager.mSolutionManager);
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionLoadBeginCallBack += VmSolution.MSolutionManager_OnSolutionLoadBeginCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionLoadEndCallBack += VmSolution.MSolutionManager_OnSolutionLoadEndCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionLoadProgressCallBack += VmSolution.MSolutionManager_OnSolutionLoadProgressCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnModelLoadWarn += VmSolution.MSolutionManager_OnModelLoadWarn;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionSaveBeginCallBack += VmSolution.MSolutionManager_OnSolutionSaveBeginCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionSaveEndCallBack += VmSolution.MSolutionManager_OnSolutionSaveEndCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionSaveProgressCallBack += VmSolution.MSolutionManager_OnSolutionSaveProgressCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnModuleContinousRunStatusCallBack += VmSolution.MSolutionManager_OnModuleContinousRunStatusCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnModuleResultCallBack += VmSolution.MModuleManager_OnModuleResultCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnWorkStatusCallBack += VmSolution.MProcessManager_OnWorkStatusCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnModuleStartContinuouslyProcessStatusCallBack += VmSolution.MProcessManager_OnProcessStartContinuousStatusCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessExecuteStatusCallBack += VmSolution.MProcessManager_OnProcessExecuteStatusCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnModuleStopRunProcessStatusCallBack += VmSolution.MProcessManager_OnModuleStopRunProcessStatusCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnUIGlobalProcessObjectIDCallBack += VmSolution.MSolutionManager_OnUIGlobalProcessObjectIDCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnReportModuleStatusCallBack += VmSolution.MModuleManager_OnReportModuleStatusCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessImportBeginCallBack += VmSolution.MProcessManager_OnProcessImportBeginCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessImportProgressCallBack += VmSolution.MProcessManager_OnProcessImportProgressCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessImportUiDataCallBack += VmSolution.MProcessManager_OnProcessImportUiDataCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessImportEndCallBack += VmSolution.MProcessManager_OnProcessImportEndCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessExportBeginCallBack += VmSolution.MProcessManager_OnProcessExportBeginCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessExportProgressCallBack += VmSolution.MProcessManager_OnProcessExportProgressCallBack;
		ServerSDKManager.serverSDKManager.mProcessManager.OnProcessExportEndCallBack += VmSolution.MProcessManager_OnProcessExportEndCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnImportGroupBeginCallBack += VmSolution.MModuleManager_OnImportGroupBeginCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnImportGroupProcessCallBack += VmSolution.MModuleManager_OnImportGroupProcessCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnImportGroupUiDataCallBack += VmSolution.MModuleManager_OnImportGroupUiDataCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnImportGroupEndCallBack += VmSolution.MModuleManager_OnImportGroupEndCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnExportGroupBeginCallBack += VmSolution.MModuleManager_OnExportGroupBeginCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnExportGroupProcessCallBack += VmSolution.MModuleManager_OnExportGroupProcessCallBack;
		ServerSDKManager.serverSDKManager.mModuleManager.OnExportGroupEndCallBack += VmSolution.MModuleManager_OnExportGroupEndCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnGlobalScriptRecvDataCallBack += VmSolution.MSolutionManager_OnGlobalScriptRecvDataCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnVarValueChangeCallBack += VmSolution.MSolutionManager_OnVarValueChangeCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnResourceUsagePushCallBack += VmSolution.MSolutionManager_OnResourceUsagePushCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnDongleCallBack += VmSolution.MSolutionManager_OnDongleCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnProxyCrashNotice += VmSolution.MSolutionManager_OnProxyCrashNotice;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnServerStatusCallBack += VmSolution.MSolutionManager_OnServerStatusCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnExecuteAfterLoad += VmSolution.MSolutionManager_OnExecuteAfterLoad;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnReportDataToVM += VmSolution.MSolutionManager_OnReportDataToVM;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCloseSolutionCallBack += VmSolution.MSolutionManager_OnCloseSolutionCallBack;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnProcedureUnRegister += VmSolution.MSolutionManager_OnProcedureUnRegister;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnDataQueueReportDataCallBack += VmSolution.MSolutionManager_DataQueueReportData;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCommunicationRecvCallBack += VmSolution.MSolutionManager_OnCommuRecvData;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCommunicationStatusCallBack += VmSolution.MSolutionManager_OnCommuStatus;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCameraCollectCallBack += VmSolution.MSolutionManager_OnCameraCollect;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCameraCollectStartCallBack += VmSolution.MSolutionManager_OnCameraCollectStart;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCameraConnectStatusCallBack += VmSolution.MSolutionManager_OnCameraConnectStatus;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnCommuConnectCallBack += VmSolution.MSolutionManager_OnCommuConnect;
		ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionRunEndCallBack += VmSolution.MSolutionManager_OnSolutionRunEndCallBack;
	}

	public static void Init()
	{
	}
}
public enum RelationType
{
	Contain,
	Connect,
	SubScribe
}
public class Relation
{
	public RelationType Type;

	public string Source;

	public string Target;

	public bool Equals(Relation relation)
	{
		if (relation.Type == Type && relation.Source == Source && relation.Target == Target)
		{
			return true;
		}
		return false;
	}
}
internal class VMVersionControlManager : IVersionControlManager
{
	private SolutionManager mSolutionManager;

	public bool IsLogin => true;

	public VMVersionControlManager(SolutionManager mSolutionManager)
	{
		this.mSolutionManager = mSolutionManager;
	}

	UIVersionControlManagerCS.DongleSeriesEnum IVersionControlManager.GetSeries()
	{
		int dongleSeries = mSolutionManager.GetDongleSeries();
		UIVersionControlManagerCS.curDongleSeries = (UIVersionControlManagerCS.DongleSeriesEnum)dongleSeries;
		return UIVersionControlManagerCS.curDongleSeries;
	}

	int IVersionControlManager.Login()
	{
		return 0;
	}

	int IVersionControlManager.Logout()
	{
		return 0;
	}
}
