using System.Collections.Generic;
using System.IO;
using System.Text;
using ICSharpCode.AvalonEdit;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.Editor;

namespace VM.CodeCompletion;

/// <summary>
/// Output formatter that creates a dictionary from AST nodes to segments in the output text.
/// </summary>
public class SegmentTrackingOutputFormatter : TextWriter
{
	private Dictionary<AstNode, ISegment> segments = new Dictionary<AstNode, ISegment>();

	private Stack<int> startOffsets = new Stack<int>();

	private readonly StringWriter stringWriter;

	public IDictionary<AstNode, ISegment> Segments => segments;

	public override Encoding Encoding => Encoding.Default;

	public SegmentTrackingOutputFormatter(StringWriter stringWriter)
	{
		this.stringWriter = stringWriter;
	}

	public static IDictionary<AstNode, ISegment> WriteNode(StringWriter writer, AstNode node, CSharpFormattingOptions policy, TextEditorOptions options)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		SegmentTrackingOutputFormatter segmentTrackingOutputFormatter = new SegmentTrackingOutputFormatter(writer);
		CSharpOutputVisitor val = new CSharpOutputVisitor((TextWriter)segmentTrackingOutputFormatter, policy);
		node.AcceptVisitor((IAstVisitor)(object)val);
		return segmentTrackingOutputFormatter.Segments;
	}
}
