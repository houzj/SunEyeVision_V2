using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using SunEyeVision.VisionSdk.Internal.Comm;
using SunEyeVision.VisionSdk.Comm;

namespace SunEyeVision.VisionSdk;

[Serializable]
public class CMvdImage : IDisposable
{
	private const uint MIN_IMAGE_WIDTH = 1u;

	private const uint MAX_IMAGE_WIDTH = 65535u;

	private const uint MIN_IMAGE_HEIGHT = 1u;

	private const uint MAX_IMAGE_HEIGHT = 65535u;

	private const uint MAX_FILE_NAME_LEN = 256u;

	private const uint MVD_CONVERT_PIXEL_FORMAT_MIN_WIDTH = 32u;

	private const uint MVD_CONVERT_PIXEL_FORMAT_MIN_HEIGHT = 32u;

	private bool _IsDisposed;

	[NonSerialized]
	private IntPtr m_pImageHandle;

	private MVD_IMAGE_DATA_INFO_INNER m_pShallowImageData;

	private MVD_IMAGE_DATA_INFO_INNER m_pValidImageData;

	private MVD_IMAGE_DATA_INFO_INNER m_pBackupImageData;

	private MVD_BUFFER_INFO m_pPvtBufferInfo;

	private uint m_nWidth;

	private uint m_nHeight;

	private MVD_PIXEL_FORMAT m_enPixelFormat;

	private byte[][] data = new byte[3][];

	private byte[] byteHead = new byte[Marshal.SizeOf(typeof(HeadCommon))];

	private byte[] byteImageHead = new byte[Marshal.SizeOf(typeof(ImageHeadComm))];

