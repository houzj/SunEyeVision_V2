namespace SunEyeVision.SourceContracts;

public interface IUpdateBridgeBase
{
	void UpdateAllUserData();

	void UpdateSignleBase(string key, IRefreshBridgeObject bridgeBase);
}
