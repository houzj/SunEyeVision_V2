namespace VM.GlobalScript.Support;

public interface ICommunicate
{
	bool InitCommuncate();

	bool SendData(string msg);
}
