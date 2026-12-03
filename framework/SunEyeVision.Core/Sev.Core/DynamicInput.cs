using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
					SevCoreException ex5 = new SevCoreException(-536870129);
					throw ex5;
				}
				SevCoreException ex6 = new SevCoreException(-536870129);
				throw ex6;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			SevCoreException ex7 = new SevCoreException(-536870881);
			throw ex7;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 3
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array3 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[3];
		string str = array2[0];
		array3[0].strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		array3[0].nValueNum = 1;
		array3[0].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[0].nValueNum);
		List<byte> list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stImageData.Width));
		Marshal.Copy(list.ToArray(), 0, array3[0].pIntValue, list.Count);
		string str2 = array2[1];
		array3[1].strParamName = StringUtil.UTF8GetFixLenBytes(str2, 128);
		array3[1].nValueNum = 1;
		array3[1].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array3[1].nValueNum);
		list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stImageData.Height));
		Marshal.Copy(list.ToArray(), 0, array3[1].pIntValue, list.Count);
		string str3 = array2[2];
		array3[2].strParamName = StringUtil.UTF8GetFixLenBytes(str3, 128);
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
				SevCoreException ex8 = new SevCoreException(-536870911);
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
		num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
			SevCoreException ex9 = new SevCoreException(num);
			throw ex9;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str4 = array[0];
		pstImageInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str4, 128);
		pstImageInfo.nDataLen = stImageData.DataLen;
		pstImageInfo.pData = stImageData.ImageDataPtr;
		num = ServerSDKAPI.IMVS_SetInputImage(CSevObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			SevCoreException ex10 = new SevCoreException(num);
			throw ex10;
		}
	}

	public void SetInputBox(string strParamName, List<RectBox> stRoiBox)
	{
		if (string.IsNullOrEmpty(strParamName) || stRoiBox == null || stRoiBox.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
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
						SevCoreException ex6 = new SevCoreException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex7 = new SevCoreException(-536870129);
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
				array7[m].strParamName = StringUtil.UTF8GetFixLenBytes(array[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputAnnulus(string strParamName, List<Annulus> stAnnulus)
	{
		if (string.IsNullOrEmpty(strParamName) || stAnnulus == null || stAnnulus.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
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
						SevCoreException ex6 = new SevCoreException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array9[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputCircle(string strParamName, List<Circle> stCircle)
	{
		if (string.IsNullOrEmpty(strParamName) || stCircle == null || stCircle.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex6 = new SevCoreException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array6[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputEllipse(string strParamName, List<Ellipse> stEllipse)
	{
		if (string.IsNullOrEmpty(strParamName) || stEllipse == null || stEllipse.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex6 = new SevCoreException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array8[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputLine(string strParamName, List<Line> stLine)
	{
		if (string.IsNullOrEmpty(strParamName) || stLine == null || stLine.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
					SevCoreException ex5 = new SevCoreException(-536870129);
					throw ex5;
				}
				for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
				{
					ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex6 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array7[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex7 = new SevCoreException(num);
				throw ex7;
			}
			return;
		}
		SevCoreException ex8 = new SevCoreException(-536870881);
		throw ex8;
	}

	public void SetInputPoint(string strParamName, List<PointF> stPointF)
	{
		if (string.IsNullOrEmpty(strParamName) || stPointF == null || stPointF.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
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
				array2[l].strParamName = StringUtil.UTF8GetFixLenBytes(array5[l], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex6 = new SevCoreException(num);
				throw ex6;
			}
			return;
		}
		SevCoreException ex7 = new SevCoreException(-536870881);
		throw ex7;
	}

	public void SetInputFixture(string strParamName, Fixture stFixture)
	{
		if (string.IsNullOrEmpty(strParamName) || stFixture == null)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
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
						SevCoreException ex6 = new SevCoreException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[l].strParamName = StringUtil.UTF8GetFixLenBytes(array4[l], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputPointset(string strParamName, List<MatchOutline> stMatchOutline)
	{
		if (string.IsNullOrEmpty(strParamName) || stMatchOutline == null || stMatchOutline.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
			SevCoreException ex5 = new SevCoreException(-536870881);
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
		pstPointsetInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		pstPointsetInfo.nDataLen = (uint)list.Count;
		pstPointsetInfo.pData = Marshal.AllocHGlobal(list.Count * Marshal.SizeOf(typeof(MatchPoint)));
		Marshal.Copy(list.ToArray(), 0, pstPointsetInfo.pData, list.Count);
		num = ServerSDKAPI.IMVS_SetInputPointset(CSevObjectBase.mhandle, ModuleID, ref pstPointsetInfo);
		ExternalCallHelper.FreeBytesIntPtr(pstPointsetInfo.pData);
		if (num != 0)
		{
			SevCoreException ex6 = new SevCoreException(num);
			throw ex6;
		}
	}

	public void SetInputRect(string strParamName, List<RectF> stRectF)
	{
		if (string.IsNullOrEmpty(strParamName) || stRectF == null || stRectF.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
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
						SevCoreException ex6 = new SevCoreException(-536870129);
						throw ex6;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array7[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	public void SetInputClassInfo(string strParamName, List<ClassInfo> stClassInfo)
	{
		if (string.IsNullOrEmpty(strParamName) || stClassInfo == null || stClassInfo.Count == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
				SevCoreException ex5 = new SevCoreException(-536870129);
				throw ex5;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			SevCoreException ex6 = new SevCoreException(-536870881);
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
			array2[l].strParamName = StringUtil.UTF8GetFixLenBytes(array[1], 128);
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
		num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
			SevCoreException ex7 = new SevCoreException(num);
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
			array8[num5].strValue = StringUtil.UTF8GetFixLenBytes(stClassInfo[num5].Name, 4096);
		}
		for (int num6 = 0; num6 < pstStringListInfo.nNum; num6++)
		{
			array6[num6].strParamName = StringUtil.UTF8GetFixLenBytes(array[0], 128);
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
		num = ServerSDKAPI.IMVS_SetInputString(CSevObjectBase.mhandle, ModuleID, ref pstStringListInfo);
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
			SevCoreException ex8 = new SevCoreException(num);
			throw ex8;
		}
	}

	public void SetInputPixelImage(string strParamName, PixelImage stPixelImage)
	{
		if (string.IsNullOrEmpty(strParamName) || stPixelImage == null || (17301505 == stPixelImage.Image.Pixelformat && stPixelImage.Image.DataLen < (uint)stPixelImage.Image.Width * stPixelImage.Image.Height) || ((35127316 == stPixelImage.Image.Pixelformat || 35127329 == stPixelImage.Image.Pixelformat) && stPixelImage.Image.DataLen < (uint)stPixelImage.Image.Width * stPixelImage.Image.Height * 3))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
							SevCoreException ex5 = new SevCoreException(-536870129);
							throw ex5;
						}
						continue;
					}
					SevCoreException ex6 = new SevCoreException(-536870129);
					throw ex6;
				}
				SevCoreException ex7 = new SevCoreException(-536870129);
				throw ex7;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			SevCoreException ex8 = new SevCoreException(-536870881);
			throw ex8;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 4
		};
		ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array4 = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[pstIntListInfo.nNum];
		string str = array3[0];
		array4[0].strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		array4[0].nValueNum = 1;
		array4[0].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[0].nValueNum);
		List<byte> list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stPixelImage.Image.Width));
		Marshal.Copy(list.ToArray(), 0, array4[0].pIntValue, list.Count);
		string str2 = array3[1];
		array4[1].strParamName = StringUtil.UTF8GetFixLenBytes(str2, 128);
		array4[1].nValueNum = 1;
		array4[1].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[1].nValueNum);
		list = new List<byte>();
		list.AddRange(DataTransf.IntToByte(stPixelImage.Image.Height));
		Marshal.Copy(list.ToArray(), 0, array4[1].pIntValue, list.Count);
		string str3 = array3[2];
		array4[2].strParamName = StringUtil.UTF8GetFixLenBytes(str3, 128);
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
				SevCoreException ex9 = new SevCoreException(-536870911);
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
		array4[3].strParamName = StringUtil.UTF8GetFixLenBytes(str4, 128);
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
		num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
			SevCoreException ex10 = new SevCoreException(num);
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
			array8[num6].strValue = StringUtil.UTF8GetFixLenBytes(stPixelImage.Info[num6].Name, 4096);
		}
		int count2 = list.Count;
		string str5 = array2[0];
		structure2.strParamName = StringUtil.UTF8GetFixLenBytes(str5, 128);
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
		num = ServerSDKAPI.IMVS_SetInputString(CSevObjectBase.mhandle, ModuleID, ref pstStringListInfo);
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
			SevCoreException ex11 = new SevCoreException(num);
			throw ex11;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str6 = array[0];
		pstImageInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str6, 128);
		pstImageInfo.nDataLen = stPixelImage.Image.DataLen;
		pstImageInfo.pData = stPixelImage.Image.ImageDataPtr;
		num = ServerSDKAPI.IMVS_SetInputImage(CSevObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			SevCoreException ex12 = new SevCoreException(num);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex6 = new SevCoreException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("int" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array4[0], 128);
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
			num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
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
				array7[num10].strParamName = StringUtil.UTF8GetFixLenBytes(array4[num10 + 1], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex9 = new SevCoreException(num);
				throw ex9;
			}
			return;
		}
		SevCoreException ex10 = new SevCoreException(-536870881);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
						SevCoreException ex5 = new SevCoreException(-536870129);
						throw ex5;
					}
					for (int k = 0; k < iMVS_MODULE_IO_INFO2.nNum; k++)
					{
						ImvsSdkDefine.IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO3 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(iMVS_MODULE_IO_INFO2.pstCombInfo + k * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
						if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamType).TrimEnd(default(char)))
						{
							SevCoreException ex6 = new SevCoreException(-536870129);
							throw ex6;
						}
						array[num3++] = Encoding.Default.GetString(iMVS_MODULE_IO_INFO3.szParamName).TrimEnd(default(char));
					}
				}
				else if (1 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("float" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex7 = new SevCoreException(-536870129);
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
				array2[m].strParamName = StringUtil.UTF8GetFixLenBytes(array6[m], 128);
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
			num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
				SevCoreException ex8 = new SevCoreException(num);
				throw ex8;
			}
			return;
		}
		SevCoreException ex9 = new SevCoreException(-536870881);
		throw ex9;
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<SevDynamicIODefine.IoNameInfo> GetAllInputNameInfo()
	{
		List<SevDynamicIODefine.IoNameInfo> list = new List<SevDynamicIODefine.IoNameInfo>();
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex2 = new SevCoreException(-536870910);
			throw ex2;
		}
		ExternalCallHelper.PtrToStructureWithoutFree(pstModuIOInfo, ref structure);
		Marshal.FreeHGlobal(pstModuIOInfo);
		pstModuIOInfo = IntPtr.Zero;
		SevDynamicIODefine.IoNameInfo item = default;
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
					SevCoreException ex3 = new SevCoreException(-536870657);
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
		if (string.IsNullOrEmpty(strParamName) || stImageData == null || (SevPixelFormat.Sev_PIXEL_MONO_08 == stImageData.Pixelformat && stImageData.DataLen < stImageData.Width * stImageData.Height) || (SevPixelFormat.Sev_PIXEL_RGB24_C3 == stImageData.Pixelformat && stImageData.DataLen < stImageData.Width * stImageData.Height * 3) || (SevPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == stImageData.IntensityImageData.Pixelformat && stImageData.IntensityImageData.DataLen < stImageData.IntensityImageData.Height * stImageData.IntensityImageData.Width * 2 * 3) || (SevPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == stImageData.IntensityImageData.Pixelformat && stImageData.IntensityImageData.DataLen < stImageData.IntensityImageData.Height * stImageData.IntensityImageData.Width * 2))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		string text = ReName(strParamName);
		int num = -536870657;
		IntPtr pstModuIOInfo = IntPtr.Zero;
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST structure = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		num = ServerSDKAPI.IMVS_GetModuInputIOInfo(CSevObjectBase.mhandle, ModuleID, ref pstModuIOInfo);
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
		if (IntPtr.Zero == pstModuIOInfo)
		{
			SevCoreException ex3 = new SevCoreException(-536870910);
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
				SevCoreException ex4 = new SevCoreException(-536870129);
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
					SevCoreException ex5 = new SevCoreException(-536870129);
					throw ex5;
				}
				if (2 == iMVS_MODULE_IO_INFO2.nDataType)
				{
					if ("IMAGE" != Encoding.Default.GetString(iMVS_MODULE_IO_INFO2.szParamType).TrimEnd(default(char)))
					{
						SevCoreException ex6 = new SevCoreException(-536870129);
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
						SevCoreException ex7 = new SevCoreException(-536870129);
						throw ex7;
					}
					continue;
				}
				SevCoreException ex8 = new SevCoreException(-536870129);
				throw ex8;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			SevCoreException ex9 = new SevCoreException(-536870130);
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
			array4[l].strParamName = StringUtil.UTF8GetFixLenBytes(array8[l], 128);
			array4[l].nValueNum = 1;
			if (2 == l || 5 == l)
			{
				SevPixelFormat sevPixelFormat = SevPixelFormat.Sev_PIXEL_NULL;
				if (2 == l)
				{
					sevPixelFormat = stImageData.IntensityImageData.Pixelformat;
				}
				else if (5 == l)
				{
					sevPixelFormat = stImageData.Pixelformat;
				}
				array4[l].nValueNum = 1;
				int num5 = 0;
				if (SevPixelFormat.Sev_PIXEL_MONO_08 != stImageData.Pixelformat)
				{
					continue;
				}
				if (SevPixelFormat.Sev_PIXEL_MONO_08 == sevPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (SevPixelFormat.Sev_PIXEL_RGB24_C3 == sevPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (SevPixelFormat.PixelType_Gvsp_Coord3D_ABC16 == sevPixelFormat)
				{
					num5 = array5[l];
					array4[l].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array4[l].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num5));
					Marshal.Copy(list.ToArray(), 0, array4[l].pIntValue, list.Count);
					continue;
				}
				if (SevPixelFormat.PixelType_Gvsp_Coord3D_C16 != sevPixelFormat)
				{
					SevCoreException ex10 = new SevCoreException(-536870911);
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
		num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
			SevCoreException ex11 = new SevCoreException(num);
			throw ex11;
		}
		string[] array10 = array3;
		List<byte> list2;
		for (int num6 = 0; num6 < pstFloatListInfo.nNum; num6++)
		{
			array6[num6].strParamName = StringUtil.UTF8GetFixLenBytes(array10[num6], 128);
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
		num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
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
			SevCoreException ex12 = new SevCoreException(num);
			throw ex12;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
		string str = array[0];
		pstImageInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		pstImageInfo.nDataLen = stImageData.DataLen;
		pstImageInfo.pData = stImageData.ImageData;
		num = ServerSDKAPI.IMVS_SetInputImage(CSevObjectBase.mhandle, ModuleID, ref pstImageInfo);
		if (num != 0)
		{
			SevCoreException ex13 = new SevCoreException(num);
			throw ex13;
		}
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo2 = default;
		str = array[1];
		pstImageInfo2.strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		pstImageInfo2.nDataLen = stImageData.IntensityImageData.DataLen;
		pstImageInfo2.pData = stImageData.IntensityImageData.ImageData;
		num = ServerSDKAPI.IMVS_SetInputImage(CSevObjectBase.mhandle, ModuleID, ref pstImageInfo2);
		if (num != 0)
		{
			SevCoreException ex14 = new SevCoreException(num);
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
		SevCoreException ex = new SevCoreException(-536870130);
		throw ex;
	}
}
