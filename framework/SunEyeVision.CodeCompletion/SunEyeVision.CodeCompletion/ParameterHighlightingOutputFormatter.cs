using System.IO;
using System.Text;
using ICSharpCode.NRefactory.CSharp;

namespace SunEyeVision.CodeCompletion;

internal sealed class ParameterHighlightingOutputFormatter : TextWriterTokenWriter
{
	private StringBuilder b;

	private int highlightedParameterIndex;

	private int parameterIndex;

	internal int parameterStartOffset;

	internal int parameterLength;

	public ParameterHighlightingOutputFormatter(StringBuilder b, int highlightedParameterIndex)
		: base((TextWriter)new StringWriter(b))
	{
		this.b = b;
		this.highlightedParameterIndex = highlightedParameterIndex;
	}

	public override void StartNode(AstNode node)
	{
		if (parameterIndex == highlightedParameterIndex && node is ParameterDeclaration)
		{
			parameterStartOffset = b.Length;
		}
		// 原件对基类的非虚调用；强转直译会变 callvirt 回到本类重写 → 自递归，改用 base.。
		base.StartNode(node);
	}

	public override void EndNode(AstNode node)
	{
		base.EndNode(node);
		if (node is ParameterDeclaration)
		{
			if (parameterIndex == highlightedParameterIndex)
			{
				parameterLength = b.Length - parameterStartOffset;
			}
			parameterIndex++;
		}
	}
}
