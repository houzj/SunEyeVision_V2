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
		((TextWriterTokenWriter)this).StartNode(node);
	}

	public override void EndNode(AstNode node)
	{
		((TextWriterTokenWriter)this).EndNode(node);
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
