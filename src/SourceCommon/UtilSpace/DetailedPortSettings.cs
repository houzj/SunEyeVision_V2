using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class DetailedPortSettings
{
	public BasicPortSettings BasicSettings;

	public bool OutCTS;

	public bool OutDSR;

	public DTRControlFlows DTRControl;

	public bool DSRSensitive;

	public bool TxContinueOnXOff = true;

	public bool OutX;

	public bool InX;

	public bool ReplaceErrorChar;

	public RTSControlFlows RTSControl;

	public bool DiscardNulls;

	public bool AbortOnError;

	public char XonChar = '\u0011';

	public char XoffChar = '\u0013';

	public char ErrorChar = '\u0015';

	public char EOFChar = '\u0004';

	public char EVTChar;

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
