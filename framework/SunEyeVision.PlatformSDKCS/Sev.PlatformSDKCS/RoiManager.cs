using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// ROI管理类
/// </summary>
public class RoiManager
{
	/// <summary>
	/// 所属模块参数
	/// </summary>
	public CModuleParamBase RefModuParams { get; internal set; }

	/// <summary>
	/// ROI名称
	/// </summary>
	public string RoiName { get; internal set; }

	/// <summary>
	/// 支持的ROI类型
	/// </summary>
	public RoiType[] RoiTypeAllowed { get; internal set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	public RoiManager()
	{
		RefModuParams = new CModuleParamBase();
		RoiName = "RoiType";
		RoiTypeAllowed = new RoiType[1] { RoiType.ROI_TYPE_BOX };
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public RoiManager(CModuleParamBase moduParams, string roiName, string roiType)
	{
		RefModuParams = moduParams;
		RoiName = roiName;
		List<RoiType> list = new List<RoiType>();
		if (roiType.Contains("Full"))
		{
			list.Add(RoiType.ROI_TYPE_IMAGE);
		}
		if (roiType.Contains("Box"))
		{
			list.Add(RoiType.ROI_TYPE_BOX);
		}
		if (roiType.Contains("SectorRing"))
		{
			list.Add(RoiType.ROI_TYPE_ANNULUS);
		}
		if (roiType.Contains("Polygon"))
		{
			list.Add(RoiType.ROI_TYPE_POLYGON);
		}
		if (roiType.Contains("LineCaliper"))
		{
			list.Add(RoiType.ROI_TYPE_LINECALIPER);
		}
		if (roiType.Contains("CircleCaliper"))
		{
			list.Add(RoiType.ROI_TYPE_CIRCLECALIPER);
		}
		RoiTypeAllowed = list.ToArray();
	}

	/// <summary>
	/// 设置绘制ROI全图
	/// </summary>
	public void SetDrawRoi()
	{
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_IMAGE))
		{
			WriteFullImageRoi();
			return;
		}
		throw new SevCoreException(-536869612);
	}

