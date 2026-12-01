using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class SyncWaitor
{
	public static void Wait(ref bool flag)
	{
		bool flag2 = flag;
		int num = 0;
		while (!flag)
		{
			num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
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

	public static void PrecisionWait(ref bool flag, bool bIsRespondToUI)
	{
		if (bIsRespondToUI)
		{
			bool flag2 = flag;
			int num = 0;
			while (!flag)
			{
				num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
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
		else
		{
			WinApi.TimeBeginPeriod(1u);
			bool flag3 = flag;
			while (!flag)
			{
				Thread.Sleep(1);
			}
			WinApi.TimeEndPeriod(1u);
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

	public static void PrecisionWait(bool[] flag, uint nIndex, uint nTimeout, bool bIsRespondToUI)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (bIsRespondToUI)
		{
			object obj = new object();
			bool flag2 = flag[nIndex];
			int num = 0;
			while (!flag[nIndex] && stopwatch.ElapsedMilliseconds <= nTimeout)
			{
				num = WinApi.PeekMessage(out var lpMsg, 0, 0, 0, 1);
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
		else
		{
			WinApi.TimeBeginPeriod(1u);
			bool flag3 = flag[nIndex];
			while (!flag[nIndex] && stopwatch.ElapsedMilliseconds <= nTimeout)
			{
				Thread.Sleep(1);
			}
			WinApi.TimeEndPeriod(1u);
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
		bool flag2 = flag;
		int num = 0;
		while (!flag)
		{
			num = WinApi.GetMessage(out var lpMsg, 0, 0, 0);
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
}
