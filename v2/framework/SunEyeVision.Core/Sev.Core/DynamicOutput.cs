using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// DynamicOutput3D
/// </summary>
public class DynamicOutput
{
	private SevModule moduTool;

	private uint m_nModuleId;

	public DynamicOutput(SevModule ModuTool)
	{
		if (ModuTool == null)
		{
			throw new SevCoreException(-536870911);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		if (!moduTool.GetOutputIOByName("%" + strParam + "%", out var _))
		{
			LogHelper.Error("Cannot Find IO Name " + strParam.ToString());
			throw new SevCoreException(-536870881, "Cannot Find IO " + strParam.ToString() + " From Name");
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		byte[] imageByteData = null;
		string sharedMemAddress = null;
		ISevImageData imageByteData2 = moduTool.GetImageByteData("%" + strParam + "%", ref imageByteData, ref sharedMemAddress);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevPointData[] sevIOPointValue = moduTool.GetSevIOPointValue("%" + strParam + "%");
		if (sevIOPointValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		List<PointF> list = new List<PointF>(sevIOPointValue.Length);
		ISevPointData[] array = sevIOPointValue;
		foreach (ISevPointData sevPoint in array)
		{
			if (sevPoint != null)
			{
				pointF = new PointF(sevPoint.X, sevPoint.Y);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevROIPolygon[] sevIOROIPolygonValue = moduTool.GetSevIOROIPolygonValue("%" + strParam + "%");
		if (sevIOROIPolygonValue == null)
		{
			return null;
		}
		Polygon polygon = new Polygon();
		PointF pointF = new PointF();
		List<Polygon> list = new List<Polygon>(sevIOROIPolygonValue.Length);
		ISevROIPolygon[] array = sevIOROIPolygonValue;
		foreach (ISevROIPolygon sevROIPolygon in array)
		{
			if (sevROIPolygon != null)
			{
				PointF[] array2 = new PointF[sevROIPolygon.Num];
				int num = 0;
				ISevPointData[] points = sevROIPolygon.Points;
				foreach (ISevPointData sevPoint in points)
				{
					pointF = new PointF(sevPoint.X, sevPoint.Y);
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevLineData[] sevIOLineValue = moduTool.GetSevIOLineValue("%" + strParam + "%");
		if (sevIOLineValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		PointF pointF2 = new PointF();
		Line line = new Line();
		List<Line> list = new List<Line>(sevIOLineValue.Length);
		ISevLineData[] array = sevIOLineValue;
		foreach (ISevLineData sevLine in array)
		{
			if (sevLine != null)
			{
				pointF = new PointF(sevLine.StartPoint.X, sevLine.StartPoint.Y);
				pointF2 = new PointF(sevLine.EndPoint.X, sevLine.EndPoint.Y);
				double num = Math.Atan2(sevLine.EndPoint.Y - sevLine.StartPoint.Y, sevLine.EndPoint.X - sevLine.StartPoint.X) * 180.0 / Math.PI;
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevCircle[] sevIOCircleValue = moduTool.GetSevIOCircleValue("%" + strParam + "%");
		if (sevIOCircleValue == null)
		{
			return null;
		}
		Circle circle = new Circle();
		PointF pointF = new PointF();
		List<Circle> list = new List<Circle>(sevIOCircleValue.Length);
		ISevCircle[] array = sevIOCircleValue;
		foreach (ISevCircle sevCircle in array)
		{
			if (sevCircle != null)
			{
				pointF = new PointF(sevCircle.CenterPoint.X, sevCircle.CenterPoint.Y);
				circle = new Circle(pointF, sevCircle.Radius);
				list.Add(circle);
			}
		}
		return list;
	}

	public List<Ellipse> GetOutputEllipseArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevEllipse[] sevIOEllipseValue = moduTool.GetSevIOEllipseValue("%" + strParam + "%");
		if (sevIOEllipseValue == null)
		{
			return null;
		}
		Ellipse ellipse = new Ellipse();
		PointF pointF = new PointF();
		List<Ellipse> list = new List<Ellipse>(sevIOEllipseValue.Length);
		ISevEllipse[] array = sevIOEllipseValue;
		foreach (ISevEllipse sevEllipse in array)
		{
			if (sevEllipse != null)
			{
				pointF = new PointF(sevEllipse.CenterPoint.X, sevEllipse.CenterPoint.Y);
				ellipse = new Ellipse(pointF, sevEllipse.MajorRadius, sevEllipse.MinorRadius, sevEllipse.Angle);
				list.Add(ellipse);
			}
		}
		return list;
	}

	public List<RectBox> GetOutputRectBoxArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevROIBox[] sevIORoiBoxValue = moduTool.GetSevIORoiBoxValue("%" + strParam + "%");
		if (sevIORoiBoxValue == null)
		{
			return null;
		}
		RectBox rectBox = new RectBox();
		PointF pointF = new PointF();
		List<RectBox> list = new List<RectBox>(sevIORoiBoxValue.Length);
		ISevROIBox[] array = sevIORoiBoxValue;
		foreach (ISevROIBox sevROIBox in array)
		{
			if (sevROIBox != null)
			{
				pointF = new PointF(sevROIBox.CenterPoint.X, sevROIBox.CenterPoint.Y);
				rectBox = new RectBox(pointF, sevROIBox.Width, sevROIBox.Height, sevROIBox.Angle);
				list.Add(rectBox);
			}
		}
		return list;
	}

	public List<RectF> GetOutputRectFArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevRect[] sevIORectValue = moduTool.GetSevIORectValue("%" + strParam + "%");
		if (sevIORectValue == null)
		{
			return null;
		}
		RectF rectF = new RectF();
		PointF pointF = new PointF();
		List<RectF> list = new List<RectF>(sevIORectValue.Length);
		ISevRect[] array = sevIORectValue;
		foreach (ISevRect sevRect in array)
		{
			if (sevRect != null)
			{
				pointF = new PointF(sevRect.CenterPoint.X, sevRect.CenterPoint.Y);
				rectF = new RectF(pointF, sevRect.Width, sevRect.Height);
				list.Add(rectF);
			}
		}
		return list;
	}

	public List<Fixture> GetOutputFixtureArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevFixture[] sevIOFixtureValue = moduTool.GetSevIOFixtureValue("%" + strParam + "%");
		if (sevIOFixtureValue == null)
		{
			return null;
		}
		PointF pointF = new PointF();
		PointF pointF2 = new PointF();
		Fixture fixture = new Fixture();
		List<Fixture> list = new List<Fixture>(sevIOFixtureValue.Length);
		ISevFixture[] array = sevIOFixtureValue;
		foreach (ISevFixture sevFixture in array)
		{
			if (sevFixture != null)
			{
				pointF = new PointF(sevFixture.FixtureInfo.Point.X, sevFixture.FixtureInfo.Point.Y);
				pointF2 = new PointF(sevFixture.UnFixtureInfo.Point.X, sevFixture.UnFixtureInfo.Point.Y);
				fixture = new Fixture(pointF, sevFixture.FixtureInfo.Angle, sevFixture.FixtureInfo.ScaleX, sevFixture.FixtureInfo.ScaleY, pointF2, sevFixture.UnFixtureInfo.Angle, sevFixture.UnFixtureInfo.ScaleX, sevFixture.UnFixtureInfo.ScaleY);
				list.Add(fixture);
			}
		}
		return list;
	}

	public List<Annulus> GetOutputAnnulusArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevROIAnnulus[] sevIOROIAnnulusValue = moduTool.GetSevIOROIAnnulusValue("%" + strParam + "%");
		if (sevIOROIAnnulusValue == null)
		{
			return null;
		}
		Annulus annulus = new Annulus();
		PointF pointF = new PointF();
		List<Annulus> list = new List<Annulus>(sevIOROIAnnulusValue.Length);
		ISevROIAnnulus[] array = sevIOROIAnnulusValue;
		foreach (ISevROIAnnulus sevROIAnnulus in array)
		{
			if (sevROIAnnulus != null)
			{
				pointF = new PointF(sevROIAnnulus.CenterPoint.X, sevROIAnnulus.CenterPoint.Y);
				annulus = new Annulus(pointF, sevROIAnnulus.InnerRadius, sevROIAnnulus.OuterRadius, sevROIAnnulus.StartAngle, sevROIAnnulus.AngleExtend);
				list.Add(annulus);
			}
		}
		return list;
	}

	public List<ClassInfo> GetOutputClassInfoArray(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevClassInfo[] sevIOClassInfoValue = moduTool.GetSevIOClassInfoValue("%" + strParam + "%");
		if (sevIOClassInfoValue == null)
		{
			return null;
		}
		ClassInfo classInfo = new ClassInfo();
		List<ClassInfo> list = new List<ClassInfo>(sevIOClassInfoValue.Length);
		ISevClassInfo[] array = sevIOClassInfoValue;
		foreach (ISevClassInfo sevClassInfo in array)
		{
			if (sevClassInfo != null)
			{
				classInfo = new ClassInfo
				{
					Name = sevClassInfo.ClassName,
					GrayValue = sevClassInfo.GrayValue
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		byte[] imageByteData = null;
		string sharedMemAddress = null;
		ISevPixelImageData pixelImageByteData = moduTool.GetPixelImageByteData("%" + strParam + "%", ref imageByteData, ref sharedMemAddress);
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
		ISevClassInfo[] classInfo = pixelImageByteData.ClassInfo;
		foreach (ISevClassInfo sevClassInfo in classInfo)
		{
			if (sevClassInfo != null)
			{
				ClassInfo item = new ClassInfo
				{
					Name = sevClassInfo.ClassName,
					GrayValue = sevClassInfo.GrayValue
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
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ISevPosture[] sevIOPostureValue = moduTool.GetSevIOPostureValue("%" + strParam + "%");
		if (sevIOPostureValue == null)
		{
			return null;
		}
		Posture posture = new Posture();
		PointF pointF = new PointF();
		List<Posture> list = new List<Posture>(sevIOPostureValue.Length);
		ISevPosture[] array = sevIOPostureValue;
		foreach (ISevPosture sevPosture in array)
		{
			if (sevPosture != null)
			{
				pointF = new PointF(sevPosture.Point.X, sevPosture.Point.Y);
				posture = new Posture(pointF, sevPosture.R);
				list.Add(posture);
			}
		}
		return list;
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<SevDynamicIODefine.IoNameInfo> GetAllOutputNameInfo()
	{
		List<SevDynamicIODefine.IoNameInfo> list = new List<SevDynamicIODefine.IoNameInfo>();
		foreach (DynamicSevIO item in moduTool.Outputs.OfType<DynamicSevIO>())
		{
			if (item.Visible)
			{
				IMVS_MODULE_BASE_DATA_TYPE iMVS_MODULE_BASE_DATA_TYPE = ConvertTypeName(item.TypeName);
				if (iMVS_MODULE_BASE_DATA_TYPE != IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_UNDEFINED)
				{
					list.Add(new SevDynamicIODefine.IoNameInfo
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
		ISevRangeImageData sevIORangeImageValue = moduTool.GetSevIORangeImageValue("%" + strParam + "%");
		if (sevIORangeImageValue == null)
		{
			return null;
		}
		SevPixelFormat value = (SevPixelFormat)(sevIORangeImageValue.IntensityImageData?.ImageFormat).Value;
		ImageBaseData_V2 intensityImageData = new ImageBaseData_V2(sevIORangeImageValue.IntensityImageData.Data, (uint)sevIORangeImageValue.IntensityImageData.DataLenth, sevIORangeImageValue.IntensityImageData.Width, sevIORangeImageValue.IntensityImageData.Height, value);
		SevPixelFormat rangeImageFormat = (SevPixelFormat)sevIORangeImageValue.RangeImageFormat;
		return new RangeImageBaseData_V2(sevIORangeImageValue.RangeData, (uint)sevIORangeImageValue.RangeDataLenth, intensityImageData, sevIORangeImageValue.RangeWidth, sevIORangeImageValue.RangeHeight, rangeImageFormat, sevIORangeImageValue.Xoffset, sevIORangeImageValue.Yoffset, sevIORangeImageValue.Zoffset, sevIORangeImageValue.Xscale, sevIORangeImageValue.Yscale, sevIORangeImageValue.Zscale);
	}

	public ImageBaseData3D_V2 GetOutputImageBaseData3D(string strParam)
	{
		ISev3DImageData sevIO3DImageValue = moduTool.GetSevIO3DImageValue("%" + strParam + "%");
		if (sevIO3DImageValue == null)
		{
			return null;
		}
		SevPixelFormat value = (SevPixelFormat)(sevIO3DImageValue.RangeImageData.IntensityImageData?.ImageFormat).Value;
		ImageBaseData_V2 intensityImageData = new ImageBaseData_V2(sevIO3DImageValue.RangeImageData.IntensityImageData.Data, (uint)sevIO3DImageValue.RangeImageData.IntensityImageData.DataLenth, sevIO3DImageValue.RangeImageData.IntensityImageData.Width, sevIO3DImageValue.RangeImageData.IntensityImageData.Height, value);
		SevPixelFormat rangeImageFormat = (SevPixelFormat)sevIO3DImageValue.RangeImageData.RangeImageFormat;
		RangeImageBaseData_V2 rangeImageData = new RangeImageBaseData_V2(sevIO3DImageValue.RangeImageData.RangeData, (uint)sevIO3DImageValue.RangeImageData.RangeDataLenth, intensityImageData, sevIO3DImageValue.RangeImageData.RangeWidth, sevIO3DImageValue.RangeImageData.RangeHeight, rangeImageFormat, sevIO3DImageValue.RangeImageData.Xoffset, sevIO3DImageValue.RangeImageData.Yoffset, sevIO3DImageValue.RangeImageData.Zoffset, sevIO3DImageValue.RangeImageData.Xscale, sevIO3DImageValue.RangeImageData.Yscale, sevIO3DImageValue.RangeImageData.Zscale);
		return new ImageBaseData3D_V2(sevIO3DImageValue.ImageMode, rangeImageData);
	}
}
