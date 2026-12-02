using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.CSharp.Refactoring;
using ICSharpCode.NRefactory.CSharp.Resolver;
using ICSharpCode.NRefactory.CSharp.TypeSystem;
using ICSharpCode.NRefactory.TypeSystem;

namespace SunEyeVision.CodeCompletion.DataItems;

/// <summary>
/// Completion item that introduces a using declaration.
/// </summary>
internal class ImportCompletionData : EntityCompletionData
{
	private string insertUsing;

	private string insertionText;

	public ImportCompletionData(ITypeDefinition typeDef, CSharpTypeResolveContext contextAtCaret, bool useFullName)
		: base((IEntity)(object)typeDef)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		Description = "using " + ((INamedElement)typeDef).Namespace + ";";
		if (useFullName)
		{
			TypeSystemAstBuilder val = new TypeSystemAstBuilder(new CSharpResolver(contextAtCaret));
			insertionText = ((AstNode)val.ConvertType((IType)(object)typeDef)).ToString((CSharpFormattingOptions)null);
		}
		else
		{
			insertionText = ((IEntity)typeDef).Name;
			insertUsing = ((INamedElement)typeDef).Namespace;
		}
	}
}