	private IntPtr pHeadComm = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(HeadCommon)));

	private IntPtr pImageHead = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImageHeadComm)));

	public MVD_PIXEL_FORMAT PixelFormat
	{
		get
		{
			if (m_nWidth == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
			}
			return m_enPixelFormat;
		}
		private set
		{
			m_enPixelFormat = value;
		}
	}

	public uint Height
	{
		get
		{
			if (m_nWidth == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
			}
			return m_nHeight;
		}
		private set
		{
			m_nHeight = value;
		}
	}

	public uint Width
	{
		get
		{
			if (m_nWidth == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
			}
			return m_nWidth;
		}
		private set
		{
			m_nWidth = value;
		}
	}

	public bool IsEmpty
	{
		get
		{
			if (m_nWidth == 0)
			{
				return true;
			}
			return false;
		}
	}

	public byte[] PrivateData
	{
		get
		{
			if (IntPtr.Zero == m_pImageHandle || Width == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
			}
			return m_pPvtBufferInfo.bData;
		}
		set
		{
			if (IntPtr.Zero == m_pImageHandle || Width == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
			}
			m_pPvtBufferInfo.bData = value;
			if (value == null)
			{
				m_pPvtBufferInfo.nSize = (m_pPvtBufferInfo.nLen = 0u);
			}
			else
			{
				m_pPvtBufferInfo.nSize = (m_pPvtBufferInfo.nLen = Convert.ToUInt32(value.Length));
			}
		}
	}

	public CMvdImage()
	{
		Init();
	}

	~CMvdImage()
	{
		Dispose(bDisposeStatus: false);
	}

	private CMvdImage(CMvdImage refCMVDImageNet)
	{
		if (this != refCMVDImageNet)
		{
			Init();
			InitImage(refCMVDImageNet);
		}
	}

	private void IsValidImgDataInfo(uint nWidth, uint nHeight, MVD_PIXEL_FORMAT enPixelFormat, MVD_IMAGE_DATA_INFO stImageData)
	{
		uint imageSize = GetImageSize(enPixelFormat, nWidth, nHeight);
		if (imageSize == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		if (stImageData.stDataChannel[0].arrDataBytes == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Data array in channel 0 is null.");
		}
		if (stImageData.stDataChannel[0].nSize < stImageData.stDataChannel[0].nLen)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "The buffer size should not be less than the data length.");
		}
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 == enPixelFormat)
		{
			if (stImageData.stDataChannel[1].arrDataBytes == null || stImageData.stDataChannel[2].arrDataBytes == null)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Data array in channel 1 or 2 is null.");
			}
			if (stImageData.stDataChannel[1].nSize < stImageData.stDataChannel[1].nLen || stImageData.stDataChannel[2].nSize < stImageData.stDataChannel[2].nLen)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "The buffer size should not be less than the data length.");
			}
		}
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == enPixelFormat)
		{
			if (stImageData.stDataChannel[3].arrDataBytes == null)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Data array in channel 3 is null.");
			}
			if (stImageData.stDataChannel[3].nSize < stImageData.stDataChannel[3].nLen)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "The buffer size should not be less than the data length.");
			}
		}
		uint num = imageSize;
		uint imageSize2 = GetImageSize(enPixelFormat, nWidth, 1u);
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == enPixelFormat)
		{
			num /= 4;
			imageSize2 /= 4;
			if (num != stImageData.stDataChannel[0].nLen || (imageSize2 != stImageData.stDataChannel[0].nRowStep && stImageData.stDataChannel[0].nRowStep != 0) || num != stImageData.stDataChannel[1].nLen || (imageSize2 != stImageData.stDataChannel[1].nRowStep && stImageData.stDataChannel[1].nRowStep != 0) || num != stImageData.stDataChannel[2].nLen || (imageSize2 != stImageData.stDataChannel[2].nRowStep && stImageData.stDataChannel[2].nRowStep != 0) || num != stImageData.stDataChannel[3].nLen || (imageSize2 != stImageData.stDataChannel[3].nRowStep && stImageData.stDataChannel[3].nRowStep != 0))
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "Data length or row step does not match the image.");
			}
		}
		else if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 == enPixelFormat)
		{
			num /= 3;
			imageSize2 /= 3;
			if (num != stImageData.stDataChannel[0].nLen || (imageSize2 != stImageData.stDataChannel[0].nRowStep && stImageData.stDataChannel[0].nRowStep != 0) || num != stImageData.stDataChannel[1].nLen || (imageSize2 != stImageData.stDataChannel[1].nRowStep && stImageData.stDataChannel[1].nRowStep != 0) || num != stImageData.stDataChannel[2].nLen || (imageSize2 != stImageData.stDataChannel[2].nRowStep && stImageData.stDataChannel[2].nRowStep != 0))
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "Data length or row step does not match the image.");
			}
		}
		else if (num != stImageData.stDataChannel[0].nLen || (imageSize2 != stImageData.stDataChannel[0].nRowStep && stImageData.stDataChannel[0].nRowStep != 0))
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "Data length or row step does not match the image.");
		}
	}

	private void Init()
	{
		m_nWidth = 0u;
		m_nHeight = 0u;
		m_enPixelFormat = MVD_PIXEL_FORMAT.MVD_PIXEL_NULL;
		m_pImageHandle = IntPtr.Zero;
		m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
		m_pValidImageData = new MVD_IMAGE_DATA_INFO_INNER();
		m_pBackupImageData = new MVD_IMAGE_DATA_INFO_INNER();
		m_pPvtBufferInfo = new MVD_BUFFER_INFO();
	}

	private void DeInit()
	{
		if (IntPtr.Zero != m_pImageHandle)
		{
			MV_MP_DestroyHandle(m_pImageHandle);
			m_pImageHandle = IntPtr.Zero;
		}
		FreeImageData(m_pValidImageData);
		FreeImageData(m_pBackupImageData);
		FreeImageData(m_pShallowImageData);
		FreeBuffer(m_pPvtBufferInfo);
		m_nWidth = 0u;
		m_nHeight = 0u;
		if (IntPtr.Zero != pImageHead)
		{
			Marshal.FreeHGlobal(pImageHead);
		}
		if (IntPtr.Zero != pHeadComm)
		{
			Marshal.FreeHGlobal(pHeadComm);
		}
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		m_pImageHandle = MV_MP_CreateHandle();
		if (IntPtr.Zero == m_pImageHandle)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT);
		}
	}

	private void InitImage(CMvdImage refCMVDImageNet)
	{
		if (IntPtr.Zero == m_pImageHandle)
		{
			m_pImageHandle = MV_MP_CreateHandle();
			if (IntPtr.Zero == m_pImageHandle)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT);
			}
		}
		if (GetImageSize(refCMVDImageNet.PixelFormat, refCMVDImageNet.Width, refCMVDImageNet.Height) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Invalid image instance to clone.");
		}
		CalcImageDataLen(refCMVDImageNet.PixelFormat, refCMVDImageNet.Width, refCMVDImageNet.Height, m_pValidImageData);
		ReallocImageData(m_pValidImageData);
		MVD_IMAGE_DATA_INFO_INNER mVD_IMAGE_DATA_INFO_INNER = ((refCMVDImageNet.m_pShallowImageData.stDataChannel[0].arrDataBytes == null) ? refCMVDImageNet.m_pValidImageData : refCMVDImageNet.m_pShallowImageData);
		for (uint num = 0u; num < 4 && mVD_IMAGE_DATA_INFO_INNER.stDataChannel[num].arrDataBytes != null && mVD_IMAGE_DATA_INFO_INNER.stDataChannel[num].nLen != 0 && mVD_IMAGE_DATA_INFO_INNER.stDataChannel[num].nSize != 0; num++)
		{
			Buffer.BlockCopy(mVD_IMAGE_DATA_INFO_INNER.stDataChannel[num].arrDataBytes, 0, m_pValidImageData.stDataChannel[num].arrDataBytes, 0, (int)mVD_IMAGE_DATA_INFO_INNER.stDataChannel[num].nLen);
		}
		Width = refCMVDImageNet.Width;
		Height = refCMVDImageNet.Height;
		PixelFormat = refCMVDImageNet.PixelFormat;
		if (refCMVDImageNet.m_pPvtBufferInfo.bData != null)
		{
			Buffer.BlockCopy(refCMVDImageNet.m_pPvtBufferInfo.bData, 0, m_pPvtBufferInfo.bData, 0, Convert.ToInt32(m_pPvtBufferInfo.nLen));
			m_pPvtBufferInfo.nLen = (m_pPvtBufferInfo.nSize = refCMVDImageNet.m_pPvtBufferInfo.nLen);
		}
		ImageDataIntPtrFree(m_pShallowImageData);
		m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
	}

	private uint GetImageSize(MVD_PIXEL_FORMAT enPixelFormat, uint nWidth, uint nHeight)
	{
		ulong num = Convert.ToUInt64(nWidth) * Convert.ToUInt64(nHeight);
		switch (enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_16:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10:
			num *= 2;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12_Packed:
			num = ((nWidth % 2 != 0) ? 0 : (num * 3 / 2));
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_422_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_YUYV_Packed:
			num *= 2;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12_Packed:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12_Packed:
			num = ((nWidth % 2 != 0) ? 0 : (num * 3 / 2));
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12:
			num *= 2;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGR24_C3:
			num *= 3;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGRA_C4:
			num *= 4;
			break;
		default:
			num = 0uL;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_08:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_08:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_08:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_08:
			break;
		}
		if (num > Convert.ToUInt64(uint.MaxValue))
		{
			return 0u;
		}
		return Convert.ToUInt32(num);
	}

	private void CalcImageDataLen(MVD_PIXEL_FORMAT enPixelFormat, uint nWidth, uint nHeight, MVD_IMAGE_DATA_INFO_INNER stImageData)
	{
		uint imageSize = GetImageSize(enPixelFormat, nWidth, nHeight);
		if (imageSize == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL);
		}
		uint num = 1u;
		num = ((MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 == enPixelFormat) ? 3u : ((MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 != enPixelFormat) ? 1u : 4u));
		uint nLen = imageSize / num;
		uint nRowStep = GetImageSize(enPixelFormat, nWidth, 1u) / num;
		for (int i = 0; i < stImageData.stDataChannel.Length; i++)
		{
			if (i < num)
			{
				stImageData.stDataChannel[i].nLen = nLen;
				stImageData.stDataChannel[i].nRowStep = nRowStep;
			}
			else
			{
				stImageData.stDataChannel[i].nLen = 0u;
				stImageData.stDataChannel[i].nRowStep = 0u;
			}
		}
	}

	private void RellocBuffer(MVD_BUFFER_INFO stBufferInfo, uint nNeedSize)
	{
		if (stBufferInfo.nSize < nNeedSize)
		{
			FreeBuffer(stBufferInfo);
		}
		if (stBufferInfo.bData == null)
		{
			stBufferInfo.bData = new byte[nNeedSize];
			if (stBufferInfo.bData == null)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_RESOURCE, "Fail to alloc memory");
			}
			stBufferInfo.nSize = nNeedSize;
		}
	}

	private void FreeBuffer(MVD_BUFFER_INFO stBufferInfo)
	{
		if (stBufferInfo.bData != null)
		{
			stBufferInfo.bData = null;
		}
	}

	private void ReallocImageData(MVD_IMAGE_DATA_INFO_INNER stImageData)
	{
		ImageDataIntPtrFree(stImageData);
		if (stImageData == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL);
		}
		for (int i = 0; i < stImageData.stDataChannel.Length; i++)
		{
			if (stImageData.stDataChannel[i].nLen == 0)
			{
				stImageData.stDataChannel[i] = new MVD_DATA_CHANNEL_INFO_INNER();
			}
			else if (stImageData.stDataChannel[i].nLen > stImageData.stDataChannel[i].nSize)
			{
				stImageData.stDataChannel[i].arrDataBytes = new byte[stImageData.stDataChannel[i].nLen];
				if (stImageData.stDataChannel[i].arrDataBytes == null)
				{
					throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_RESOURCE, "Fail to alloc memory");
				}
				stImageData.stDataChannel[i].nSize = stImageData.stDataChannel[i].nLen;
			}
		}
		for (int j = 0; j < stImageData.stDataChannel.Length; j++)
		{
			if (stImageData.stDataChannel[j].nSize != 0)
			{
				Array.Clear(stImageData.stDataChannel[j].arrDataBytes, 0, Convert.ToInt32(stImageData.stDataChannel[j].nSize));
			}
		}
		ImageDataIntPtrAlloc(stImageData);
	}

	private void FreeImageData(MVD_IMAGE_DATA_INFO_INNER stImageData)
	{
		ImageDataIntPtrFree(stImageData);
		if (stImageData == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL);
		}
		for (int i = 0; i < stImageData.stDataChannel.Length; i++)
		{
			if (stImageData.stDataChannel[i].nSize != 0)
			{
				stImageData.stDataChannel[i].arrDataBytes = null;
				stImageData.stDataChannel[i].nSize = (stImageData.stDataChannel[i].nLen = (stImageData.stDataChannel[i].nRowStep = 0u));
			}
		}
	}

	private void SwapImageData()
	{
		MVD_IMAGE_DATA_INFO_INNER mVD_IMAGE_DATA_INFO_INNER = new MVD_IMAGE_DATA_INFO_INNER();
		mVD_IMAGE_DATA_INFO_INNER = m_pValidImageData;
		m_pValidImageData = m_pBackupImageData;
		m_pBackupImageData = mVD_IMAGE_DATA_INFO_INNER;
	}

	private MediaProcessDefine.MV_PIXEL_TYPE GetImagePixelType(MVD_PIXEL_FORMAT enPixelFormat)
	{
		return enPixelFormat switch
		{
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono8, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono10, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono12, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_16 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono16, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono10_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono12_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_422_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_YUV422_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_YUYV_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_YUV422_YUYV_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_RGB24_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_RGBA8_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGR24_C3 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BGR24_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGRA_C4 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BGRA8_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_08 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR8, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_08 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG8, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_08 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB8, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_08 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG8, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR10, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG10, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB10, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG10, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR12, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG12, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB12, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12 => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG12, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR10_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG10_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB10_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG10_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR12_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG12_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB12_Packed, 
			MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12_Packed => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG12_Packed, 
			_ => MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined, 
		};
	}

	private MVD_PIXEL_FORMAT GetImagePixelFormat(MediaProcessDefine.MV_PIXEL_TYPE enPixelType)
	{
		return enPixelType switch
		{
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono8 => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono10 => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono12 => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono16 => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_16, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono10_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_10_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Mono12_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_12_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_YUV422_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_422_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_YUV422_YUYV_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_YUYV_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_RGB24_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_RGBA8_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BGR24_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGR24_C3, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BGRA8_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BGR_BGRA_C4, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR8 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_08, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG8 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_08, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB8 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_08, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG8 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_08, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR10 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG10 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB10 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG10 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR12 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG12 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB12 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG12 => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR10_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_10_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG10_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_10_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB10_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_10_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG10_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_10_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGR12_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GRBG_12_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerRG12_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_RGGB_12_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerGB12_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_GBRG_12_Packed, 
			MediaProcessDefine.MV_PIXEL_TYPE.PixelType_BayerBG12_Packed => MVD_PIXEL_FORMAT.MVD_PIXEL_BAYER_BGGR_12_Packed, 
			_ => MVD_PIXEL_FORMAT.MVD_PIXEL_NULL, 
		};
	}

	private MediaProcessDefine.MV_IMAGE_TYPE GetFileType(MVD_FILE_FORMAT enFileType)
	{
		return enFileType switch
		{
			MVD_FILE_FORMAT.MVD_FILE_BMP => MediaProcessDefine.MV_IMAGE_TYPE.ImageType_BMP, 
			MVD_FILE_FORMAT.MVD_FILE_JPEG => MediaProcessDefine.MV_IMAGE_TYPE.ImageType_JPG, 
			MVD_FILE_FORMAT.MVD_FILE_TIFF => MediaProcessDefine.MV_IMAGE_TYPE.ImageType_TIFF, 
			MVD_FILE_FORMAT.MVD_FILE_PNG => MediaProcessDefine.MV_IMAGE_TYPE.ImageType_PNG, 
			_ => MediaProcessDefine.MV_IMAGE_TYPE.ImageType_BMP, 
		};
	}

	private MVD_ERROR_CODE GetErrorCode(uint MPErrorCode)
	{
		return MPErrorCode switch
		{
			0u => MVD_ERROR_CODE.MVD_OK, 
			2147483648u => MVD_ERROR_CODE.MVD_E_HANDLE, 
			2147483649u => MVD_ERROR_CODE.MVD_E_SUPPORT, 
			2147483650u => MVD_ERROR_CODE.MVD_E_OVER_ABILITY, 
			2147483651u => MVD_ERROR_CODE.MVD_E_CALLORDER, 
			2147483652u => MVD_ERROR_CODE.MVD_E_PARAMETER_GENERIC, 
			2147483654u => MVD_ERROR_CODE.MVD_E_RESOURCE, 
			2147483660u => MVD_ERROR_CODE.MVD_E_LOAD_LIBRARY, 
			_ => MVD_ERROR_CODE.MVD_E_UNKNOW, 
		};
	}

	private MVD_ERROR_CODE RGBPacked2Plane(MVD_PIXEL_FORMAT nDstPixelFormat)
	{
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 == PixelFormat)
		{
			for (uint num = 0u; num < Height; num++)
			{
				for (uint num2 = 0u; num2 < Width; num2++)
				{
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num * Width + num2] = m_pValidImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3];
					m_pBackupImageData.stDataChannel[1].arrDataBytes[num * Width + num2] = m_pValidImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3 + 1];
					m_pBackupImageData.stDataChannel[2].arrDataBytes[num * Width + num2] = m_pValidImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3 + 2];
				}
			}
			if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == nDstPixelFormat)
			{
				uint value = Width * Height;
				Buffer.BlockCopy(Enumerable.Repeat(byte.MaxValue, Convert.ToInt32(value)).ToArray(), 0, m_pBackupImageData.stDataChannel[3].arrDataBytes, 0, Convert.ToInt32(value));
			}
		}
		else
		{
			for (uint num3 = 0u; num3 < Height; num3++)
			{
				for (uint num4 = 0u; num4 < Width; num4++)
				{
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width + num4] = m_pValidImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4];
					m_pBackupImageData.stDataChannel[1].arrDataBytes[num3 * Width + num4] = m_pValidImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 1];
					m_pBackupImageData.stDataChannel[2].arrDataBytes[num3 * Width + num4] = m_pValidImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 2];
					if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == nDstPixelFormat)
					{
						m_pBackupImageData.stDataChannel[3].arrDataBytes[num3 * Width + num4] = m_pValidImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 3];
					}
				}
			}
		}
		PixelFormat = nDstPixelFormat;
		return MVD_ERROR_CODE.MVD_OK;
	}

	private MVD_ERROR_CODE RGBPlane2Packed(MVD_PIXEL_FORMAT nDstPixelFormat)
	{
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 == nDstPixelFormat)
		{
			for (uint num = 0u; num < Height; num++)
			{
				for (uint num2 = 0u; num2 < Width; num2++)
				{
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3] = m_pValidImageData.stDataChannel[0].arrDataBytes[num * Width + num2];
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3 + 1] = m_pValidImageData.stDataChannel[1].arrDataBytes[num * Width + num2];
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num * Width * 3 + num2 * 3 + 2] = m_pValidImageData.stDataChannel[2].arrDataBytes[num * Width + num2];
				}
			}
		}
		else
		{
			for (uint num3 = 0u; num3 < Height; num3++)
			{
				for (uint num4 = 0u; num4 < Width; num4++)
				{
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4] = m_pValidImageData.stDataChannel[0].arrDataBytes[num3 * Width + num4];
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 1] = m_pValidImageData.stDataChannel[1].arrDataBytes[num3 * Width + num4];
					m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 2] = m_pValidImageData.stDataChannel[2].arrDataBytes[num3 * Width + num4];
					if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == PixelFormat)
					{
						m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 3] = m_pValidImageData.stDataChannel[3].arrDataBytes[num3 * Width + num4];
					}
					else
					{
						m_pBackupImageData.stDataChannel[0].arrDataBytes[num3 * Width * 4 + num4 * 4 + 3] = byte.MaxValue;
					}
				}
			}
		}
		PixelFormat = nDstPixelFormat;
		return MVD_ERROR_CODE.MVD_OK;
	}

	private MVD_ERROR_CODE ConvertPixelFormatByMP(MVD_PIXEL_FORMAT nDstPixelFormat)
	{
		if (IntPtr.Zero == m_pImageHandle)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(PixelFormat);
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType2 = GetImagePixelType(nDstPixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined || imagePixelType2 == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			return MVD_ERROR_CODE.MVD_E_SUPPORT;
		}
		MediaProcessDefine.MV_PIXEL_CONVERT_PARAM pstParam = new MediaProcessDefine.MV_PIXEL_CONVERT_PARAM
		{
			nWidth = Convert.ToUInt16(Width),
			nHeight = Convert.ToUInt16(Height),
			enSrcPixelType = imagePixelType
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(m_pValidImageData.stDataChannel[0].arrDataBytes, 0, intPtr, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		pstParam.pSrcData = intPtr;
		pstParam.nSrcDataLen = m_pValidImageData.stDataChannel[0].nLen;
		pstParam.enDstPixelType = imagePixelType2;
		IntPtr intPtr2 = Marshal.AllocHGlobal((int)m_pBackupImageData.stDataChannel[0].nSize);
		Marshal.Copy(m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, intPtr2, (int)m_pBackupImageData.stDataChannel[0].nLen);
		pstParam.pDstBuffer = intPtr2;
		pstParam.nDstBufferSize = m_pBackupImageData.stDataChannel[0].nSize;
		uint num = MV_MP_ConvertPixelType(m_pImageHandle, ref pstParam);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			Marshal.FreeHGlobal(intPtr2);
			return GetErrorCode(num);
		}
		m_pBackupImageData.stDataChannel[0].nLen = pstParam.nDstLen;
		Marshal.Copy(intPtr, m_pValidImageData.stDataChannel[0].arrDataBytes, 0, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(intPtr2, m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, (int)m_pBackupImageData.stDataChannel[0].nLen);
		Marshal.FreeHGlobal(intPtr);
		Marshal.FreeHGlobal(intPtr2);
		return MVD_ERROR_CODE.MVD_OK;
	}

	private void Shallow2DeepCopy()
	{
		if (GetImageSize(PixelFormat, Width, Height) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		if (m_pShallowImageData.stDataChannel[0].arrDataBytes != null)
		{
			CalcImageDataLen(PixelFormat, Width, Height, m_pValidImageData);
			ReallocImageData(m_pValidImageData);
			for (uint num = 0u; num < 4 && m_pShallowImageData.stDataChannel[num].arrDataBytes != null && m_pShallowImageData.stDataChannel[num].nLen != 0 && m_pShallowImageData.stDataChannel[num].nSize != 0; num++)
			{
				Buffer.BlockCopy(m_pShallowImageData.stDataChannel[num].arrDataBytes, 0, m_pValidImageData.stDataChannel[num].arrDataBytes, 0, (int)m_pShallowImageData.stDataChannel[num].nLen);
			}
			ImageDataIntPtrFree(m_pShallowImageData);
			m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
		}
	}

	private int GetInterpolationType(MVD_IMG_INTERPOLATION_TYPE enInterpolationType)
	{
		return enInterpolationType switch
		{
			MVD_IMG_INTERPOLATION_TYPE.MVD_IMG_INTERPOLATION_BILINEAR => 1, 
			MVD_IMG_INTERPOLATION_TYPE.MVD_IMG_INTERPOLATION_BICUBIC => 2, 
			MVD_IMG_INTERPOLATION_TYPE.MVD_IMG_INTERPOLATION_AREA => 3, 
			MVD_IMG_INTERPOLATION_TYPE.MVD_IMG_INTERPOLATION_GAUSS => 4, 
			MVD_IMG_INTERPOLATION_TYPE.MVD_IMG_INTERPOLATION_LANCZOS => 5, 
			_ => 2, 
		};
	}

	private MediaProcessDefine.MV_IMAGE_ROTATION_ANGLE GetMediaImageRotationAngle(MVD_IMG_ROTATION_ANGLE enDesignerRotationAngle)
	{
		return enDesignerRotationAngle switch
		{
			MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_MIN => MediaProcessDefine.MV_IMAGE_ROTATION_ANGLE.ImageRotate_90, 
			MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_180 => MediaProcessDefine.MV_IMAGE_ROTATION_ANGLE.ImageRotate_180, 
			MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_270 => MediaProcessDefine.MV_IMAGE_ROTATION_ANGLE.ImageRotate_270, 
			_ => MediaProcessDefine.MV_IMAGE_ROTATION_ANGLE.ImageRotate_90, 
		};
	}

	private MediaProcessDefine.MV_IMAGE_FLIP_TYPE GetMediaImageFlipType(MVD_IMG_FLIP_TYPE enDesignerFlipType)
	{
		return enDesignerFlipType switch
		{
			MVD_IMG_FLIP_TYPE.MVD_IMG_FLIP_HORIZONTAL => MediaProcessDefine.MV_IMAGE_FLIP_TYPE.Flip_Horizontal, 
			MVD_IMG_FLIP_TYPE.MVD_IMG_FLIP_MIN => MediaProcessDefine.MV_IMAGE_FLIP_TYPE.Flip_Vertical, 
			_ => MediaProcessDefine.MV_IMAGE_FLIP_TYPE.Flip_Horizontal, 
		};
	}

	private MVD_FILE_FORMAT GetFileFormat(string sFileName)
	{
		string text = null;
		try
		{
			text = Path.GetExtension(sFileName).Remove(0, 1);
		}
		catch (Exception)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH);
		}
		if (text.Equals("") || text == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH);
		}
		if (text.Equals("PNG", StringComparison.OrdinalIgnoreCase))
		{
			return MVD_FILE_FORMAT.MVD_FILE_PNG;
		}
		if (text.Equals("BMP", StringComparison.OrdinalIgnoreCase))
		{
			return MVD_FILE_FORMAT.MVD_FILE_BMP;
		}
		if (text.Equals("TIFF", StringComparison.OrdinalIgnoreCase) || text.Equals("TIF", StringComparison.OrdinalIgnoreCase))
		{
			return MVD_FILE_FORMAT.MVD_FILE_TIFF;
		}
		if (text.Equals("JPEG", StringComparison.OrdinalIgnoreCase) || text.Equals("JPG", StringComparison.OrdinalIgnoreCase))
		{
			return MVD_FILE_FORMAT.MVD_FILE_JPEG;
		}
		throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_FORMAT);
	}

	private bool MVD_IsTextUTF8(byte[] pcText)
	{
		int num = 0;
		bool flag = true;
		byte b = 0;
		for (int i = 0; i < pcText.Length; i++)
		{
			b = pcText[i];
			if ((b & 0x80) != 0)
			{
				flag = false;
			}
			if (num == 0)
			{
				if (b < 128)
				{
					continue;
				}
				if (b >= 252 && b <= 253)
				{
					num = 6;
				}
				else if (b >= 248)
				{
					num = 5;
				}
				else if (b >= 240)
				{
					num = 4;
				}
				else if (b >= 224)
				{
					num = 3;
				}
				else
				{
					if (b < 192)
					{
						return false;
					}
					num = 2;
				}
				num--;
			}
			else
			{
				if ((b & 0xC0) != 128)
				{
					return false;
				}
				num--;
			}
		}
		if (flag)
		{
			return false;
		}
		if (num != 0)
		{
			return false;
		}
		return true;
	}

	private void ImageDataIntPtrAlloc(MVD_IMAGE_DATA_INFO_INNER stImageData)
	{
		for (int i = 0; i < stImageData.stDataChannel.Length; i++)
		{
			if (stImageData.stDataChannel[i].arrDataBytes != null)
			{
				stImageData.stDataChannel[i].DataHandle = GCHandle.Alloc(stImageData.stDataChannel[i].arrDataBytes, GCHandleType.Pinned);
				stImageData.stDataChannel[i].DataIntPtr = stImageData.stDataChannel[i].DataHandle.AddrOfPinnedObject();
			}
		}
	}

	private void ImageDataIntPtrFree(MVD_IMAGE_DATA_INFO_INNER stImageData)
	{
		for (int i = 0; i < stImageData.stDataChannel.Length; i++)
		{
			if (stImageData.stDataChannel[i].DataHandle.IsAllocated)
			{
				stImageData.stDataChannel[i].DataHandle.Free();
				stImageData.stDataChannel[i].DataIntPtr = IntPtr.Zero;
			}
		}
	}

	private void ImageChannelDataIntPtrAlloc(MVD_DATA_CHANNEL_INFO_INNER stImageChannelData)
	{
		if (stImageChannelData.arrDataBytes != null)
		{
			stImageChannelData.DataHandle = GCHandle.Alloc(stImageChannelData.arrDataBytes, GCHandleType.Pinned);
			stImageChannelData.DataIntPtr = stImageChannelData.DataHandle.AddrOfPinnedObject();
		}
	}

	private void ImageChannelDataIntPtrFree(MVD_DATA_CHANNEL_INFO_INNER stImageChannelData)
	{
		if (stImageChannelData.DataHandle.IsAllocated)
		{
			stImageChannelData.DataHandle.Free();
			stImageChannelData.DataIntPtr = IntPtr.Zero;
		}
	}

	public void InitImage(string sFileName)
	{
		try
		{
			InitImage(sFileName, MVD_PIXEL_FORMAT.MVD_PIXEL_NULL);
		}
		catch (MvdException ex)
		{
			throw ex;
		}
	}

	public void InitImage(string sFileName, MVD_PIXEL_FORMAT enPixelFormat)
	{
		MV_MP_DestroyHandle(m_pImageHandle);
		m_pImageHandle = IntPtr.Zero;
		if (sFileName == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "File path can not be null.");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(sFileName);
		if (bytes.Length == 0 || (long)bytes.Length >= 256L)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "Illegal file path(The file path is empty or too long).");
		}
		if (!File.Exists(sFileName))
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "Illegal file path(The file does not exist).");
		}
		try
		{
			GetFileFormat(sFileName);
		}
		catch (MvdException ex)
		{
			throw ex;
		}
		if (GetImageSize(enPixelFormat, 2u, 1u) == 0 && enPixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_NULL)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format.");
		}
		if (IntPtr.Zero == m_pImageHandle)
		{
			m_pImageHandle = MV_MP_CreateHandle();
			if (IntPtr.Zero == m_pImageHandle)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT);
			}
		}
		MediaProcessDefine.MV_DECODE_FROM_FILE_PARAM pstParam = new MediaProcessDefine.MV_DECODE_FROM_FILE_PARAM
		{
			pImagePath = Enumerable.Repeat((byte)0, Convert.ToInt32(256u)).ToArray()
		};
		Array.Copy(bytes, pstParam.pImagePath, bytes.Length);
		uint mPErrorCode = MV_MP_DecodeFromFile(m_pImageHandle, ref pstParam);
		if (pstParam.nDstBufLen == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(mPErrorCode));
		}
		if (GetImagePixelFormat(pstParam.enDstPixelType) == MVD_PIXEL_FORMAT.MVD_PIXEL_NULL)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "The pixel format not supported by tool");
		}
		if (m_pValidImageData.stDataChannel[0].nSize < pstParam.nDstBufLen)
		{
			ImageChannelDataIntPtrFree(m_pValidImageData.stDataChannel[0]);
			m_pValidImageData.stDataChannel[0].arrDataBytes = new byte[pstParam.nDstBufLen];
			if (m_pValidImageData.stDataChannel[0].arrDataBytes == null)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_RESOURCE, "Fail to alloc memory");
			}
			m_pValidImageData.stDataChannel[0].nSize = pstParam.nDstBufLen;
			ImageChannelDataIntPtrAlloc(m_pValidImageData.stDataChannel[0]);
		}
		m_pValidImageData.stDataChannel[0].nLen = 0u;
		for (int i = 1; i < m_pValidImageData.stDataChannel.Length; i++)
		{
			ImageChannelDataIntPtrFree(m_pValidImageData.stDataChannel[i]);
			m_pValidImageData.stDataChannel[i] = new MVD_DATA_CHANNEL_INFO_INNER();
		}
		if (MediaProcessDefine.MV_IMAGE_TYPE.ImageType_JPG == pstParam.enDstImgType)
		{
			MediaProcessDefine.MV_JPEG_DECODE_PARAM pstParam2 = default;
			FileStream fileStream = new FileStream(sFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			GCHandle gCHandle = default;
			GCHandle gCHandle2 = default;
			GCHandle gCHandle3 = default;
			try
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, Convert.ToInt32(fileStream.Length));
				gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				pstParam2.pSrcData = gCHandle.AddrOfPinnedObject();
				pstParam2.nSrcDataLen = Convert.ToUInt32(array.Length);
				gCHandle2 = GCHandle.Alloc(m_pValidImageData.stDataChannel[0].arrDataBytes, GCHandleType.Pinned);
				pstParam2.pDstData = gCHandle2.AddrOfPinnedObject();
				pstParam2.nDstDataSize = m_pValidImageData.stDataChannel[0].nSize;
				if (m_pPvtBufferInfo.nSize < 1)
				{
					pstParam2.pPvtData = IntPtr.Zero;
					pstParam2.nPvtDataSize = 0u;
				}
				else
				{
					Array.Clear(m_pPvtBufferInfo.bData, 0, Convert.ToInt32(m_pPvtBufferInfo.nSize));
					gCHandle3 = GCHandle.Alloc(m_pPvtBufferInfo.bData, GCHandleType.Pinned);
					pstParam2.pPvtData = gCHandle3.AddrOfPinnedObject();
					pstParam2.nPvtDataSize = m_pPvtBufferInfo.nSize;
				}
				mPErrorCode = MV_MP_DecodeJpeg(m_pImageHandle, ref pstParam2);
				if (-2147483646 == (int)mPErrorCode)
				{
					RellocBuffer(m_pPvtBufferInfo, pstParam2.nPvtDataLen);
					if (gCHandle3.IsAllocated)
					{
						gCHandle3.Free();
					}
					gCHandle3 = GCHandle.Alloc(m_pPvtBufferInfo.bData, GCHandleType.Pinned);
					pstParam2.pPvtData = gCHandle3.AddrOfPinnedObject();
					pstParam2.nPvtDataSize = m_pPvtBufferInfo.nSize;
					mPErrorCode = MV_MP_DecodeJpeg(m_pImageHandle, ref pstParam2);
				}
				if (mPErrorCode != 0)
				{
					throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(mPErrorCode), "Internal component error: Failed to decode jpeg.");
				}
				m_pValidImageData.stDataChannel[0].nLen = pstParam2.nDstDataLen;
				Width = pstParam2.nWidth;
				Height = pstParam2.nHeight;
				PixelFormat = GetImagePixelFormat(pstParam2.enDstPixelType);
			}
			finally
			{
				fileStream.Close();
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
				if (gCHandle2.IsAllocated)
				{
					gCHandle2.Free();
				}
				if (gCHandle3.IsAllocated)
				{
					gCHandle3.Free();
				}
			}
		}
		else
		{
			GCHandle gCHandle4 = default;
			try
			{
				gCHandle4 = GCHandle.Alloc(m_pValidImageData.stDataChannel[0].arrDataBytes, GCHandleType.Pinned);
				pstParam.pDstBuf = gCHandle4.AddrOfPinnedObject();
				pstParam.nDstBufSize = m_pValidImageData.stDataChannel[0].nSize;
				mPErrorCode = MV_MP_DecodeFromFile(m_pImageHandle, ref pstParam);
				if (mPErrorCode != 0)
				{
					throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(mPErrorCode), "Internal component error: Failed to decode image file.");
				}
				m_pValidImageData.stDataChannel[0].nLen = pstParam.nDstBufLen;
				Width = pstParam.nWidth;
				Height = pstParam.nHeight;
				PixelFormat = GetImagePixelFormat(pstParam.enDstPixelType);
			}
			finally
			{
				if (gCHandle4.IsAllocated)
				{
					gCHandle4.Free();
				}
			}
		}
		CalcImageDataLen(PixelFormat, Width, Height, m_pValidImageData);
		ImageDataIntPtrFree(m_pShallowImageData);
		m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
		if (PixelFormat != enPixelFormat && enPixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_NULL)
		{
			ConvertImagePixelFormat(enPixelFormat);
		}
	}

	public void InitImage(uint nWidth, uint nHeight, MVD_PIXEL_FORMAT enPixelFormat)
	{
		MV_MP_DestroyHandle(m_pImageHandle);
		m_pImageHandle = IntPtr.Zero;
		if (nWidth < 1 || nWidth > 65535 || nHeight < 1 || nHeight > 65535)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Out of image width [" + 1u + "," + 65535u + "] or height [" + 1u + "," + 65535u + "]");
		}
		if (IntPtr.Zero == m_pImageHandle)
		{
			m_pImageHandle = MV_MP_CreateHandle();
			if (IntPtr.Zero == m_pImageHandle)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_RESOURCE, "Create MP handle failed. Please check runtime environment.");
			}
		}
		if (GetImageSize(enPixelFormat, nWidth, nHeight) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		CalcImageDataLen(enPixelFormat, nWidth, nHeight, m_pValidImageData);
		ReallocImageData(m_pValidImageData);
		m_pPvtBufferInfo.nLen = 0u;
		Width = nWidth;
		Height = nHeight;
		PixelFormat = enPixelFormat;
		ImageDataIntPtrFree(m_pShallowImageData);
		m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
	}

	public void InitImage(uint nWidth, uint nHeight, int nPixelFormat)
	{
		MVD_PIXEL_FORMAT enPixelFormat = (MVD_PIXEL_FORMAT)Enum.Parse(typeof(MVD_PIXEL_FORMAT), nPixelFormat.ToString());
		InitImage(nWidth, nHeight, enPixelFormat);
	}

	public void InitImage(uint nWidth, uint nHeight, MVD_PIXEL_FORMAT enPixelFormat, MVD_IMAGE_DATA_INFO stImageData)
	{
		MV_MP_DestroyHandle(m_pImageHandle);
		m_pImageHandle = IntPtr.Zero;
		if (nWidth < 1 || nWidth > 65535 || nHeight < 1 || nHeight > 65535)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Out of image width [" + 1u + "," + 65535u + "] or height [" + 1u + "," + 65535u + "]");
		}
		if (IntPtr.Zero == m_pImageHandle)
		{
			m_pImageHandle = MV_MP_CreateHandle();
			if (IntPtr.Zero == m_pImageHandle)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_RESOURCE, "Create MP handle failed. Please check runtime environment.");
			}
		}
		IsValidImgDataInfo(nWidth, nHeight, enPixelFormat, stImageData);
		ImageDataIntPtrFree(m_pShallowImageData);
		m_pShallowImageData = new MVD_IMAGE_DATA_INFO_INNER();
		m_pShallowImageData.stDataChannel[0].arrDataBytes = stImageData.stDataChannel[0].arrDataBytes;
		m_pShallowImageData.stDataChannel[0].nSize = stImageData.stDataChannel[0].nSize;
		m_pShallowImageData.stDataChannel[0].nLen = stImageData.stDataChannel[0].nLen;
		if (stImageData.stDataChannel[0].nRowStep == 0)
		{
			m_pShallowImageData.stDataChannel[0].nRowStep = GetImageSize(enPixelFormat, nWidth, 1u);
		}
		else
		{
			m_pShallowImageData.stDataChannel[0].nRowStep = stImageData.stDataChannel[0].nRowStep;
		}
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 == enPixelFormat)
		{
			int num = ((MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 == enPixelFormat) ? 3 : 4);
			for (int i = 0; i < num; i++)
			{
				m_pShallowImageData.stDataChannel[i].arrDataBytes = stImageData.stDataChannel[i].arrDataBytes;
				m_pShallowImageData.stDataChannel[i].nSize = stImageData.stDataChannel[i].nSize;
				m_pShallowImageData.stDataChannel[i].nLen = stImageData.stDataChannel[i].nLen;
				m_pShallowImageData.stDataChannel[i].nRowStep = ((stImageData.stDataChannel[i].nRowStep == 0) ? nWidth : stImageData.stDataChannel[i].nRowStep);
			}
		}
		Width = nWidth;
		Height = nHeight;
		PixelFormat = enPixelFormat;
		m_pPvtBufferInfo.nLen = 0u;
		ImageDataIntPtrAlloc(m_pShallowImageData);
		ImageDataIntPtrFree(m_pValidImageData);
		m_pValidImageData = new MVD_IMAGE_DATA_INFO_INNER();
	}

	public MVD_DATA_CHANNEL_INFO GetImageData(int nIndex)
	{
		if (Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize image data firstly.");
		}
		switch (PixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
			if (nIndex > 3)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
			if (nIndex > 2)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		default:
			if (nIndex > 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		}
		if (GetImageData() != null)
		{
			return GetImageData().stDataChannel[nIndex];
		}
		return null;
	}

	public IntPtr GetImageDataPtr(int nIndex)
	{
		if (Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize image data firstly.");
		}
		if (GetImageSize(PixelFormat, Width, 1u) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format");
		}
		switch (PixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
			if (nIndex > 3)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
			if (nIndex > 2)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		default:
			if (nIndex > 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Index value is out of range");
			}
			break;
		}
		if (m_pShallowImageData.stDataChannel[0].arrDataBytes != null)
		{
			return m_pShallowImageData.stDataChannel[nIndex].DataIntPtr;
		}
		return m_pValidImageData.stDataChannel[nIndex].DataIntPtr;
	}

	public MVD_IMAGE_DATA_INFO GetImageData()
	{
		if (Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize image data firstly.");
		}
		if (GetImageSize(PixelFormat, Width, 1u) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format");
		}
		MVD_IMAGE_DATA_INFO mVD_IMAGE_DATA_INFO = new MVD_IMAGE_DATA_INFO();
		if (m_pShallowImageData.stDataChannel[0].arrDataBytes != null)
		{
			for (int i = 0; i < 4; i++)
			{
				mVD_IMAGE_DATA_INFO.stDataChannel[i].arrDataBytes = m_pShallowImageData.stDataChannel[i].arrDataBytes;
				mVD_IMAGE_DATA_INFO.stDataChannel[i].nLen = m_pShallowImageData.stDataChannel[i].nLen;
				mVD_IMAGE_DATA_INFO.stDataChannel[i].nRowStep = m_pShallowImageData.stDataChannel[i].nRowStep;
				mVD_IMAGE_DATA_INFO.stDataChannel[i].nSize = m_pShallowImageData.stDataChannel[i].nSize;
			}
			return mVD_IMAGE_DATA_INFO;
		}
		for (int j = 0; j < 4; j++)
		{
			mVD_IMAGE_DATA_INFO.stDataChannel[j].arrDataBytes = m_pValidImageData.stDataChannel[j].arrDataBytes;
			mVD_IMAGE_DATA_INFO.stDataChannel[j].nLen = m_pValidImageData.stDataChannel[j].nLen;
			mVD_IMAGE_DATA_INFO.stDataChannel[j].nRowStep = m_pValidImageData.stDataChannel[j].nRowStep;
			mVD_IMAGE_DATA_INFO.stDataChannel[j].nSize = m_pValidImageData.stDataChannel[j].nSize;
		}
		return mVD_IMAGE_DATA_INFO;
	}

	public CMvdImage Clone()
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		return new CMvdImage(this);
	}

	public void ConvertImagePixelFormat(MVD_PIXEL_FORMAT enDstPixelFormat)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		if (enDstPixelFormat == PixelFormat)
		{
			return;
		}
		if ((MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_I420 == PixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_YV12 == PixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_NV12 == PixelFormat) && MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08 == enDstPixelFormat)
		{
			if (m_pShallowImageData.stDataChannel[0].arrDataBytes != null)
			{
				ImageChannelDataIntPtrFree(m_pShallowImageData.stDataChannel[1]);
				m_pShallowImageData.stDataChannel[1] = new MVD_DATA_CHANNEL_INFO_INNER();
				ImageChannelDataIntPtrFree(m_pShallowImageData.stDataChannel[2]);
				m_pShallowImageData.stDataChannel[2] = new MVD_DATA_CHANNEL_INFO_INNER();
				ImageChannelDataIntPtrFree(m_pShallowImageData.stDataChannel[3]);
				m_pShallowImageData.stDataChannel[3] = new MVD_DATA_CHANNEL_INFO_INNER();
			}
			else
			{
				ImageChannelDataIntPtrFree(m_pValidImageData.stDataChannel[1]);
				m_pValidImageData.stDataChannel[1] = new MVD_DATA_CHANNEL_INFO_INNER();
				ImageChannelDataIntPtrFree(m_pValidImageData.stDataChannel[2]);
				m_pValidImageData.stDataChannel[2] = new MVD_DATA_CHANNEL_INFO_INNER();
				ImageChannelDataIntPtrFree(m_pValidImageData.stDataChannel[3]);
				m_pValidImageData.stDataChannel[3] = new MVD_DATA_CHANNEL_INFO_INNER();
			}
		}
		else
		{
			Shallow2DeepCopy();
			if (GetImageSize(enDstPixelFormat, Width, Height) == 0)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
			}
			CalcImageDataLen(enDstPixelFormat, Width, Height, m_pBackupImageData);
			ReallocImageData(m_pBackupImageData);
			MVD_ERROR_CODE mVD_ERROR_CODE = MVD_ERROR_CODE.MVD_OK;
			if ((MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 == enDstPixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 == enDstPixelFormat) && (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 == PixelFormat || MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4 == PixelFormat))
			{
				mVD_ERROR_CODE = RGBPacked2Plane(enDstPixelFormat);
			}
			else
			{
				mVD_ERROR_CODE = (((MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 != enDstPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4 != enDstPixelFormat) || (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 != PixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 != PixelFormat)) ? ConvertPixelFormatByMP(enDstPixelFormat) : RGBPlane2Packed(enDstPixelFormat));
			}
			if (mVD_ERROR_CODE != MVD_ERROR_CODE.MVD_OK)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, mVD_ERROR_CODE);
			}
			SwapImageData();
		}
		PixelFormat = enDstPixelFormat;
	}

	public void SaveImage(string sFileName)
	{
		try
		{
			SaveImage(sFileName, MVD_FILE_FORMAT.MVD_FILE_AUTO);
		}
		catch (MvdException ex)
		{
			throw ex;
		}
	}

	public void SaveImage(string sFileName, MVD_FILE_FORMAT enFileFormat)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize image data firstly.");
		}
		if (sFileName == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "File path cannot be null.");
		}
		if (sFileName.Equals("") || sFileName.Length < 0 || (long)sFileName.Length >= 256L)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "File path length is out of range.");
		}
		switch (enFileFormat)
		{
		case MVD_FILE_FORMAT.MVD_FILE_AUTO:
			enFileFormat = GetFileFormat(sFileName);
			break;
		default:
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT);
		case MVD_FILE_FORMAT.MVD_FILE_BMP:
		case MVD_FILE_FORMAT.MVD_FILE_JPEG:
		case MVD_FILE_FORMAT.MVD_FILE_TIFF:
		case MVD_FILE_FORMAT.MVD_FILE_PNG:
			sFileName = enFileFormat switch
			{
				MVD_FILE_FORMAT.MVD_FILE_BMP => Path.ChangeExtension(sFileName, ".bmp"), 
				MVD_FILE_FORMAT.MVD_FILE_PNG => Path.ChangeExtension(sFileName, ".png"), 
				MVD_FILE_FORMAT.MVD_FILE_JPEG => Path.ChangeExtension(sFileName, ".jpeg"), 
				MVD_FILE_FORMAT.MVD_FILE_TIFF => Path.ChangeExtension(sFileName, ".tiff"), 
				_ => throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_FORMAT), 
			};
			break;
		}
		if (MVD_FILE_FORMAT.MVD_FILE_JPEG == enFileFormat && m_pPvtBufferInfo.nLen != 0)
		{
			SaveJpeg(75u, sFileName);
			return;
		}
		Shallow2DeepCopy();
		bool flag = false;
		MVD_PIXEL_FORMAT pixelFormat = PixelFormat;
		if (PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 || PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4)
		{
			flag = true;
			ConvertImagePixelFormat((PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3) ? MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 : MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4);
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(PixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Undefined pixel format in dependency library (MP).");
		}
		MediaProcessDefine.MV_IMG_SAVE_TO_FILE_PARAM pstParam = new MediaProcessDefine.MV_IMG_SAVE_TO_FILE_PARAM
		{
			enPixelType = imagePixelType
		};
		GCHandle gCHandle = GCHandle.Alloc(m_pValidImageData.stDataChannel[0].arrDataBytes, GCHandleType.Pinned);
		pstParam.pData = gCHandle.AddrOfPinnedObject();
		pstParam.nDataLen = m_pValidImageData.stDataChannel[0].nLen;
		pstParam.nWidth = Convert.ToUInt16(Width);
		pstParam.nHeight = Convert.ToUInt16(Height);
		pstParam.enImageType = GetFileType(enFileFormat);
		if (enFileFormat == MVD_FILE_FORMAT.MVD_FILE_PNG)
		{
			pstParam.nQuality = 8u;
		}
		else
		{
			pstParam.nQuality = 75u;
		}
		pstParam.pImagePath = new byte[256];
		byte[] bytes = Encoding.UTF8.GetBytes(sFileName);
		if ((long)bytes.Length >= 256L)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "File path length is too long.");
		}
		Array.Copy(bytes, pstParam.pImagePath, bytes.Length);
		uint num = MV_MP_SaveImageToFile(m_pImageHandle, ref pstParam);
		gCHandle.Free();
		if (flag)
		{
			SwapImageData();
			PixelFormat = pixelFormat;
		}
		if (num != 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num), "Save image based on dependency library failed.");
		}
	}

	public void SaveJpeg(uint nJpegQuality, string sFileName)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize image data firstly.");
		}
		if (nJpegQuality == 0 || nJpegQuality > 100)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Invalid quality parameter.");
		}
		if (sFileName == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "File path cannot be null.");
		}
		if (sFileName.Equals("") || sFileName.Length < 0 || (long)sFileName.Length >= 256L)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "File path length is out of range.");
		}
		MVD_FILE_FORMAT mVD_FILE_FORMAT = MVD_FILE_FORMAT.MVD_FILE_AUTO;
		try
		{
			mVD_FILE_FORMAT = GetFileFormat(sFileName);
		}
		catch (MvdException ex)
		{
			throw ex;
		}
		catch (Exception)
		{
		}
		if (mVD_FILE_FORMAT != MVD_FILE_FORMAT.MVD_FILE_JPEG)
		{
			sFileName = Path.ChangeExtension(sFileName, ".jpeg");
		}
		Shallow2DeepCopy();
		bool flag = false;
		MVD_PIXEL_FORMAT pixelFormat = PixelFormat;
		if (PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 || PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4)
		{
			flag = true;
			ConvertImagePixelFormat((PixelFormat == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3) ? MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 : MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_C4);
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(PixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Undefined pixel format in dependency library (MP).");
		}
		GCHandle gCHandle = GCHandle.Alloc(m_pValidImageData.stDataChannel[0].arrDataBytes, GCHandleType.Pinned);
		GCHandle gCHandle2 = default;
		GCHandle gCHandle3 = default;
		uint num = 0u;
		if (m_pPvtBufferInfo.nLen != 0)
		{
			MediaProcessDefine.MV_JPEG_ENCODE_PARAM pstParam = new MediaProcessDefine.MV_JPEG_ENCODE_PARAM
			{
				enSrcPixelType = imagePixelType,
				nWidth = Convert.ToUInt16(Width),
				nHeight = Convert.ToUInt16(Height),
				nQuality = nJpegQuality,
				nMethodValue = 1u,
				pSrcData = gCHandle.AddrOfPinnedObject(),
				nSrcDataLen = m_pValidImageData.stDataChannel[0].nLen,
				nDstDataSize = m_pValidImageData.stDataChannel[0].nLen + m_pPvtBufferInfo.nLen
			};
			byte[] array = new byte[pstParam.nDstDataSize];
			gCHandle2 = GCHandle.Alloc(array, GCHandleType.Pinned);
			pstParam.pDstData = gCHandle2.AddrOfPinnedObject();
			gCHandle3 = GCHandle.Alloc(m_pPvtBufferInfo.bData, GCHandleType.Pinned);
			pstParam.pPvtData = gCHandle3.AddrOfPinnedObject();
			pstParam.nPvtDataLen = m_pPvtBufferInfo.nLen;
			num = MV_MP_EncodeJpeg(m_pImageHandle, ref pstParam);
			if (num == 0)
			{
				using FileStream fileStream = new FileStream(sFileName, FileMode.Create);
				fileStream.Write(array, 0, Convert.ToInt32(pstParam.nDstDataLen));
			}
		}
		else
		{
			MediaProcessDefine.MV_IMG_SAVE_TO_FILE_PARAM pstParam2 = new MediaProcessDefine.MV_IMG_SAVE_TO_FILE_PARAM
			{
				enPixelType = imagePixelType,
				pData = gCHandle.AddrOfPinnedObject(),
				nDataLen = m_pValidImageData.stDataChannel[0].nLen,
				nWidth = Convert.ToUInt16(Width),
				nHeight = Convert.ToUInt16(Height),
				enImageType = GetFileType(MVD_FILE_FORMAT.MVD_FILE_JPEG),
				nQuality = nJpegQuality,
				pImagePath = new byte[256]
			};
			byte[] bytes = Encoding.UTF8.GetBytes(sFileName);
			if ((long)bytes.Length >= 256L)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_FILE_PATH, "File path length is too long.");
			}
			Array.Copy(bytes, pstParam2.pImagePath, bytes.Length);
			num = MV_MP_SaveImageToFile(m_pImageHandle, ref pstParam2);
		}
		gCHandle.Free();
		if (gCHandle2.IsAllocated)
		{
			gCHandle2.Free();
		}
		if (gCHandle3.IsAllocated)
		{
			gCHandle3.Free();
		}
		if (flag)
		{
			SwapImageData();
			PixelFormat = pixelFormat;
		}
		if (num != 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num));
		}
	}

	public void SetPixel(uint nRowId, uint nColId, byte[] pcDstVal)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		if (nRowId >= Height || nColId >= Width)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE);
		}
		if (pcDstVal == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL);
		}
		uint num = m_nWidth;
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 != m_enPixelFormat)
		{
			num = GetImageSize(m_enPixelFormat, m_nWidth, 1u);
		}
		if (num == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		if (num == m_nWidth * 3 / 2)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Current pixel format is not supported to set pixel.");
		}
		uint num2 = num / m_nWidth;
		uint num3 = 1u;
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
			num3 = 3u;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
			num3 = 4u;
			break;
		default:
			num3 = 1u;
			break;
		}
		if (pcDstVal.Length != num2 * num3)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "The length of pixel value doesn't match pixel format.");
		}
		uint num4 = nRowId * num + nColId * num2;
		MVD_IMAGE_DATA_INFO imageData = GetImageData();
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
		{
			for (int j = 0; j < num3; j++)
			{
				imageData.stDataChannel[j].arrDataBytes[num4] = pcDstVal[j];
			}
			break;
		}
		default:
		{
			for (int i = 0; i < num2; i++)
			{
				imageData.stDataChannel[0].arrDataBytes[num4 + i] = pcDstVal[i];
			}
			break;
		}
		}
	}

	public void SetPixel(int nX, int nY, List<byte> pixelValue)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		if (nX < 0 || nX >= Width || nY < 0 || nY >= Height)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE);
		}
		if (pixelValue == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL);
		}
		uint num = m_nWidth;
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 != m_enPixelFormat)
		{
			num = GetImageSize(m_enPixelFormat, m_nWidth, 1u);
		}
		if (num == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		if (num == m_nWidth * 3 / 2)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Current pixel format is not supported to set pixel.");
		}
		uint num2 = num / m_nWidth;
		uint num3 = 1u;
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
			num3 = 3u;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
			num3 = 4u;
			break;
		default:
			num3 = 1u;
			break;
		}
		if (pixelValue.Count != num2 * num3)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH, "The length of pixel value doesn't match pixel format.");
		}
		uint num4 = (uint)(nY * num + nX * num2);
		MVD_IMAGE_DATA_INFO imageData = GetImageData();
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
		{
			for (int j = 0; j < num3; j++)
			{
				imageData.stDataChannel[j].arrDataBytes[num4] = pixelValue[j];
			}
			break;
		}
		default:
		{
			for (int i = 0; i < num2; i++)
			{
				imageData.stDataChannel[0].arrDataBytes[num4 + i] = pixelValue[i];
			}
			break;
		}
		}
	}

	public List<byte> GetPixel(int nX, int nY)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		if (nX < 0 || nX >= Width || nY < 0 || nY >= Height)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE);
		}
		uint num = m_nWidth;
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4 != m_enPixelFormat && MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444 != m_enPixelFormat)
		{
			num = GetImageSize(m_enPixelFormat, m_nWidth, 1u);
		}
		if (num == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		if (num == m_nWidth * 3 / 2)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Current pixel format is not supported to set pixel.");
		}
		uint num2 = num / m_nWidth;
		uint num3 = 1u;
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
			num3 = 3u;
			break;
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
			num3 = 4u;
			break;
		default:
			num3 = 1u;
			break;
		}
		List<byte> list = new List<byte>();
		uint num4 = (uint)(nY * num + nX * num2);
		MVD_IMAGE_DATA_INFO imageData = GetImageData();
		switch (m_enPixelFormat)
		{
		case MVD_PIXEL_FORMAT.MVD_PIXEL_YUV_444:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_P3:
		case MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGBA_P4:
		{
			for (int j = 0; j < num3; j++)
			{
				list.Add(imageData.stDataChannel[j].arrDataBytes[num4]);
			}
			break;
		}
		default:
		{
			for (int i = 0; i < num2; i++)
			{
				list.Add(imageData.stDataChannel[0].arrDataBytes[num4 + i]);
			}
			break;
		}
		}
		return list;
	}

	public void ResizeImage(uint nDstWidth, uint nDstHeight, MVD_IMG_INTERPOLATION_TYPE enInterpolationType)
	{
		if (IntPtr.Zero == m_pImageHandle || Width == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER);
		}
		if (nDstWidth < 1 || nDstWidth > 65535 || nDstHeight < 1 || nDstHeight > 65535)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Out of image width [" + 1u + "," + 65535u + "] or height [" + 1u + "," + 65535u + "]");
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(PixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT);
		}
		Shallow2DeepCopy();
		if (GetImageSize(PixelFormat, nDstWidth, nDstHeight) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		CalcImageDataLen(PixelFormat, nDstWidth, nDstHeight, m_pBackupImageData);
		ReallocImageData(m_pBackupImageData);
		MediaProcessDefine.MV_SCALING_PARAM pstParam = new MediaProcessDefine.MV_SCALING_PARAM
		{
			nSrcWidth = Width,
			nSrcHeight = Height
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(m_pValidImageData.stDataChannel[0].arrDataBytes, 0, intPtr, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		pstParam.pSrcBuf = intPtr;
		pstParam.nSrcBufLen = m_pValidImageData.stDataChannel[0].nLen;
		pstParam.nDstWidth = nDstWidth;
		pstParam.nDstHeight = nDstHeight;
		IntPtr intPtr2 = Marshal.AllocHGlobal((int)m_pBackupImageData.stDataChannel[0].nSize);
		Marshal.Copy(m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, intPtr2, (int)m_pBackupImageData.stDataChannel[0].nSize);
		pstParam.pDstBuf = intPtr2;
		pstParam.nDstBufSize = m_pBackupImageData.stDataChannel[0].nSize;
		pstParam.enPixelType = imagePixelType;
		pstParam.iMethodValue = GetInterpolationType(enInterpolationType);
		uint num = MV_MP_Scaling(m_pImageHandle, ref pstParam);
		if (num != 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num));
		}
		Marshal.Copy(intPtr, m_pValidImageData.stDataChannel[0].arrDataBytes, 0, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(intPtr2, m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, (int)m_pBackupImageData.stDataChannel[0].nSize);
		Marshal.FreeHGlobal(intPtr);
		Marshal.FreeHGlobal(intPtr2);
		m_pBackupImageData.stDataChannel[0].nLen = pstParam.nDstBufLen;
		SwapImageData();
		Width = nDstWidth;
		Height = nDstHeight;
	}

	public void ClipImage(uint nClipX, uint nClipY, uint nClipWidth, uint nClipHeight)
	{
		if (IntPtr.Zero == m_pImageHandle || m_nWidth == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize the image resource first.");
		}
		if (nClipX < 0 || nClipX >= m_nWidth || nClipY < 0 || nClipY >= m_nHeight || nClipWidth < 1 || nClipX + nClipWidth > m_nWidth || nClipHeight < 1 || nClipY + nClipHeight > m_nHeight)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Unsupported ROI parameter.");
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(m_enPixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format.");
		}
		Shallow2DeepCopy();
		if (GetImageSize(m_enPixelFormat, nClipWidth, nClipHeight) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		CalcImageDataLen(PixelFormat, nClipWidth, nClipHeight, m_pBackupImageData);
		ReallocImageData(m_pBackupImageData);
		MediaProcessDefine.MV_CLIP_PARAM pstParam = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(m_pValidImageData.stDataChannel[0].arrDataBytes, 0, intPtr, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		pstParam.pSrcBuf = intPtr;
		pstParam.nSrcBufLen = m_pValidImageData.stDataChannel[0].nLen;
		IntPtr intPtr2 = Marshal.AllocHGlobal((int)m_pBackupImageData.stDataChannel[0].nSize);
		Marshal.Copy(m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, intPtr2, (int)m_pBackupImageData.stDataChannel[0].nSize);
		pstParam.pDstBuf = intPtr2;
		pstParam.nDstBufSize = m_pBackupImageData.stDataChannel[0].nSize;
		pstParam.nSrcWidth = m_nWidth;
		pstParam.nSrcHeight = m_nHeight;
		pstParam.enPixelType = imagePixelType;
		pstParam.nClipX = nClipX;
		pstParam.nClipY = nClipY;
		pstParam.nClipWidth = nClipWidth;
		pstParam.nClipHeight = nClipHeight;
		uint num = MV_MP_Clip(m_pImageHandle, ref pstParam);
		if (num != 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num), "Internal component error(Fail to clip the image).");
		}
		Marshal.Copy(intPtr, m_pValidImageData.stDataChannel[0].arrDataBytes, 0, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(intPtr2, m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, (int)m_pBackupImageData.stDataChannel[0].nSize);
		Marshal.FreeHGlobal(intPtr);
		Marshal.FreeHGlobal(intPtr2);
		m_pBackupImageData.stDataChannel[0].nLen = pstParam.nDstBufLen;
		SwapImageData();
		m_nWidth = nClipWidth;
		m_nHeight = nClipHeight;
	}

	public unsafe void RotateImage(MVD_IMG_ROTATION_ANGLE enRotationAngle)
	{
		if (IntPtr.Zero == m_pImageHandle || m_nWidth == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize the image resource first.");
		}
		if (enRotationAngle < MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_MIN || enRotationAngle > MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_270)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Unsupported rotation angle.");
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(m_enPixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format.");
		}
		Shallow2DeepCopy();
		if (GetImageSize(m_enPixelFormat, m_nWidth, m_nHeight) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		CalcImageDataLen(PixelFormat, m_nWidth, m_nHeight, m_pBackupImageData);
		ReallocImageData(m_pBackupImageData);
		uint nWidth = m_nWidth;
		uint nHeight = m_nHeight;
		if (MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_MIN == enRotationAngle || MVD_IMG_ROTATION_ANGLE.MVD_IMG_ROTATION_270 == enRotationAngle)
		{
			nWidth = m_nHeight;
			nHeight = m_nWidth;
		}
		// 反编译把 byte[] 的 fixed 指针写成了 IntPtr*；原件数组元素为 byte，按 byte* 固定后转 IntPtr。
		fixed (byte* arrDataBytes = m_pValidImageData.stDataChannel[0].arrDataBytes)
		{
			fixed (byte* arrDataBytes2 = m_pBackupImageData.stDataChannel[0].arrDataBytes)
			{
				MediaProcessDefine.MV_ROTATE_PARAM pstParam = new MediaProcessDefine.MV_ROTATE_PARAM
				{
					pSrcBuf = (IntPtr)arrDataBytes,
					nSrcBufLen = m_pValidImageData.stDataChannel[0].nLen,
					pDstBuf = (IntPtr)arrDataBytes2,
					nDstBufSize = m_pBackupImageData.stDataChannel[0].nSize,
					enPixelType = GetImagePixelType(m_enPixelFormat),
					nWidth = m_nWidth,
					nHeight = m_nHeight,
					nSrcStep = GetImageSize(m_enPixelFormat, m_nWidth, 1u),
					nDstStep = GetImageSize(m_enPixelFormat, nWidth, 1u),
					enRotationAngle = GetMediaImageRotationAngle(enRotationAngle),
					nKernelSize = 64u
				};
				uint num = MV_MP_Rotate(m_pImageHandle, ref pstParam);
				if (num != 0)
				{
					throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num), "Internal component error(Fail to rotate the image).");
				}
				m_pBackupImageData.stDataChannel[0].nLen = pstParam.nDstBufLen;
				m_pBackupImageData.stDataChannel[0].nRowStep = pstParam.nDstStep;
			}
		}
		SwapImageData();
		m_nWidth = nWidth;
		m_nHeight = nHeight;
	}

	public void FlipImage(MVD_IMG_FLIP_TYPE enFlipType)
	{
		if (IntPtr.Zero == m_pImageHandle || m_nWidth == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_CALLORDER, "Please initialize the image resource first.");
		}
		if (enFlipType < MVD_IMG_FLIP_TYPE.MVD_IMG_FLIP_MIN || enFlipType > MVD_IMG_FLIP_TYPE.MVD_IMG_FLIP_HORIZONTAL)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE, "Unsupported flip type.");
		}
		MediaProcessDefine.MV_PIXEL_TYPE imagePixelType = GetImagePixelType(m_enPixelFormat);
		if (imagePixelType == MediaProcessDefine.MV_PIXEL_TYPE.PixelType_Undefined)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format.");
		}
		Shallow2DeepCopy();
		if (GetImageSize(m_enPixelFormat, m_nWidth, m_nHeight) == 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_SUPPORT, "Unsupported pixel format, or invalid combination of pixel format and width.");
		}
		CalcImageDataLen(PixelFormat, m_nWidth, m_nHeight, m_pBackupImageData);
		ReallocImageData(m_pBackupImageData);
		uint nWidth = m_nWidth;
		uint nHeight = m_nHeight;
		MediaProcessDefine.MV_FLIP_PARAM pstParam = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(m_pValidImageData.stDataChannel[0].arrDataBytes, 0, intPtr, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		pstParam.pSrcBuf = intPtr;
		pstParam.nSrcBufLen = m_pValidImageData.stDataChannel[0].nLen;
		IntPtr intPtr2 = Marshal.AllocHGlobal(Convert.ToInt32(m_pBackupImageData.stDataChannel[0].nSize));
		Marshal.Copy(m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, intPtr2, Convert.ToInt32(m_pBackupImageData.stDataChannel[0].nSize));
		pstParam.pDstBuf = intPtr2;
		pstParam.nDstBufSize = m_pBackupImageData.stDataChannel[0].nSize;
		pstParam.enPixelType = GetImagePixelType(m_enPixelFormat);
		pstParam.nWidth = m_nWidth;
		pstParam.nHeight = m_nHeight;
		pstParam.nSrcStep = GetImageSize(m_enPixelFormat, m_nWidth, 1u);
		pstParam.nDstStep = GetImageSize(m_enPixelFormat, nWidth, 1u);
		pstParam.enFlipType = GetMediaImageFlipType(enFlipType);
		uint num = MV_MP_Flip(m_pImageHandle, ref pstParam);
		if (num != 0)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, GetErrorCode(num), "Internal component error(Fail to flip image).");
		}
		Marshal.Copy(intPtr, m_pValidImageData.stDataChannel[0].arrDataBytes, 0, Convert.ToInt32(m_pValidImageData.stDataChannel[0].nLen));
		Marshal.Copy(intPtr2, m_pBackupImageData.stDataChannel[0].arrDataBytes, 0, Convert.ToInt32(m_pBackupImageData.stDataChannel[0].nSize));
		Marshal.FreeHGlobal(intPtr);
		Marshal.FreeHGlobal(intPtr2);
		m_pBackupImageData.stDataChannel[0].nLen = pstParam.nDstBufLen;
		SwapImageData();
		m_nWidth = nWidth;
		m_nHeight = nHeight;
	}

	public void Dispose()
	{
		Dispose(bDisposeStatus: true);
	}

	protected virtual void Dispose(bool bDisposeStatus)
	{
		if (!_IsDisposed)
		{
			DeInit();
			_IsDisposed = true;
		}
	}

	public unsafe void SetData(byte[][] data)
	{
		if (data == null)
		{
			throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_TOOL, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Data is not null.");
		}
		fixed (byte* ptr = data[0])
		{
			fixed (byte* ptr2 = data[1])
			{
				if (COMM_BASE_DATA_TYPE.COMM_BASE_TYPE_IMAGE_DATA != ((HeadCommon)Marshal.PtrToStructure((IntPtr)ptr, typeof(HeadCommon))).Type)
				{
					throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Type not supported.");
				}
				ImageHeadComm imageHeadComm = (ImageHeadComm)Marshal.PtrToStructure((IntPtr)ptr2, typeof(ImageHeadComm));
				MVD_IMAGE_DATA_INFO mVD_IMAGE_DATA_INFO = new MVD_IMAGE_DATA_INFO();
				if (PixelFormatCommon.COMM_PIXEL_MONO_08 == imageHeadComm.Pixelformat)
				{
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nRowStep = (uint)imageHeadComm.Width;
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nLen = (uint)(imageHeadComm.Width * imageHeadComm.Height);
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nSize = (uint)(imageHeadComm.Width * imageHeadComm.Height);
					mVD_IMAGE_DATA_INFO.stDataChannel[0].arrDataBytes = data[2];
					InitImage((uint)imageHeadComm.Width, (uint)imageHeadComm.Height, MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08, mVD_IMAGE_DATA_INFO);
					return;
				}
				if (PixelFormatCommon.COMM_PIXEL_RGB24_C3 == imageHeadComm.Pixelformat)
				{
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nRowStep = (uint)(imageHeadComm.Width * 3);
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nLen = (uint)(imageHeadComm.Width * imageHeadComm.Height * 3);
					mVD_IMAGE_DATA_INFO.stDataChannel[0].nSize = (uint)(imageHeadComm.Width * imageHeadComm.Height * 3);
					mVD_IMAGE_DATA_INFO.stDataChannel[0].arrDataBytes = data[2];
					InitImage((uint)imageHeadComm.Width, (uint)imageHeadComm.Height, MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3, mVD_IMAGE_DATA_INFO);
					return;
				}
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Image format not supported.");
			}
		}
	}

	public byte[][] GetData()
	{
		Marshal.StructureToPtr((object)new HeadCommon
		{
			Version = COMM_DATA_VERSION_INFO.COMM_DATA_VERSION_440,
			Source = COMM_DATA_SOURCE_INFO.COMM_DATA_SOURCE_MVDSDK,
			Type = COMM_BASE_DATA_TYPE.COMM_BASE_TYPE_IMAGE_DATA
		}, pHeadComm, true);
		Marshal.Copy(pHeadComm, byteHead, 0, Marshal.SizeOf(typeof(HeadCommon)));
		MVD_IMAGE_DATA_INFO imageData = GetImageData();
		if (MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08 == m_enPixelFormat)
		{
			Marshal.StructureToPtr((object)new ImageHeadComm
			{
				Width = (int)Width,
				Height = (int)Height,
				DataLen = (uint)imageData.stDataChannel[0].arrDataBytes.Length,
				Pixelformat = PixelFormatCommon.COMM_PIXEL_MONO_08
			}, pImageHead, true);
			Marshal.Copy(pImageHead, byteImageHead, 0, Marshal.SizeOf(typeof(ImageHeadComm)));
		}
		else
		{
			if (MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3 != m_enPixelFormat)
			{
				throw new MvdException(MVD_MODULE_TYPE.MVD_MODUL_IMAGE, MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL, "Image format not supported.");
			}
			Marshal.StructureToPtr((object)new ImageHeadComm
			{
				Width = (int)(Width * 3),
				Height = (int)(Height * 3),
				DataLen = (uint)imageData.stDataChannel[0].arrDataBytes.Length,
				Pixelformat = PixelFormatCommon.COMM_PIXEL_RGB24_C3
			}, pImageHead, true);
			Marshal.Copy(pImageHead, byteImageHead, 0, Marshal.SizeOf(typeof(ImageHeadComm)));
		}
		data[0] = byteHead;
		data[1] = byteImageHead;
		data[2] = imageData.stDataChannel[0].arrDataBytes;
		return data;
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static int MV_MP_GetVersion()
	{
		throw new NotImplementedException("原生入口 MV_MP_GetVersion 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static IntPtr MV_MP_CreateHandle()
	{
		throw new NotImplementedException("原生入口 MV_MP_CreateHandle 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_DestroyHandle(IntPtr hHandle)
	{
		throw new NotImplementedException("原生入口 MV_MP_DestroyHandle 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_GetPixelSize(MediaProcessDefine.MV_PIXEL_TYPE enType, ushort nWidth, ushort nHeight)
	{
		throw new NotImplementedException("原生入口 MV_MP_GetPixelSize 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_SaveImage(IntPtr hHandle, ref MediaProcessDefine.MV_IMG_CONVERT_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_SaveImage 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_SaveImageToFile(IntPtr hHandle, ref MediaProcessDefine.MV_IMG_SAVE_TO_FILE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_SaveImageToFile 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_EncodeJpeg(IntPtr hHandle, ref MediaProcessDefine.MV_JPEG_ENCODE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_EncodeJpeg 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_DecodeJpeg(IntPtr hHandle, ref MediaProcessDefine.MV_JPEG_DECODE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_DecodeJpeg 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_SetRecordParam(IntPtr hHandle, MediaProcessDefine.MV_RECORD_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_SetRecordParam 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_InputData(IntPtr hHandle, IntPtr pData, uint nDataLen)
	{
		throw new NotImplementedException("原生入口 MV_MP_InputData 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_StopRecord(IntPtr hHandle)
	{
		throw new NotImplementedException("原生入口 MV_MP_StopRecord 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_ConvertPixelType(IntPtr hHandle, ref MediaProcessDefine.MV_PIXEL_CONVERT_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_ConvertPixelType 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_Scaling(IntPtr hHandle, ref MediaProcessDefine.MV_SCALING_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_Scaling 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_Clip(IntPtr hHandle, ref MediaProcessDefine.MV_CLIP_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_Clip 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_Rotate(IntPtr hHandle, ref MediaProcessDefine.MV_ROTATE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_Rotate 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_Flip(IntPtr hHandle, ref MediaProcessDefine.MV_FLIP_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_Flip 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_Decode(IntPtr hHandle, ref MediaProcessDefine.MV_DECODE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_Decode 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_DecodeFromFile(IntPtr hHandle, ref MediaProcessDefine.MV_DECODE_FROM_FILE_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_DecodeFromFile 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_GetImageInfo(IntPtr hHandle, ref MediaProcessDefine.GET_INFO_PARAM pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_GetImageInfo 尚未托管实现");
	}

	// 原 DllImport("MVDMediaProcess.dll")：原厂原生入口，本产品不链接原厂原生库，收敛为托管 seam。
	private static uint MV_MP_SavePointCloudDataEx(IntPtr hHandle, ref MediaProcessDefine.MV_POINT_CLOUD_DATA_EX pstParam)
	{
		throw new NotImplementedException("原生入口 MV_MP_SavePointCloudDataEx 尚未托管实现");
	}
}
