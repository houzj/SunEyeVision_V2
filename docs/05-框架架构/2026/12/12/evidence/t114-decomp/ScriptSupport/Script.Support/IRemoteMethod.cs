namespace Script.Support;

internal interface IRemoteMethod
{
	object Invoke(string lcMethod, object[] Parameters);
}
