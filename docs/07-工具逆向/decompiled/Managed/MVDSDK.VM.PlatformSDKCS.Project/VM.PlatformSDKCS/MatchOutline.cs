using System.Collections.Generic;

namespace VM.PlatformSDKCS;

public class MatchOutline : IBaseData
{
	public List<MatchPoint> MatchOutlinePoints { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_MATCHOUTLINE;

	public MatchOutline()
	{
		MatchOutlinePoints = new List<MatchPoint>();
	}

	public MatchOutline(List<MatchPoint> matchOutlinePoints)
	{
		MatchOutlinePoints = matchOutlinePoints;
	}
}
