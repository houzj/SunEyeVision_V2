using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public class IndexData : IIndexData
{
	public string strParamKey;

	public bool bIsLoad;

	public byte[] pParamValue;

	string IIndexData.ParamKey => strParamKey;

	byte[] IIndexData.ParamValue => pParamValue;

	bool IIndexData.IsLoad
	{
		get
		{
			return bIsLoad;
		}
		set
		{
			if (bIsLoad != value)
			{
				bIsLoad = value;
			}
		}
	}
}
