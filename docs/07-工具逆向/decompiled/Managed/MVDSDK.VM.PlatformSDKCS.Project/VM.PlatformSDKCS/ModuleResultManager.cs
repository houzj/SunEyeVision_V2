using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public class ModuleResultManager
{
	public void SetModuleResult(ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool isOptimizeImage = false)
	{
		stModuBase.ErrorCode = stModuleResult.nErrorCode;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			PropertyInfo property = stModuBase.GetType().GetProperty(stModuleResult.pInfo[i].strParamName);
			if (!(null != property))
			{
				continue;
			}
			object value = property.GetValue(stModuBase, null);
			switch (stModuleResult.pInfo[i].nParamType)
			{
			case 1:
				if (value is List<int>)
				{
					List<int> list2 = new List<int>();
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						list2.Add(stModuleResult.pInfo[i].pIntValue[k]);
					}
					property.SetValue(stModuBase, list2, null);
				}
				else if (1 == stModuleResult.pInfo[i].nValueNum && stModuleResult.pInfo[i].pIntValue != null)
				{
					property.SetValue(stModuBase, stModuleResult.pInfo[i].pIntValue[0], null);
				}
				break;
			case 2:
				if (value is List<float>)
				{
					List<float> list3 = new List<float>();
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						list3.Add(stModuleResult.pInfo[i].pFloatValue[l]);
					}
					property.SetValue(stModuBase, list3, null);
				}
				else if (1 == stModuleResult.pInfo[i].nValueNum && stModuleResult.pInfo[i].pFloatValue != null)
				{
					property.SetValue(stModuBase, stModuleResult.pInfo[i].pFloatValue[0], null);
				}
				break;
			case 3:
				if (value is List<string>)
				{
					List<string> list = new List<string>();
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						list.Add(stModuleResult.pInfo[i].pStringValue[j].strValue);
					}
					property.SetValue(stModuBase, list, null);
				}
				else if (1 == stModuleResult.pInfo[i].nValueNum && stModuleResult.pInfo[i].pStringValue != null)
				{
					property.SetValue(stModuBase, stModuleResult.pInfo[i].pStringValue[0].strValue, null);
				}
				break;
			}
		}
		PropertyInfo[] properties = stModuBase.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value2 = propertyInfo.GetValue(stModuBase, null);
			if (value2 is IBaseData)
			{
				IBaseData baseData = (IBaseData)value2;
				if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_BASE_TYPE_IMAGE_DATA)
				{
					SetImageResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS)
				{
					SetAnnulusResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE)
				{
					SetCircleResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_DEFECT_FIXTURE)
				{
					SetDefectFixtureResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_LINE)
				{
					SetLineResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_MATCHOUTLINE)
				{
					SetOutLineResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POINT_F)
				{
					SetPointFResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_BOX)
				{
					SetRectBoxResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
				else if (baseData.BaseDataType == IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_I)
				{
					SetRectIResultData(propertyInfo, ref stModuleResult, ref stModuBase);
				}
			}
			else if (value2 is List<Annulus>)
			{
				SetAnnulusResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<Circle>)
			{
				SetCircleResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<DefectFixture>)
			{
				SetDefectFixtureResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<Line>)
			{
				SetLineResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<PointF>)
			{
				SetPointFResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<RectBox>)
			{
				SetRectBoxResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
			else if (value2 is List<RectI>)
			{
				SetRectIResultData(propertyInfo, ref stModuleResult, ref stModuBase, bMultiRes: true);
			}
		}
	}

	private void SetImageResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool isOptimizeImage = false)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (propInfo.Name == "ImageData")
		{
			text = "Image";
			text2 = "Width";
			text3 = "Height";
			text4 = "PixelFormat";
		}
		else if (propInfo.Name == "ImageDataMono8")
		{
			text = "ImageMono8";
			text2 = "WidthMono8";
			text3 = "HeightMono8";
			text4 = "PixelFormatMono8";
		}
		else if (propInfo.Name == "OutputImage" || propInfo.Name == "OutImageComb")
		{
			text = "OutImage";
			text2 = "OutImageWidth";
			text3 = "OutImageHeight";
			text4 = "OutImagePixelFormat";
		}
		else if (propInfo.Name == "OutputMask")
		{
			text = "OutMask";
			text2 = "OutMaskWidth";
			text3 = "OutMaskHeight";
			text4 = "OutMaskPixelFormat";
		}
		else if (propInfo.Name == "BinaryImageComb" || propInfo.Name == "BlobBinImage")
		{
			text = "BinaryImage";
			text2 = "BinaryImageWidth";
			text3 = "BinaryImageHeight";
			text4 = "BinaryImagePixelFormat";
		}
		else if (propInfo.Name == "BlobImageComb" || propInfo.Name == "BlobBlockImage")
		{
			text = "BlobImage";
			text2 = "BlobImageWidth";
			text3 = "BlobImageHeight";
			text4 = "BlobImagePixelFormat";
		}
		else if (propInfo.Name == "PImage")
		{
			text = "ProcImage";
			text2 = "ProcImageWidth";
			text3 = "ProcImageHeight";
			text4 = "ProcImagePixelFormat";
		}
		else if (propInfo.Name == "StitchImageComb")
		{
			text = "StitchImage";
			text2 = "StitchImageWidth";
			text3 = "StitchImageHeight";
			text4 = "StitchImagePixelFormat";
		}
		else if (propInfo.Name == "AlbedoImageCom")
		{
			text = "AlbedoImage";
			text2 = "AlbedoImageWidth";
			text3 = "AlbedoImageHeight";
			text4 = "AlbedoImagePixelFormat";
		}
		else if (propInfo.Name == "OutResidualImage")
		{
			text = "ResidualImage";
			text2 = "ResidualImageWidth";
			text3 = "ResidualImageHeight";
			text4 = "ResidualImagePixelFormat";
		}
		else if (propInfo.Name == "MarkFlawImage")
		{
			text = "FlawImage";
			text2 = "FlawImageWidth";
			text3 = "FlawImageHeight";
			text4 = "FlawImagePixelFormat";
		}
		else if (propInfo.Name == "ScoreImageData")
		{
			text = "ScoreImage";
			text2 = "ScoreImageWidth";
			text3 = "ScoreImageHeight";
			text4 = "ScoreImagePixelFormat";
		}
		else if (propInfo.Name == "ClassImageData")
		{
			text = "ClassImage";
			text2 = "ClassImageWidth";
			text3 = "ClassImageHeight";
			text4 = "ClassImagePixelFormat";
		}
		else if (propInfo.Name == "OutMaskImage")
		{
			text = "MaskImage";
			text2 = "MaskImageWidth";
			text3 = "MaskImageHeight";
			text4 = "MaskImagePixelFormat";
		}
		else if (propInfo.Name == "ProbabilityImageData")
		{
			text = "ProbabilityImage";
			text2 = "ProbabilityImageWidth";
			text3 = "ProbabilityImageHeight";
			text4 = "ProbabilityImagePixelFormat";
		}
		else if (propInfo.Name == "OutRenderImage")
		{
			text = "RenderImage";
			text2 = "RenderImageWidth";
			text3 = "RenderImageHeight";
			text4 = "RenderImagePixelFormat";
		}
		else
		{
			string text5 = "";
			if (propInfo.Name.Length > 3)
			{
				text5 = propInfo.Name.Substring(propInfo.Name.Length - 3, 3);
			}
			if (text5 == "Com")
			{
				text5 = propInfo.Name.Substring(0, propInfo.Name.Length - 3);
				text = text5;
				text2 = text5 + "Width";
				text3 = text5 + "Height";
				text4 = text5 + "PixelFormat";
			}
			else if (HasNumber(text5) && propInfo.Name.Contains("OutImage"))
			{
				text = propInfo.Name + "Image";
				text2 = propInfo.Name + "Width";
				text3 = propInfo.Name + "Height";
				text4 = propInfo.Name + "PixelFormat";
			}
			else if (HasNumber(propInfo.Name) && propInfo.Name.Contains("ScoreImage"))
			{
				if (propInfo.Name.Length > 4)
				{
					text5 = propInfo.Name.Substring(0, propInfo.Name.Length - 4);
				}
				text = text5;
				text2 = text5 + "Width";
				text3 = text5 + "Height";
				text4 = text5 + "PixelFormat";
			}
			else
			{
				text = propInfo.Name;
				text2 = propInfo.Name + "Width";
				text3 = propInfo.Name + "Height";
				text4 = propInfo.Name + "PixelFormat";
			}
		}
		ImageBaseData_Base imageBaseData_Base = null;
		imageBaseData_Base = ((!isOptimizeImage) ? ((ImageBaseData_Base)new ImageBaseData()) : ((ImageBaseData_Base)new ImageBaseData_V2()));
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			switch (stModuleResult.pInfo[i].nParamType)
			{
			case 1:
				if (stModuleResult.pInfo[i].strParamName == text2)
				{
					if (stModuleResult.pInfo[i].nValueNum > 0)
					{
						imageBaseData_Base.Width = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text3)
				{
					if (stModuleResult.pInfo[i].nValueNum > 0)
					{
						imageBaseData_Base.Height = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text4 && stModuleResult.pInfo[i].nValueNum > 0)
				{
					if (isOptimizeImage)
					{
						(imageBaseData_Base as ImageBaseData_V2).Pixelformat = (VMPixelFormat)stModuleResult.pInfo[i].pIntValue[0];
					}
					else
					{
						(imageBaseData_Base as ImageBaseData).Pixelformat = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				break;
			case 4:
				if (string.Compare(stModuleResult.pInfo[i].strParamName, text) == 0 && stModuleResult.pInfo[i].nValueNum > 0)
				{
					if (isOptimizeImage)
					{
						(imageBaseData_Base as ImageBaseData_V2).ImageData = stModuleResult.pInfo[i].pImageValue[0].GetData(out var lenth);
						imageBaseData_Base.DataLen = (uint)lenth;
					}
					else
					{
						imageBaseData_Base.DataLen = (uint)(((imageBaseData_Base as ImageBaseData).ImageData = stModuleResult.pInfo[i].pImageValue[0].GetData())?.Length ?? 0);
					}
				}
				break;
			}
		}
		propInfo.SetValue(stModuBase, imageBaseData_Base, null);
	}

	private void SetAnnulusResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = "DetectAnnulusCenterX";
		string text2 = "DetectAnnulusCenterY";
		string text3 = "DetectAnnulusInnerRadius";
		string text4 = "DetectAnnulusOuterRadius";
		string text5 = "DetectAnnulusStartAngle";
		string text6 = "DetectAnnulusAngleExtend";
		if (propInfo.Name == "OutputAnnulus")
		{
			text = "OutputAnnulusCenterX";
			text2 = "OutputAnnulusCenterY";
			text3 = "OutputAnnulusInnerRadius";
			text4 = "OutputAnnulusOuterRadius";
			text5 = "OutputAnnulusStartAngle";
			text6 = "OutputAnnulusAngleExtend";
		}
		else if (propInfo.Name == "ListOutputResultCircle")
		{
			text = "ListCircleCenterX";
			text2 = "ListCircleCenterY";
			text3 = "ListCircleInnerRadius";
			text4 = "ListRadius";
			text5 = "ListCircleStartAngle";
			text6 = "ListCircleAngleExtend";
		}
		else if (propInfo.Name == "OutputCircleAnnulus")
		{
			text = "CircleCenterX";
			text2 = "CircleCenterY";
			text3 = "CircleInnerRadius";
			text4 = "CircleRadius";
			text5 = "CircleStartAngle";
			text6 = "CircleAngleExtend";
		}
		else if (propInfo.Name == "ROIAnnuluss")
		{
			text = "MultiDetectAnnulusCenterX";
			text2 = "MultiDetectAnnulusCenterY";
			text3 = "MultiDetectAnnulusInnerRadius";
			text4 = "MultiDetectAnnulusOuterRadius";
			text5 = "MultiDetectAnnulusStartAngle";
			text6 = "MultiDetectAnnulusAngleExtend";
		}
		Annulus annulus = new Annulus();
		List<Annulus> list = new List<Annulus>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 2)
			{
				continue;
			}
			if (stModuleResult.pInfo[i].strParamName == text)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[j].CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[j];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text2)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[k].CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[k];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text3)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[l].InnerRadius = stModuleResult.pInfo[i].pFloatValue[l];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.InnerRadius = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text4)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[m].OuterRadius = stModuleResult.pInfo[i].pFloatValue[m];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.OuterRadius = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text5)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int n = 0; n < stModuleResult.pInfo[i].nValueNum; n++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[n].StartAngle = stModuleResult.pInfo[i].pFloatValue[n];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.StartAngle = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else
			{
				if (!(stModuleResult.pInfo[i].strParamName == text6) || stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int num = 0; num < stModuleResult.pInfo[i].nValueNum; num++)
					{
						if (flag)
						{
							annulus = new Annulus();
							list.Add(annulus);
						}
						list[num].AngleExtend = stModuleResult.pInfo[i].pFloatValue[num];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					annulus.AngleExtend = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, annulus, null);
		}
	}

	private void SetCircleResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		if (propInfo.Name == "StandardCircle")
		{
			text = "StandardCircleRadius";
			text2 = "StandardCircleCenterX";
			text3 = "StandardCircleCenterY";
		}
		else if (propInfo.Name == "MeasureCircle")
		{
			text = "InputCircleRadius";
			text2 = "InputCircleCenterPointX";
			text3 = "InputCircleCenterPointY";
		}
		else if (propInfo.Name == "MeasureCircle1")
		{
			text = "Circle1Radius";
			text2 = "Circle1CenterX";
			text3 = "Circle1CenterY";
		}
		else if (propInfo.Name == "MeasureCircle2")
		{
			text = "Circle2Radius";
			text2 = "Circle2CenterX";
			text3 = "Circle2CenterY";
		}
		else if (propInfo.Name == "OutputResultCircle")
		{
			text = "Radius";
			text2 = "CircleCenterX";
			text3 = "CircleCenterY";
		}
		else
		{
			text = "Radius";
			text2 = "CenterX";
			text3 = "CenterY";
		}
		Circle circle = new Circle();
		List<Circle> list = new List<Circle>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 2)
			{
				continue;
			}
			if (stModuleResult.pInfo[i].strParamName == text)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						if (flag)
						{
							circle = new Circle();
							list.Add(circle);
						}
						list[j].Radius = stModuleResult.pInfo[i].pFloatValue[j];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					circle.Radius = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text2)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						if (flag)
						{
							circle = new Circle();
							list.Add(circle);
						}
						list[k].CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[k];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					circle.CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else
			{
				if (!(stModuleResult.pInfo[i].strParamName == text3) || stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						if (flag)
						{
							circle = new Circle();
							list.Add(circle);
						}
						list[l].CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[l];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					circle.CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, circle, null);
		}
	}

	private void SetDefectFixtureResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = "MinWidth";
		string text2 = "MaxWidth";
		string text3 = "AverageWidth";
		string text4 = "ApproximateArea";
		DefectFixture defectFixture = new DefectFixture();
		List<DefectFixture> list = new List<DefectFixture>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 2)
			{
				continue;
			}
			if (stModuleResult.pInfo[i].strParamName == text)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						if (flag)
						{
							defectFixture = new DefectFixture();
							list.Add(defectFixture);
						}
						list[j].MinWidth = stModuleResult.pInfo[i].pFloatValue[j];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					defectFixture.MinWidth = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text2)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						if (flag)
						{
							defectFixture = new DefectFixture();
							list.Add(defectFixture);
						}
						list[k].MaxWidth = stModuleResult.pInfo[i].pFloatValue[k];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					defectFixture.MaxWidth = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text3)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						if (flag)
						{
							defectFixture = new DefectFixture();
							list.Add(defectFixture);
						}
						list[l].AverageWidth = stModuleResult.pInfo[i].pFloatValue[l];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					defectFixture.AverageWidth = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else
			{
				if (!(stModuleResult.pInfo[i].strParamName == text4) || stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
					{
						if (flag)
						{
							defectFixture = new DefectFixture();
							list.Add(defectFixture);
						}
						list[m].ApproximateArea = stModuleResult.pInfo[i].pFloatValue[m];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					defectFixture.ApproximateArea = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, defectFixture, null);
		}
	}

	private void SetLineResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = propInfo.Name + "StartPointX";
		string text2 = propInfo.Name + "StartPointY";
		string text3 = propInfo.Name + "EndPointX";
		string text4 = propInfo.Name + "EndPointY";
		string text5 = propInfo.Name + "Angle";
		if ("OutputLine" == propInfo.Name)
		{
			text = "LineStartPointX";
			text2 = "LineStartPointY";
			text3 = "LineEndPointX";
			text4 = "LineEndPointY";
			text5 = "LineAngle";
		}
		else if ("MeasureLine" == propInfo.Name)
		{
			text = "InputLine" + "StartPointX";
			text2 = "InputLine" + "StartPointY";
			text3 = "InputLine" + "EndPointX";
			text4 = "InputLine" + "EndPointY";
			text5 = "InputLine" + "Angle";
		}
		else if ("MeasureLine1" == propInfo.Name)
		{
			text = "InputLine1" + "StartPointX";
			text2 = "InputLine1" + "StartPointY";
			text3 = "InputLine1" + "EndPointX";
			text4 = "InputLine1" + "EndPointY";
			text5 = "InputLine1" + "Angle";
		}
		else if ("MeasureLine2" == propInfo.Name)
		{
			text = "InputLine2" + "StartPointX";
			text2 = "InputLine2" + "StartPointY";
			text3 = "InputLine2" + "EndPointX";
			text4 = "InputLine2" + "EndPointY";
			text5 = "InputLine2" + "Angle";
		}
		else if ("OutputResultLine" == propInfo.Name)
		{
			text = "StartX";
			text2 = "StartY";
			text3 = "EndX";
			text4 = "EndY";
			text5 = "LineAngle";
		}
		else if (propInfo.Name.Contains("EdgeLine"))
		{
			string text6 = propInfo.Name.Substring(propInfo.Name.Length - 1);
			text = "Line" + text6 + "StartPointX";
			text2 = "Line" + text6 + "StartPointY";
			text3 = "Line" + text6 + "EndPointX";
			text4 = "Line" + text6 + "EndPointY";
			text5 = "Line" + text6 + "Angle";
		}
		else if ("EdgeMidLine" == propInfo.Name)
		{
			text = "LineMidStartPointX";
			text2 = "LineMidStartPointY";
			text3 = "LineMidEndPointX";
			text4 = "LineMidEndPointY";
			text5 = "LineMidAngle";
		}
		else if ("LinesInfo" == propInfo.Name)
		{
			text = "StartPointX";
			text2 = "StartPointY";
			text3 = "EndPointX";
			text4 = "EndPointY";
			text5 = "LineAngle";
		}
		else if ("StandardLine" == propInfo.Name)
		{
			text = "StandardLinePointStartX";
			text2 = "StandardLinePointStartY";
			text3 = "StandardLinePointEndX";
			text4 = "StandardLinePointEndY";
			text5 = "StandardLineAngle";
		}
		else if ("InputOutLine" == propInfo.Name)
		{
			text = "InOutLinePointStartX";
			text2 = "InOutLinePointStartY";
			text3 = "InOutLinePointEndX";
			text4 = "InOutLinePointEndY";
		}
		else if ("MedianLine" == propInfo.Name)
		{
			text = "LineMidStartPointX";
			text2 = "LineMidStartPointY";
			text3 = "LineMidEndPointX";
			text4 = "LineMidEndPointY";
			text5 = "LineAngle";
		}
		else if ("AngleBisector" == propInfo.Name)
		{
			text5 = "L2LAngle";
		}
		else if ("ParallelLine" == propInfo.Name || "ParallelLine1" == propInfo.Name || "ParallelLine2" == propInfo.Name)
		{
			text5 = "InputLineAngle";
		}
		else if ("VerticalLine" == propInfo.Name)
		{
			text5 = "OutputLineAngle";
		}
		else if ("MinDistMatchedLine" == propInfo.Name)
		{
			text = "MinDistPoint0X";
			text2 = "MinDistPoint0Y";
			text3 = "MinDistPoint1X";
			text4 = "MinDistPoint1Y";
			text5 = "Angle";
		}
		else if ("MaxDistMatchedLine" == propInfo.Name)
		{
			text = "MaxDistPoint0X";
			text2 = "MaxDistPoint0Y";
			text3 = "MaxDistPoint1X";
			text4 = "MaxDistPoint1Y";
			text5 = "Angle";
		}
		else if ("ListOutputResultLine" == propInfo.Name)
		{
			text = "ListStartX";
			text2 = "ListStartY";
			text3 = "ListEndX";
			text4 = "ListEndY";
			text5 = "ListLineAngle";
		}
		Line line = new Line();
		List<Line> list = new List<Line>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 2)
			{
				continue;
			}
			if (stModuleResult.pInfo[i].strParamName == text)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						if (flag)
						{
							line = new Line();
							list.Add(line);
						}
						list[j].StartPoint.X = stModuleResult.pInfo[i].pFloatValue[j];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					line.StartPoint.X = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text2)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						if (flag)
						{
							line = new Line();
							list.Add(line);
						}
						list[k].StartPoint.Y = stModuleResult.pInfo[i].pFloatValue[k];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					line.StartPoint.Y = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text3)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						if (flag)
						{
							line = new Line();
							list.Add(line);
						}
						list[l].EndPoint.X = stModuleResult.pInfo[i].pFloatValue[l];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					line.EndPoint.X = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text4)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
					{
						if (flag)
						{
							line = new Line();
							list.Add(line);
						}
						list[m].EndPoint.Y = stModuleResult.pInfo[i].pFloatValue[m];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					line.EndPoint.Y = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else
			{
				if (!(stModuleResult.pInfo[i].strParamName == text5) || stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int n = 0; n < stModuleResult.pInfo[i].nValueNum; n++)
					{
						if (flag)
						{
							line = new Line();
							list.Add(line);
						}
						list[n].Angle = stModuleResult.pInfo[i].pFloatValue[n];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					line.Angle = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, line, null);
		}
	}

	private unsafe static void SetOutLineResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase)
	{
		MatchOutline matchOutline = new MatchOutline();
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 5 || stModuleResult.pInfo[i].nValueNum <= 0)
			{
				continue;
			}
			byte[] data = stModuleResult.pInfo[i].pChunkValue[0].GetData();
			if (data == null)
			{
				continue;
			}
			int num = Marshal.SizeOf(typeof(MatchPoint));
			int num2 = data.Length / num;
			fixed (byte* ptr = data)
			{
				MatchPoint* ptr2 = (MatchPoint*)ptr;
				for (int j = 0; j < num2; j++)
				{
					matchOutline.MatchOutlinePoints.Add(ptr2[j]);
				}
			}
		}
		propInfo.SetValue(stModuBase, matchOutline, null);
	}

	private bool HasNumber(string strInput)
	{
		for (int i = 0; i < strInput.Length; i++)
		{
			if (char.IsNumber(strInput[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void SetPointFResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = propInfo.Name + "X";
		string text2 = propInfo.Name + "Y";
		if (propInfo.Name == "PointsAssemble" || propInfo.Name == "OutputPoint")
		{
			text = "PointX";
			text2 = "PointY";
		}
		else if (propInfo.Name == "Midpoint")
		{
			text = "PointMidX";
			text2 = "PointMidY";
		}
		else if (propInfo.Name == "MeasurePoint")
		{
			text = "InputPointX";
			text2 = "InputPointY";
		}
		else if (propInfo.Name == "MeasurePoint1")
		{
			text = "InputPoint1X";
			text2 = "InputPoint1Y";
		}
		else if (propInfo.Name == "MeasurePoint2")
		{
			text = "InputPoint2X";
			text2 = "InputPoint2Y";
		}
		else if (propInfo.Name == "FootPoint")
		{
			text = "PointProjx";
			text2 = "PointProjy";
		}
		else if (propInfo.Name == "OutputFittingPoint")
		{
			text = "FitPointX";
			text2 = "FitPointY";
		}
		else if (propInfo.Name == "CaliperPoint")
		{
			text = "CalipIdeaPointX";
			text2 = "CalipIdeaPointY";
		}
		else if (propInfo.Name == "ContourPoint")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name.Contains("Vertex"))
		{
			text = propInfo.Name + "PointX";
			text2 = propInfo.Name + "PointY";
		}
		else if (propInfo.Name == "Line0ContourPoint")
		{
			text = "Edge0PointX";
			text2 = "Edge0PointY";
		}
		else if (propInfo.Name == "Line1ContourPoint")
		{
			text = "Edge1PointX";
			text2 = "Edge1PointY";
		}
		else if (propInfo.Name == "Line2ContourPoint")
		{
			text = "Edge2PointX";
			text2 = "Edge2PointY";
		}
		else if (propInfo.Name == "Line3ContourPoint")
		{
			text = "Edge3PointX";
			text2 = "Edge3PointY";
		}
		else if (propInfo.Name == "Line4ContourPoint")
		{
			text = "Edge4PointX";
			text2 = "Edge4PointY";
		}
		else if (propInfo.Name == "EdgePoints")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name == "EdgePoint")
		{
			text = "CaliperEdgePointX";
			text2 = "CaliperEdgePointY";
		}
		else if (propInfo.Name == "TopPoint")
		{
			text = "PeakPointX";
			text2 = "PeakPointY";
		}
		else if (propInfo.Name == "EdgesInfo")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name == "EdgePoint0")
		{
			text = "CaliperEdge0PointX";
			text2 = "CaliperEdge0PointY";
		}
		else if (propInfo.Name == "EdgePoint1")
		{
			text = "CaliperEdge1PointX";
			text2 = "CaliperEdge1PointY";
		}
		else if (propInfo.Name == "CaliperCorner")
		{
			text = "CornerPointX";
			text2 = "CornerPointY";
		}
		else if (propInfo.Name == "RotAxisPoint")
		{
			text = "RotCenterImageX";
			text2 = "RotCenterImageY";
		}
		else if (propInfo.Name == "RotPhysicalPoint")
		{
			text = "RotCenterWorldX";
			text2 = "RotCenterWorldY";
		}
		else if (propInfo.Name == "CalibImagePoint")
		{
			text = "OutImagePointX";
			text2 = "OutImagePointY";
		}
		else if (propInfo.Name == "CalibPhysicalPoint")
		{
			text = "WorldPointX";
			text2 = "WorldPointY";
		}
		else if (propInfo.Name == "CalibrationPoint")
		{
			text = "CalibPointX";
			text2 = "CalibPointY";
		}
		else if (propInfo.Name == "Intersection")
		{
			text = "L2LPointInterX";
			text2 = "L2LPointInterY";
		}
		else if (propInfo.Name == "Intersection1")
		{
			text = "PointInter1x";
			text2 = "PointInter1y";
		}
		else if (propInfo.Name == "Intersection2")
		{
			text = "PointInter2x";
			text2 = "PointInter2y";
		}
		else if (propInfo.Name == "CornerPoint")
		{
			text = "CodePosX";
			text2 = "CodePosY";
		}
		else if (propInfo.Name == "CaliperIdeaPoint")
		{
			text = "CalipIdeaPointX";
			text2 = "CalipIdeaPointY";
		}
		else if (propInfo.Name == "CurrentCornersPoint")
		{
			text = "CornersCurPointX";
			text2 = "CornersCurPointY";
		}
		else if (propInfo.Name == "ObjectCornersPoint")
		{
			text = "CornersObjPointX";
			text2 = "CornersObjPointY";
		}
		else if (propInfo.Name == "ProjectionCornersPoint")
		{
			text = "CornersProPointX";
			text2 = "CornersProPointY";
		}
		else if (propInfo.Name == "CircleCoutourPoint")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name == "CentroidPoint")
		{
			text = "CentroidX";
			text2 = "CentroidY";
		}
		else if (propInfo.Name == "MidLineCoutourPoint")
		{
			text = "EdgeMidPointX";
			text2 = "EdgeMidPointY";
		}
		else if (propInfo.Name == "LinearContourPoint")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name == "TransPoint")
		{
			text = "WorldPointX";
			text2 = "WorldPointY";
		}
		else if (propInfo.Name == "InOutRotateCenter")
		{
			text = "InOutRotatePointX";
			text2 = "InOutRotatePointY";
		}
		else if (propInfo.Name == "InputOutPoint")
		{
			text = "InOutPointX";
			text2 = "InOutPointY";
		}
		else if (propInfo.Name == "OutputFittingPoint1")
		{
			text = "FitPoint1X";
			text2 = "FitPoint1Y";
		}
		else if (propInfo.Name == "OutputFittingPoint2")
		{
			text = "FitPoint2X";
			text2 = "FitPoint2Y";
		}
		else if (propInfo.Name == "PolyonContourPoint")
		{
			text = "EdgePointX";
			text2 = "EdgePointY";
		}
		else if (propInfo.Name == "RotCenterImagePoint")
		{
			text = "RotCenterImagePointX";
			text2 = "RotCenterImagePointY";
		}
		else if (propInfo.Name == "RotCenterWorldPoint")
		{
			text = "RotCenterWorldPointX";
			text2 = "RotCenterWorldPointY";
		}
		else if (propInfo.Name == "SnapImagePoint")
		{
			text = "SnapImagePointX";
			text2 = "SnapImagePointY";
		}
		else if (propInfo.Name == "SnapWorldPoint")
		{
			text = "SnapWorldPointX";
			text2 = "SnapWorldPointY";
		}
		else if (propInfo.Name == "TeachWorldPoint")
		{
			text = "TeachWorldPointX";
			text2 = "TeachWorldPointY";
		}
		else if (propInfo.Name == "SnapWorldCurPoint")
		{
			text = "SnapWorldCurPointX";
			text2 = "SnapWorldCurPointY";
		}
		else if (propInfo.Name == "SnapWorldObjPoint")
		{
			text = "SnapWorldObjPointX";
			text2 = "SnapWorldObjPointY";
		}
		else if (propInfo.Name == "GluePathAll")
		{
			text = "GluePointX";
			text2 = "GluePointY";
		}
		else if (propInfo.Name == "DstOutputPoint")
		{
			text = "DstPointX";
			text2 = "DstPointY";
		}
		else if (propInfo.Name == "RunParam_EdgePoint")
		{
			text = "CaliperEdgePointX";
			text2 = "CaliperEdgePointY";
		}
		else if (propInfo.Name == "RunParam_EdgePoint0")
		{
			text = "CaliperEdge0PointX";
			text2 = "CaliperEdge0PointY";
		}
		else if (propInfo.Name == "RunParam_EdgePoint1")
		{
			text = "CaliperEdge1PointX";
			text2 = "CaliperEdge1PointY";
		}
		else if (propInfo.Name == "EdgePosMinDistIndexPoint")
		{
			text = "MinDistPointX";
			text2 = "MinDistPointY";
		}
		else if (propInfo.Name == "EdgePosMaxDistIndexPoint")
		{
			text = "MaxDistPointX";
			text2 = "MaxDistPointY";
		}
		else if (propInfo.Name == "ListOutputPoint")
		{
			text = "ListPointX";
			text2 = "ListPointY";
		}
		else if (HasNumber(propInfo.Name) && propInfo.Name.Contains("GluePath"))
		{
			string text3 = "GluePath";
			int num = propInfo.Name.IndexOf(text3);
			string text4 = propInfo.Name.Substring(num + text3.Length);
			text = "GluePointX" + text4;
			text2 = "GluePointY" + text4;
		}
		PointF pointF = new PointF();
		List<PointF> list = new List<PointF>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			switch (stModuleResult.pInfo[i].nParamType)
			{
			case 2:
				if (stModuleResult.pInfo[i].strParamName == text)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
						{
							if (flag)
							{
								pointF = new PointF();
								list.Add(pointF);
							}
							list[l].X = stModuleResult.pInfo[i].pFloatValue[l];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						pointF.X = stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				else
				{
					if (!(stModuleResult.pInfo[i].strParamName == text2) || stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
						{
							if (flag)
							{
								pointF = new PointF();
								list.Add(pointF);
							}
							list[m].Y = stModuleResult.pInfo[i].pFloatValue[m];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						pointF.Y = stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				break;
			case 1:
				if (stModuleResult.pInfo[i].strParamName == text)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
						{
							if (flag)
							{
								pointF = new PointF();
								list.Add(pointF);
							}
							list[j].X = stModuleResult.pInfo[i].pIntValue[j];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						pointF.X = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else
				{
					if (!(stModuleResult.pInfo[i].strParamName == text2) || stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
						{
							if (flag)
							{
								pointF = new PointF();
								list.Add(pointF);
							}
							list[k].Y = stModuleResult.pInfo[i].pIntValue[k];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						pointF.Y = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				break;
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, pointF, null);
		}
	}

	private void SetRectBoxResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = "CenterX";
		string text2 = "CenterY";
		string text3 = "Width";
		string text4 = "Height";
		string text5 = "Angle";
		if (propInfo.Name == "ROI")
		{
			text = "DetectCenterX";
			text2 = "DetectCenterY";
			text3 = "DetectWidth";
			text4 = "DetectHeight";
			text5 = "DetectAngle";
		}
		else if (propInfo.Name == "MatchRect")
		{
			text = "MatchBoxCenterX";
			text2 = "MatchBoxCenterY";
			text3 = "MatchBoxWidth";
			text4 = "MatchBoxHeight";
			text5 = "MatchBoxAngle";
		}
		else if (propInfo.Name == "CaliperBox")
		{
			text = "CaliperCenterX";
			text2 = "CaliperCenterY";
			text3 = "CaliperWidth";
			text4 = "CaliperHeight";
			text5 = "CaliperAngle";
		}
		else if (propInfo.Name == "CharRect")
		{
			text = "CharCenterX";
			text2 = "CharCenterY";
			text3 = "CharBoxWidth";
			text4 = "CharBoxHeight";
			text5 = "CharBoxAngle";
		}
		else if (propInfo.Name == "Rect")
		{
			text3 = "BoxWidth";
			text4 = "BoxHeight";
			text5 = "BoxAngle";
		}
		else if (propInfo.Name == "MinBoudingRect")
		{
			text3 = "BoxWidth";
			text4 = "BoxHeight";
			text5 = "Angle";
		}
		else if (HasNumber(propInfo.Name))
		{
			if (propInfo.Name.Contains("ROI"))
			{
				string text6 = propInfo.Name.Substring(propInfo.Name.Length - 1, 1);
				text = "Detect" + text6 + "CenterX";
				text2 = "Detect" + text6 + "CenterY";
				text3 = "Detect" + text6 + "Width";
				text4 = "Detect" + text6 + "Height";
				text5 = "Detect" + text6 + "Angle";
			}
			else
			{
				string text7 = propInfo.Name.Substring(propInfo.Name.Length - 1, 1);
				int num = propInfo.Name.IndexOf("Box");
				string text8 = "";
				if (num >= 0)
				{
					text8 = propInfo.Name.Remove(num);
				}
				text = text8 + text + text7;
				text2 = text8 + text2 + text7;
				text3 = text8 + text3 + text7;
				text4 = text8 + text4 + text7;
				text5 = text8 + text5 + text7;
			}
		}
		else if (propInfo.Name == "TextBox" || propInfo.Name == "IdeaTrajCaliper")
		{
			text = propInfo.Name + text;
			text2 = propInfo.Name + text2;
			text3 = propInfo.Name + text3;
			text4 = propInfo.Name + text4;
			text5 = propInfo.Name + text5;
		}
		else if (propInfo.Name == "CharInfoRect")
		{
			text = "StringCenterX";
			text2 = "StringCenterY";
			text3 = "StringBoxWidth";
			text4 = "StringBoxHeight";
			text5 = "StringBoxAngle";
		}
		else if (propInfo.Name == "_RectBox")
		{
			text = "RectCenterX";
			text2 = "RectCenterY";
			text3 = "RectWidth";
			text4 = "RectHeight";
			text5 = "RectAngle";
		}
		else if (propInfo.Name == "TargetInfoRect")
		{
			text = "ObjCenterX";
			text2 = "ObjCenterY";
			text3 = "ObjBoxWidth";
			text4 = "ObjBoxHeight";
			text5 = "ObjBoxAngle";
		}
		else if (propInfo.Name == "FlawRect")
		{
			text = "FlawCenterX";
			text2 = "FlawCenterY";
			text3 = "FlawWidth";
			text4 = "FlawHeight";
			text5 = "FlawAngle";
		}
		else if (propInfo.Name == "FlawBox")
		{
			text = "FlawBoxCenterX";
			text2 = "FlawBoxCenterY";
			text3 = "FlawBoxWidth";
			text4 = "FlawBoxHeight";
			text5 = "FlawBoxAngle";
		}
		else if (propInfo.Name == "MarkBox")
		{
			text = "MarkBoxCenterX";
			text2 = "MarkBoxCenterY";
			text3 = "MarkBoxWidth";
			text4 = "MarkBoxHeight";
			text5 = "MarkBoxAngle";
		}
		else if (propInfo.Name == "InspROI")
		{
			text = "InspDetectCenterX";
			text2 = "InspDetectCenterY";
			text3 = "InspDetectWidth";
			text4 = "InspDetectHeight";
			text5 = "InspDetectAngle";
		}
		else if (propInfo.Name == "OutputResultBox")
		{
			text = "BoxCenterX";
			text2 = "BoxCenterY";
			text3 = "BoxWidth";
			text4 = "BoxHeight";
			text5 = "BoxAngle";
		}
		else if (propInfo.Name == "MergeBox")
		{
			text = "MergeBoxCenterX";
			text2 = "MergeBoxCenterY";
			text3 = "MergeBoxWidth";
			text4 = "MergeBoxHeight";
			text5 = "MergeBoxAngle";
		}
		else if (propInfo.Name == "DivideRect")
		{
			text = "DivideRectCenterX";
			text2 = "DivideRectCenterY";
			text3 = "DivideRectWidth";
			text4 = "DivideRectHeight";
			text5 = "DivideRectAngle";
		}
		else if (propInfo.Name == "TrackRect")
		{
			text = "TrackRectCenterX";
			text2 = "TrackRectCenterY";
			text3 = "TrackRectWidth";
			text4 = "TrackRectHeight";
			text5 = "TrackRectAngle";
		}
		else if (propInfo.Name == "MinRowRect")
		{
			text = "MinRowRectCenterX";
			text2 = "MinRowRectCenterY";
			text3 = "MinRowRectBoxWidth";
			text4 = "MinRowRectBoxHeight";
			text5 = "MinRowRectAngle";
		}
		else if (propInfo.Name == "FixRect")
		{
			text = "FixRectCenterX";
			text2 = "FixRectCenterY";
			text3 = "FixRectBoxWidth";
			text4 = "FixRectBoxHeight";
			text5 = "FixRectAngle";
		}
		else if (propInfo.Name == "ListOutputResultBox")
		{
			text = "ListBoxCenterX";
			text2 = "ListBoxCenterY";
			text3 = "ListBoxWidth";
			text4 = "ListBoxHeight";
			text5 = "ListBoxAngle";
		}
		else
		{
			int num2 = propInfo.Name.IndexOf("Box");
			string text9 = "";
			if (num2 >= 0)
			{
				text9 = propInfo.Name.Remove(num2);
			}
			text = text9 + text;
			text2 = text9 + text2;
			text3 = text9 + text3;
			text4 = text9 + text4;
			text5 = text9 + text5;
		}
		RectBox rectBox = new RectBox();
		List<RectBox> list = new List<RectBox>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			int nParamType = stModuleResult.pInfo[i].nParamType;
			if (nParamType != 2)
			{
				continue;
			}
			if (stModuleResult.pInfo[i].strParamName == text)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
					{
						if (flag)
						{
							rectBox = new RectBox();
							list.Add(rectBox);
						}
						list[j].CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[j];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					rectBox.CenterPoint.X = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text2)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
					{
						if (flag)
						{
							rectBox = new RectBox();
							list.Add(rectBox);
						}
						list[k].CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[k];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					rectBox.CenterPoint.Y = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text3)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
					{
						if (flag)
						{
							rectBox = new RectBox();
							list.Add(rectBox);
						}
						list[l].BoxWidth = stModuleResult.pInfo[i].pFloatValue[l];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					rectBox.BoxWidth = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else if (stModuleResult.pInfo[i].strParamName == text4)
			{
				if (stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
					{
						if (flag)
						{
							rectBox = new RectBox();
							list.Add(rectBox);
						}
						list[m].BoxHeight = stModuleResult.pInfo[i].pFloatValue[m];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					rectBox.BoxHeight = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
			else
			{
				if (!(stModuleResult.pInfo[i].strParamName == text5) || stModuleResult.pInfo[i].nValueNum <= 0)
				{
					continue;
				}
				if (bMultiRes)
				{
					for (int n = 0; n < stModuleResult.pInfo[i].nValueNum; n++)
					{
						if (flag)
						{
							rectBox = new RectBox();
							list.Add(rectBox);
						}
						list[n].Angle = stModuleResult.pInfo[i].pFloatValue[n];
					}
					if (flag)
					{
						flag = false;
					}
				}
				else
				{
					rectBox.Angle = stModuleResult.pInfo[i].pFloatValue[0];
				}
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, rectBox, null);
		}
	}

	private void SetRectIResultData(PropertyInfo propInfo, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data stModuleResult, ref CModuleResultBase stModuBase, bool bMultiRes = false)
	{
		string text = "X";
		string text2 = "Y";
		string text3 = "Width";
		string text4 = "Height";
		if (propInfo.Name == "BlobRect")
		{
			text = propInfo.Name + text;
			text2 = propInfo.Name + text2;
			text3 = propInfo.Name + text3;
			text4 = propInfo.Name + text4;
		}
		RectI rectI = new RectI();
		List<RectI> list = new List<RectI>();
		bool flag = true;
		for (int i = 0; i < stModuleResult.nResultNum; i++)
		{
			switch (stModuleResult.pInfo[i].nParamType)
			{
			case 1:
				if (stModuleResult.pInfo[i].strParamName == text)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int n = 0; n < stModuleResult.pInfo[i].nValueNum; n++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[n].RectPoint.X = stModuleResult.pInfo[i].pIntValue[n];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectPoint.X = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text2)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int num = 0; num < stModuleResult.pInfo[i].nValueNum; num++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[num].RectPoint.Y = stModuleResult.pInfo[i].pIntValue[num];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectPoint.Y = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text3)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int num2 = 0; num2 < stModuleResult.pInfo[i].nValueNum; num2++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[num2].RectWidth = stModuleResult.pInfo[i].pIntValue[num2];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectWidth = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				else
				{
					if (!(stModuleResult.pInfo[i].strParamName == text4) || stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int num3 = 0; num3 < stModuleResult.pInfo[i].nValueNum; num3++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[num3].RectHeight = stModuleResult.pInfo[i].pIntValue[num3];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectHeight = stModuleResult.pInfo[i].pIntValue[0];
					}
				}
				break;
			case 2:
				if (stModuleResult.pInfo[i].strParamName == text)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int j = 0; j < stModuleResult.pInfo[i].nValueNum; j++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[j].RectPoint.X = (int)stModuleResult.pInfo[i].pFloatValue[j];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectPoint.X = (int)stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text2)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int k = 0; k < stModuleResult.pInfo[i].nValueNum; k++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[k].RectPoint.Y = (int)stModuleResult.pInfo[i].pFloatValue[k];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectPoint.Y = (int)stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				else if (stModuleResult.pInfo[i].strParamName == text3)
				{
					if (stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int l = 0; l < stModuleResult.pInfo[i].nValueNum; l++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[l].RectWidth = (int)stModuleResult.pInfo[i].pFloatValue[l];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectWidth = (int)stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				else
				{
					if (!(stModuleResult.pInfo[i].strParamName == text4) || stModuleResult.pInfo[i].nValueNum <= 0)
					{
						break;
					}
					if (bMultiRes)
					{
						for (int m = 0; m < stModuleResult.pInfo[i].nValueNum; m++)
						{
							if (flag)
							{
								rectI = new RectI();
								list.Add(rectI);
							}
							list[m].RectHeight = (int)stModuleResult.pInfo[i].pFloatValue[m];
						}
						if (flag)
						{
							flag = false;
						}
					}
					else
					{
						rectI.RectHeight = (int)stModuleResult.pInfo[i].pFloatValue[0];
					}
				}
				break;
			}
		}
		if (bMultiRes)
		{
			propInfo.SetValue(stModuBase, list, null);
		}
		else
		{
			propInfo.SetValue(stModuBase, rectI, null);
		}
	}
}
