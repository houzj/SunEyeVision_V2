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
			return;
		}
		throw new SevCoreException(-536869612);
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

	/// <summary>
	/// 读取参数里保存的 ROI 形状类型（二进制第一个字节）。
	/// 没有 ROI 数据或数据为空时按全图处理。
	/// </summary>
	public RoiType GetRoiType()
	{
		if (!TryReadRoiBinary(out byte[] data) || data.Length == 0)
		{
			return RoiType.ROI_TYPE_IMAGE;
		}
		return (RoiType)data[0];
	}

	/// <summary>
	/// 读取参数里绘制的矩形 ROI（按图像尺寸还原成像素坐标）。
	/// 当前 ROI 不是矩形或无数据时返回 false。
	/// </summary>
	public bool TryGetDrawBox(uint imgWidth, uint imgHeight, out RectBox roi)
	{
		roi = null;
		if (imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (!TryReadRoiBinary(out byte[] data) || data.Length < Marshal.SizeOf(typeof(RoiBox)) || data[0] != (byte)RoiType.ROI_TYPE_BOX)
		{
			return false;
		}
		RoiBox box = ToStructure<RoiBox>(data);
		roi = new RectBox
		{
			CenterPoint = new PointF { X = box.fCenterX * imgWidth, Y = box.fCenterY * imgHeight },
			BoxWidth = box.fWidth * imgWidth,
			BoxHeight = box.fHeight * imgHeight,
			Angle = box.fAngle
		};
		return true;
	}

	/// <summary>
	/// 读取参数里绘制的扇环 ROI（按图像尺寸还原；半径按写入时的宽度归一化）。
	/// 当前 ROI 不是扇环或无数据时返回 false。
	/// </summary>
	public bool TryGetDrawAnnulus(uint imgWidth, uint imgHeight, out Annulus roi)
	{
		roi = null;
		if (imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (!TryReadRoiBinary(out byte[] data) || data.Length < Marshal.SizeOf(typeof(RoiAnnulus)) || data[0] != (byte)RoiType.ROI_TYPE_ANNULUS)
		{
			return false;
		}
		RoiAnnulus annulus = ToStructure<RoiAnnulus>(data);
		roi = new Annulus
		{
			CenterPoint = new PointF { X = annulus.stCenterPoint.fX * imgWidth, Y = annulus.stCenterPoint.fY * imgHeight },
			InnerRadius = annulus.fInnerRadius * imgWidth,
			OuterRadius = annulus.fOuterRadius * imgWidth,
			StartAngle = annulus.fStartAngle,
			AngleExtend = annulus.fEndAngle - annulus.fStartAngle
		};
		return true;
	}

	/// <summary>
	/// 读取参数里绘制的多边形 ROI（按图像尺寸还原）。
	/// 当前 ROI 不是多边形或无数据时返回 false。
	/// </summary>
	public bool TryGetDrawPolygon(uint imgWidth, uint imgHeight, out Polygon roi)
	{
		roi = null;
		if (imgWidth == 0 || imgHeight == 0)
		{
			throw new SevCoreException(-536870911);
		}
		if (!TryReadRoiBinary(out byte[] data) || data.Length < 6 || data[0] != (byte)RoiType.ROI_TYPE_POLYGON)
		{
			return false;
		}
		// 多边形按实际点数截断写入；这里补齐到结构体大小再解析，避免越界读取
		int structureSize = Marshal.SizeOf(typeof(RoiPolygon));
		byte[] padded = new byte[structureSize];
		Array.Copy(data, padded, data.Length);
		RoiPolygon polygon = ToStructure<RoiPolygon>(padded);
		int count = (int)Math.Min(32u, polygon.nVertexNum);
		if (count <= 0 || polygon.stVertexPoints == null)
		{
			return false;
		}
		PointF[] points = new PointF[count];
		for (int i = 0; i < count; i++)
		{
			points[i] = new PointF
			{
				X = polygon.stVertexPoints[i].fX * imgWidth,
				Y = polygon.stVertexPoints[i].fY * imgHeight
			};
		}
		roi = new Polygon { VertexPoints = points };
		return true;
	}

	/// <summary>读取 ROI 参数的原始二进制；不存在或读取失败返回 false。</summary>
	private bool TryReadRoiBinary(out byte[] data)
	{
		data = null;
		int capacity = Marshal.SizeOf(typeof(RoiPolygon));
		IntPtr buffer = Marshal.AllocHGlobal(capacity);
		try
		{
			uint length = 0;
			int code = RefModuParams.GetBinaryData(RoiName, buffer, (uint)capacity, ref length);
			if (code != 0 || length == 0)
			{
				return false;
			}
			data = new byte[length];
			Marshal.Copy(buffer, data, 0, (int)length);
			return true;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}
}
