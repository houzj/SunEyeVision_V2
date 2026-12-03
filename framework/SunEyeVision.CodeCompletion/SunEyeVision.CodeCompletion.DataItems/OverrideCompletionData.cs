using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.CSharp.Refactoring;
using ICSharpCode.NRefactory.CSharp.Resolver;
using ICSharpCode.NRefactory.CSharp.TypeSystem;
using ICSharpCode.NRefactory.Editor;
using ICSharpCode.NRefactory.TypeSystem;

namespace SunEyeVision.CodeCompletion.DataItems;

/// <summary>
/// Item for 'override' completion.
/// </summary>
internal class OverrideCompletionData : EntityCompletionData
{
	private readonly int declarationBegin;

	private readonly CSharpTypeResolveContext contextAtCaret;

	public OverrideCompletionData(int declarationBegin, IMember m, CSharpTypeResolveContext contextAtCaret)
		: base((IEntity)(object)m)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		this.declarationBegin = declarationBegin;
		this.contextAtCaret = contextAtCaret;
		CSharpAmbience val = new CSharpAmbience
		{
			ConversionFlags = (ConversionFlags)259
		};
		CompletionText = val.ConvertSymbol((ISymbol)(object)m);
	}

	public override void Complete(TextArea textArea, ICSharpCode.AvalonEdit.Document.ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected Obj, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Invalid comparison between Unknown and I4
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		if (declarationBegin > completionSegment.Offset)
		{
			base.Complete(textArea, completionSegment, insertionRequestEventArgs);
			return;
		}
		TypeSystemAstBuilder val = new TypeSystemAstBuilder(new CSharpResolver(contextAtCaret))
		{
			ShowTypeParameterConstraints = false,
			GenerateBody = true
		};
		EntityDeclaration val2 = val.ConvertEntity(Entity);
		val2.Modifiers = (Modifiers)(val2.Modifiers & (Modifiers)(-49));
		val2.Modifiers = (Modifiers)(val2.Modifiers | (Modifiers)0x100);
		if (!Entity.IsAbstract)
		{
			if ((int)((ISymbol)Entity).SymbolKind == 6)
			{
				InvocationExpression val3 = ((Expression)new BaseReferenceExpression()).Invoke(Entity.Name, ParametersToExpressions(Entity));
				BlockStatement childByRole = ((AstNode)val2).GetChildByRole<BlockStatement>(Roles.Body);
				childByRole.Statements.Clear();
				if (TypeSystemExtensions.IsKnownType(((IMember)(IMethod)Entity).ReturnType, (KnownTypeCode)19))
				{
					childByRole.Statements.Add((Statement)new ExpressionStatement((Expression)(object)val3));
				}
				else
				{
					childByRole.Statements.Add((Statement)new ReturnStatement((Expression)(object)val3));
				}
			}
			else if ((int)((ISymbol)Entity).SymbolKind == 4 || (int)((ISymbol)Entity).SymbolKind == 3)
			{
				Expression val4 = (((int)((ISymbol)Entity).SymbolKind != 4) ? ((Expression)(object)((Expression)new BaseReferenceExpression()).Member(Entity.Name)) : ((Expression)(object)((Expression)new BaseReferenceExpression()).Indexer(ParametersToExpressions(Entity))));
				BlockStatement body = ((AstNode)val2).GetChildByRole<Accessor>(PropertyDeclaration.GetterRole).Body;
				if (!((AstNode)body).IsNull)
				{
					body.Statements.Clear();
					body.Add((Statement)new ReturnStatement(val4.Clone()));
				}
				BlockStatement body2 = ((AstNode)val2).GetChildByRole<Accessor>(PropertyDeclaration.SetterRole).Body;
				if (!((AstNode)body2).IsNull)
				{
					body2.Statements.Clear();
					body2.Add((Statement)new ExpressionStatement((Expression)new AssignmentExpression(val4.Clone(), (Expression)new IdentifierExpression("value"))));
				}
			}
		}
		TextDocument document = textArea.Document;
		StringWriter stringWriter = new StringWriter();
		CSharpFormattingOptions val5 = FormattingOptionsFactory.CreateSharpDevelop();
		IDictionary<AstNode, ICSharpCode.NRefactory.Editor.ISegment> dictionary = SegmentTrackingOutputFormatter.WriteNode(stringWriter, (AstNode)(object)val2, val5, textArea.Options);
		string text = stringWriter.ToString().TrimEnd();
		document.Replace(declarationBegin, completionSegment.EndOffset - declarationBegin, text);
		AstNode val6 = ((AstNode)val2).Descendants.FirstOrDefault((AstNode n) => n is ThrowStatement);
		if (val6 != null)
		{
			ICSharpCode.NRefactory.Editor.ISegment val7 = dictionary[val6];
			textArea.Selection = (Selection)new RectangleSelection(textArea, new TextViewPosition(textArea.Document.GetLocation(declarationBegin + val7.Offset)), new TextViewPosition(textArea.Document.GetLocation(declarationBegin + val7.Offset + val7.Length)));
		}
		CSharpFormatter val8 = new CSharpFormatter(val5, (ICSharpCode.NRefactory.CSharp.TextEditorOptions)null);
		val8.AddFormattingRegion(new DomRegion(document.GetLocation(declarationBegin).Line, document.GetLocation(declarationBegin).Column, document.GetLocation(declarationBegin + text.Length).Line, document.GetLocation(declarationBegin + text.Length).Column));
		SyntaxTree val9 = new CSharpParser().Parse((ICSharpCode.NRefactory.Editor.ITextSource)(object)document, "");
		val8.AnalyzeFormatting((ICSharpCode.NRefactory.Editor.IDocument)(object)document, val9, default(CancellationToken)).ApplyChanges();
	}

	private IEnumerable<Expression> ParametersToExpressions(IEntity entity)
	{
		foreach (IParameter p in ((IParameterizedMember)entity).Parameters)
		{
			if (p.IsRef || p.IsOut)
			{
				yield return (Expression)new DirectionExpression((FieldDirection)(p.IsOut ? 1 : 2), (Expression)new IdentifierExpression(((IVariable)p).Name));
			}
			else
			{
				yield return (Expression)new IdentifierExpression(((IVariable)p).Name);
			}
		}
	}
}
