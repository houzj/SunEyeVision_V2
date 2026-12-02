using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.VisionSdk.Internal.Comm;

[Serializable]
public class MediaProcessDefine
{
	public enum MV_PIXEL_TYPE
	{
		PixelType_Undefined = -1,
		PixelType_Mono8,
		PixelType_Mono10,
		PixelType_Mono12,
		PixelType_Mono10_Packed,
		PixelType_Mono12_Packed,
		PixelType_BayerGR8,
		PixelType_BayerRG8,
		PixelType_BayerGB8,
		PixelType_BayerBG8,
		PixelType_BayerGB10,
		PixelType_BayerGB10_Packed,
		PixelType_BayerBG10,
		PixelType_BayerBG10_Packed,
		PixelType_BayerRG10,
		PixelType_BayerRG10_Packed,
		PixelType_BayerGR10,
		PixelType_BayerGR10_Packed,
		PixelType_BayerGB12,
		PixelType_BayerGB12_Packed,
		PixelType_BayerBG12,
		PixelType_BayerBG12_Packed,
		PixelType_BayerRG12,
		PixelType_BayerRG12_Packed,
		PixelType_BayerGR12,
		PixelType_BayerGR12_Packed,
		PixelType_YUV422_Packed,
		PixelType_YUV422_YUYV_Packed,
		PixelType_RGB24_Packed,
		PixelType_YV12,
		PixelType_RGB8_Packed,
		PixelType_BGR24_Packed,
		PixelType_RGBA8_Packed,
		PixelType_BGRA8_Packed,
		PixelType_Coord3D_ABC32f,
		PixelType_Coord3D_AC32f,
		PixelType_Coord3D_AB32f,
		PixelType_Coord3D_A32f,
		PixelType_Coord3D_C32f,
		PixelType_Coord3D_ABC32,
		PixelType_Coord3D_AC32,
		PixelType_Coord3D_AB32,
		PixelType_Coord3D_A32,
		PixelType_Coord3D_C32,
		PixelType_Coord3D_ABC16,
		PixelType_Mono16
	}

	public enum MV_IMAGE_ROTATION_ANGLE
	{
		ImageRotate_90 = 1,
		ImageRotate_180,
		ImageRotate_270
	}

	public enum MV_IMAGE_FLIP_TYPE
	{
		Flip_Vertical = 1,
		Flip_Horizontal
	}

	public enum MV_IMAGE_TYPE
	{
		ImageType_BMP,
		ImageType_JPG,
		ImageType_TIFF,
		ImageType_PNG
	}

	public enum MV_VIDEO_FORMAT_TYPE
	{
		VFormatType_MP4,
		VFormatType_AVI
	}

	public struct MV_IMG_CONVERT_PARAM
	{
		public MV_PIXEL_TYPE enPixelType;

		public IntPtr pData;

		public uint nDataLen;

		public ushort nWidth;

		public ushort nHeight;

		public MV_IMAGE_TYPE enImageType;

		public IntPtr pImageBuffer;

		public uint nImageLen;

		public uint nBufferSize;

		public uint nJpgQuality;

		public int iMethodValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		private uint[] nReserved;
	}

	public struct MV_IMG_SAVE_TO_FILE_PARAM
	{
		public MV_PIXEL_TYPE enPixelType;

		public IntPtr pData;

		public uint nDataLen;

		public ushort nWidth;

		public ushort nHeight;

		public MV_IMAGE_TYPE enImageType;

		public uint nQuality;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] pImagePath;

		public int iMethodValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_WHITE_BALANCE_PARAM
	{
		public ushort r_gain;

		public ushort g_gain;

		public ushort b_gain;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public ushort[] nReserved;
	}

	public struct MV_RECORD_PARAM
	{
		public MV_PIXEL_TYPE enPixelType;

		public ushort nWidth;

		public ushort nHeight;

		public float fFrameRate;

		public uint nBitRate;

		public MV_VIDEO_FORMAT_TYPE enVFmtType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strFilePath;
	}

	public struct MV_PIXEL_CONVERT_PARAM
	{
		public ushort nWidth;

		public ushort nHeight;

		public MV_PIXEL_TYPE enSrcPixelType;

		public IntPtr pSrcData;

		public uint nSrcDataLen;

		public MV_PIXEL_TYPE enDstPixelType;

		public IntPtr pDstBuffer;

		public uint nDstLen;

		public uint nDstBufferSize;

		public int iMethodValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_SCALING_PARAM
	{
		public uint nSrcWidth;

		public uint nSrcHeight;

		public IntPtr pSrcBuf;

		public uint nSrcBufLen;

		public uint nDstWidth;

		public uint nDstHeight;

		public IntPtr pDstBuf;

		public uint nDstBufLen;

		public uint nDstBufSize;

		public MV_PIXEL_TYPE enPixelType;

		public int iMethodValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public uint[] nReserved;
	}

	public struct MV_CLIP_PARAM
	{
		public uint nSrcWidth;

