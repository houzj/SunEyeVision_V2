namespace SunEyeVision.SourceContracts;

public interface IGroupRunParamWithMultiParams : IGroupRunParam
{
	object GetAllData();

	void SetAllData(object data);

	void Clear();
}
