using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media;
using Conceal;
using Script.Algorithm;
using Script.Render;

namespace Script.Methods;

public class ScriptMethods : ISetData
{
	public ModuleGroup CurrentProcess = new ModuleGroup();

	public GlobalCommModule GlobalCommunicateModule = new GlobalCommModule
	{
		ModuleID = 11000
	};

	private VarModule _GlobalVariableModule;

	private VarModule _LocalVariableModule;

	public IAlgorithm Algorithm;

	public int nErrorCode;

	private object _InternalObject;

	public VarModule GlobalVariableModule
	{
		get
		{
			if (_GlobalVariableModule == null)
			{
				_GlobalVariableModule = new VarModule(13000, (Algorithm == null) ? (-1) : Algorithm.ModuleID);
				_GlobalVariableModule.objAlgorithm = Algorithm;
			}
			return _GlobalVariableModule;
		}
	}

	public VarModule LocalVariable
	{
		get
		{
			if (_LocalVariableModule == null)
			{
				int nVarID = -1;
				if (Algorithm == null)
				{
					return null;
				}
				if (Algorithm.GetLocalVarModuleID(ref nVarID) == 0 && nVarID > 0)
				{
					_LocalVariableModule = new VarModule(nVarID, Algorithm.ModuleID);
					_LocalVariableModule.objAlgorithm = Algorithm;
				}
			}
			return _LocalVariableModule;
		}
	}

	protected object InternalObject
	{
		get
		{
			if (_InternalObject == null)
			{
				_InternalObject = new InternalMethods();
			}
			return _InternalObject;
		}
	}

	public static void InitForDLL()
	{
	}

	public void SetAlgorithm(IAlgorithm algorithm)
	{
		Algorithm = algorithm;
		CurrentProcess.objAlgorithm = Algorithm;
		GlobalCommunicateModule.objAlgorithm = Algorithm;
		(InternalObject as InternalMethods).SetAlgorithm(algorithm);
	}

	public void SetAlgorithmData(string key, object objData)
	{
		if (Algorithm != null)
		{
			Algorithm.SetData(key, objData);
		}
	}

	public int SetHandle(long input, long output)
	{
		Algorithm.SetInOutputHandle(input, output);
		return 0;
	}

	public void Clear()
	{
		(InternalObject as InternalMethods).Clear();
	}

	public int GetIntValue(string paramName, ref int paramValue)
	{
		object paramValue2 = string.Empty;
		int arrayCount = 0;
		int objectValue = Algorithm.GetObjectValue(RepairName(paramName), 0, 0, ref paramValue2, ref arrayCount);
		if (paramValue2 != null && !string.IsNullOrEmpty((string)paramValue2) && objectValue == 0)
		{
			int.TryParse((string)paramValue2, out paramValue);
		}
		return objectValue;
	}

	public int GetFloatValue(string paramName, ref float paramValue)
	{
		object paramValue2 = string.Empty;
		int arrayCount = 0;
		int objectValue = Algorithm.GetObjectValue(RepairName(paramName), 1, 0, ref paramValue2, ref arrayCount);
		if (paramValue2 != null && !string.IsNullOrEmpty((string)paramValue2) && objectValue == 0)
		{
			float.TryParse((string)paramValue2, out paramValue);
		}
		return objectValue;
	}

	public int GetStringValue(string paramName, ref string paramValue)
	{
		int arrayCount = 0;
		object paramValue2 = string.Empty;
		int objectValue = Algorithm.GetObjectValue(RepairName(paramName), 2, 0, ref paramValue2, ref arrayCount);
		if (objectValue != 0)
		{
			return objectValue;
		}
		paramValue = paramValue2 as string;
		return objectValue;
	}

	public int GetBytesValue(string paramName, ref byte[] paramValue)
	{
		int arrayCount = 0;
		object paramValue2 = new object();
		int objectValue = Algorithm.GetObjectValue(RepairName(paramName), 3, 0, ref paramValue2, ref arrayCount);
		if (objectValue != 0)
		{
			return objectValue;
		}
		if (paramValue2 is byte[])
		{
			paramValue = (byte[])paramValue2;
		}
		return objectValue;
	}

	public int GetIntArrayValue(string paramName, ref int[] paramValue, out int arrayCount)
	{
		arrayCount = 0;
		int num = paramValue.Length;
		int[] paramValue2 = null;
		int intArrayValue = Algorithm.GetIntArrayValue(RepairName(paramName), ref paramValue2);
		if (intArrayValue != 0 || paramValue2 == null)
		{
			return intArrayValue;
		}
		arrayCount = paramValue2.Length;
		try
		{
			for (int i = 0; i < arrayCount && num > i; i++)
			{
				try
				{
					paramValue[i] = paramValue2[i];
				}
				catch (Exception)
				{
					paramValue[i] = 0;
					return -536870892;
				}
			}
		}
		catch (Exception ex2)
		{
			ConsoleWrite(ex2.Message);
			return -536870657;
		}
		return intArrayValue;
	}

	public int GetFloatArrayValue(string paramName, ref float[] paramValue, out int arrayCount)
	{
		int num = paramValue.Length;
		arrayCount = 0;
		if (num == 0)
		{
			return -536870892;
		}
		float[] paramValue2 = null;
		int floatArrayValue = Algorithm.GetFloatArrayValue(RepairName(paramName), ref paramValue2);
		if (floatArrayValue != 0 || paramValue2 == null)
		{
			return floatArrayValue;
		}
		arrayCount = paramValue2.Length;
		try
		{
			for (int i = 0; i < arrayCount && num > i; i++)
			{
				try
				{
					paramValue[i] = paramValue2[i];
				}
				catch (Exception)
				{
					paramValue[i] = 0f;
					return -536870892;
				}
			}
		}
		catch (Exception ex2)
		{
			ConsoleWrite(ex2.Message);
			return -536870657;
		}
		return floatArrayValue;
	}

