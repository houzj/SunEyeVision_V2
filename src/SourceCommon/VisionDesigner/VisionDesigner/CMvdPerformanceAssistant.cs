using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public class CMvdPerformanceAssistant
{
	private int _ThreadNum;

	private ulong _CoreBinding;

	public int ThreadNum
	{
		get
		{
			return _ThreadNum;
		}
		set
		{
			_ThreadNum = value;
		}
	}

	public ulong CoreBinding
	{
		get
		{
			return _CoreBinding;
		}
		set
		{
			_CoreBinding = value;
		}
	}

	public CMvdPerformanceAssistant()
	{
		_ThreadNum = 1;
		_CoreBinding = 0uL;
	}
}
