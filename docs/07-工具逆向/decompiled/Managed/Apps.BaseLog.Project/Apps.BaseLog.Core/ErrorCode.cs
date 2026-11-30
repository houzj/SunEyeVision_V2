namespace Apps.BaseLog.Core;

public enum ErrorCode
{
	GenericFailure,
	WriteFailure,
	FlushFailure,
	CloseFailure,
	FileOpenFailure,
	MissingLayout,
	AddressParseFailure
}
