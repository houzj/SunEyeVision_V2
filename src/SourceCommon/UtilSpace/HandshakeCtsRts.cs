namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

public class HandshakeCtsRts : DetailedPortSettings
{
	protected override void Init()
	{
		base.Init();
		OutCTS = true;
		OutDSR = false;
		OutX = false;
		InX = false;
		RTSControl = RTSControlFlows.handshake;
		DTRControl = DTRControlFlows.enable;
		TxContinueOnXOff = true;
		DSRSensitive = false;
	}
}
