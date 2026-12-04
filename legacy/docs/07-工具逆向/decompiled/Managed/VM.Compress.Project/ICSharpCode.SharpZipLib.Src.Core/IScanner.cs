namespace ICSharpCode.SharpZipLib.Src.Core;

public interface IScanner
{
	event MatchHandler Match;

	void Scan();
}
