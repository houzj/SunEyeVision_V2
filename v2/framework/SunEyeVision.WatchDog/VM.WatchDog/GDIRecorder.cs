using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Log;
using Microsoft.Diagnostics.Runtime;

namespace SunEyeVision.WatchDog;

public class GDIRecorder : IRecorder
{
	[DllImport("User32")]
	private static extern int GetGuiResources(IntPtr hProcess, int uiFlags);

	public void RecordText()
	{
		LogHelper.Info("----yytest-----检测到繁忙开始狗叫");
		bool flag = false;
		using (Process process = Process.GetCurrentProcess())
		{
			int guiResources = GetGuiResources(process.Handle, 0);
			int guiResources2 = GetGuiResources(process.Handle, 1);
			if (guiResources > 9000)
			{
				flag = true;
				LogHelper.Info($"检测到主界面繁忙,GDI存在泄漏，此时用户对象句柄数为{guiResources2},GDI句柄数为{guiResources}");
			}
		}
		if (flag)
		{
			return;
		}
		LogHelper.Info("界面可能出现死锁，以下记录所有线程堆栈");
		// ClrMD 4.x 移除了 DataTarget.AttachToProcess + ClrThread.StackTrace，
		// 改为对自身进程建快照后附加，并逐线程 EnumerateStackTrace()；枚举语义与原件一致。
		using DataTarget val = DataTarget.CreateSnapshotAndAttach(Environment.ProcessId);
		using ClrRuntime val2 = val.ClrVersions.First().CreateRuntime();
		{
			foreach (ClrThread thread in val2.Threads)
			{
				IList<ClrStackFrame> stackTrace = thread.EnumerateStackTrace().ToList();
				if (!thread.IsAlive || stackTrace.Count <= 0)
				{
					continue;
				}
				List<ClrStackFrame> list = stackTrace.Where((ClrStackFrame o) => o.Method != null).ToList();
				if (list.Count <= 0)
				{
					continue;
				}
				string text = $"当前线程ID为{thread.ManagedThreadId}\n";
				foreach (ClrStackFrame item in list)
				{
					text = text + ((object)item.Method).ToString() + "\n";
				}
				LogHelper.Info(text);
			}
		}
	}
}
