using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class DetailedPortSettings
{
	public BasicPortSettings BasicSettings;

	public bool OutCTS = false;

	public bool OutDSR = false;

	public DTRControlFlows DTRControl = DTRControlFlows.disable;

	public bool DSRSensitive = false;

	public bool TxContinueOnXOff = true;

	public bool OutX = false;

	public bool InX = false;

	public bool ReplaceErrorChar = false;

	public RTSControlFlows RTSControl = RTSControlFlows.disable;

	public bool DiscardNulls = false;

	public bool AbortOnError = false;

	public char XonChar = '\u0011';

	public char XoffChar = '\u0013';

	public char ErrorChar = '\u0015';

	public char EOFChar = '\u0004';

	public char EVTChar = '\0';

	public DetailedPortSettings()
	{
		BasicSettings = new BasicPortSettings();
		Init();
	}

	protected virtual void Init()
	{
		BasicSettings.BaudRate = BaudRates.CBR_19200;
		BasicSettings.ByteSize = 8;
		BasicSettings.Parity = Parity.None;
		BasicSettings.StopBits = StopBits.one;
		OutCTS = false;
		OutDSR = false;
		DTRControl = DTRControlFlows.disable;
		DSRSensitive = false;
		TxContinueOnXOff = true;
		OutX = false;
		InX = false;
		ReplaceErrorChar = false;
		RTSControl = RTSControlFlows.disable;
		DiscardNulls = false;
		AbortOnError = false;
		XonChar = '\u0011';
		XoffChar = '\u0013';
		ErrorChar = '\u0015';
		EOFChar = '\u0004';
		EVTChar = '\0';
	}
}