	public int GetStringArrayValue(string paramName, ref string[] paramValue, out int arrayCount)
	{
		int num = paramValue.Length;
		arrayCount = 0;
		if (num == 0)
		{
			return -536870892;
		}
		string[] paramValue2 = null;
		int objectArrayValue = Algorithm.GetObjectArrayValue(RepairName(paramName), 2, ref paramValue2);
		if (objectArrayValue != 0 || paramValue2 == null)
		{
			return objectArrayValue;
		}
		arrayCount = paramValue2.Length;
		try
		{
			for (int i = 0; i < arrayCount && num > i; i++)
			{
				try
				{
					paramValue[i] = paramValue2[i];
				}
				catch (Exception)
				{
					paramValue[i] = string.Empty;
					return -536870892;
				}
			}
		}
		catch (Exception ex2)
		{
			ConsoleWrite(ex2.Message);
			return -536870657;
		}
		return objectArrayValue;
	}

	public int GetObjectArrayValueForModule(int moduleId, int index, string paramKey, ref int nType, ref string[] paramValue)
	{
		return 0;
	}

	public int SetObjectValueForModule(int moduleId, string paramKey, string paramValue, int valueType = 0)
	{
		return Algorithm.SetObjectValueForModule(moduleId, paramKey, paramValue, valueType);
	}

	public int SetIntValue(string key, int value)
	{
		return Algorithm.SetObjectValue(0, 0, RepairName(key), value.ToString());
	}

	public int SetFloatValue(string key, float value)
	{
		return Algorithm.SetObjectValue(0, 1, RepairName(key), value.ToString());
	}

	public int SetStringValue(string key, string value)
	{
		return Algorithm.SetObjectValue(0, 2, RepairName(key), value);
	}

	public int SetBytesValue(string key, byte[] value)
	{
		return Algorithm.SetObjectValue(0, 3, RepairName(key), value);
	}

	public int SetImageValue(string key, ImageData imageData)
	{
		return Algorithm.SetImageData(RepairName(key), 4, imageData.Buffer, imageData.Width, imageData.Height, (int)imageData.PixelFormat);
	}

	public int GetImageValue(string key, ref ImageData imageData)
	{
		byte[] imageBuffer = null;
		int nWidth = -1;
		int nHeight = -1;
		int nPxiFormat = -1;
		int imageData2 = Algorithm.GetImageData(RepairName(key), 4, ref imageBuffer, ref nWidth, ref nHeight, ref nPxiFormat);
		if (imageData2 != 0)
		{
			return imageData2;
		}
		imageData = new ImageData();
		imageData.Buffer = imageBuffer;
		imageData.Width = nWidth;
		imageData.Height = nHeight;
		imageData.PixelFormat = (ImagePixelFormate)nPxiFormat;
		return imageData2;
	}

	public int SetRoiboxValue(string key, RoiboxData roiboxData)
	{
		return Algorithm.SetRoiBoxData(RepairName(key), 5, 0, roiboxData.CenterX, roiboxData.CenterY, roiboxData.Width, roiboxData.Height, roiboxData.Angle);
	}

	public int GetRoiboxValue(string key, ref RoiboxData roiboxData)
	{
		float fCenterX = -1f;
		float fCenterY = -1f;
		float fWidth = -1f;
		float fHeight = -1f;
		float fAngle = -1f;
		int roiBoxData = Algorithm.GetRoiBoxData(RepairName(key), 5, ref fCenterX, ref fCenterY, ref fWidth, ref fHeight, ref fAngle);
		if (roiBoxData != 0)
		{
			return roiBoxData;
		}
		roiboxData = new RoiboxData();
		roiboxData.CenterX = fCenterX;
		roiboxData.CenterY = fCenterY;
		roiboxData.Width = fWidth;
		roiboxData.Height = fHeight;
		roiboxData.Angle = fAngle;
		return roiBoxData;
	}

	public int SetRoiBoxArrayValue(string key, RoiboxData[] valueArray, int index, int len)
	{
		int num = 0;
		if (valueArray == null || index < 0 || len < 0)
		{
			return -536870911;
		}
		if (valueArray.Length < index + len)
		{
			return -536870911;
		}
		key = RepairName(key);
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		for (int i = index; i < len + index; i++)
		{
			list.Add(valueArray[i].CenterX);
			list2.Add(valueArray[i].CenterY);
			list3.Add(valueArray[i].Width);
			list4.Add(valueArray[i].Height);
			list5.Add(valueArray[i].Angle);
		}
		RoiBoxArrayData roiBoxArrayData = new RoiBoxArrayData();
		roiBoxArrayData.Count = len;
		roiBoxArrayData.CenterXArray = list.ToArray();
		roiBoxArrayData.CenterYArray = list2.ToArray();
		roiBoxArrayData.WidthArray = list3.ToArray();
		roiBoxArrayData.HeightArray = list4.ToArray();
		roiBoxArrayData.AngleArray = list5.ToArray();
		return Algorithm.SetRoiBoxArrayData(RepairName(key), roiBoxArrayData);
	}

