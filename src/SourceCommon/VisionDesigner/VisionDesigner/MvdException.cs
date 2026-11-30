using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public class MvdException : ApplicationException
{
	private string m_strMsg;

	private MVD_ERROR_CODE m_enErrorCode;

	private MVD_MODULE_TYPE m_enModuleType;

	public override string Message => m_strMsg;

	public MVD_ERROR_CODE ErrorCode => m_enErrorCode;

	public MVD_MODULE_TYPE ModuleType => m_enModuleType;

	protected MvdException()
	{
		m_enErrorCode = MVD_ERROR_CODE.MVD_E_UNKNOW;
		m_enModuleType = MVD_MODULE_TYPE.MVD_MODULE_UNDEFINE;
		InitDefaultDescription();
	}

	public MvdException(MVD_MODULE_TYPE enModuleType, MVD_ERROR_CODE enErrCode)
	{
		m_enModuleType = enModuleType;
		m_enErrorCode = enErrCode;
		InitDefaultDescription();
	}

	public MvdException(MVD_MODULE_TYPE enModuleType, string strMsg)
	{
		m_enModuleType = enModuleType;
		m_enErrorCode = MVD_ERROR_CODE.MVD_E_UNKNOW;
		m_strMsg = strMsg;
	}

	public MvdException(MVD_MODULE_TYPE enModuleType, MVD_ERROR_CODE enErrCode, string strMsg)
	{
		m_enModuleType = enModuleType;
		m_enErrorCode = enErrCode;
		m_strMsg = strMsg;
	}

	private void InitDefaultDescription()
	{
		if (m_enErrorCode.GetHashCode() >= 268435456 && m_enErrorCode.GetHashCode() <= 285212671)
		{
			m_strMsg = "Algorithm error";
			return;
		}
		if ((uint)m_enErrorCode.GetHashCode() >= 2147483648u && (uint)m_enErrorCode.GetHashCode() <= 2147484927u)
		{
			m_strMsg = "Camera error";
			return;
		}
		switch (m_enErrorCode)
		{
		case MVD_ERROR_CODE.MVD_E_SUPPORT:
			m_strMsg = "Not supported function.";
			break;
		case MVD_ERROR_CODE.MVD_E_OVER_ABILITY:
			m_strMsg = "Beyond the limits of ability.";
			break;
		case MVD_ERROR_CODE.MVD_E_CALLORDER:
			m_strMsg = "Function call order is wrong.";
			break;
		case MVD_ERROR_CODE.MVD_E_PRECONDITION:
			m_strMsg = "Precondition error for current processing.";
			break;
		case MVD_ERROR_CODE.MVD_E_PARAMETER_RANGE:
			m_strMsg = "Parameter out of range limit.";
			break;
		case MVD_ERROR_CODE.MVD_E_PARAMETER_ILLEGAL:
			m_strMsg = "Illegal parameter. Such as a null pointer. ";
			break;
		case MVD_ERROR_CODE.MVD_E_PARAMETER_MATCH:
			m_strMsg = "Parameters do not match each other.";
			break;
		case MVD_ERROR_CODE.MVD_E_PARAMETER_GENERIC:
			m_strMsg = "General parameter error.";
			break;
		case MVD_ERROR_CODE.MVD_E_RESOURCE:
			m_strMsg = "Applying resource failed.";
			break;
		case MVD_ERROR_CODE.MVD_E_BUFOVER:
			m_strMsg = "Out of memory.";
			break;
		case MVD_ERROR_CODE.MVD_E_NOOUTBUF:
			m_strMsg = "No Avaliable Buffer.";
			break;
		case MVD_ERROR_CODE.MVD_E_NOENOUGH_BUF:
			m_strMsg = "Insufficient memory prepared.";
			break;
		case MVD_ERROR_CODE.MVD_E_FILE_PATH:
			m_strMsg = "Unsupported file path.";
			break;
		case MVD_ERROR_CODE.MVD_E_FILE_FORMAT:
			m_strMsg = "Unsupported file format.";
			break;
		case MVD_ERROR_CODE.MVD_E_FILE_CORRUPTED:
			m_strMsg = "Corrupted file.";
			break;
		case MVD_ERROR_CODE.MVD_E_FILE_GENERIC:
			m_strMsg = "General file error.";
			break;
		case MVD_ERROR_CODE.MVD_E_NODATA:
			m_strMsg = "No data.";
			break;
		case MVD_ERROR_CODE.MVD_E_ABNORMAL_IMAGE:
			m_strMsg = "Abnormal image.";
			break;
		case MVD_ERROR_CODE.MVD_E_VERSION:
			m_strMsg = "Version mismatches.";
			break;
		case MVD_ERROR_CODE.MVD_E_LOAD_LIBRARY:
			m_strMsg = "Load library failed.";
			break;
		case MVD_ERROR_CODE.MVD_E_RUNTIME:
			m_strMsg = "Wrong with running environment.";
			break;
		case MVD_ERROR_CODE.MVD_E_NO_AVAILABLE_DEVICE:
			m_strMsg = "No available device.";
			break;
		case MVD_ERROR_CODE.MVD_ALGORITHM_E_ALGORITHM:
			m_strMsg = "Unknown error on algorithms.";
			break;
		case MVD_ERROR_CODE.MVD_ALGORITHM_E_CONFIG:
			m_strMsg = "Wrong configuration.";
			break;
		default:
			m_strMsg = "Undefined application error.";
			break;
		}
	}
}
