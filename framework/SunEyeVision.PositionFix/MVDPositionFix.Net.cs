using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

// ============================================================================
// 原厂 MVDPositionFix.Net.dll 托管类骨架逐字迁移
// 蓝本：docs/07-工具逆向/位置修正-原厂伪代码-20261215/MVDPositionFix.Net.decompiled.cs
// 行内注释中的「原厂 ...:NNN」均指该蓝本文件行号。
//
// 唯一有意偏差（迁移任务要求）：m_pPositionFixArith 字段类型改为 IMvdAlgorithm
// 接口，并新增 PositionFixArith 注入属性；原厂为 new MvdAlgorithm(...)。
// 调用链、方法名/签名、字段名、枚举值、Run() 的 switch 分发、五种 Fix 的
// 「填 INPUT → MVD_Algorithm_Process_NET → 读 OUTPUT → 写 Result」结构均照原样。
// ============================================================================

namespace VisionDesigner.PositionFix;

/// <summary>
/// Position Fix Mode
/// </summary>
// 原厂 MVDPositionFix.Net.decompiled.cs:31-61
[Serializable]
public enum MVD_POSFIX_MODE
{
	/// <summary>
	/// Do not make fixture
	/// </summary>
	MVD_POSFIX_MODE_NONE = 1,
	/// <summary>
	/// Fixture horizontally
	/// </summary>
	MVD_POSFIX_MODE_HORI,
	/// <summary>
	/// Fixture vertically
	/// </summary>
	MVD_POSFIX_MODE_VERT,
	/// <summary>
	/// Fixture both horizontally and vertically
	/// </summary>
	MVD_POSFIX_MODE_HV,
	/// <summary>
	/// Angle fixture both horizontally and vertically
	/// </summary>
	MVD_POSFIX_MODE_HVA,
	/// <summary>
	/// Angle fixture both horizontally and vertically, supported scale
	/// </summary>
	MVD_POSFIX_MODE_HVAS
}

/// <summary>
/// fiducial pose point info with 'float' type
/// </summary>
// 原厂 MVDPositionFix.Net.decompiled.cs:62-91
[Serializable]
public struct MVD_FIDUCIAL_POINT_F
{
	public MVD_POINT_F stPosition;

	public float fAngle;

	public float fScaleX;

	public float fScaleY;

	// 注意：原厂本结构体（位置修正专用）只有 4 个字段、两参构造的 scale 默认为 0f；
	// 与 MVDCore.Net 中的同名结构体（含 nReserved[6]、scale 默认 1f）不同，此处照原厂本文件。
	public MVD_FIDUCIAL_POINT_F(MVD_POINT_F point, float angle)
	{
		stPosition = point;
		fAngle = angle;
		fScaleX = 0f;
		fScaleY = 0f;
	}

	public MVD_FIDUCIAL_POINT_F(MVD_POINT_F point, float angle, float scaleX, float scaleY)
	{
		stPosition = point;
		fAngle = angle;
		fScaleX = scaleX;
		fScaleY = scaleY;
	}
}

/// <summary>
/// Class for describing PositionFix Basic Param
/// </summary>
// 原厂 MVDPositionFix.Net.decompiled.cs:92-139
[Serializable]
public class CPositionFixBasicParam
{
	/// <summary>
	/// the dependent background image size
	/// </summary>
	public MVD_SIZE_I RunImageSize { get; set; }

	/// <summary>
	/// the posion of the basis point
	/// </summary>
	public MVD_FIDUCIAL_POINT_F BasePoint { get; set; }

	/// <summary>
	/// the running point
	/// </summary>
	public MVD_FIDUCIAL_POINT_F RunningPoint { get; set; }

	/// <summary>
	/// the mode to finishing fixture
	/// </summary>
	public MVD_POSFIX_MODE FixMode { get; set; }

	/// <summary>
	/// the pre-fixed shape properties. Default value is null.
	/// </summary>
	public CMvdShape InitialShape { get; set; }

	/// <summary>
	/// CPositionFixBasicParam constructor
	/// </summary>
	public CPositionFixBasicParam()
	{
		Init();
	}

	// 原厂 MVDPositionFix.Net.decompiled.cs:131-138（默认 FixMode = HVA）
	private void Init()
	{
		FixMode = MVD_POSFIX_MODE.MVD_POSFIX_MODE_HVA;
		RunImageSize = default;
		BasePoint = default;
		RunningPoint = default;
		InitialShape = null;
	}
}

