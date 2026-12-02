using System;
using System.IO;
using System.Text.RegularExpressions;
using ICSharpCode.NRefactory;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.CSharp.Completion;
using ICSharpCode.NRefactory.CSharp.Resolver;
using ICSharpCode.NRefactory.CSharp.TypeSystem;
using ICSharpCode.NRefactory.Editor;
using ICSharpCode.NRefactory.TypeSystem;

namespace SunEyeVision.CodeCompletion;

public sealed class CSharpCompletionContext
{
	public readonly IDocument OriginalDocument;

	public readonly int OriginalOffset;

	public readonly string OriginalUsings;

	public readonly string OriginalVariables;

	public readonly string OriginalNamespace;

	public readonly int Offset;

	public readonly IDocument Document;

	public readonly ICompilation Compilation;

	public readonly IProjectContent ProjectContent;

	public readonly CSharpResolver Resolver;

	public readonly CSharpTypeResolveContext TypeResolveContextAtCaret;

	public readonly ICompletionContextProvider CompletionContextProvider;

	private static Regex replaceRegex = new Regex("[^a-zA-Z0-9_]");

	/// <summary>
	/// Initializes a new instance of the <see cref="T:SunEyeVision.CodeCompletion.CSharpCompletionContext" /> class.
	/// </summary>
	/// <param name="document">The document, make sure the FileName property is set on the document.</param>
	/// <param name="offset">The offset.</param>
	/// <param name="projectContent">Content of the project.</param>
	/// <param name="usings">The usings.</param>
	/// <param name="variables">The variables</param>
	public CSharpCompletionContext(IDocument document, int offset, IProjectContent projectContent, string usings = null, string variables = null, string @namespace = null)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		OriginalDocument = document;
		OriginalOffset = offset;
		OriginalUsings = usings;
		OriginalVariables = variables;
		OriginalNamespace = @namespace;
		Document = PrepareCompletionDocument(document, ref offset, usings, variables, @namespace);
		Offset = offset;
		SyntaxTree val = new CSharpParser().Parse((ITextSource)(object)Document, Document.FileName);
		((AstNode)val).Freeze();
		CSharpUnresolvedFile val2 = val.ToTypeSystem();
		ProjectContent = projectContent.AddOrUpdateFiles(new IUnresolvedFile[1] { (IUnresolvedFile)val2 });
		Compilation = ProjectContent.CreateCompilation();
		TextLocation location = Document.GetLocation(Offset);
		Resolver = val2.GetResolver(Compilation, location);
		TypeResolveContextAtCaret = val2.GetTypeResolveContext(Compilation, location);
		CompletionContextProvider = (ICompletionContextProvider)new DefaultCompletionContextProvider(Document, val2);
	}

	private static IDocument PrepareCompletionDocument(IDocument document, ref int offset, string usings = null, string variables = null, string @namespace = null)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(document.FileName))
		{
			return document;
		}
		string extension = Path.GetExtension(document.FileName);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(document.FileName);
		if (string.IsNullOrEmpty(extension) || string.IsNullOrEmpty(fileNameWithoutExtension))
		{
			return document;
		}
		if (extension.ToLower() == ".csx")
		{
			string text = replaceRegex.Replace(fileNameWithoutExtension, "");
			text = text.TrimStart('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
			string empty = string.Empty;
			empty = empty + usings + Environment.NewLine;
			if (@namespace != null)
			{
				empty = empty + "namespace " + @namespace + " {" + Environment.NewLine;
			}
			empty = empty + "public static class " + text + " {" + Environment.NewLine;
			empty = empty + "public static void Main() {" + Environment.NewLine;
			empty = empty + variables + Environment.NewLine;
			string text2 = "}" + Environment.NewLine + "}" + Environment.NewLine;
			if (@namespace != null)
			{
				text2 = text2 + "}" + Environment.NewLine;
			}
			string text3 = empty + document.Text + Environment.NewLine + text2;
			offset += empty.Length;
			return (IDocument)new ReadOnlyDocument((ITextSource)new StringTextSource(text3), document.FileName);
		}
		return document;
	}
}
