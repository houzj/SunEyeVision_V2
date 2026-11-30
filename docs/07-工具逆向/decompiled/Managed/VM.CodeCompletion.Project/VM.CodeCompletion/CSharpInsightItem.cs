using System.Text;
using System.Windows.Controls;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.Documentation;
using ICSharpCode.NRefactory.TypeSystem;
using ICSharpCode.NRefactory.Xml;
using VM.CodeCompletion.DataItems;

namespace VM.CodeCompletion;

public sealed class CSharpInsightItem
{
	public readonly IParameterizedMember Method;

	private TextBlock header;

	private int highlightedParameterIndex = -1;

	private string documentation;

	public object Header
	{
		get
		{
			if (header == null)
			{
				header = new TextBlock();
				GenerateHeader();
			}
			return header;
		}
	}

	public object Content => Documentation;

	public string Documentation
	{
		get
		{
			if (documentation == null)
			{
				if (((IEntity)Method).Documentation == null)
				{
					documentation = "";
				}
				else
				{
					documentation = EntityCompletionData.XmlDocumentationToText(DocumentationComment.op_Implicit(((IEntity)Method).Documentation));
				}
			}
			return documentation;
		}
	}

	public CSharpInsightItem(IParameterizedMember method)
	{
		Method = method;
	}

	public void HighlightParameter(int parameterIndex)
	{
		if (highlightedParameterIndex != parameterIndex)
		{
			highlightedParameterIndex = parameterIndex;
			if (header != null)
			{
				GenerateHeader();
			}
		}
	}

	private void GenerateHeader()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		CSharpAmbience val = new CSharpAmbience();
		val.ConversionFlags = (ConversionFlags)879;
		StringBuilder stringBuilder = new StringBuilder();
		TokenWriter val2 = (TokenWriter)(object)new ParameterHighlightingOutputFormatter(stringBuilder, highlightedParameterIndex);
		val.ConvertSymbol((ISymbol)(object)Method, val2, FormattingOptionsFactory.CreateSharpDevelop());
		XmlDocumentationElement val3 = XmlDocumentationElement.Get((IEntity)(object)Method, true);
		val.ConversionFlags = (ConversionFlags)256;
		HighlightedInlineBuilder val4 = new HighlightedInlineBuilder(stringBuilder.ToString());
		header.Inlines.Clear();
		header.Inlines.AddRange(val4.CreateRuns());
	}
}