/// <summary>
/// Class for describing PositionFix Result
/// </summary>
// 原厂 MVDPositionFix.Net.decompiled.cs:140-228
[Serializable]
public class CPositionFixResult
{
	internal MVDALIGN_POINT_FIX_OUTPUT m_stPointOutput;

	internal MVDALIGN_BOX_FIX_OUTPUT m_stBoxOutput;

	internal MVDALIGN_ANNULUS_FIX_OUTPUT m_stAnnulusOutput;

	internal MVDALIGN_POLYGON_FIX_OUTPUT m_stPolygonOutput;

	internal MVDALIGN_ARC_FIX_OUTPUT m_stArcOutput;

	internal CMvdShape m_CorrectedShape;

	internal int m_nStatus;

	internal MVD_SHAPE_TYPE m_nShapeType;

	/// <summary>
	/// the fixed shape properties. Default value is null.
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:165-215（按 m_nShapeType 分发）
	public CMvdShape CorrectedShape
	{
		get
		{
			switch (m_nShapeType)
			{
			case MVD_SHAPE_TYPE.MvdShapeRectangle:
			{
				CMvdRectangleF cMvdRectangleF = new CMvdRectangleF(m_stBoxOutput.out_box.fCenterX, m_stBoxOutput.out_box.fCenterY, m_stBoxOutput.out_box.fWidth, m_stBoxOutput.out_box.fHeight);
				cMvdRectangleF.Angle = m_stBoxOutput.out_box.fAngle;
				m_CorrectedShape = cMvdRectangleF;
				break;
			}
			case MVD_SHAPE_TYPE.MvdShapeAnnularSector:
			{
				MVD_POINT_F stCenter2 = default;
				stCenter2.fX = m_stAnnulusOutput.out_annulus.stCenter.fX;
				stCenter2.fY = m_stAnnulusOutput.out_annulus.stCenter.fY;
				CMvdAnnularSectorF correctedShape2 = new CMvdAnnularSectorF(stCenter2, m_stAnnulusOutput.out_annulus.fInnerRadius, m_stAnnulusOutput.out_annulus.fOuterRadius, m_stAnnulusOutput.out_annulus.fStartAngle, m_stAnnulusOutput.out_annulus.fAngleExtend);
				m_CorrectedShape = correctedShape2;
				break;
			}
			case MVD_SHAPE_TYPE.MvdShapePolygon:
			{
				CMvdPolygonF cMvdPolygonF = new CMvdPolygonF();
				for (int i = 0; i < m_stPolygonOutput.out_polygon.nVertexNum; i++)
				{
					IntPtr ptr = new IntPtr(m_stPolygonOutput.out_polygon.ptrVertexPoints.ToInt64() + i * Marshal.SizeOf((object)default(MVD_POINT_F)));
					MVD_POINT_F mVD_POINT_F = (MVD_POINT_F)Marshal.PtrToStructure(ptr, typeof(MVD_POINT_F));
					cMvdPolygonF.AddVertex(mVD_POINT_F.fX, mVD_POINT_F.fY);
				}
				m_CorrectedShape = cMvdPolygonF;
				break;
			}
			case MVD_SHAPE_TYPE.MvdShapeCircle:
			{
				MVD_POINT_F stCenter = default;
				stCenter.fX = m_stArcOutput.out_arc.stCenter.fX;
				stCenter.fY = m_stArcOutput.out_arc.stCenter.fY;
				CMvdCircleF correctedShape = new CMvdCircleF(stCenter, m_stArcOutput.out_arc.radius);
				m_CorrectedShape = correctedShape;
				break;
			}
			default:
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_SUPPORT, "MVD_SHAPE_TYPE IS OUT OF RANGE.");
			case MVD_SHAPE_TYPE.MvdShapePointSet:
				break;
			}
			return m_CorrectedShape;
		}
	}

	/// <summary>
	/// ch: 输出是否有效标志 | en: Whether the output is valid. Default value is false.
	/// </summary>
	public int Status => m_nStatus;

	/// <summary>
	/// CPositionFixResult constructor
	/// </summary>
	public CPositionFixResult()
	{
	}
}

/// <summary>
/// Class for CPositionFixTool
/// </summary>
// 原厂 MVDPositionFix.Net.decompiled.cs:229-651
[Serializable]
public class CPositionFixTool : IDisposable, ISerializable, IDeserializationCallback
{
	private CPositionFixResult m_stResult = new CPositionFixResult();

