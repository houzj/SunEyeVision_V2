namespace SunEyeVision.SourceContracts;

public interface IGroupRunParam
{
	string DisplayForGroupType { get; }

	IDecorate SupportDisplayForGroupData();
}
