using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security.Permissions;
using MVD.InnerTool;
using MVD.Internal.Comm;

[assembly: CompilationRelaxations(8)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: TargetFramework(".NETFramework,Version=v4.0", FrameworkDisplayName = ".NET Framework 4")]
[assembly: AssemblyTitle("MVDImageFixture.Net(B2025/04/14 14:07:35)")]
[assembly: AssemblyDescription("ImageFixture module in the VisionDesigner namespace")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("MVDImageFixture.Net")]
[assembly: AssemblyCopyright("Copyright © 2019")]
[assembly: AssemblyTrademark("MVDImageFixture.Net")]
[assembly: ComVisible(false)]
[assembly: Guid("497cc887-1439-4001-b847-dabd55df170b")]
[assembly: AssemblyFileVersion("4.4.1.3(1516146)")]
[assembly: AssemblyVersion("4.2.1.4")]
namespace VisionDesigner.ImageFixture;

/// <summary>
/// Image Fix Mode
/// </summary>
[Serializable]
public enum MVD_IMGFIX_MODE
{
	/// <summary>
	/// Do not make fixture
	/// </summary>
	MVD_IMGFIX_MODE_NONE = 1,
	/// <summary>
	/// Fixture horizontally
	/// </summary>
	MVD_IMGFIX_MODE_HORI,
	/// <summary>
	/// Fixture vertically
	/// </summary>
	MVD_IMGFIX_MODE_VERT,
	/// <summary>
	/// Fixture both horizontally and vertically
	/// </summary>
	MVD_IMGFIX_MODE_HV,
	/// <summary>
	/// Angle fixture both horizontally and vertically
	/// </summary>
	MVD_IMGFIX_MODE_HVA,
	/// <summary>
	///  Angle fixture both horizontally and vertically, support scale
	/// </summary>
	MVD_IMGFIX_MODE_HVAS
}
/// <summary>
/// fiducial pose point info with 'float' type
/// </summary>
[Serializable]
public struct MVD_FIDUCIAL_POINT_F(MVD_POINT_F stPosition, float fAngle)
{
	public MVD_POINT_F stPosition = stPosition;

	public float fAngle = fAngle;
}
/// <summary>
/// Class for describing ImageFixture Basic Param
/// </summary>
[Serializable]
public class CImageFixtureBasicParam
{
	/// <summary>
	/// the posion of the basis point
	/// </summary>
	public MVD_FIDUCIAL_POINT_F BasePoint { get; set; }

	/// <summary>
	/// the running point
	/// </summary>
	public MVD_FIDUCIAL_POINT_F RunningPoint { get; set; }

	/// <summary>
	/// Fixture mode
	/// </summary>
	public MVD_IMGFIX_MODE FixMode { get; set; }

	/// <summary>
	/// CImageFixtureBasicParam constructor
	/// </summary>
	public CImageFixtureBasicParam()
	{
		Init();
	}

	private void Init()
	{
		FixMode = MVD_IMGFIX_MODE.MVD_IMGFIX_MODE_HVA;
		BasePoint = default;
		RunningPoint = default;
	}
}
/// <summary>
/// Class for describing ImageFixture Result
/// </summary>
[Serializable]
public class CImageFixtureResult
{
	/// <summary>
	/// the mean grey level
	/// </summary>
	public CMvdImage OutputImage { get; internal set; }

	/// <summary>
	/// ch: 输出是否有效标志 | en: Whether the output is valid.
	/// </summary>
	public int Status { get; internal set; }

	/// <summary>
	/// CImageFixtureResult constructor
	/// </summary>
	public CImageFixtureResult()
	{
	}
}
/// <summary>
/// Class for CImageFixtureTool
/// </summary>
[Serializable]
public class CImageFixtureTool : IDisposable
{
	private CMvdImage m_stInputImage;

	private CMvdImage m_stDeSerInputImage;

	private bool m_bDeSerializeFlag;

	private CImageFixtureResult m_stResult;

	private MvdAlgorithm m_stAlgorithm;

	private bool m_bRunStatus;

	private bool _IsDisposed;

	private CImageFixtureBasicParam m_stBasicParam;

	[NonSerialized]
	private SerializationInfo m_info;

	/// <summary>
	/// input image to process
	/// </summary>
	public CMvdImage InputImage
	{
		get
		{
			return m_stInputImage;
		}
		set
		{
			if (m_stInputImage != value && m_bDeSerializeFlag && m_stDeSerInputImage != null)
			{
				m_stDeSerInputImage.Dispose();
				m_stDeSerInputImage = null;
			}
			m_stInputImage = value;
		}
	}

	/// <summary>
	/// BasicParam
	/// </summary>
	public CImageFixtureBasicParam BasicParam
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
	public CImageFixtureResult Result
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
	/// CImageFixtureTool Constructor
	/// </summary>
	public CImageFixtureTool()
	{
		Init();
	}

	~CImageFixtureTool()
	{
		Dispose(bDisposeStatus: false);
	}

	/// <summary>
	/// 序列化时调用，外部不允许调用
	/// </summary>
	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("BasicParam", m_stBasicParam, typeof(CImageFixtureBasicParam));
		info.AddValue("InputImage", m_stInputImage, typeof(CMvdImage));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	protected CImageFixtureTool(SerializationInfo info, StreamingContext context)
	{
		m_info = info;
	}

