using System;

namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public class ErrorException : Exception
{
	public string _message;

	public long _messageId;

	public ErrorException(long MessageId, string Message)
	{
		_message = Message;
		_messageId = MessageId;
	}

	public ErrorException(string Message)
	{
		_message = Message;
	}

	public ErrorException(long MessageId)
	{
		_messageId = MessageId;
	}
}
