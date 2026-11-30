using System;
using System.IO;
using System.Runtime.InteropServices;
using Apps.Log;
using VM.Controls;

namespace HikExternalCall.MvbOCR;

public class OCRManager
{
	private delegate int EmptyParam();

	private delegate void EmptyParamNoReturn();

	private delegate int IntPtrParam(IntPtr intPtr);

	private delegate int TwoIntPtrParam(IntPtr inPtr, IntPtr outPtr);

	private delegate int IntPtrCharParam(IntPtr inPtr, char ch);

	private delegate int IntPtrByteParam(IntPtr inPtr, ref byte ch);

	private delegate int IntPtrNumParam(IntPtr inPtr, int dataLen);

	private delegate int NumIntPtrParam(int index, ref IntPtr outPtr);

	public const string FontLibVersion = "v3.1.0 build0411";

	public const int MVBOCR_CHARACTER_WIDTH_MIN = 4;

	public const int MVBOCR_CHARACTER_HEIGHT_MIN = 8;

	public const int MVBOCR_CHARACTER_MIN_WIDTH_MIN = 4;

	public const int MVBOCR_CHARACTER_MIN_WIDTH_MAX = 128;

	public const int MVBOCR_CHARACTER_MIN_WIDTH_DEFAULT = 4;

	public const int MVBOCR_CHARACTER_MAX_WIDTH_MIN = 4;

	public const int MVBOCR_CHARACTER_MAX_WIDTH_MAX = 512;

	public const int MVBOCR_CHARACTER_MAX_WIDTH_DEFAULT = 128;

	public const int MVBOCR_CHARACTER_MIN_HEIGHT_MIN = 8;

	public const int MVBOCR_CHARACTER_MIN_HEIGHT_MAX = 128;

	public const int MVBOCR_CHARACTER_MIN_HEIGHT_DEFAULT = 8;

	public const int MVBOCR_CHARACTER_MAX_HEIGHT_MIN = 8;

	public const int MVBOCR_CHARACTER_MAX_HEIGHT_MAX = 512;

	public const int MVBOCR_CHARACTER_MAX_HEIGHT_DEFAULT = 128;

	public const long MVBOCR_CHARACTER_FIELD_TYPE_MIN = 1L;

	public const long MVBOCR_DIGIT_CHARACTER = 1023L;

	public const long MVBOCR_UPPERCASE_CHARACTER = 68719475712L;

	public const long MVBOCR_LOWERCASE_CHARACTER = 4611685949707911168L;

	public const long MVBOCR_SPECIAL_CHARACTER = 8589934591L;

	public const long MVBOCR_CHARACTER_FIELD_TYPE_LOW_U64_MAX = 4611686018427387903L;

	public const long MVBOCR_CHARACTER_FIELD_TYPE_HIGH_U64_MAX = 8589934591L;

	public const int MVBOCR_MAX_CHARACTER_TRAIN_NUM = 100;

	public const int MVBOCR_MAX_TEXT_LEN = 50;

	public const int HKA_MEM_TAB_NUM = 2;

	public const int MVBOCR_MAX_FONT_TRAIN_NUM = 1000;

	public const int MVBOCR_MAX_CHARACTER_GENERATE_SRC_NUM = 32;

	public const int MVBOCR_MAX_CHARACTER_GENERATE_DST_NUM = 320;

	public static IntPtr m_hOCRProcess = IntPtr.Zero;

