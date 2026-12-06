namespace ICSharpCode.WpfDesign.XamlDom;

internal sealed class MarkupExtensionToken
{
	public readonly MarkupExtensionTokenKind Kind;

	public readonly string Value;

	public MarkupExtensionToken(MarkupExtensionTokenKind kind, string value)
	{
		Kind = kind;
		Value = value;
	}

	public override string ToString()
	{
		return string.Concat("[", Kind, " ", Value, "]");
	}
}
