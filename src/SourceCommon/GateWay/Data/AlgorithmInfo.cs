namespace SunEyeVision.SourceCommon.GateWay.Data;

public class AlgorithmInfo
{
	public string AlgorithmName { get; set; }

	public object AlgorithmItem { get; set; }

	public AlgorithmInfo(string algorithmName, object algorithmItem)
	{
		AlgorithmName = algorithmName;
		AlgorithmItem = algorithmItem;
	}
}
