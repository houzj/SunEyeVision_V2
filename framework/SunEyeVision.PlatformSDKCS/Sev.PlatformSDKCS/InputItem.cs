using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SunEyeVision.ExternalCall.Common;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 输入项模板
/// </summary>
/// <summary>
/// ModuleParam3D
/// </summary>
public class InputItem
{
	/// <summary>
	/// 输入类型枚举
	/// </summary>
	public enum InputType
	{
		INPUT_TYPE_NULL,
		INPUT_TYPE_INT,
		INPUT_TYPE_FLOAT,
		INPUT_TYPE_STRING,
		INPUT_TYPE_POINT,
		INPUT_TYPE_LINE,
		INPUT_TYPE_BOX,
		INPUT_TYPE_ANNULUS,
		INPUT_TYPE_CIRCLE,
		INPUT_TYPE_FIXTURE,
		INPUT_TYPE_IMAGE,
		// 原厂 VM.PlatformSDKCS/InputItem.cs:32
		INPUT_TYPE_IMAGE3D
	}

	/// <summary>
	/// 所属模块参数
	/// </summary>
	public CModuleParamBase RefModuParams { get; set; }

	/// <summary>
	/// 输入名称
	/// </summary>
	public string[] Names { get; set; }

	/// <summary>
	/// 输入类型
	/// </summary>
	public InputType Type { get; set; }