	// 原厂 MVDPositionFix.Net.decompiled.cs:237 为
	//   private MvdAlgorithm m_pPositionFixArith = new MvdAlgorithm(Convert.ToUInt32(MVD_ALGORITHM_TOOL_TYPES.MVD_ALG_ALIGN_TOOL_POSITION_FIX));
	// 此处仅把字段类型改为注入接口 IMvdAlgorithm，初始化表达式逐字保留。
	private IMvdAlgorithm m_pPositionFixArith = new MvdAlgorithm(Convert.ToUInt32(MVD_ALGORITHM_TOOL_TYPES.MVD_ALG_ALIGN_TOOL_POSITION_FIX));

	private bool m_bRunStatus;

	private bool _IsDisposed;

	// 原厂 MVDPositionFix.Net.decompiled.cs:243-281
	private IntPtr m_pstAlgorPointInPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_POINT_FIX_INPUT)));

	private IntPtr m_pstAlgorPointOutPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_POINT_FIX_OUTPUT)));

	private MVDALIGN_POINT_FIX_INPUT m_stAlgorPointInput = default;

	private MVDALIGN_POINT_FIX_OUTPUT m_stAlgorPointOutput = default;

	private IntPtr m_pstAlgorBoxInPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_BOX_FIX_INPUT)));

	private IntPtr m_pstAlgorBoxOutPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_BOX_FIX_OUTPUT)));

	private MVDALIGN_BOX_FIX_INPUT m_stAlgorBoxInput = default;

	private MVDALIGN_BOX_FIX_OUTPUT m_stAlgorBoxOutput = default;

	private IntPtr m_pstAlgorAnnulusInPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_ANNULUS_FIX_INPUT)));

	private IntPtr m_pstAlgorAnnulusOutPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_ANNULUS_FIX_OUTPUT)));

	private MVDALIGN_ANNULUS_FIX_INPUT m_stAlgorAnnulusInput = default;

	private MVDALIGN_ANNULUS_FIX_OUTPUT m_stAlgorAnnulusOutput = default;

	private IntPtr m_pstAlgorCircleInPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_ARC_FIX_INPUT)));

	private IntPtr m_pstAlgorCircleOutPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_ARC_FIX_OUTPUT)));

	private MVDALIGN_ARC_FIX_INPUT m_stAlgorCircleInput = default;

	private MVDALIGN_ARC_FIX_OUTPUT m_stAlgorCircleOutput = default;

	private IntPtr m_pstAlgorPolygonInPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_POLYGON_FIX_INPUT)));

	private IntPtr m_pstAlgorPolygonOutPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVDALIGN_POLYGON_FIX_OUTPUT)));

	private MVDALIGN_POLYGON_FIX_INPUT m_stAlgorPolygonInput = default;

	private MVDALIGN_POLYGON_FIX_OUTPUT m_stAlgorPolygonOutput = default;

	private MVD_POINT_F[] m_stBoxArr;

	private int m_nBoxArraySize;

	[NonSerialized]
	private SerializationInfo m_info;

	private CPositionFixBasicParam m_stBasicParam = new CPositionFixBasicParam();

	/// <summary>
	/// 算法实例注入点（native 变换队员实现 IMvdAlgorithm 后设置此处）。
	/// 原厂无此属性，本属性为迁移任务要求的注入缝，见 README。
	/// </summary>
	public IMvdAlgorithm PositionFixArith
	{
		get
		{
			return m_pPositionFixArith;
		}
		set
		{
			m_pPositionFixArith = value;
		}
	}

	/// <summary>
	/// BasicParam
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:292-305
	public CPositionFixBasicParam BasicParam
	{
		get
		{
			return m_stBasicParam;
		}
		set
		{
			m_stBasicParam = value;
		}
	}

	/// <summary>
	/// Result
	/// </summary>
	public CPositionFixResult Result
	{
		get
		{
			if (m_bRunStatus)
			{
				return m_stResult;
			}
			return null;
		}
	}

	/// <summary>
	/// CPositionFixTool Constructor.
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:322-328
	public CPositionFixTool()
	{
		Init();
	}

	/// <summary>
	/// 终结器
	/// </summary>
	~CPositionFixTool()
	{
		Dispose(bDisposeStatus: false);
	}

	/// <summary>
	/// 序列化时调用，外部不允许调用
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:338-345
	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("BasicParam", m_stBasicParam, typeof(CPositionFixBasicParam));
	}

	// 原厂 MVDPositionFix.Net.decompiled.cs:347-351
	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	protected CPositionFixTool(SerializationInfo info, StreamingContext context)
	{
		m_info = info;
	}

	/// <summary>
	/// 反序列化时调用，外部不允许调用
	/// </summary>
	public void OnDeserialization(object sender)
	{
		m_stBasicParam = (CPositionFixBasicParam)m_info.GetValue("BasicParam", typeof(CPositionFixBasicParam));
	}

	/// <summary>
	/// 释放资源
	/// </summary>
	public void Dispose()
	{
		Dispose(bDisposeStatus: true);
		GC.SuppressFinalize(this);
	}

	/// <summary>
	/// Runs the tool using the current parameter settings.
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:370-402
	public void Run()
	{
		m_bRunStatus = false;
		CheckPreCondition();
		switch (BasicParam.InitialShape.ShapeType)
		{
		case MVD_SHAPE_TYPE.MvdShapeRectangle:
			FixBox();
			m_bRunStatus = true;
			break;
		case MVD_SHAPE_TYPE.MvdShapeAnnularSector:
			FixAnnularSector();
			m_bRunStatus = true;
			break;
		case MVD_SHAPE_TYPE.MvdShapePointSet:
			FixPointSet();
			m_bRunStatus = true;
			break;
		case MVD_SHAPE_TYPE.MvdShapePolygon:
			FixPolygon();
			m_bRunStatus = true;
			break;
		case MVD_SHAPE_TYPE.MvdShapeCircle:
			FixCircle();
			m_bRunStatus = true;
			break;
		default:
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_SUPPORT, "MVD_SHAPE_TYPE IS OUT OF RANGE.");
		}
	}

	/// <summary>
	/// 获取运行时间
	/// </summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:404-410
	public double GetAlgRunTime()
	{
		return m_pPositionFixArith.MVD_Algorithm_GetAlgorithmRunTime_NET();
	}

	// 原厂 MVDPositionFix.Net.decompiled.cs:412-422
	private void CheckPreCondition()
	{
		if (m_stBasicParam == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PRECONDITION, "The Algorithm Basic Param is required.");
		}
		if (m_stBasicParam.InitialShape == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PRECONDITION, "The input CorrectedShape image is required.");
		}
	}

	// 原厂 MVDPositionFix.Net.decompiled.cs:424-426
	private void Init()
	{
	}

	/// <summary>填 INPUT → 调算法 → 读 OUTPUT → 写 Result（box）</summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:428-453
	private void FixBox()
	{
		CMvdRectangleF cMvdRectangleF = BasicParam.InitialShape as CMvdRectangleF;
		m_stAlgorBoxInput.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
		m_stAlgorBoxInput.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
		m_stAlgorBoxInput.basis_init.fScaleX = m_stBasicParam.BasePoint.fScaleX;
		m_stAlgorBoxInput.basis_init.fScaleY = m_stBasicParam.BasePoint.fScaleY;
		m_stAlgorBoxInput.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
		m_stAlgorBoxInput.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
		m_stAlgorBoxInput.basis_run.fScaleX = m_stBasicParam.RunningPoint.fScaleX;
		m_stAlgorBoxInput.basis_run.fScaleY = m_stBasicParam.RunningPoint.fScaleY;
		m_stAlgorBoxInput.run_img_size = m_stBasicParam.RunImageSize;
		m_stAlgorBoxInput.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
		m_stAlgorBoxInput.box_init.fAngle = cMvdRectangleF.Angle;
		m_stAlgorBoxInput.box_init.fCenterX = cMvdRectangleF.CenterX;
		m_stAlgorBoxInput.box_init.fCenterY = cMvdRectangleF.CenterY;
		m_stAlgorBoxInput.box_init.fHeight = cMvdRectangleF.Height;
		m_stAlgorBoxInput.box_init.fWidth = cMvdRectangleF.Width;
		Marshal.StructureToPtr((object)m_stAlgorBoxInput, m_pstAlgorBoxInPtr, false);
		Marshal.StructureToPtr((object)m_stAlgorBoxOutput, m_pstAlgorBoxOutPtr, false);
		m_pPositionFixArith.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_BOX_FIX), m_pstAlgorBoxInPtr, m_pstAlgorBoxOutPtr);
		m_stAlgorBoxOutput = (MVDALIGN_BOX_FIX_OUTPUT)Marshal.PtrToStructure(m_pstAlgorBoxOutPtr, typeof(MVDALIGN_BOX_FIX_OUTPUT));
		m_stResult.m_stBoxOutput = m_stAlgorBoxOutput;
		m_stResult.m_nShapeType = MVD_SHAPE_TYPE.MvdShapeRectangle;
		m_stResult.m_nStatus = m_stAlgorBoxOutput.status;
	}

	/// <summary>填 INPUT → 调算法 → 读 OUTPUT → 写 Result（annular sector）</summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:455-481
	private void FixAnnularSector()
	{
		CMvdAnnularSectorF cMvdAnnularSectorF = BasicParam.InitialShape as CMvdAnnularSectorF;
		m_stAlgorAnnulusInput.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
		m_stAlgorAnnulusInput.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
		m_stAlgorAnnulusInput.basis_init.fScaleX = m_stBasicParam.BasePoint.fScaleX;
		m_stAlgorAnnulusInput.basis_init.fScaleY = m_stBasicParam.BasePoint.fScaleY;
		m_stAlgorAnnulusInput.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
		m_stAlgorAnnulusInput.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
		m_stAlgorAnnulusInput.basis_run.fScaleX = m_stBasicParam.RunningPoint.fScaleX;
		m_stAlgorAnnulusInput.basis_run.fScaleY = m_stBasicParam.RunningPoint.fScaleY;
		m_stAlgorAnnulusInput.run_img_size = m_stBasicParam.RunImageSize;
		m_stAlgorAnnulusInput.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
		m_stAlgorAnnulusInput.annulus_init.stCenter.fX = cMvdAnnularSectorF.Center.fX;
		m_stAlgorAnnulusInput.annulus_init.stCenter.fY = cMvdAnnularSectorF.Center.fY;
		m_stAlgorAnnulusInput.annulus_init.fInnerRadius = cMvdAnnularSectorF.InnerRadius;
		m_stAlgorAnnulusInput.annulus_init.fOuterRadius = cMvdAnnularSectorF.OuterRadius;
		m_stAlgorAnnulusInput.annulus_init.fStartAngle = cMvdAnnularSectorF.StartAngle;
		m_stAlgorAnnulusInput.annulus_init.fAngleExtend = cMvdAnnularSectorF.AngleRange;
		Marshal.StructureToPtr((object)m_stAlgorAnnulusInput, m_pstAlgorAnnulusInPtr, false);
		Marshal.StructureToPtr((object)m_stAlgorAnnulusOutput, m_pstAlgorAnnulusOutPtr, false);
		m_pPositionFixArith.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_ANNULUS_FIX), m_pstAlgorAnnulusInPtr, m_pstAlgorAnnulusOutPtr);
		m_stAlgorAnnulusOutput = (MVDALIGN_ANNULUS_FIX_OUTPUT)Marshal.PtrToStructure(m_pstAlgorAnnulusOutPtr, typeof(MVDALIGN_ANNULUS_FIX_OUTPUT));
		m_stResult.m_stAnnulusOutput = m_stAlgorAnnulusOutput;
		m_stResult.m_nShapeType = MVD_SHAPE_TYPE.MvdShapeAnnularSector;
		m_stResult.m_nStatus = m_stAlgorAnnulusOutput.status;
	}

	/// <summary>填 INPUT → 调算法 → 读 OUTPUT → 写 Result（polygon）</summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:483-517
	private unsafe void FixPolygon()
	{
		if (IntPtr.Zero != m_stAlgorPolygonOutput.out_polygon.ptrVertexPoints)
		{
			Marshal.FreeHGlobal(m_stAlgorPolygonOutput.out_polygon.ptrVertexPoints);
			m_stAlgorPolygonOutput.out_polygon.ptrVertexPoints = IntPtr.Zero;
		}
		CMvdPolygonF cMvdPolygonF = BasicParam.InitialShape as CMvdPolygonF;
		m_stAlgorPolygonInput.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
		m_stAlgorPolygonInput.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
		m_stAlgorPolygonInput.basis_init.fScaleX = m_stBasicParam.BasePoint.fScaleX;
		m_stAlgorPolygonInput.basis_init.fScaleY = m_stBasicParam.BasePoint.fScaleY;
		m_stAlgorPolygonInput.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
		m_stAlgorPolygonInput.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
		m_stAlgorPolygonInput.basis_run.fScaleX = m_stBasicParam.RunningPoint.fScaleX;
		m_stAlgorPolygonInput.basis_run.fScaleY = m_stBasicParam.RunningPoint.fScaleY;
		m_stAlgorPolygonInput.run_img_size = m_stBasicParam.RunImageSize;
		m_stAlgorPolygonInput.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
		int vertexNum = cMvdPolygonF.VertexNum;
		if (vertexNum > m_nBoxArraySize)
		{
			m_stBoxArr = new MVD_POINT_F[vertexNum];
			m_nBoxArraySize = vertexNum;
		}
		fixed (MVD_POINT_F* stBoxArr = m_stBoxArr)
		{
			for (int i = 0; i < vertexNum; i++)
			{
				m_stBoxArr[i].fX = cMvdPolygonF.GetVertex(i).fX;
				m_stBoxArr[i].fY = cMvdPolygonF.GetVertex(i).fY;
			}
			m_stAlgorPolygonInput.polygon_init.nVertexNum = vertexNum;
			m_stAlgorPolygonInput.polygon_init.ptrVertexPoints = (IntPtr)stBoxArr;
		}
		m_stAlgorPolygonOutput.out_polygon.nVertexNum = cMvdPolygonF.VertexNum;
		m_stAlgorPolygonOutput.out_polygon.ptrVertexPoints = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MVD_POINT_F)) * cMvdPolygonF.VertexNum);
		Marshal.StructureToPtr((object)m_stAlgorPolygonInput, m_pstAlgorPolygonInPtr, false);
		Marshal.StructureToPtr((object)m_stAlgorPolygonOutput, m_pstAlgorPolygonOutPtr, false);
		m_pPositionFixArith.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_POLYGON_FIX), m_pstAlgorPolygonInPtr, m_pstAlgorPolygonOutPtr);
		m_stAlgorPolygonOutput = (MVDALIGN_POLYGON_FIX_OUTPUT)Marshal.PtrToStructure(m_pstAlgorPolygonOutPtr, typeof(MVDALIGN_POLYGON_FIX_OUTPUT));
		m_stResult.m_stPolygonOutput = m_stAlgorPolygonOutput;
		m_stResult.m_nShapeType = MVD_SHAPE_TYPE.MvdShapePolygon;
		m_stResult.m_nStatus = m_stAlgorPolygonOutput.status;
	}

	/// <summary>逐点填 INPUT → 调算法 → 读 OUTPUT → 累积写 Result（point set）</summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:528-560
	private void FixPointSet()
	{
		CMvdPointSetF cMvdPointSetF = BasicParam.InitialShape as CMvdPointSetF;
		m_stAlgorPointInput.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
		m_stAlgorPointInput.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
		m_stAlgorPointInput.basis_init.fScaleX = m_stBasicParam.BasePoint.fScaleX;
		m_stAlgorPointInput.basis_init.fScaleY = m_stBasicParam.BasePoint.fScaleY;
		m_stAlgorPointInput.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
		m_stAlgorPointInput.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
		m_stAlgorPointInput.basis_run.fScaleX = m_stBasicParam.RunningPoint.fScaleX;
		m_stAlgorPointInput.basis_run.fScaleY = m_stBasicParam.RunningPoint.fScaleY;
		m_stAlgorPointInput.run_img_size = m_stBasicParam.RunImageSize;
		m_stAlgorPointInput.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
		CMvdPointSetF cMvdPointSetF2 = new CMvdPointSetF();
		cMvdPointSetF2.PointsList.Clear();
		for (int i = 0; i < cMvdPointSetF.PointsNum; i++)
		{
			m_stAlgorPointInput.point_init = cMvdPointSetF.PointsList[i];
			Marshal.StructureToPtr((object)m_stAlgorPointInput, m_pstAlgorPointInPtr, false);
			Marshal.StructureToPtr((object)m_stAlgorPointOutput, m_pstAlgorPointOutPtr, false);
			m_pPositionFixArith.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_POINT_FIX), m_pstAlgorPointInPtr, m_pstAlgorPointOutPtr);
			if (m_stResult == null)
			{
				m_stResult = new CPositionFixResult();
			}
			m_stAlgorPointOutput = (MVDALIGN_POINT_FIX_OUTPUT)Marshal.PtrToStructure(m_pstAlgorPointOutPtr, typeof(MVDALIGN_POINT_FIX_OUTPUT));
			_ = m_stAlgorPointOutput.status;
			cMvdPointSetF2.AddPoint(m_stAlgorPointOutput.out_point.fX, m_stAlgorPointOutput.out_point.fY);
		}
		m_stResult.m_CorrectedShape = cMvdPointSetF2;
		m_stResult.m_nShapeType = MVD_SHAPE_TYPE.MvdShapePointSet;
		m_stResult.m_nStatus = m_stAlgorPointOutput.status;
	}

	/// <summary>填 INPUT → 调算法 → 读 OUTPUT → 写 Result（circle / arc）</summary>
	// 原厂 MVDPositionFix.Net.decompiled.cs:562-587
	private void FixCircle()
	{
		CMvdCircleF cMvdCircleF = BasicParam.InitialShape as CMvdCircleF;
		m_stAlgorCircleInput.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
		m_stAlgorCircleInput.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
		m_stAlgorCircleInput.basis_init.fScaleX = m_stBasicParam.BasePoint.fScaleX;
		m_stAlgorCircleInput.basis_init.fScaleY = m_stBasicParam.BasePoint.fScaleY;
		m_stAlgorCircleInput.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
		m_stAlgorCircleInput.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
		m_stAlgorCircleInput.basis_run.fScaleX = m_stBasicParam.RunningPoint.fScaleX;
		m_stAlgorCircleInput.basis_run.fScaleY = m_stBasicParam.RunningPoint.fScaleY;
		m_stAlgorCircleInput.run_img_size = m_stBasicParam.RunImageSize;
		m_stAlgorCircleInput.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
		m_stAlgorCircleInput.arc_init.stCenter.fX = cMvdCircleF.Center.fX;
		m_stAlgorCircleInput.arc_init.stCenter.fY = cMvdCircleF.Center.fY;
		m_stAlgorCircleInput.arc_init.radius = cMvdCircleF.Radius;
		m_stAlgorCircleInput.arc_init.start_angle = 0f;
		m_stAlgorCircleInput.arc_init.angle_extend = 360f;
		Marshal.StructureToPtr((object)m_stAlgorCircleInput, m_pstAlgorCircleInPtr, false);
		Marshal.StructureToPtr((object)m_stAlgorCircleOutput, m_pstAlgorCircleOutPtr, false);
		m_pPositionFixArith.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_ARC_FIX), m_pstAlgorCircleInPtr, m_pstAlgorCircleOutPtr);
		m_stAlgorCircleOutput = (MVDALIGN_ARC_FIX_OUTPUT)Marshal.PtrToStructure(m_pstAlgorCircleOutPtr, typeof(MVDALIGN_ARC_FIX_OUTPUT));
		m_stResult.m_stArcOutput = m_stAlgorCircleOutput;
		m_stResult.m_nShapeType = MVD_SHAPE_TYPE.MvdShapeCircle;
		m_stResult.m_nStatus = m_stAlgorCircleOutput.status;
	}

	// 原厂 MVDPositionFix.Net.decompiled.cs:589-650
	protected virtual void Dispose(bool bDisposeStatus)
	{
		if (!_IsDisposed)
		{
			if (IntPtr.Zero != m_pstAlgorPointInPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorPointInPtr);
				m_pstAlgorPointInPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorPointOutPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorPointOutPtr);
				m_pstAlgorPointOutPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorBoxInPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorBoxInPtr);
				m_pstAlgorBoxInPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorBoxOutPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorBoxOutPtr);
				m_pstAlgorBoxOutPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorAnnulusInPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorAnnulusInPtr);
				m_pstAlgorAnnulusInPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorAnnulusOutPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorAnnulusOutPtr);
				m_pstAlgorAnnulusOutPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorCircleInPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorCircleInPtr);
				m_pstAlgorCircleInPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorCircleOutPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorCircleOutPtr);
				m_pstAlgorCircleOutPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorPolygonInPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorPolygonInPtr);
				m_pstAlgorPolygonInPtr = IntPtr.Zero;
			}
			if (IntPtr.Zero != m_pstAlgorPolygonOutPtr)
			{
				Marshal.FreeHGlobal(m_pstAlgorPolygonOutPtr);
				m_pstAlgorPolygonOutPtr = IntPtr.Zero;
			}
			if (m_pPositionFixArith != null)
			{
				m_pPositionFixArith.Dispose();
				m_pPositionFixArith = null;
			}
			_IsDisposed = true;
		}
	}
}
