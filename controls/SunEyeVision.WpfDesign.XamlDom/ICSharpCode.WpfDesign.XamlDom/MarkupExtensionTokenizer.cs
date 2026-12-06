using System.Collections.Generic;
using System.Text;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Tokenizer for markup extension attributes.
/// [MS-XAML 6.6.7.1]
/// </summary>
internal sealed class MarkupExtensionTokenizer
{
	private string text;

	private int pos;

	private List<MarkupExtensionToken> tokens = new List<MarkupExtensionToken>();

	private MarkupExtensionTokenizer()
	{
	}

	public static List<MarkupExtensionToken> Tokenize(string text)
	{
		MarkupExtensionTokenizer markupExtensionTokenizer = new MarkupExtensionTokenizer();
		markupExtensionTokenizer.text = text;
		markupExtensionTokenizer.Parse();
		return markupExtensionTokenizer.tokens;
	}

	private void AddToken(MarkupExtensionTokenKind kind, string val)
	{
		tokens.Add(new MarkupExtensionToken(kind, val));
	}

	private void Parse()
	{
		AddToken(MarkupExtensionTokenKind.OpenBrace, "{");
		Expect('{');
		ConsumeWhitespace();
		CheckNotEOF();
		StringBuilder stringBuilder = new StringBuilder();
		while (pos < text.Length && !char.IsWhiteSpace(text, pos) && text[pos] != '}')
		{
			stringBuilder.Append(text[pos++]);
		}
		AddToken(MarkupExtensionTokenKind.TypeName, stringBuilder.ToString());
		ConsumeWhitespace();
		while (pos < text.Length)
		{
			switch (text[pos])
			{
			case '}':
				AddToken(MarkupExtensionTokenKind.CloseBrace, "}");
				pos++;
				break;
			case '=':
				AddToken(MarkupExtensionTokenKind.Equals, "=");
				pos++;
				break;
			case ',':
				AddToken(MarkupExtensionTokenKind.Comma, ",");
				pos++;
				break;
			default:
				MembernameOrString();
				break;
			}
			ConsumeWhitespace();
		}
	}

	private void MembernameOrString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.text[pos] == '"' || this.text[pos] == '\'')
		{
			char c = this.text[pos++];
			CheckNotEOF();
			int num = -1;
			while (this.text[pos] != c || this.text[pos - 1] == '\\')
			{
				int num2 = pos;
				char c2 = this.text[pos++];
				bool flag = string.Concat(this.text[num2 - 1], c2) == "\\\\" && num2 - 1 != num;
				if ((c2 != '\\') | flag)
				{
					stringBuilder.Append(c2);
					if (flag)
					{
						num = num2;
					}
				}
				CheckNotEOF();
			}
			pos++;
			ConsumeWhitespace();
		}
		else
		{
			int num3 = 0;
			while (true)
			{
				CheckNotEOF();
				switch (this.text[pos])
				{
				case '\\':
					pos++;
					CheckNotEOF();
					stringBuilder.Append(this.text[pos++]);
					continue;
				case '{':
					stringBuilder.Append(this.text[pos++]);
					num3++;
					continue;
				case '}':
					if (num3 == 0)
					{
						break;
					}
					stringBuilder.Append(this.text[pos++]);
					num3--;
					continue;
				case ',':
				case '=':
					if (num3 == 0)
					{
						break;
					}
					stringBuilder.Append(this.text[pos++]);
					continue;
				default:
					stringBuilder.Append(this.text[pos++]);
					continue;
				}
				break;
			}
		}
		CheckNotEOF();
		string text = stringBuilder.ToString();
		if (this.text[pos] == '=')
		{
			AddToken(MarkupExtensionTokenKind.Membername, text.Trim());
		}
		else
		{
			AddToken(MarkupExtensionTokenKind.String, text);
		}
	}

	private void Expect(char c)
	{
		CheckNotEOF();
		if (text[pos] != c)
		{
			throw new XamlMarkupExtensionParseException("Expected '" + c + "'");
		}
		pos++;
	}

	private void ConsumeWhitespace()
	{
		while (pos < text.Length && char.IsWhiteSpace(text, pos))
		{
			pos++;
		}
	}

	private void CheckNotEOF()
	{
		if (pos >= text.Length)
		{
			throw new XamlMarkupExtensionParseException("Unexpected end of markup extension");
		}
	}
}
