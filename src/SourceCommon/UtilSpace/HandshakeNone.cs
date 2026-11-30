namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

public class HandshakeNone : DetailedPortSettings
{
	protected override void Init()
	{
		base.Init();
		OutCTS = false;
		OutDSR = false;
		OutX = false;
		InX = false;
		RTSControl = RTSControlFlows.enable;
		DTRControl = DTRControlFlows.enable;
		TxContinueOnXOff = true;
		DSRSensitive = false;
	}
}
