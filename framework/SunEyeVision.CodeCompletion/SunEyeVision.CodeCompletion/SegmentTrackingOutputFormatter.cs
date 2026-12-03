using System.Collections.Generic;
using System.IO;
using System.Text;
using ICSharpCode.AvalonEdit;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.Editor;

namespace SunEyeVision.CodeCompletion;

/// <summary>
/// Output formatter that creates a dictionary from AST nodes to segments in the output text.
/// </summary>
public class SegmentTrackingOutputFormatter : TextWriter
{
	private Dictionary<AstNode, ICSharpCode.NRefactory.Editor.ISegment> segments = new Dictionary<AstNode, ICSharpCode.NRefactory.Editor.ISegment>();

	private Stack<int> startOffsets = new Stack<int>();

	private readonly StringWriter stringWriter;

	public IDictionary<AstNode, ICSharpCode.NRefactory.Editor.ISegment> Segments => segments;

	public override Encoding Encoding => Encoding.Default;

	public SegmentTrackingOutputFormatter(StringWriter stringWriter)
	{
		this.stringWriter = stringWriter;
	}

	public static IDictionary<AstNode, ICSharpCode.NRefactory.Editor.ISegment> WriteNode(StringWriter writer, AstNode node, CSharpFormattingOptions policy, ICSharpCode.AvalonEdit.TextEditorOptions options)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		SegmentTrackingOutputFormatter segmentTrackingOutputFormatter = new SegmentTrackingOutputFormatter(writer);
		CSharpOutputVisitor val = new CSharpOutputVisitor((TextWriter)segmentTrackingOutputFormatter, policy);
		node.AcceptVisitor((IAstVisitor)(object)val);
		return segmentTrackingOutputFormatter.Segments;
	}
}
