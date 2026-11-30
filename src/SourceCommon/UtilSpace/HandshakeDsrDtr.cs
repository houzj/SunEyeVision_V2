namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

public class HandshakeDsrDtr : DetailedPortSettings
{
	protected override void Init()
	{
		base.Init();
		OutCTS = false;
		OutDSR = true;
		OutX = false;
		InX = false;
		RTSControl = RTSControlFlows.enable;
		DTRControl = DTRControlFlows.handshake;
		TxContinueOnXOff = true;
		DSRSensitive = false;
	}
}
