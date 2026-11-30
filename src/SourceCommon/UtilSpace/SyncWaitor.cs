using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class SyncWaitor
{
	public static void Wait(ref bool flag)
	{
		while (!flag)
		{
			int num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
			if (num > 0)
			{
				WinApi.TranslateMessage(ref lpMsg);
				WinApi.DispatchMessage(ref lpMsg);
			}
			else
			{
				Thread.Sleep(1);
			}
		}
	}

	public static void Wait(bool[] flag, uint nIndex, uint nTimeout)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		object obj = new object();
		while (!flag[nIndex] && stopwatch.ElapsedMilliseconds <= nTimeout)
		{
			int num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
			if (num > 0)
			{
				WinApi.TranslateMessage(ref lpMsg);
				WinApi.DispatchMessage(ref lpMsg);
			}
			else
			{
				Thread.Sleep(1);
			}
		}
	}

	public static void Wait(Delegate ValidFunc, params object[] param)
	{
		MethodInfo method = ValidFunc.Method;
		if (method.ReturnType != typeof(bool))
		{
			throw new Exception("Valid function must have a return type of bool.");
		}
		while (!(bool)ValidFunc.DynamicInvoke(param))
		{
			int num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
			if (num > 0)
			{
				WinApi.TranslateMessage(ref lpMsg);
				WinApi.DispatchMessage(ref lpMsg);
			}
		}
	}

	public static void SyncWait(ref bool flag)
	{
		while (!flag)
		{
			int message = WinApi.GetMessage(out var lpMsg, 0, 0, 0);
			if (message > 0)
			{
				WinApi.TranslateMessage(ref lpMsg);
				WinApi.DispatchMessage(ref lpMsg);
			}
		}
	}
}
