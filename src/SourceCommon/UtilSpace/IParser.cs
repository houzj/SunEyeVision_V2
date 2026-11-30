namespace SunEyeVision.SourceCommon.UtilSpace.ExpEvalTS2;

public interface IParser
{
	ExpTreeNode ParseExpression(string exp);

	string ReMakeExpression(ExpTreeNode Tree);

	int Priority(string Operator);

	bool RegisterToken(string Token, Token tk_type);

	void Clear();
}
