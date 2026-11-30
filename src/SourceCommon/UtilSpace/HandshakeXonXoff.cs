namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

public class HandshakeXonXoff : DetailedPortSettings
{
	protected override void Init()
	{
		base.Init();
		OutCTS = false;
		OutDSR = false;
		OutX = true;
		InX = true;
		RTSControl = RTSControlFlows.enable;
		DTRControl = DTRControlFlows.enable;
		TxContinueOnXOff = true;
		DSRSensitive = false;
		XonChar = '\u0011';
		XoffChar = '\u0013';
	}
}