	private static IntPtr libPtr = IntPtr.Zero;

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern int OCR_Initialize();

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern void OCR_UnInitialize();

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern int OCR_SetSegmentParam(IntPtr intPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_ProcessSegment(IntPtr inPtr, IntPtr outPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_SetSegmentLabel(IntPtr inPtr, char ch);

	[DllImport("myLibs/OCRTrain_DLL.dll", SetLastError = true)]
	public static extern int OCR_GetLabel(IntPtr inPtr, ref byte ch);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_GetBinaryImage(IntPtr inPtr, IntPtr outPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_GetGrayImage(IntPtr inPtr, IntPtr outPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_AddEnhanceChar(IntPtr inPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_ClearEnhanceChar();

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_ProcessEnhance(IntPtr outPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_Train(IntPtr inPtr, IntPtr outPtr);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_ImportFont(IntPtr inPtr, int dataLen);

	[DllImport("myLibs/OCRTrain_DLL.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int OCR_GetCharHandle(int index, ref IntPtr outPtr);

	public static int OcrInit(int width, int height, int maxCharWidth, int maxCharHeight)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			num = OCR_Initialize();
		}
		else
		{
			libPtr = LoadLibrary("OCRTrain_DLL.dll");
			num = ExecuteProcess("OCR_Initialize", typeof(EmptyParam), IntPtr.Zero, IntPtr.Zero);
		}
		LogHelper.Debug("OCRInit:图像宽度" + width + "图像高度" + height + "字符宽度" + maxCharWidth + "字符高度" + maxCharHeight + "结果" + num);
		if (num != 0)
		{
			return num;
		}
		return 0;
	}

	public static void OcrDeInit()
	{
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			OCR_UnInitialize();
			return;
		}
		ExecuteProcess("OCR_UnInitialize", typeof(EmptyParamNoReturn), IntPtr.Zero, IntPtr.Zero);
		FreeLibrary(libPtr);
	}

	public static int MVBOCR_SetConfig(IntPtr intPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_SetSegmentParam(intPtr);
		}
		return ExecuteProcess("OCR_SetSegmentParam", typeof(IntPtrParam), intPtr, IntPtr.Zero);
	}

	public static int OCR_ProcessSegmentE(IntPtr inPtr, IntPtr outPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_ProcessSegment(inPtr, outPtr);
		}
		return ExecuteProcess("OCR_ProcessSegment", typeof(TwoIntPtrParam), inPtr, outPtr);
	}

	public static int OCR_SetSegmentLabelE(IntPtr inPtr, char ch)
	{
		int result = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			result = OCR_SetSegmentLabel(inPtr, ch);
		}
		else
		{
			try
			{
				IntPtrCharParam intPtrCharParam = (IntPtrCharParam)Marshal.GetDelegateForFunctionPointer(GetEntryPoint(libPtr, "OCR_SetSegmentLabel"), typeof(IntPtrCharParam));
				if (intPtrCharParam != null)
				{
					result = intPtrCharParam(inPtr, ch);
				}
			}
			catch (Exception ex)
			{
				HikMessageBox.Show(ex.Message, MessageIcons.Error);
			}
		}
		return result;
	}

	public static int OCR_GetLabelE(IntPtr inPtr, ref byte ch)
	{
		int result = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			result = OCR_GetLabel(inPtr, ref ch);
		}
		else
		{
			try
			{
				IntPtrByteParam intPtrByteParam = (IntPtrByteParam)Marshal.GetDelegateForFunctionPointer(GetEntryPoint(libPtr, "OCR_GetLabel"), typeof(IntPtrByteParam));
				if (intPtrByteParam != null)
				{
					result = intPtrByteParam(inPtr, ref ch);
				}
			}
			catch (Exception ex)
			{
				HikMessageBox.Show(ex.Message, MessageIcons.Error);
			}
		}
		return result;
	}

	public static int OCR_GetBinaryImageE(IntPtr inPtr, IntPtr outPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_GetBinaryImage(inPtr, outPtr);
		}
		return ExecuteProcess("OCR_GetBinaryImage", typeof(TwoIntPtrParam), inPtr, outPtr);
	}

