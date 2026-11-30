namespace SunEyeVision.SourceCommon.VMUtility.Internal;

internal class CanceledWorkItemsGroup
{
	public static readonly CanceledWorkItemsGroup NotCanceledWorkItemsGroup = new CanceledWorkItemsGroup();

	public bool IsCanceled { get; set; }

	public CanceledWorkItemsGroup()
	{
		IsCanceled = false;
	}
}
