using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using HikExternalCall.Common;

namespace VM.PlatformSDKCS;

public class InputItem
{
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
		INPUT_TYPE_IMAGE
	}

	public CModuleParamBase RefModuParams { get; set; }

	public string[] Names { get; set; }

	public InputType Type { get; set; }

	private static string GetObjectName<T>(Expression<Func<T>> expression)
	{
		return ((MemberExpression)expression.Body).Member.Name;
	}

	public InputItem()
	{
		RefModuParams = new CModuleParamBase();
		Names = new string[1] { GetObjectName(() => this) };
		Type = InputType.INPUT_TYPE_NULL;
	}

	public InputItem(CModuleParamBase moduParams, InputType inputType, string[] inputNames)
	{
		RefModuParams = moduParams;
		Names = inputNames;
		Type = inputType;
	}

	public void SetInputValue(List<int> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_INT != Type)
		{
			throw new VmException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new VmException(-536870129);
		}
		RefModuParams.SetInputInt(Names[0], inputValue.ToArray());
	}

	public void SetInputValue(List<float> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_FLOAT != Type)
		{
			throw new VmException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new VmException(-536870129);
		}
		RefModuParams.SetInputFloat(Names[0], inputValue.ToArray());
	}

	public void SetInputValue(List<string> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_STRING != Type)
		{
			throw new VmException(-536870129);
		}
		if (1 != Names.Length)
		{
			throw new VmException(-536870129);
		}
		InputStringData[] array = new InputStringData[inputValue.Count];
		for (int i = 0; i < inputValue.Count; i++)
		{
			string text = inputValue[i];
			if ((!MathSdkHelper.IsNumber(text) && !MathSdkHelper.IsConst(text)) || !(text != "TRIGGER_STRING") || !(text != "TRIGGER_STRING[]"))
			{
				throw new VmException(-536870911);
			}
			array[i].strValue = inputValue[i];
		}
		RefModuParams.SetInputString(Names[0], array);
	}

	public void SetInputValue(List<PointF> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_POINT != Type)
		{
			throw new VmException(-536870129);
		}
		if (2 != Names.Length)
		{
			throw new VmException(-536870129);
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

	public void SetInputValue(List<Line> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_LINE != Type)
		{
			throw new VmException(-536870129);
		}
		if (4 != Names.Length)
		{
			throw new VmException(-536870129);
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

	public void SetInputValue(List<RectBox> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_BOX != Type)
		{
			throw new VmException(-536870129);
		}
		if (5 != Names.Length)
		{
			throw new VmException(-536870129);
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

	public void SetInputValue(List<Annulus> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_ANNULUS != Type)
		{
			throw new VmException(-536870129);
		}
		if (6 != Names.Length)
		{
			throw new VmException(-536870129);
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

	public void SetInputValue(List<Circle> inputValue)
	{
		if (inputValue == null || inputValue.Count == 0)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_CIRCLE != Type)
		{
			throw new VmException(-536870129);
		}
		if (3 != Names.Length)
		{
			throw new VmException(-536870129);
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

	public void SetInputValue(Fixture inputValue)
	{
		if (inputValue == null)
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_FIXTURE != Type)
		{
			throw new VmException(-536870129);
		}
		if (10 != Names.Length)
		{
			throw new VmException(-536870129);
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
		if (inputValue == null || (17301505 == pixelformat && inputValue.DataLen < inputValue.Width * inputValue.Height) || (35127316 == pixelformat && inputValue.DataLen < inputValue.Width * inputValue.Height * 3))
		{
			throw new VmException(-536870911);
		}
		if (InputType.INPUT_TYPE_IMAGE != Type)
		{
			throw new VmException(-536870129);
		}
		if (4 != Names.Length)
		{
			throw new VmException(-536870129);
		}
		InputImageData inputImageData = new InputImageData();
		inputImageData.Data = imageData;
		inputImageData.DataLen = inputValue.DataLen;
		inputImageData.Names.DataName = Names[0];
		inputImageData.Width = inputValue.Width;
		inputImageData.Names.WidthName = Names[1];
		inputImageData.Height = inputValue.Height;
		inputImageData.Names.HeightName = Names[2];
		inputImageData.Pixelformat = ((17301505 == pixelformat) ? ImagePixelFormat.IMAGE_PIXEL_FORMAT_MONO8 : ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24);
		inputImageData.Names.PixelFormatName = Names[3];
		RefModuParams.SetInputImage(inputImageData);
	}

	public void SetInputValue(ImageBaseData_V2 inputValue)
	{
		if (inputValue == null)
		{
			throw new VmException(-536870911);
		}
		SetInputImageValue(inputValue, (int)inputValue.Pixelformat, inputValue.ImageData);
	}

	public void SetInputValue(ImageBaseData inputValue)
	{
		if (inputValue == null)
		{
			throw new VmException(-536870911);
		}
		IntPtr intPtr = ExternalCallHelper.Bytes2IntPtr(inputValue.ImageData);
		try
		{
			SetInputImageValue(inputValue, inputValue.Pixelformat, intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