		public uint nSrcHeight;

		public MV_PIXEL_TYPE enPixelType;

		public IntPtr pSrcBuf;

		public uint nSrcBufLen;

		public uint nClipX;

		public uint nClipY;

		public uint nClipWidth;

		public uint nClipHeight;

		public IntPtr pDstBuf;

		public uint nDstBufLen;

		public uint nDstBufSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_ROTATE_PARAM
	{
		public MV_PIXEL_TYPE enPixelType;

		public uint nWidth;

		public uint nHeight;

		public uint nSrcStep;

		public IntPtr pSrcBuf;

		public uint nSrcBufLen;

		public uint nDstStep;

		public IntPtr pDstBuf;

		public uint nDstBufLen;

		public uint nDstBufSize;

		public MV_IMAGE_ROTATION_ANGLE enRotationAngle;

		public uint nKernelSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_FLIP_PARAM
	{
		public MV_PIXEL_TYPE enPixelType;

		public uint nWidth;

		public uint nHeight;

		public uint nSrcStep;

		public IntPtr pSrcBuf;

		public uint nSrcBufLen;

		public uint nDstStep;

		public IntPtr pDstBuf;

		public uint nDstBufLen;

		public uint nDstBufSize;

		public MV_IMAGE_FLIP_TYPE enFlipType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_DECODE_PARAM
	{
		public IntPtr pImageBuf;

		public uint nImageLen;

		public MV_IMAGE_TYPE enImageType;

		public uint nWidth;

		public uint nHeight;

		public IntPtr pDstBuf;

		public uint nDstBufSize;

		public uint nDstBufLen;

		public MV_PIXEL_TYPE enDstPixelType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_DECODE_FROM_FILE_PARAM
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] pImagePath;

		public uint nWidth;

		public uint nHeight;

		public IntPtr pDstBuf;

		public uint nDstBufSize;

		public uint nDstBufLen;

		public MV_PIXEL_TYPE enDstPixelType;

		public MV_IMAGE_TYPE enDstImgType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public uint[] nReserved;
	}

	public struct GET_INFO_PARAM
	{
		public IntPtr pImageBuf;

		public uint nImageLen;

		public MV_IMAGE_TYPE enImageType;

		public uint nWidth;

		public uint nHeight;

		public uint nBPP;

		public uint nPitch;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public enum MV_POINT_CLOUD_FILE_TYPE
	{
		PointCloudFile_PLY,
		PointCloudFile_CSV,
		PointCloudFile_OBJ
	}

	public struct MV_POINT_CLOUD_DATA
	{
		public ushort nWidth;

		public MV_PIXEL_TYPE enSrcPixelType;

		public IntPtr pSrcData;

		public uint nSrcDataLen;

		public IntPtr pDstBuf;

		public uint nDstBufSize;

		public uint nDstBufLen;

		public MV_POINT_CLOUD_FILE_TYPE enPointCloudFileType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_POINT_CLOUD_DATA_EX
	{
		public uint nLinePntNum;

		public uint nLineNum;

		public MV_PIXEL_TYPE enSrcPixelType;

		public IntPtr pSrcData;

		public uint nSrcDataLen;

		public IntPtr pDstBuf;

		public uint nDstBufSize;

		public uint nDstBufLen;

		public MV_POINT_CLOUD_FILE_TYPE enPointCloudFileType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public struct MV_JPEG_ENCODE_PARAM
	{
		public MV_PIXEL_TYPE enSrcPixelType;

		public IntPtr pSrcData;

		public uint nSrcDataLen;

		public ushort nWidth;

		public ushort nHeight;

		public uint nQuality;

		public uint nMethodValue;

		public IntPtr pPvtData;

		public uint nPvtDataLen;

		public IntPtr pDstData;

		public uint nDstDataLen;

		public uint nDstDataSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public uint[] nReserved;
	}

	public struct MV_JPEG_DECODE_PARAM
	{
		public IntPtr pSrcData;

		public uint nSrcDataLen;

		public MV_PIXEL_TYPE enDstPixelType;

		public uint nWidth;

		public uint nHeight;

		public IntPtr pDstData;

		public uint nDstDataLen;

		public uint nDstDataSize;

		public IntPtr pPvtData;

		public uint nPvtDataLen;

		public uint nPvtDataSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public uint[] nReserved;
	}

	public const uint MV_MP_OK = 0u;

	public const uint MV_MP_E_HANDLE = 2147483648u;

	public const uint MV_MP_E_SUPPORT = 2147483649u;

	public const uint MV_MP_E_OVERFLOW = 2147483650u;

	public const uint MV_MP_E_CALLORDER = 2147483651u;

	public const uint MV_MP_E_PARA = 2147483652u;

	public const uint MV_MP_E_RESOURCE = 2147483654u;

	public const uint MV_MP_E_LOAD_LIBRARY = 2147483660u;

	public const uint MV_MP_E_OTHER = 2147483903u;
}