	public int GetRoiBoxArrayValue(string paramName, ref RoiboxData[] roiboxData, out int arrayCount)
	{
		int num = 0;
		arrayCount = 0;
		RoiBoxArrayData roiBoxArray = new RoiBoxArrayData();
		num = Algorithm.GetRoiBoxArrayData(RepairName(paramName), ref roiBoxArray);
		if (num != 0)
		{
			return num;
		}
		arrayCount = roiBoxArray.Count;
		roiboxData = new RoiboxData[arrayCount];
		for (int i = 0; i < arrayCount; i++)
		{
			roiboxData[i] = new RoiboxData();
			roiboxData[i].CenterX = roiBoxArray.CenterXArray[i];
			roiboxData[i].CenterY = roiBoxArray.CenterYArray[i];
			roiboxData[i].Width = roiBoxArray.WidthArray[i];
			roiboxData[i].Height = roiBoxArray.HeightArray[i];
			roiboxData[i].Angle = roiBoxArray.AngleArray[i];
		}
		return num;
	}

	public int SetStringValueByIndex(string key, string value, int index, int total)
	{
		return Algorithm.SetObjectValue(index, 2, RepairName(key), value);
	}

	public int SetStringArrayValue(string key, string[] valueArray, int index, int len)
	{
		int num = 0;
		if (valueArray == null || index < 0 || len < 0)
		{
			return -536870911;
		}
		if (valueArray.Length < index + len)
		{
			return -536870911;
		}
		key = RepairName(key);
		for (int i = index; i < len + index; i++)
		{
			num = Algorithm.SetObjectValue(i, 2, key, valueArray[i]);
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}

	public int SetIntValueByIndex(string key, int value, int index, int total)
	{
		return Algorithm.SetObjectValue(index, 0, RepairName(key), value.ToString());
	}

	public int SetIntArrayValue(string key, int[] valueArray, int index, int len)
	{
		int num = 0;
		if (valueArray == null || index < 0 || len < 0)
		{
			return -536870911;
		}
		if (valueArray.Length < index + len)
		{
			return -536870911;
		}
		key = RepairName(key);
		int[] array = new int[len];
		Array.Copy(valueArray, index, array, 0, len);
		return Algorithm.SetBasicArrayValue(0, key, array);
	}

	public int SetFloatValueByIndex(string key, float value, int index, int total)
	{
		return Algorithm.SetObjectValue(index, 1, RepairName(key), value.ToString());
	}

	public int SetFloatArrayValue(string key, float[] valueArray, int index, int len)
	{
		int num = 0;
		if (valueArray == null || index < 0 || len < 0)
		{
			return -536870911;
		}
		if (valueArray.Length < index + len)
		{
			return -536870911;
		}
		key = RepairName(key);
		float[] array = new float[len];
		Array.Copy(valueArray, index, array, 0, len);
		return Algorithm.SetBasicArrayValue(1, key, array);
	}

	public int GetModuleParam(uint nModuleID, string paramKey, ref string paramValue)
	{
		return Algorithm.GetModuleParamValue((int)nModuleID, paramKey, ref paramValue);
	}

	public int SetModuleParam(uint nModuleID, string paramKey, string paramValue)
	{
		return Algorithm.SetObjectValueForModule((int)nModuleID, paramKey, paramValue, 0);
	}

	public unsafe int BytesToPointset(byte[] inVariant, ref ContourPointData[] contourPointArray)
	{
		if (inVariant == null || inVariant.Length == 0)
		{
			return -536870911;
		}
		int num = Marshal.SizeOf(typeof(CONTOUR_POINT_DATA));
		int num2 = inVariant.Length / num;
		if (num2 > 0)
		{
			CONTOUR_POINT_DATA[] array = new CONTOUR_POINT_DATA[num2];
			fixed (CONTOUR_POINT_DATA* ptr = array)
			{
				byte* ptr2 = (byte*)ptr;
				for (int i = 0; i < inVariant.Length; i++)
				{
					ptr2[i] = inVariant[i];
				}
			}
			contourPointArray = new ContourPointData[num2];
			for (int j = 0; j < num2; j++)
			{
				contourPointArray[j] = new ContourPointData();
				contourPointArray[j].PointX = array[j].PointX;
				contourPointArray[j].PointY = array[j].PointY;
				contourPointArray[j].PointScore = array[j].PointScore;
			}
			return 0;
		}
		return -536870888;
	}

	public byte[] PointsetToBytes(ContourPointData[] contourPointArray)
	{
		if (contourPointArray == null || contourPointArray.Length == 0)
		{
			return null;
		}
		int num = Marshal.SizeOf(typeof(CONTOUR_POINT_DATA));
		byte[] array = new byte[num * contourPointArray.Length];
		IntPtr intPtr = IntPtr.Zero;
		int num2 = 0;
		try
		{
			intPtr = Marshal.AllocHGlobal(num);
			for (int i = 0; i < contourPointArray.Length; i++)
			{
				if (contourPointArray[i] == null)
				{
					num2 = -536870888;
					LogHelper.Error("contourPointArray[" + i + "] is null.");
					break;
				}
				Marshal.StructureToPtr(new CONTOUR_POINT_DATA
				{
					PointX = contourPointArray[i].PointX,
					PointY = contourPointArray[i].PointY,
					PointScore = contourPointArray[i].PointScore,
					PointIndex = i
				}, intPtr, fDeleteOld: false);
				Marshal.Copy(intPtr, array, i * num, num);
			}
		}
		catch (Exception ex)
		{
			num2 = -536870888;
			LogHelper.Error("Set pointset data error: " + ex.Message);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		if (num2 == 0)
		{
			return array;
		}
		return null;
	}

	public bool ShowImage(ImageData imageData)
	{
		if (RenderManager.Instance.CheckVersion())
		{
			return false;
		}
		if (imageData != null)
		{
			string format = "Gray8";
			if (imageData.PixelFormat == ImagePixelFormate.RGB24)
			{
				format = "Rgb24";
			}
			return RenderManager.Instance.ShowImage(imageData.Width, imageData.Height, imageData.Buffer, format);
		}
		return RenderManager.Instance.ShowImage(0, 0, null, "Gray8");
	}

	public bool DrawShape(object shapeData, ShapeConfig shapeConfig = null)
	{
		if (RenderManager.Instance.CheckVersion())
		{
			return false;
		}
		bool result = false;
		if (shapeData.GetType() == typeof(RoiboxData[]) || shapeData.GetType() == typeof(RoiboxData))
		{
			RoiboxData[] array = null;
			array = ((!(shapeData.GetType() == typeof(RoiboxData))) ? (shapeData as RoiboxData[]) : new RoiboxData[1] { shapeData as RoiboxData });
			if (shapeConfig == null)
			{
				result = DrawRoiBox(array);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				result = DrawRoiBox(array, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(AnnulusData[]) || shapeData.GetType() == typeof(AnnulusData))
		{
			AnnulusData[] array2 = null;
			array2 = ((!(shapeData.GetType() == typeof(AnnulusData))) ? (shapeData as AnnulusData[]) : new AnnulusData[1] { shapeData as AnnulusData });
			if (shapeConfig == null)
			{
				result = DrawAnnulus(array2);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				result = DrawAnnulus(array2, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(PolygonData[]) || shapeData.GetType() == typeof(PolygonData))
		{
			PolygonData[] array3 = null;
			array3 = ((!(shapeData.GetType() == typeof(PolygonData))) ? (shapeData as PolygonData[]) : new PolygonData[1] { shapeData as PolygonData });
			if (shapeConfig == null)
			{
				result = DrawPolygon(array3);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.Blue;
				}
				if (shapeConfig.FillColor == ShapeColor.None)
				{
					shapeConfig.FillColor = ShapeColor.OrangeRed;
				}
				result = DrawPolygon(array3, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(PointData[]) || shapeData.GetType() == typeof(PointData))
		{
			PointData[] array4 = null;
			array4 = ((!(shapeData.GetType() == typeof(PointData))) ? (shapeData as PointData[]) : new PointData[1] { shapeData as PointData });
			if (shapeConfig == null)
			{
				result = DrawPoint(array4);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawPoint(array4, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(LineData[]) || shapeData.GetType() == typeof(LineData))
		{
			LineData[] array5 = null;
			array5 = ((!(shapeData.GetType() == typeof(LineData))) ? (shapeData as LineData[]) : new LineData[1] { shapeData as LineData });
			if (shapeConfig == null)
			{
				result = DrawLine(array5);
			}
			else
			{
				bool isThroughLine = false;
				if (shapeConfig is LineConfig)
				{
					isThroughLine = (shapeConfig as LineConfig).IsThroughLine;
				}
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawLine(array5, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity, isThroughLine);
			}
		}
		else if (shapeData.GetType() == typeof(FixtureData[]) || shapeData.GetType() == typeof(FixtureData))
		{
			FixtureData[] array6 = null;
			array6 = ((!(shapeData.GetType() == typeof(FixtureData))) ? (shapeData as FixtureData[]) : new FixtureData[1] { shapeData as FixtureData });
			if (shapeConfig == null)
			{
				result = DrawFixture(array6);
			}
			else
			{
				ShapeColor initColor = ShapeColor.LightGreen;
				ShapeColor runColor = ShapeColor.Red;
				if (shapeConfig is FixtureConfig)
				{
					FixtureConfig fixtureConfig = shapeConfig as FixtureConfig;
					initColor = fixtureConfig.InitColor;
					runColor = fixtureConfig.RunColor;
				}
				result = DrawFixture(array6, initColor, runColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(CircleData[]) || shapeData.GetType() == typeof(CircleData))
		{
			CircleData[] array7 = null;
			array7 = ((!(shapeData.GetType() == typeof(CircleData))) ? (shapeData as CircleData[]) : new CircleData[1] { shapeData as CircleData });
			if (shapeConfig == null)
			{
				result = DrawCircle(array7);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawCircle(array7, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(RectData[]) || shapeData.GetType() == typeof(RectData))
		{
			RectData[] array8 = null;
			array8 = ((!(shapeData.GetType() == typeof(RectData))) ? (shapeData as RectData[]) : new RectData[1] { shapeData as RectData });
			if (shapeConfig == null)
			{
				result = DrawRect(array8);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawRect(array8, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(EllipseData[]) || shapeData.GetType() == typeof(EllipseData))
		{
			EllipseData[] array9 = null;
			array9 = ((!(shapeData.GetType() == typeof(EllipseData))) ? (shapeData as EllipseData[]) : new EllipseData[1] { shapeData as EllipseData });
			if (shapeConfig == null)
			{
				result = DrawEllipse(array9);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawEllipse(array9, shapeConfig.Color, shapeConfig.FillColor, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else if (shapeData.GetType() == typeof(string[]) || shapeData.GetType() == typeof(string))
		{
			string[] array10 = null;
			array10 = ((!(shapeData.GetType() == typeof(string))) ? (shapeData as string[]) : new string[1] { shapeData as string });
			if (array10 != null && array10.Length > 0)
			{
				if (shapeConfig == null)
				{
					for (int i = 0; i < array10.Length; i++)
					{
						result = DrawText(array10[i]);
					}
				}
				else
				{
					float positionX = 0f;
					float positionY = 0f;
					int fontSize = 10;
					if (shapeConfig is TextConfig)
					{
						TextConfig textConfig = shapeConfig as TextConfig;
						positionX = textConfig.PositionX;
						positionY = textConfig.PositionY;
						fontSize = textConfig.FontSize;
					}
					if (shapeConfig.Color == ShapeColor.None)
					{
						shapeConfig.Color = ShapeColor.LightGreen;
					}
					for (int j = 0; j < array10.Length; j++)
					{
						result = DrawText(array10[j], positionX, positionY, shapeConfig.Color, fontSize, shapeConfig.Opacity);
					}
				}
			}
		}
		else if (shapeData.GetType() == typeof(byte[]))
		{
			byte[] byteArray = shapeData as byte[];
			if (shapeConfig == null)
			{
				result = DrawPointset(byteArray);
			}
			else
			{
				if (shapeConfig.Color == ShapeColor.None)
				{
					shapeConfig.Color = ShapeColor.LightGreen;
				}
				result = DrawPointset(byteArray, shapeConfig.Color, shapeConfig.Thickness, shapeConfig.Opacity);
			}
		}
		else
		{
			LogHelper.Error("Not supported shape type.");
		}
		return result;
	}

	private bool DrawRoiBox(RoiboxData[] roiBoxDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (roiBoxDataArray != null && roiBoxDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < roiBoxDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawRect(roiBoxDataArray[i].CenterX, roiBoxDataArray[i].CenterY, roiBoxDataArray[i].Width, roiBoxDataArray[i].Height, roiBoxDataArray[i].Angle, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawAnnulus(AnnulusData[] annulusDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (annulusDataArray != null && annulusDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < annulusDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawAnnular(annulusDataArray[i].CenterX, annulusDataArray[i].CenterY, annulusDataArray[i].InnerRadius, annulusDataArray[i].OuterRadius, annulusDataArray[i].StartAngle, annulusDataArray[i].AngleExtend, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawPolygon(PolygonData[] polygonDataArray, ShapeColor color = ShapeColor.Blue, ShapeColor fillColor = ShapeColor.OrangeRed, double thickness = 2.0, int opacity = 50)
	{
		bool result = false;
		if (polygonDataArray != null && polygonDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < polygonDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawPolygon(polygonDataArray[i].PointXArray, polygonDataArray[i].PointYArray, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawPoint(PointData[] pointDataArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (pointDataArray != null && pointDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < pointDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawPoint(pointDataArray[i].PointX, pointDataArray[i].PointY, strColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawLine(LineData[] lineDataArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 2.0, int opacity = 100, bool isThroughLine = false)
	{
		bool result = false;
		if (lineDataArray != null && lineDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < lineDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawLine(lineDataArray[i].StartPointX, lineDataArray[i].StartPointY, lineDataArray[i].EndPointX, lineDataArray[i].EndPointY, strColor, dThickness, dOpacity, isThroughLine);
			}
		}
		return result;
	}

	private bool DrawFixture(FixtureData[] fixtureDataArray, ShapeColor initColor = ShapeColor.LightGreen, ShapeColor runColor = ShapeColor.Red, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (fixtureDataArray != null && fixtureDataArray.Length > 0)
		{
			string strColor = ConvertColor(initColor);
			string strColor2 = ConvertColor(runColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < fixtureDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawPoint(fixtureDataArray[i].InitPointX, fixtureDataArray[i].InitPointY, strColor, dThickness, dOpacity);
				result = RenderManager.Instance.DrawPoint(fixtureDataArray[i].RunPointX, fixtureDataArray[i].RunPointY, strColor2, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawCircle(CircleData[] circleDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (circleDataArray != null && circleDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < circleDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawCircle(circleDataArray[i].CenterX, circleDataArray[i].CenterY, circleDataArray[i].Radius, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawRect(RectData[] rectDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 2.0, int opacity = 100)
	{
		bool result = false;
		if (rectDataArray != null && rectDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < rectDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawRect(rectDataArray[i].CenterX, rectDataArray[i].CenterY, rectDataArray[i].Width, rectDataArray[i].Height, 0f, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawEllipse(EllipseData[] ellipseDataArray, ShapeColor color = ShapeColor.LightGreen, ShapeColor fillColor = ShapeColor.None, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (ellipseDataArray != null && ellipseDataArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			string strFillColor = ConvertColor(fillColor);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			for (int i = 0; i < ellipseDataArray.Length; i++)
			{
				result = RenderManager.Instance.DrawEllipse(ellipseDataArray[i].CenterX, ellipseDataArray[i].CenterY, ellipseDataArray[i].MajorRadius, ellipseDataArray[i].MinorRadius, ellipseDataArray[i].Angle, strColor, strFillColor, dThickness, dOpacity);
			}
		}
		return result;
	}

	private bool DrawText(string text, float positionX = 0f, float positionY = 0f, ShapeColor color = ShapeColor.LightGreen, int fontSize = 10, int opacity = 100)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(text))
		{
			string strColor = ConvertColor(color);
			float fPositionX = ((positionX < 0f) ? 0f : positionX);
			float fPositionY = ((positionY < 0f) ? 0f : positionY);
			int nFontSize = fontSize;
			int nOpacity = opacity;
			CheckFontSize(ref nFontSize);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			result = RenderManager.Instance.DrawText(text, fPositionX, fPositionY, strColor, nFontSize, dOpacity);
		}
		return result;
	}

	private bool DrawPointset(byte[] byteArray, ShapeColor color = ShapeColor.LightGreen, double thickness = 1.0, int opacity = 100)
	{
		bool result = false;
		if (byteArray != null && byteArray.Length > 0)
		{
			string strColor = ConvertColor(color);
			double dThickness = thickness;
			int nOpacity = opacity;
			CheckThickness(ref dThickness);
			CheckOpacity(ref nOpacity);
			double dOpacity = (double)nOpacity / 100.0;
			result = RenderManager.Instance.DrawPointset(byteArray, strColor, dThickness, dOpacity);
		}
		return result;
	}

	private void CheckThickness(ref double dThickness)
	{
		if (dThickness < 1.0)
		{
			dThickness = 1.0;
		}
		else if (dThickness > 10.0)
		{
			dThickness = 10.0;
		}
	}

	private void CheckOpacity(ref int nOpacity)
	{
		if (nOpacity < 0)
		{
			nOpacity = 0;
		}
		else if (nOpacity > 100)
		{
			nOpacity = 100;
		}
	}

	private void CheckFontSize(ref int nFontSize)
	{
		if (nFontSize < 6)
		{
			nFontSize = 6;
		}
		else if (nFontSize > 72)
		{
			nFontSize = 72;
		}
	}

	private string ConvertColor(ShapeColor shapeColor)
	{
		string result = null;
		switch (shapeColor)
		{
		case ShapeColor.AliceBlue:
			result = Colors.AliceBlue.ToString();
			break;
		case ShapeColor.PaleGoldenrod:
			result = Colors.PaleGoldenrod.ToString();
			break;
		case ShapeColor.Orchid:
			result = Colors.Orchid.ToString();
			break;
		case ShapeColor.OrangeRed:
			result = Colors.OrangeRed.ToString();
			break;
		case ShapeColor.Orange:
			result = Colors.Orange.ToString();
			break;
		case ShapeColor.OliveDrab:
			result = Colors.OliveDrab.ToString();
			break;
		case ShapeColor.Olive:
			result = Colors.Olive.ToString();
			break;
		case ShapeColor.OldLace:
			result = Colors.OldLace.ToString();
			break;
		case ShapeColor.Navy:
			result = Colors.Navy.ToString();
			break;
		case ShapeColor.NavajoWhite:
			result = Colors.NavajoWhite.ToString();
			break;
		case ShapeColor.Moccasin:
			result = Colors.Moccasin.ToString();
			break;
		case ShapeColor.MistyRose:
			result = Colors.MistyRose.ToString();
			break;
		case ShapeColor.MintCream:
			result = Colors.MintCream.ToString();
			break;
		case ShapeColor.MidnightBlue:
			result = Colors.MidnightBlue.ToString();
			break;
		case ShapeColor.MediumVioletRed:
			result = Colors.MediumVioletRed.ToString();
			break;
		case ShapeColor.MediumTurquoise:
			result = Colors.MediumTurquoise.ToString();
			break;
		case ShapeColor.MediumSpringGreen:
			result = Colors.MediumSpringGreen.ToString();
			break;
		case ShapeColor.MediumSlateBlue:
			result = Colors.MediumSlateBlue.ToString();
			break;
		case ShapeColor.LightSkyBlue:
			result = Colors.LightSkyBlue.ToString();
			break;
		case ShapeColor.LightSlateGray:
			result = Colors.LightSlateGray.ToString();
			break;
		case ShapeColor.LightSteelBlue:
			result = Colors.LightSteelBlue.ToString();
			break;
		case ShapeColor.LightYellow:
			result = Colors.LightYellow.ToString();
			break;
		case ShapeColor.Lime:
			result = Colors.Lime.ToString();
			break;
		case ShapeColor.LimeGreen:
			result = Colors.LimeGreen.ToString();
			break;
		case ShapeColor.PaleGreen:
			result = Colors.PaleGreen.ToString();
			break;
		case ShapeColor.Linen:
			result = Colors.Linen.ToString();
			break;
		case ShapeColor.Maroon:
			result = Colors.Maroon.ToString();
			break;
		case ShapeColor.MediumAquamarine:
			result = Colors.MediumAquamarine.ToString();
			break;
		case ShapeColor.MediumBlue:
			result = Colors.MediumBlue.ToString();
			break;
		case ShapeColor.MediumOrchid:
			result = Colors.MediumOrchid.ToString();
			break;
		case ShapeColor.MediumPurple:
			result = Colors.MediumPurple.ToString();
			break;
		case ShapeColor.MediumSeaGreen:
			result = Colors.MediumSeaGreen.ToString();
			break;
		case ShapeColor.Magenta:
			result = Colors.Magenta.ToString();
			break;
		case ShapeColor.PaleTurquoise:
			result = Colors.PaleTurquoise.ToString();
			break;
		case ShapeColor.PaleVioletRed:
			result = Colors.PaleVioletRed.ToString();
			break;
		case ShapeColor.PapayaWhip:
			result = Colors.PapayaWhip.ToString();
			break;
		case ShapeColor.SlateGray:
			result = Colors.SlateGray.ToString();
			break;
		case ShapeColor.Snow:
			result = Colors.Snow.ToString();
			break;
		case ShapeColor.SpringGreen:
			result = Colors.SpringGreen.ToString();
			break;
		case ShapeColor.SteelBlue:
			result = Colors.SteelBlue.ToString();
			break;
		case ShapeColor.Tan:
			result = Colors.Tan.ToString();
			break;
		case ShapeColor.Teal:
			result = Colors.Teal.ToString();
			break;
		case ShapeColor.SlateBlue:
			result = Colors.SlateBlue.ToString();
			break;
		case ShapeColor.Thistle:
			result = Colors.Thistle.ToString();
			break;
		case ShapeColor.Transparent:
			result = Colors.Transparent.ToString();
			break;
		case ShapeColor.Turquoise:
			result = Colors.Turquoise.ToString();
			break;
		case ShapeColor.Violet:
			result = Colors.Violet.ToString();
			break;
		case ShapeColor.Wheat:
			result = Colors.Wheat.ToString();
			break;
		case ShapeColor.White:
			result = Colors.White.ToString();
			break;
		case ShapeColor.WhiteSmoke:
			result = Colors.WhiteSmoke.ToString();
			break;
		case ShapeColor.Tomato:
			result = Colors.Tomato.ToString();
			break;
		case ShapeColor.LightSeaGreen:
			result = Colors.LightSeaGreen.ToString();
			break;
		case ShapeColor.SkyBlue:
			result = Colors.SkyBlue.ToString();
			break;
		case ShapeColor.Sienna:
			result = Colors.Sienna.ToString();
			break;
		case ShapeColor.PeachPuff:
			result = Colors.PeachPuff.ToString();
			break;
		case ShapeColor.Peru:
			result = Colors.Peru.ToString();
			break;
		case ShapeColor.Pink:
			result = Colors.Pink.ToString();
			break;
		case ShapeColor.Plum:
			result = Colors.Plum.ToString();
			break;
		case ShapeColor.PowderBlue:
			result = Colors.PowderBlue.ToString();
			break;
		case ShapeColor.Purple:
			result = Colors.Purple.ToString();
			break;
		case ShapeColor.Silver:
			result = Colors.Silver.ToString();
			break;
		case ShapeColor.Red:
			result = Colors.Red.ToString();
			break;
		case ShapeColor.RoyalBlue:
			result = Colors.RoyalBlue.ToString();
			break;
		case ShapeColor.SaddleBrown:
			result = Colors.SaddleBrown.ToString();
			break;
		case ShapeColor.Salmon:
			result = Colors.Salmon.ToString();
			break;
		case ShapeColor.SandyBrown:
			result = Colors.SandyBrown.ToString();
			break;
		case ShapeColor.SeaGreen:
			result = Colors.SeaGreen.ToString();
			break;
		case ShapeColor.SeaShell:
			result = Colors.SeaShell.ToString();
			break;
		case ShapeColor.RosyBrown:
			result = Colors.RosyBrown.ToString();
			break;
		case ShapeColor.Yellow:
			result = Colors.Yellow.ToString();
			break;
		case ShapeColor.LightSalmon:
			result = Colors.LightSalmon.ToString();
			break;
		case ShapeColor.LightGreen:
			result = Colors.LightGreen.ToString();
			break;
		case ShapeColor.DarkRed:
			result = Colors.DarkRed.ToString();
			break;
		case ShapeColor.DarkOrchid:
			result = Colors.DarkOrchid.ToString();
			break;
		case ShapeColor.DarkOrange:
			result = Colors.DarkOrange.ToString();
			break;
		case ShapeColor.DarkOliveGreen:
			result = Colors.DarkOliveGreen.ToString();
			break;
		case ShapeColor.DarkMagenta:
			result = Colors.DarkMagenta.ToString();
			break;
		case ShapeColor.DarkKhaki:
			result = Colors.DarkKhaki.ToString();
			break;
		case ShapeColor.DarkGreen:
			result = Colors.DarkGreen.ToString();
			break;
		case ShapeColor.DarkGray:
			result = Colors.DarkGray.ToString();
			break;
		case ShapeColor.DarkGoldenrod:
			result = Colors.DarkGoldenrod.ToString();
			break;
		case ShapeColor.DarkCyan:
			result = Colors.DarkCyan.ToString();
			break;
		case ShapeColor.DarkBlue:
			result = Colors.DarkBlue.ToString();
			break;
		case ShapeColor.Cyan:
			result = Colors.Cyan.ToString();
			break;
		case ShapeColor.Crimson:
			result = Colors.Crimson.ToString();
			break;
		case ShapeColor.Cornsilk:
			result = Colors.Cornsilk.ToString();
			break;
		case ShapeColor.CornflowerBlue:
			result = Colors.CornflowerBlue.ToString();
			break;
		case ShapeColor.Coral:
			result = Colors.Coral.ToString();
			break;
		case ShapeColor.Chocolate:
			result = Colors.Chocolate.ToString();
			break;
		case ShapeColor.AntiqueWhite:
			result = Colors.AntiqueWhite.ToString();
			break;
		case ShapeColor.Aqua:
			result = Colors.Aqua.ToString();
			break;
		case ShapeColor.Aquamarine:
			result = Colors.Aquamarine.ToString();
			break;
		case ShapeColor.Azure:
			result = Colors.Azure.ToString();
			break;
		case ShapeColor.Beige:
			result = Colors.Beige.ToString();
			break;
		case ShapeColor.Bisque:
			result = Colors.Bisque.ToString();
			break;
		case ShapeColor.DarkSalmon:
			result = Colors.DarkSalmon.ToString();
			break;
		case ShapeColor.Black:
			result = Colors.Black.ToString();
			break;
		case ShapeColor.Blue:
			result = Colors.Blue.ToString();
			break;
		case ShapeColor.BlueViolet:
			result = Colors.BlueViolet.ToString();
			break;
		case ShapeColor.Brown:
			result = Colors.Brown.ToString();
			break;
		case ShapeColor.BurlyWood:
			result = Colors.BurlyWood.ToString();
			break;
		case ShapeColor.CadetBlue:
			result = Colors.CadetBlue.ToString();
			break;
		case ShapeColor.Chartreuse:
			result = Colors.Chartreuse.ToString();
			break;
		case ShapeColor.BlanchedAlmond:
			result = Colors.BlanchedAlmond.ToString();
			break;
		case ShapeColor.DarkSeaGreen:
			result = Colors.DarkSeaGreen.ToString();
			break;
		case ShapeColor.DarkSlateBlue:
			result = Colors.DarkSlateBlue.ToString();
			break;
		case ShapeColor.DarkSlateGray:
			result = Colors.DarkSlateGray.ToString();
			break;
		case ShapeColor.HotPink:
			result = Colors.HotPink.ToString();
			break;
		case ShapeColor.IndianRed:
			result = Colors.IndianRed.ToString();
			break;
		case ShapeColor.Indigo:
			result = Colors.Indigo.ToString();
			break;
		case ShapeColor.Ivory:
			result = Colors.Ivory.ToString();
			break;
		case ShapeColor.Khaki:
			result = Colors.Khaki.ToString();
			break;
		case ShapeColor.Lavender:
			result = Colors.Lavender.ToString();
			break;
		case ShapeColor.Honeydew:
			result = Colors.Honeydew.ToString();
			break;
		case ShapeColor.LavenderBlush:
			result = Colors.LavenderBlush.ToString();
			break;
		case ShapeColor.LemonChiffon:
			result = Colors.LemonChiffon.ToString();
			break;
		case ShapeColor.LightBlue:
			result = Colors.LightBlue.ToString();
			break;
		case ShapeColor.LightCoral:
			result = Colors.LightCoral.ToString();
			break;
		case ShapeColor.LightCyan:
			result = Colors.LightCyan.ToString();
			break;
		case ShapeColor.LightGoldenrodYellow:
			result = Colors.LightGoldenrodYellow.ToString();
			break;
		case ShapeColor.LightGray:
			result = Colors.LightGray.ToString();
			break;
		case ShapeColor.LawnGreen:
			result = Colors.LawnGreen.ToString();
			break;
		case ShapeColor.LightPink:
			result = Colors.LightPink.ToString();
			break;
		case ShapeColor.GreenYellow:
			result = Colors.GreenYellow.ToString();
			break;
		case ShapeColor.Gray:
			result = Colors.Gray.ToString();
			break;
		case ShapeColor.DarkTurquoise:
			result = Colors.DarkTurquoise.ToString();
			break;
		case ShapeColor.DarkViolet:
			result = Colors.DarkViolet.ToString();
			break;
		case ShapeColor.DeepPink:
			result = Colors.DeepPink.ToString();
			break;
		case ShapeColor.DeepSkyBlue:
			result = Colors.DeepSkyBlue.ToString();
			break;
		case ShapeColor.DimGray:
			result = Colors.DimGray.ToString();
			break;
		case ShapeColor.DodgerBlue:
			result = Colors.DodgerBlue.ToString();
			break;
		case ShapeColor.Green:
			result = Colors.Green.ToString();
			break;
		case ShapeColor.Firebrick:
			result = Colors.Firebrick.ToString();
			break;
		case ShapeColor.ForestGreen:
			result = Colors.ForestGreen.ToString();
			break;
		case ShapeColor.Fuchsia:
			result = Colors.Fuchsia.ToString();
			break;
		case ShapeColor.Gainsboro:
			result = Colors.Gainsboro.ToString();
			break;
		case ShapeColor.GhostWhite:
			result = Colors.GhostWhite.ToString();
			break;
		case ShapeColor.Gold:
			result = Colors.Gold.ToString();
			break;
		case ShapeColor.Goldenrod:
			result = Colors.Goldenrod.ToString();
			break;
		case ShapeColor.FloralWhite:
			result = Colors.FloralWhite.ToString();
			break;
		case ShapeColor.YellowGreen:
			result = Colors.YellowGreen.ToString();
			break;
		}
		return result;
	}

	public virtual void Dispose()
	{
		if (Algorithm != null)
		{
			Algorithm.Dispose();
		}
	}

	public static void ConsoleWrite(string content)
	{
		Debugger.Log(0, null, content);
	}

	public static void Sleep(int millisecondsTimeout)
	{
		Thread.Sleep(millisecondsTimeout);
	}

	public static void ShowMessageBox(string msg)
	{
		Interop.ShowMessageBox(msg, "tips");
	}

	private static string RepairName(string paraName)
	{
		if (string.IsNullOrEmpty(paraName))
		{
			return paraName;
		}
		if (paraName.Length > 0 && paraName[0] != '%' && paraName[paraName.Length - 1] != '%')
		{
			paraName = "%" + paraName + "%";
		}
		return paraName;
	}
}