	/// <summary>
	/// 反序列化时调用，外部不允许调用
	/// </summary>
	public void OnDeserialization(object sender)
	{
		Init();
		m_stBasicParam = (CImageFixtureBasicParam)m_info.GetValue("BasicParam", typeof(CImageFixtureBasicParam));
		m_stDeSerInputImage = (CMvdImage)m_info.GetValue("InputImage", typeof(CMvdImage));
		InputImage = m_stDeSerInputImage;
		m_bDeSerializeFlag = true;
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
	public void Run()
	{
		m_bRunStatus = false;
		BuildPreCondition();
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		GCHandle gCHandle = GCHandle.Alloc(InputImage.GetImageData(0).arrDataBytes, GCHandleType.Pinned);
		GCHandle gCHandle2 = default;
		bool flag = false;
		try
		{
			MVD_IMAGE stAlgImage = new MVD_IMAGE();
			CMvdInnerTool.ImageObjToAlgImage(m_stInputImage, ref stAlgImage);
			if (m_stResult.OutputImage == null)
			{
				m_stResult.OutputImage = new CMvdImage();
				m_stResult.OutputImage.InitImage(m_stInputImage.Width, m_stInputImage.Height, m_stInputImage.PixelFormat);
			}
			if (m_stResult.OutputImage.Width != m_stInputImage.Width || m_stResult.OutputImage.Height != m_stInputImage.Height || m_stResult.OutputImage.PixelFormat != m_stInputImage.PixelFormat)
			{
				m_stResult.OutputImage.InitImage(m_stInputImage.Width, m_stInputImage.Height, m_stInputImage.PixelFormat);
			}
			MVD_IMAGEFIX_INPUT mVD_IMAGEFIX_INPUT = default;
			MVD_IMAGEFIX_OUTPUT mVD_IMAGEFIX_OUTPUT = default;
			mVD_IMAGEFIX_INPUT.image_init = stAlgImage;
			mVD_IMAGEFIX_INPUT.basis_init.stPosition = m_stBasicParam.BasePoint.stPosition;
			mVD_IMAGEFIX_INPUT.basis_init.fAngle = m_stBasicParam.BasePoint.fAngle;
			mVD_IMAGEFIX_INPUT.basis_run.stPosition = m_stBasicParam.RunningPoint.stPosition;
			mVD_IMAGEFIX_INPUT.basis_run.fAngle = m_stBasicParam.RunningPoint.fAngle;
			mVD_IMAGEFIX_INPUT.fixture_mode = Convert.ToInt32(m_stBasicParam.FixMode);
			MVD_IMAGE stAlgImage2 = new MVD_IMAGE();
			CMvdInnerTool.ImageObjToAlgImage(m_stResult.OutputImage, ref stAlgImage2);
			mVD_IMAGEFIX_OUTPUT.out_image = stAlgImage2;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)mVD_IMAGEFIX_INPUT));
			intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf((object)mVD_IMAGEFIX_OUTPUT));
			Marshal.StructureToPtr((object)mVD_IMAGEFIX_INPUT, intPtr, false);
			Marshal.StructureToPtr((object)mVD_IMAGEFIX_OUTPUT, intPtr2, false);
			m_stAlgorithm.MVD_Algorithm_Process_NET(Convert.ToUInt32(MVD_ALGORITHM_PROCESS_TYPES.MVD_ALG_ALIGN_PRC_IMAGE_FIX), intPtr, intPtr2);
			mVD_IMAGEFIX_OUTPUT = (MVD_IMAGEFIX_OUTPUT)Marshal.PtrToStructure(intPtr2, typeof(MVD_IMAGEFIX_OUTPUT));
			m_stResult.Status = mVD_IMAGEFIX_OUTPUT.status;
			m_bRunStatus = true;
		}
		finally
		{
			gCHandle.Free();
			if (flag)
			{
				gCHandle2.Free();
				flag = false;
			}
			Marshal.FreeHGlobal(intPtr);
			Marshal.FreeHGlobal(intPtr2);
		}
	}

	/// <summary>
	/// 获取运行时间
	/// </summary>
	public double GetAlgRunTime()
	{
		return m_stAlgorithm.MVD_Algorithm_GetAlgorithmRunTime_NET();
	}

	private void Init()
	{
		m_bRunStatus = false;
		m_stInputImage = null;
		m_stAlgorithm = new MvdAlgorithm(Convert.ToUInt32(MVD_ALGORITHM_TOOL_TYPES.MVD_ALG_ALIGN_TOOL_IMAGE_FIX));
		m_stBasicParam = new CImageFixtureBasicParam();
		m_stResult = new CImageFixtureResult();
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		m_stAlgorithm = new MvdAlgorithm(Convert.ToUInt32(MVD_ALGORITHM_TOOL_TYPES.MVD_ALG_ALIGN_TOOL_IMAGE_FIX));
		m_stResult = new CImageFixtureResult();
	}

	private void BuildPreCondition()
	{
		if (m_stInputImage == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PRECONDITION, "The input image is required.");
		}
		if (m_stBasicParam == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PRECONDITION, "The basic parameter is required.");
		}
		if (m_stResult == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PRECONDITION);
		}
	}

	protected virtual void Dispose(bool bDisposeStatus)
	{
		if (!_IsDisposed)
		{
			if (m_stAlgorithm != null)
			{
				m_stAlgorithm.Dispose();
				m_stAlgorithm = null;
			}
			if (m_stResult != null && m_stResult.OutputImage != null)
			{
				m_stResult.OutputImage.Dispose();
				m_stResult.OutputImage = null;
			}
			if (m_stDeSerInputImage != null)
			{
				m_stDeSerInputImage.Dispose();
				m_stDeSerInputImage = null;
			}
			_IsDisposed = true;
		}
	}
}
