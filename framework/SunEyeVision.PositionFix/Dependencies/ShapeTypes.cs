using System;
using System.Collections.Generic;

// ============================================================================
// 依赖类型：CMvdShape 形状类族（骨架）
//
// 来源：docs/07-工具逆向/位置修正-原厂伪代码-20261215/MVDPositionFix.Net.decompiled.cs
// 仅声明原厂调用点实际读写的成员，成员名与签名逐字照原厂：
//   ShapeType / Angle / CenterX / CenterY / Width / Height / Center /
//   InnerRadius / OuterRadius / StartAngle / AngleRange / Radius /
//   VertexNum / GetVertex / AddVertex / PointsNum / PointsList / AddPoint
// 原厂形状类的其余成员未在本反编译产物中出现 —— 见 README「停手补证项」。
// ============================================================================

namespace VisionDesigner.PositionFix;

/// <summary>
/// 原厂 CMvdShape：形状基类，携带 ShapeType（decompiled.cs:377/169）。
/// </summary>
[Serializable]
public class CMvdShape
{
	public MVD_SHAPE_TYPE ShapeType { get; set; }
}

[Serializable]
public class CMvdRectangleF : CMvdShape
{
	public float Angle { get; set; }

	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public float Height { get; set; }

	public float Width { get; set; }

	public CMvdRectangleF(float fCenterX, float fCenterY, float fWidth, float fHeight)
	{
		ShapeType = MVD_SHAPE_TYPE.MvdShapeRectangle;
		CenterX = fCenterX;
		CenterY = fCenterY;
		Width = fWidth;
		Height = fHeight;
		Angle = 0f;
	}
}

[Serializable]
public class CMvdAnnularSectorF : CMvdShape
{
	public MVD_POINT_F Center { get; set; }

	public float InnerRadius { get; set; }

	public float OuterRadius { get; set; }

	public float StartAngle { get; set; }

	public float AngleRange { get; set; }

	public CMvdAnnularSectorF(MVD_POINT_F stCenter, float fInnerRadius, float fOuterRadius, float fStartAngle, float fAngleExtend)
	{
		ShapeType = MVD_SHAPE_TYPE.MvdShapeAnnularSector;
		Center = stCenter;
		InnerRadius = fInnerRadius;
		OuterRadius = fOuterRadius;
		StartAngle = fStartAngle;
		AngleRange = fAngleExtend;
	}
}

[Serializable]
public class CMvdPolygonF : CMvdShape
{
	private List<MVD_POINT_F> m_stVertexPoints = new List<MVD_POINT_F>();

	public int VertexNum => m_stVertexPoints.Count;

	public MVD_POINT_F GetVertex(int nIndex)
	{
		return m_stVertexPoints[nIndex];
	}

	public void AddVertex(float fX, float fY)
	{
		m_stVertexPoints.Add(new MVD_POINT_F(fX, fY));
	}

	public CMvdPolygonF()
	{
		ShapeType = MVD_SHAPE_TYPE.MvdShapePolygon;
	}
}

[Serializable]
public class CMvdCircleF : CMvdShape
{
	public MVD_POINT_F Center { get; set; }

	public float Radius { get; set; }

	public CMvdCircleF(MVD_POINT_F stCenter, float fRadius)
	{
		ShapeType = MVD_SHAPE_TYPE.MvdShapeCircle;
		Center = stCenter;
		Radius = fRadius;
	}
}

[Serializable]
public class CMvdPointSetF : CMvdShape
{
	public List<MVD_POINT_F> PointsList { get; private set; } = new List<MVD_POINT_F>();

	public int PointsNum => PointsList.Count;

	public void AddPoint(float fX, float fY)
	{
		PointsList.Add(new MVD_POINT_F(fX, fY));
	}

	public CMvdPointSetF()
	{
		ShapeType = MVD_SHAPE_TYPE.MvdShapePointSet;
	}
}
