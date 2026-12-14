using System;

namespace Script.Algorithm;

public class BaseZmqCommunicate : ICommunicate, IDisposable
{
	public ZmqDataContext zmqDataContext;

	public Action<string> GetReceiveData;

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

	public virtual bool ReceiveData(ref string msg)
	{
		throw new NotImplementedException();
	}
}
