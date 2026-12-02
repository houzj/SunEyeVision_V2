namespace SunEyeVision.Controls.Interface;

public interface IUpdateBridgeBase
{
	void UpdateAllUserData();

	void UpdateSignleBase(string key, IRefreshBridgeObject bridgeBase);
}