	public static int OCR_GetGrayImageE(IntPtr inPtr, IntPtr outPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_GetGrayImage(inPtr, outPtr);
		}
		return ExecuteProcess("OCR_GetGrayImage", typeof(TwoIntPtrParam), inPtr, outPtr);
	}

	public static int OCR_AddEnhanceCharE(IntPtr inPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_AddEnhanceChar(inPtr);
		}
		return ExecuteProcess("OCR_AddEnhanceChar", typeof(IntPtrParam), inPtr, IntPtr.Zero);
	}

	public static int OCR_ClearEnhanceCharE()
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_ClearEnhanceChar();
		}
		return ExecuteProcess("OCR_ClearEnhanceChar", typeof(EmptyParam), IntPtr.Zero, IntPtr.Zero);
	}

	public static int OCR_ProcessEnhanceE(IntPtr outPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_ProcessEnhance(outPtr);
		}
		return ExecuteProcess("OCR_ProcessEnhance", typeof(IntPtrParam), outPtr, IntPtr.Zero);
	}

	public static int OCR_TrainE(IntPtr inPtr, IntPtr outPtr)
	{
		int num = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			return OCR_Train(inPtr, outPtr);
		}
		return ExecuteProcess("OCR_Train", typeof(TwoIntPtrParam), inPtr, outPtr);
	}

	public static int OCR_ImportFontE(IntPtr inPtr, int dataLen)
	{
		int result = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			result = OCR_ImportFont(inPtr, dataLen);
		}
		else
		{
			try
			{
				IntPtrNumParam intPtrNumParam = (IntPtrNumParam)Marshal.GetDelegateForFunctionPointer(GetEntryPoint(libPtr, "OCR_ImportFont"), typeof(IntPtrNumParam));
				if (intPtrNumParam != null)
				{
					result = intPtrNumParam(inPtr, dataLen);
				}
			}
			catch (Exception ex)
			{
				HikMessageBox.Show(ex.Message, MessageIcons.Error);
			}
		}
		return result;
	}

	public static int OCR_GetCharHandleE(int index, ref IntPtr outPtr)
	{
		int result = -1;
		if (File.Exists("myLibs/OCRTrain_DLL.dll"))
		{
			result = OCR_GetCharHandle(index, ref outPtr);
		}
		else
		{
			try
			{
				NumIntPtrParam numIntPtrParam = (NumIntPtrParam)Marshal.GetDelegateForFunctionPointer(GetEntryPoint(libPtr, "OCR_GetCharHandle"), typeof(NumIntPtrParam));
				if (numIntPtrParam != null)
				{
					result = numIntPtrParam(index, ref outPtr);
				}
			}
			catch (Exception ex)
			{
				HikMessageBox.Show(ex.Message, MessageIcons.Error);
			}
		}
		return result;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibraryA")]
	private static extern IntPtr LoadLibrary(string lpLibFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern int FreeLibrary(IntPtr hLibModule);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	private static IntPtr GetEntryPoint(IntPtr libPtr, string method)
	{
		if (!libPtr.Equals(IntPtr.Zero))
		{
			IntPtr procAddress = GetProcAddress(libPtr, method);
			if (!procAddress.Equals(IntPtr.Zero))
			{
				return procAddress;
			}
		}
		return IntPtr.Zero;
	}

	private static int ExecuteProcess(string method, Type type, IntPtr inPtr, IntPtr outPtr)
	{
		int result = 0;
		try
		{
			IntPtr entryPoint = GetEntryPoint(libPtr, method);
			if (typeof(EmptyParam) == type)
			{
				EmptyParam emptyParam = (EmptyParam)Marshal.GetDelegateForFunctionPointer(entryPoint, typeof(EmptyParam));
				if (emptyParam != null)
				{
					result = emptyParam();
				}
			}
			else if (typeof(EmptyParamNoReturn) == type)
			{
				((EmptyParamNoReturn)Marshal.GetDelegateForFunctionPointer(entryPoint, typeof(EmptyParamNoReturn)))?.Invoke();
			}
			else if (typeof(IntPtrParam) == type)
			{
				IntPtrParam intPtrParam = (IntPtrParam)Marshal.GetDelegateForFunctionPointer(entryPoint, typeof(IntPtrParam));
				if (intPtrParam != null)
				{
					result = intPtrParam(inPtr);
				}
			}
			else if (typeof(TwoIntPtrParam) == type)
			{
				TwoIntPtrParam twoIntPtrParam = (TwoIntPtrParam)Marshal.GetDelegateForFunctionPointer(entryPoint, typeof(TwoIntPtrParam));
				if (twoIntPtrParam != null)
				{
					result = twoIntPtrParam(inPtr, outPtr);
				}
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		return result;
	}
}
