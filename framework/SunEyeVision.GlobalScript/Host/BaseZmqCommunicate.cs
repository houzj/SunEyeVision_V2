using System;

namespace SunEyeVision.GlobalScript.Support;

public class BaseZmqCommunicate : ICommunicate, IDisposable
{
	public ZmqDataContext zmqDataContext;

	public Func<string, string> GetReceiveData;

	public BaseZmqCommunicate(ZmqDataContext contex)
	{
		zmqDataContext = contex;
	}

	public virtual bool InitCommuncate()
	{
		return false;
	}

	public virtual bool SendData(string msg)
	{
		return false;
	}

	public virtual void Dispose()
	{
		throw new NotImplementedException();
	}
}