	/// <summary>
	/// 写本方创建后钩子的默认 ROI。
	/// 默认值由工具允许的 ROI 类型决定：
	/// 允许整幅图（roiType 含 "Full"）→ 全屏头 [1][0]，参数页显示为「全屏」选中；
	/// 直线卡尺（roiType 含 "LineCaliper" 且不含 "Full"）→ 一条真实的直线卡尺条目，
	/// 参数页显示默认卡尺并选中「直线卡尺」。
	/// 注意：参数页选择器遇到全屏头 [1][0] 直接返回、不生成任何 ROI 条目
	/// （ROISelecter.cs:2373-2375），工具没有可见的「全屏」按钮时界面就什么都不显示，
	/// 所以卡尺类工具不能写 [1][0]。
	/// 创建默认语义已由原厂实机取证直接支撑：全新方案+全新直线查找节点不绘制即保存，
	/// 方案内即含 34 字节 LineCaliper ROI 二进制（linefind-fresh.sol 实测，见
	/// WriteDefaultLineCaliperRoi 注释）；本方 SetDefaultRoi 等价复现该默认。
	/// </summary>
	public void SetDefaultRoi()
	{
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_IMAGE))
		{
			WriteFullImageRoi();
			return;
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_LINECALIPER))
		{
			WriteDefaultLineCaliperRoi();
			return;
		}
		throw new InvalidOperationException(
			$"RoiManager.SetDefaultRoi 不支持该工具的 ROI 类型集合（RoiName={RoiName}），无法给出默认 ROI。");
	}

	/// <summary>
	/// 默认直线卡尺条目（字节 [5][版本][RoiLineCaliper 32 字节]）。
	/// 几何来自原厂实机取证（linefind-fresh.sol：全新方案+全新直线查找节点不绘制即保存，
	/// MoudleFrame 内 RoiType 二进制 34 字节实测）：
	/// fStartX=0.25、fStartY=0.5、fEndX=0.75、fEndY=0.5、fWidth=0.00390625、
	/// fHeight=0.15、fAngle=0、nNum=20。
	/// 起点/终点是图像尺寸比例（0.25W,0.5H)→(0.75W,0.5H) 水平线；
	/// fWidth 0.00390625 = 5px/1280 归一化（异尺寸图像下按 5px/图宽 推断，待异尺寸方案验证）；
	/// fHeight=0.15 与 nNum=20 为固定默认值。
	/// </summary>
	private void WriteDefaultLineCaliperRoi()
	{
		RoiLineCaliper structure = default;
		structure.bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER;
		structure.fStartX = 0.25f;
		structure.fStartY = 0.5f;
		structure.fEndX = 0.75f;
		structure.fEndY = 0.5f;
		structure.fWidth = 0.00390625f;
		structure.fHeight = 0.15f;
		structure.fAngle = 0f;
		structure.nNum = 20;
		int size = Marshal.SizeOf(structure);
		IntPtr intPtr = Marshal.AllocHGlobal(size);
		if (IntPtr.Zero == intPtr)
		{
			throw new SevCoreException(-536870910);
		}
		try
		{
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, (uint)size);
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	private void WriteFullImageRoi()
	{
		RoiBox structure = new RoiBox
		{
			bRoiType = 1,
			fCenterX = 0.5f,
			fCenterY = 0.5f,
			fWidth = 1f,
			fHeight = 1f,
			fAngle = 0f
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
		if (IntPtr.Zero == intPtr)
		{
			throw new SevCoreException(-536870910);
		}
		Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
		int num = RefModuParams.SetBinaryData(RoiName, intPtr, 2u);
		if (IntPtr.Zero != intPtr)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new SevCoreException(num);
		}
	}

	/// <summary>
	/// 设置绘制ROI
	/// </summary>
	public void SetDrawRoi(RectBox roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_BOX))
		{
			RoiBox structure = new RoiBox
			{
				bRoiType = 2,
				fCenterX = roiValue.CenterPoint.X / (float)imgWidth,
				fCenterY = roiValue.CenterPoint.Y / (float)imgHeight,
				fWidth = roiValue.BoxWidth / (float)imgWidth,
				fHeight = roiValue.BoxHeight / (float)imgHeight,
				fAngle = roiValue.Angle
			};
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			if (IntPtr.Zero == intPtr)
			{
				throw new SevCoreException(-536870910);
			}
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, (uint)Marshal.SizeOf(structure));
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
			return;
		}
		throw new SevCoreException(-536869612);
	}

	/// <summary>
	/// 设置绘制ROI
	/// </summary>
	public void SetDrawRoi(Annulus roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_ANNULUS))
		{
			RoiAnnulus structure = new RoiAnnulus
			{
				bRoiType = 3,
				stCenterPoint = 
				{
					fX = roiValue.CenterPoint.X / (float)imgWidth,
					fY = roiValue.CenterPoint.Y / (float)imgHeight
				},
				fInnerRadius = roiValue.InnerRadius / (float)imgWidth,
				fOuterRadius = roiValue.OuterRadius / (float)imgWidth,
				fStartAngle = roiValue.StartAngle,
				fEndAngle = roiValue.StartAngle + roiValue.AngleExtend
			};
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			if (IntPtr.Zero == intPtr)
			{
				throw new SevCoreException(-536870910);
			}
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, (uint)Marshal.SizeOf(structure));
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
			return;
		}
		throw new SevCoreException(-536869612);
	}

	/// <summary>
	/// 设置绘制ROI
	/// </summary>
	public void SetDrawRoi(Polygon roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (roiValue.VertexPoints == null)
		{
			throw new SevCoreException(-536870911);
		}
		int num = roiValue.VertexPoints.Length;
		if (num == 0 || 32 < num)
		{
			throw new SevCoreException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_POLYGON))
		{
			RoiPolygon structure = default;
			uint num2 = (uint)Marshal.SizeOf(structure);
			structure.bRoiType = 4;
			structure.stVertexPoints = new RoiPoint[32];
			for (int i = 0; i < num; i++)
			{
				structure.stVertexPoints[i].fX = roiValue.VertexPoints[i].X / (float)imgWidth;
				structure.stVertexPoints[i].fY = roiValue.VertexPoints[i].Y / (float)imgHeight;
			}
			structure.nVertexNum = (uint)num;
			num2 = (uint)(num2 - (32 - structure.nVertexNum) * Marshal.SizeOf(structure.stVertexPoints[0]));
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			if (IntPtr.Zero == intPtr)
			{
				throw new SevCoreException(-536870910);
			}
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
			int num3 = RefModuParams.SetBinaryData(RoiName, intPtr, num2);
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num3 != 0)
			{
				throw new SevCoreException(num3);
			}
			return;
		}
		throw new SevCoreException(-536869612);
	}

	/// <summary>
	/// 设置继承ROI
	/// </summary>
	public void SetInheritRoi(RectBox roiValue)
	{
		if (roiValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "0");
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		InputItem inputItem = new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_BOX, new string[5] { "roicenterx", "roicentery", "roiwidth", "roiheight", "roiangle" });
		inputItem.SetInputValue(new List<RectBox> { roiValue });
	}

	/// <summary>
	/// 设置继承ROI
	/// </summary>
	public void SetInheritRoi(Annulus roiValue)
	{
		if (roiValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "0");
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		InputItem inputItem = new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_ANNULUS, new string[6] { "roiAnnulusCenterX", "roiAnnulusCenterY", "roiAnnulusInnerRadius", "roiAnnulusOuterRadius", "roiAnnulusStartAngle", "roiAnnulusAngleExtend" });
		inputItem.SetInputValue(new List<Annulus> { roiValue });
	}

	/// <summary>
	/// 设置继承屏蔽区
	/// </summary>
	public void SetInheritBlind(List<string> blindValue)
	{
		if (blindValue == null)
		{
			throw new SevCoreException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "0");
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		InputItem inputItem = new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_STRING, new string[1] { "InputBlindPolygonString" });
		inputItem.SetInputValue(blindValue);
	}

	/// <summary>
	/// 读当前模块 ROI 参数（<see cref="RoiName"/>）的二进制（原始字节，可能含多条条目）。
	/// 读取失败或参数不存在返回 null。
	/// </summary>
	public byte[] TryReadRoiBinary()
	{
		return ReadBinaryOrNull(RoiName);
	}

	/// <summary>
	/// 读当前 ROI 条目列表（统一入口，01649 流式解析语义，见 <see cref="SevRoiCodec"/>）。
	/// 单条 ROI 时列表长度为 1；空流/未知类型按原厂错误码抛 <see cref="SevCoreException"/>。
	/// </summary>
	public List<byte[]> GetRoiEntries()
	{
		return SevRoiCodec.ParseEntries(TryReadRoiBinary());
	}

	/// <summary>按强类型取第一条指定形状的 ROI 条目；不存在返回 null。</summary>
	public T? TryGetRoiEntry<T>(RoiType roiType) where T : struct
	{
		byte[] binary = TryReadRoiBinary();
		if (binary == null)
		{
			return null;
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(binary))
		{
			if (entry[0] == (byte)roiType)
			{
				return SevRoiCodec.ToStructure<T>(entry);
			}
		}
		return null;
	}

	/// <summary>
	/// 读屏蔽区多边形列表（统一入口，01650 解析语义，见 <see cref="SevRoiCodec.ParseBlindAreas"/>）。
	/// 参数名默认 ExternRoiType（参数页屏蔽区条目）。
	/// </summary>
	public List<RoiPolygon> GetBlindAreas(string binaryParamName = "ExternRoiType")
	{
		return SevRoiCodec.ParseBlindAreas(ReadBinaryOrNull(binaryParamName));
	}

	/// <summary>两阶段 binary 读：先取长度再读内容；失败或不存在返回 null。</summary>
	private byte[] ReadBinaryOrNull(string strName)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO lenInfo = default;
		lenInfo.strName = StringUtil.UTF8GetFixLenBytes(strName, 256);
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CSevObjectBase.mhandle, RefModuParams.ModuleID, ref lenInfo, 3000u);
		if (num != 0 || lenInfo.nBinaryLength == 0)
		{
			return null;
		}
		byte[] data = new byte[lenInfo.nBinaryLength];
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO dataInfo = default;
			dataInfo.strName = StringUtil.UTF8GetFixLenBytes(strName, 256);
			dataInfo.pBinaryData = handle.AddrOfPinnedObject();
			dataInfo.nBinaryDataMallocSize = (uint)data.Length;
			num = ServerSDKAPI.IMVS_GetBinaryData(CSevObjectBase.mhandle, RefModuParams.ModuleID, ref dataInfo, 3000u);
			if (num != 0)
			{
				return null;
			}
			if (dataInfo.nBinaryLength < data.Length)
			{
				Array.Resize(ref data, (int)dataInfo.nBinaryLength);
			}
			return data;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 设置掩膜图像
	/// </summary>
	public void SetMaskImage(ImageBaseData maskImage)
	{
		if (maskImage == null)
		{
			throw new SevCoreException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "1");
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		InputItem inputItem = new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_IMAGE, new string[4] { "InMask", "InMaskWidth", "InMaskHeight", "InMaskPixelFormat" });
		inputItem.SetInputValue(maskImage);
	}
}
