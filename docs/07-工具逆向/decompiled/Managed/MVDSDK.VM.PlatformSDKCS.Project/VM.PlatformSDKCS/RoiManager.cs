using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public class RoiManager
{
	public CModuleParamBase RefModuParams { get; internal set; }

	public string RoiName { get; internal set; }

	public RoiType[] RoiTypeAllowed { get; internal set; }

	public RoiManager()
	{
		RefModuParams = new CModuleParamBase();
		RoiName = "RoiType";
		RoiTypeAllowed = new RoiType[1] { RoiType.ROI_TYPE_BOX };
	}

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

	public void SetDrawRoi()
	{
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_IMAGE))
		{
			RoiBox roiBox = new RoiBox
			{
				bRoiType = 1,
				fCenterX = 0.5f,
				fCenterY = 0.5f,
				fWidth = 1f,
				fHeight = 1f,
				fAngle = 0f
			};
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)roiBox));
			if (IntPtr.Zero == intPtr)
			{
				throw new VmException(-536870910);
			}
			Marshal.StructureToPtr((object)roiBox, intPtr, true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, 2u);
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num != 0)
			{
				throw new VmException(num);
			}
			return;
		}
		throw new VmException(-536869612);
	}

	public void SetDrawRoi(RectBox roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new VmException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_BOX))
		{
			RoiBox roiBox = new RoiBox
			{
				bRoiType = 2,
				fCenterX = roiValue.CenterPoint.X / (float)imgWidth,
				fCenterY = roiValue.CenterPoint.Y / (float)imgHeight,
				fWidth = roiValue.BoxWidth / (float)imgWidth,
				fHeight = roiValue.BoxHeight / (float)imgHeight,
				fAngle = roiValue.Angle
			};
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)roiBox));
			if (IntPtr.Zero == intPtr)
			{
				throw new VmException(-536870910);
			}
			Marshal.StructureToPtr((object)roiBox, intPtr, true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, (uint)Marshal.SizeOf((object)roiBox));
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num != 0)
			{
				throw new VmException(num);
			}
			return;
		}
		throw new VmException(-536869612);
	}

	public void SetDrawRoi(Annulus roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new VmException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_ANNULUS))
		{
			RoiAnnulus roiAnnulus = new RoiAnnulus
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
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)roiAnnulus));
			if (IntPtr.Zero == intPtr)
			{
				throw new VmException(-536870910);
			}
			Marshal.StructureToPtr((object)roiAnnulus, intPtr, true);
			int num = RefModuParams.SetBinaryData(RoiName, intPtr, (uint)Marshal.SizeOf((object)roiAnnulus));
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num != 0)
			{
				throw new VmException(num);
			}
			return;
		}
		throw new VmException(-536869612);
	}

	public void SetDrawRoi(Polygon roiValue, uint imgWidth, uint imgHeight)
	{
		if (roiValue == null || imgWidth == 0 || imgHeight == 0)
		{
			throw new VmException(-536870911);
		}
		if (roiValue.VertexPoints == null)
		{
			throw new VmException(-536870911);
		}
		int num = roiValue.VertexPoints.Length;
		if (num == 0 || 32 < num)
		{
			throw new VmException(-536870911);
		}
		if (RoiTypeAllowed.Contains(RoiType.ROI_TYPE_POLYGON))
		{
			RoiPolygon roiPolygon = default;
			uint num2 = (uint)Marshal.SizeOf((object)roiPolygon);
			roiPolygon.bRoiType = 4;
			roiPolygon.stVertexPoints = new RoiPoint[32];
			for (int i = 0; i < num; i++)
			{
				roiPolygon.stVertexPoints[i].fX = roiValue.VertexPoints[i].X / (float)imgWidth;
				roiPolygon.stVertexPoints[i].fY = roiValue.VertexPoints[i].Y / (float)imgHeight;
			}
			roiPolygon.nVertexNum = (uint)num;
			num2 = (uint)(num2 - (32 - roiPolygon.nVertexNum) * Marshal.SizeOf((object)roiPolygon.stVertexPoints[0]));
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)roiPolygon));
			if (IntPtr.Zero == intPtr)
			{
				throw new VmException(-536870910);
			}
			Marshal.StructureToPtr((object)roiPolygon, intPtr, true);
			int num3 = RefModuParams.SetBinaryData(RoiName, intPtr, num2);
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (num3 != 0)
			{
				throw new VmException(num3);
			}
			return;
		}
		throw new VmException(-536869612);
	}

	public void SetInheritRoi(RectBox roiValue)
	{
		if (roiValue == null)
		{
			throw new VmException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "0");
		if (num != 0)
		{
			throw new VmException(num);
		}
		new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_BOX, new string[5] { "roicenterx", "roicentery", "roiwidth", "roiheight", "roiangle" }).SetInputValue(new List<RectBox> { roiValue });
	}

	public void SetInheritRoi(Annulus roiValue)
	{
		if (roiValue == null)
		{
			throw new VmException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "0");
		if (num != 0)
		{
			throw new VmException(num);
		}
		new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_ANNULUS, new string[6] { "roiAnnulusCenterX", "roiAnnulusCenterY", "roiAnnulusInnerRadius", "roiAnnulusOuterRadius", "roiAnnulusStartAngle", "roiAnnulusAngleExtend" }).SetInputValue(new List<Annulus> { roiValue });
	}

	public void SetMaskImage(ImageBaseData maskImage)
	{
		if (maskImage == null)
		{
			throw new VmException(-536870911);
		}
		int num = RefModuParams.SetParamValue("ROIAreaType", "1");
		if (num != 0)
		{
			throw new VmException(num);
		}
		new InputItem(RefModuParams, InputItem.InputType.INPUT_TYPE_IMAGE, new string[4] { "InMask", "InMaskWidth", "InMaskHeight", "InMaskPixelFormat" }).SetInputValue(maskImage);
	}
}
