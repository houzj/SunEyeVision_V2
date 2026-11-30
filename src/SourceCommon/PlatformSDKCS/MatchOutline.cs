using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 匹配轮廓信息
/// </summary>
public class MatchOutline : IBaseData
{
	private List<MatchPoint> matchOutlinePoints;

	/// <summary>
	/// 共享内存管理(指针互斥) 用于二次开发浅拷贝模式 获取指针解析到MatchOutlinePoints
	/// </summary>
	internal SharedMemoryItemVM sharedMemObj = null;

	/// <summary>
	/// 数据指针(共享内存互斥) 用于二次开发浅拷贝模式 需要时解析到MatchOutlinePoints
	/// </summary>
	internal IntPtr dataPtr = IntPtr.Zero;

	/// <summary>
	/// 数据长度 用于二次开发浅拷贝模式 需要时解析到MatchOutlinePoints
	/// </summary>
	internal uint dataLen = 0u;

	/// <param name="MatchOutlinePoints">CH: 匹配轮廓点 | EN: Matching contour point </param>
	public List<MatchPoint> MatchOutlinePoints
	{
		get
		{
			if (IntPtr.Zero != dataPtr)
			{
				SetDataByDataPtr();
				dataPtr = IntPtr.Zero;
				dataLen = 0u;
			}
			if (sharedMemObj != null)
			{
				SetDataPtrBySharedMem();
				sharedMemObj = null;
			}
			return matchOutlinePoints;
		}
		set
		{
			matchOutlinePoints = value;
		}
	}

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_MATCHOUTLINE;

	public MatchOutline()
	{
		MatchOutlinePoints = new List<MatchPoint>();
	}

	public MatchOutline(List<MatchPoint> matchOutlinePoints)
	{
		MatchOutlinePoints = matchOutlinePoints;
	}

	/// <summary>
	/// 浅拷贝模式时 通过共享内存设置数据
	/// </summary>
	private unsafe void SetDataPtrBySharedMem()
	{
		matchOutlinePoints = new List<MatchPoint>();
		if (sharedMemObj == null)
		{
			return;
		}
		IntPtr intPtr = sharedMemObj.GetDataPtr();
		if (IntPtr.Zero != intPtr)
		{
			int num = Marshal.SizeOf(typeof(MatchPoint));
			int num2 = (int)sharedMemObj.DataLen / num;
			MatchPoint* ptr = (MatchPoint*)intPtr.ToPointer();
			matchOutlinePoints = new List<MatchPoint>(num2);
			for (int i = 0; i < num2; i++)
			{
				matchOutlinePoints.Add(ptr[i]);
			}
		}
	}

	/// <summary>
	/// 浅拷贝模式时 通过数据指针设置数据
	/// </summary>
	private unsafe void SetDataByDataPtr()
	{
		matchOutlinePoints = new List<MatchPoint>();
		if (IntPtr.Zero != dataPtr)
		{
			int num = Marshal.SizeOf(typeof(MatchPoint));
			int num2 = (int)dataLen / num;
			MatchPoint* ptr = (MatchPoint*)dataPtr.ToPointer();
			matchOutlinePoints = new List<MatchPoint>(num2);
			for (int i = 0; i < num2; i++)
			{
				matchOutlinePoints.Add(ptr[i]);
			}
		}
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public byte[] GetDataForMVDConvert()
	{
		return null;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public void SetDataForMVDConvert(byte[] inputMatchOutlineCommon)
	{
	}
}
