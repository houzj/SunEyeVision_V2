namespace Script.Algorithm;

public enum CommandStatus
{
	HeartBeat = 4001,
	SetShellContent,
	GetParams,
	GetSubResult,
	Process,
	SetModuleOutput,
	CloseModule,
	SendAgain,
	SetRefrences,
	UpdateCode,
	ExportSln
}
