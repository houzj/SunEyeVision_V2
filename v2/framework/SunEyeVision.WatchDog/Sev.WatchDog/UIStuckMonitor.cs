using System;
using System.Windows.Threading;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.Utility;

namespace SunEyeVision.WatchDog;

public class UIStuckMonitor : IMonitorBase, IDispose
{
	private DispatcherTimer innerTimer;

	private int AdjustBusyScore = 5;

	private int ReAdjustScore = 1;

	private int AdjustDisCardScore = 3;

	private int MaxAdjustThreshold = 20;

	private int MaxContinueBusyNum = 3;

	private int MaxDiscardNum = 3;

	private int MaxContinousSuccessNum = 30;

	private int AccumulateAdjustedScore = 0;

	private int AccumulateSuccessNum = 0;

	private int AccumulateContinousBusyNum = 0;

	private int AccumulateContinousDisCardNum = 0;

	private int AccumulateBusyNum = 0;

	public IDog Dog { get; set; }

	public bool MonitorMethod()
	{
		if (!innerTimer.IsEnabled)
		{
			return false;
		}
		if (SevSolution.Instance.GloalScriptContinusRunEnable)
		{
			AccumulateBusyNum = 0;
			int num = Dog.ConsumeStatus(2);
			LogHelper.Info($"---yytest----看门狗当前周期检测状态为{num}");
			switch (num)
			{
			case 0:
				AccumulateContinousDisCardNum = 0;
				AccumulateSuccessNum = 0;
				if (AccumulateAdjustedScore >= MaxAdjustThreshold)
				{
					AccumulateContinousBusyNum++;
					if (AccumulateContinousBusyNum >= MaxContinueBusyNum)
					{
						return true;
					}
					return false;
				}
				if (UpAdjust(AdjustBusyScore))
				{
					AccumulateContinousBusyNum = 0;
				}
				return false;
			case 1:
				AccumulateContinousBusyNum = 0;
				AccumulateSuccessNum = 0;
				AccumulateContinousDisCardNum++;
				if (AccumulateContinousDisCardNum >= MaxDiscardNum && UpAdjust(AdjustDisCardScore))
				{
					AccumulateContinousDisCardNum = 0;
				}
				return false;
			case 2:
				AccumulateContinousDisCardNum = 0;
				AccumulateContinousBusyNum = 0;
				AccumulateSuccessNum++;
				if (AccumulateSuccessNum < MaxContinousSuccessNum)
				{
					break;
				}
				try
				{
					if (AccumulateAdjustedScore > 0 && DownAdjust())
					{
						AccumulateAdjustedScore -= ReAdjustScore;
					}
				}
				finally
				{
					AccumulateSuccessNum = 0;
				}
				break;
			}
			return false;
		}
		AccumulateContinousBusyNum = 0;
		AccumulateSuccessNum = 0;
		AccumulateContinousDisCardNum = 0;
		if (Dog.Consume())
		{
			AccumulateBusyNum++;
			if (AccumulateBusyNum >= MaxContinueBusyNum)
			{
				return true;
			}
			return false;
		}
		AccumulateBusyNum = 0;
		return false;
	}

	private bool UpAdjust(int scroce)
	{
		string config = ConfigurationHelper.GetConfig("ProcedureDelayTime");
		if (!int.TryParse(config, out var result))
		{
			return false;
		}
		string text = (result + scroce).ToString();
		try
		{
			LogHelper.Info("----yytest----看门狗进入正向调节");
			SevSolution.SetProcedureDelayTime(uint.Parse(text));
		}
		catch (Exception)
		{
			return false;
		}
		ConfigurationHelper.SaveConfig("ProcedureDelayTime", text);
		AccumulateAdjustedScore += scroce;
		return true;
	}

	private bool DownAdjust()
	{
		string config = ConfigurationHelper.GetConfig("ProcedureDelayTime");
		if (!int.TryParse(config, out var result) || result <= 0)
		{
			return false;
		}
		string text = (result - ReAdjustScore).ToString();
		try
		{
			LogHelper.Info("----yytest----看门狗进入反向调节");
			SevSolution.SetProcedureDelayTime(uint.Parse(text));
		}
		catch (Exception)
		{
			return false;
		}
		ConfigurationHelper.SaveConfig("ProcedureDelayTime", text);
		return true;
	}

	public void ProduceFood()
	{
		innerTimer = new DispatcherTimer(DispatcherPriority.Normal);
		innerTimer.Interval = new TimeSpan(0, 0, 0, 4);
		innerTimer.Tick -= InnerTimer_Tick;
		innerTimer.Tick += InnerTimer_Tick;
		innerTimer.Start();
	}

	private void InnerTimer_Tick(object sender, EventArgs e)
	{
		Dog.food++;
		LogHelper.Info($"----yytest-----喂狗完成{Dog.food}");
	}

	public void Dispose()
	{
		innerTimer.Tick -= InnerTimer_Tick;
		innerTimer.Stop();
	}
}
