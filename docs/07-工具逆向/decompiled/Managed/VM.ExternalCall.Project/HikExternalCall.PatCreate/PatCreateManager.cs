using System;
using System.Runtime.InteropServices;
using VM.Controls;

namespace HikExternalCall.PatCreate;

public class PatCreateManager
{
	private static object syncObj = new object();

	private static PatCreateManager instance = null;

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int CreatePat(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int CreateDipolePat(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int CreateFastPat(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int CreateGrayPat(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int CreateMarkFindPat(IntPtr INPUT_INFO, IntPtr OUTPUT_INFO);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern void FreePat(IntPtr modelData);

	[DllImport("myLibs/PatCreate.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GetPatAlgorithmVersion();

	public int GetPatAlgorithmVersionE()
	{
		try
		{
			return GetPatAlgorithmVersion();
		}
		catch
		{
			return 0;
		}
	}

	public void FreePatE(IntPtr modelData)
	{
		try
		{
			FreePat(modelData);
		}
		catch
		{
		}
	}

	public int CreatePatE(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO)
	{
		try
		{
			return CreatePat(ref INPUT_INFO, OUTPUT_INFO);
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
			return -1;
		}
	}

	public int CreateFastPatE(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO)
	{
		try
		{
			return CreateFastPat(ref INPUT_INFO, OUTPUT_INFO);
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
			return -1;
		}
	}

	public int CreateDipolePatE(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO)
	{
		try
		{
			return CreateDipolePat(ref INPUT_INFO, OUTPUT_INFO);
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
			return -1;
		}
	}

	public int CreateGrayPatE(ref CREATE_PAT_INPUT_INFO INPUT_INFO, IntPtr OUTPUT_INFO)
	{
		try
		{
			return CreateGrayPat(ref INPUT_INFO, OUTPUT_INFO);
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
			return -1;
		}
	}

	public int CreateMarkFindPatE(IntPtr INPUT_INFO, IntPtr OUTPUT_INFO)
	{
		try
		{
			return CreateMarkFindPat(INPUT_INFO, OUTPUT_INFO);
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
			return -1;
		}
	}

	private PatCreateManager()
	{
	}

	public static PatCreateManager GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new PatCreateManager();
			}
		}
		return instance;
	}
}