	/// <summary>
	/// 获取输入默认名称
	/// </summary>
	/// <param name="expression">Lambda表达式 | Lambda Expression</param>
	/// <returns></returns>
	private static string GetObjectName<T>(Expression<Func<T>> expression)
	{
		MemberExpression memberExpression = (MemberExpression)expression.Body;
		return memberExpression.Member.Name;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public InputItem()
	{
		RefModuParams = new CModuleParamBase();
		Names = new string[1] { GetObjectName(() => this) };
		Type = InputType.INPUT_TYPE_NULL;
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public InputItem(CModuleParamBase moduParams, InputType inputType, string[] inputNames)
	{
		RefModuParams = moduParams;
		Names = inputNames;
		Type = inputType;
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<int> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_INT != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		RefModuParams.SetInputInt(Names[0], inputValue.ToArray());
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<float> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_FLOAT != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		RefModuParams.SetInputFloat(Names[0], inputValue.ToArray());
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<string> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_STRING != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		InputStringData[] array = new InputStringData[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			string text = inputValue[i];
			if (!(text != "TRIGGER_STRING") || !(text != "TRIGGER_STRING[]"))
			{
				throw new SevCoreException(-536870911);
			}
			array[i].strValue = inputValue[i];
		}
		RefModuParams.SetInputString(Names[0], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<PointF> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_POINT != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (2 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		float[] array = new float[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			array[i] = inputValue[i].X;
		}
		RefModuParams.SetInputFloat(Names[0], array);
		for (int j = 0; j < inputValue.Count; j++)
		{
			array[j] = inputValue[j].Y;
		}
		RefModuParams.SetInputFloat(Names[1], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<Line> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_LINE != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (4 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		float[] array = new float[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			array[i] = inputValue[i].StartPoint.X;
		}
		RefModuParams.SetInputFloat(Names[0], array);
		for (int j = 0; j < inputValue.Count; j++)
		{
			array[j] = inputValue[j].StartPoint.Y;
		}
		RefModuParams.SetInputFloat(Names[1], array);
		for (int k = 0; k < inputValue.Count; k++)
		{
			array[k] = inputValue[k].EndPoint.X;
		}
		RefModuParams.SetInputFloat(Names[2], array);
		for (int l = 0; l < inputValue.Count; l++)
		{
			array[l] = inputValue[l].EndPoint.Y;
		}
		RefModuParams.SetInputFloat(Names[3], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<RectBox> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_BOX != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (5 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		float[] array = new float[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			array[i] = inputValue[i].CenterPoint.X;
		}
		RefModuParams.SetInputFloat(Names[0], array);
		for (int j = 0; j < inputValue.Count; j++)
		{
			array[j] = inputValue[j].CenterPoint.Y;
		}
		RefModuParams.SetInputFloat(Names[1], array);
		for (int k = 0; k < inputValue.Count; k++)
		{
			array[k] = inputValue[k].BoxWidth;
		}
		RefModuParams.SetInputFloat(Names[2], array);
		for (int l = 0; l < inputValue.Count; l++)
		{
			array[l] = inputValue[l].BoxHeight;
		}
		RefModuParams.SetInputFloat(Names[3], array);
		for (int m = 0; m < inputValue.Count; m++)
		{
			array[m] = inputValue[m].Angle;
		}
		RefModuParams.SetInputFloat(Names[4], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<Annulus> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_ANNULUS != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (6 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		float[] array = new float[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			array[i] = inputValue[i].CenterPoint.X;
		}
		RefModuParams.SetInputFloat(Names[0], array);
		for (int j = 0; j < inputValue.Count; j++)
		{
			array[j] = inputValue[j].CenterPoint.Y;
		}
		RefModuParams.SetInputFloat(Names[1], array);
		for (int k = 0; k < inputValue.Count; k++)
		{
			array[k] = inputValue[k].InnerRadius;
		}
		RefModuParams.SetInputFloat(Names[2], array);
		for (int l = 0; l < inputValue.Count; l++)
		{
			array[l] = inputValue[l].OuterRadius;
		}
		RefModuParams.SetInputFloat(Names[3], array);
		for (int m = 0; m < inputValue.Count; m++)
		{
			array[m] = inputValue[m].StartAngle;
		}
		RefModuParams.SetInputFloat(Names[4], array);
		for (int n = 0; n < inputValue.Count; n++)
		{
			array[n] = inputValue[n].AngleExtend;
		}
		RefModuParams.SetInputFloat(Names[5], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(List<Circle> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_CIRCLE != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (3 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		float[] array = new float[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			array[i] = inputValue[i].Radius;
		}
		RefModuParams.SetInputFloat(Names[0], array);
		for (int j = 0; j < inputValue.Count; j++)
		{
			array[j] = inputValue[j].CenterPoint.X;
		}
		RefModuParams.SetInputFloat(Names[1], array);
		for (int k = 0; k < inputValue.Count; k++)
		{
			array[k] = inputValue[k].CenterPoint.Y;
		}
		RefModuParams.SetInputFloat(Names[2], array);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(Fixture inputValue)
	{
		if (inputValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_FIXTURE != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (10 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		RefModuParams.SetInputFloat(Names[0], new float[1] { inputValue.stInitPoint.X });
		RefModuParams.SetInputFloat(Names[1], new float[1] { inputValue.stInitPoint.Y });
		RefModuParams.SetInputFloat(Names[2], new float[1] { inputValue.fInitAngle });
		RefModuParams.SetInputFloat(Names[3], new float[1] { inputValue.fInitScaleX });
		RefModuParams.SetInputFloat(Names[4], new float[1] { inputValue.fInitScaleY });
		RefModuParams.SetInputFloat(Names[5], new float[1] { inputValue.stRunPoint.X });
		RefModuParams.SetInputFloat(Names[6], new float[1] { inputValue.stRunPoint.Y });
		RefModuParams.SetInputFloat(Names[7], new float[1] { inputValue.fRunAngle });
		RefModuParams.SetInputFloat(Names[8], new float[1] { inputValue.fRunScaleX });
		RefModuParams.SetInputFloat(Names[9], new float[1] { inputValue.fRunScaleY });
	}

	private void SetInputImageValue(ImageBaseData_Base inputValue, int pixelformat, IntPtr imageData)
	{
		if (inputValue == null || (17301505 == pixelformat && inputValue.DataLen < (uint)inputValue.Width * inputValue.Height) || ((35127316 == pixelformat || 35127329 == pixelformat) && inputValue.DataLen < (uint)inputValue.Width * inputValue.Height * 3))
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_IMAGE != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (4 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		InputImageData inputImageData = new InputImageData();
		inputImageData.Data = imageData;
		inputImageData.DataLen = inputValue.DataLen;
		inputImageData.Names.DataName = Names[0];
		inputImageData.Width = inputValue.Width;
		inputImageData.Names.WidthName = Names[1];
		inputImageData.Height = inputValue.Height;
		inputImageData.Names.HeightName = Names[2];
		inputImageData.Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_MONO8;
		if (35127316 == pixelformat)
		{
			inputImageData.Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24;
		}
		else if (35127329 == pixelformat)
		{
			inputImageData.Pixelformat = ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24_P3;
		}
		inputImageData.Names.PixelFormatName = Names[3];
		RefModuParams.SetInputImage(inputImageData);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(ImageBaseData_V2 inputValue)
	{
		if (inputValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		SetInputImageValue(inputValue, (int)inputValue.Pixelformat, inputValue.ImageData);
	}

	/// <summary>
	/// 设置输入
	/// </summary>
	public void SetInputValue(ImageBaseData inputValue)
	{
		if (inputValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		try
		{
			SetInputImageValue(inputValue, inputValue.Pixelformat, inputValue.ImageDataPtr);
		}
		finally
		{
		}
	}

	/// <summary>
	/// 设置输入
	/// 原厂 VM.PlatformSDKCS/InputItem.cs:448-485（VmException→SevCoreException，
	/// HikExternalCall.Common→SunEyeVision.ExternalCall.Common）
	/// </summary>
	public void SetInputValue(RangeImageBaseData inputValue)
	{
		if (inputValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		if (InputType.INPUT_TYPE_IMAGE3D != Type)
		{
			throw new SevCoreException(-536870129);
		}
		if (14 != Names.Length)
		{
			throw new SevCoreException(-536870129);
		}
		int num = 0;
		BytesData stBytesData = default;
		BytesData stBytesData2 = default;
		stBytesData.pData = ExternalCallHelper.Bytes2IntPtr(inputValue.ImageData);
		stBytesData.nDataLen = inputValue.DataLen;
		RefModuParams.SetInputBytes(Names[0], stBytesData);
		stBytesData2.pData = ExternalCallHelper.Bytes2IntPtr(inputValue.IntensityImageData?.ImageData ?? null);
		stBytesData2.nDataLen = inputValue.IntensityImageData?.DataLen ?? 0;
		RefModuParams.SetInputBytes(Names[1], stBytesData2);
		RefModuParams.SetInputInt(Names[2], new int[1] { inputValue.IntensityImageData.Width });
		RefModuParams.SetInputInt(Names[3], new int[1] { inputValue.IntensityImageData.Height });
		RefModuParams.SetInputInt(Names[4], new int[1] { inputValue.IntensityImageData.Pixelformat });
		RefModuParams.SetInputInt(Names[5], new int[1] { inputValue.Width });
		RefModuParams.SetInputInt(Names[6], new int[1] { inputValue.Height });
		RefModuParams.SetInputInt(Names[7], new int[1] { inputValue.Pixelformat });
		RefModuParams.SetInputInt(Names[8], new int[1] { inputValue.Xoffset });
		RefModuParams.SetInputInt(Names[9], new int[1] { inputValue.Yoffset });
		RefModuParams.SetInputInt(Names[10], new int[1] { inputValue.Zoffset });
		RefModuParams.SetInputFloat(Names[11], new float[1] { inputValue.Xscale });
		RefModuParams.SetInputFloat(Names[12], new float[1] { inputValue.Yscale });
		RefModuParams.SetInputFloat(Names[13], new float[1] { inputValue.Zscale });
		ExternalCallHelper.FreeBytesIntPtr(stBytesData.pData);
		ExternalCallHelper.FreeBytesIntPtr(stBytesData2.pData);
	}
}
