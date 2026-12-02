using System;
using System.Collections.Generic;
using System.Linq;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.CSharp.Completion;
using ICSharpCode.NRefactory.CSharp.TypeSystem;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.TypeSystem;
using SunEyeVision.CodeCompletion.DataItems;

namespace SunEyeVision.CodeCompletion;

internal sealed class CSharpCompletionDataFactory : ICompletionDataFactory, IParameterCompletionDataFactory
{
	private readonly CSharpTypeResolveContext contextAtCaret;

	private readonly CSharpCompletionContext context;

	public CSharpCompletionDataFactory(CSharpTypeResolveContext contextAtCaret, CSharpCompletionContext context)
	{
		this.contextAtCaret = contextAtCaret;
		this.context = context;
	}

	ICompletionData ICompletionDataFactory.CreateEntityCompletionData(IEntity entity)
	{
		return (ICompletionData)(object)new EntityCompletionData(entity);
	}

	ICompletionData ICompletionDataFactory.CreateEntityCompletionData(IEntity entity, string text)
	{
		return (ICompletionData)(object)new EntityCompletionData(entity)
		{
			CompletionText = text,
			DisplayText = text
		};
	}

	ICompletionData ICompletionDataFactory.CreateTypeCompletionData(IType type, bool showFullName, bool isInAttributeContext, bool addForTypeCreation)
	{
		ITypeDefinition definition = type.GetDefinition();
		if (definition != null)
		{
			return (ICompletionData)(object)new EntityCompletionData((IEntity)(object)definition);
		}
		string text = (showFullName ? ((INamedElement)type).FullName : ((INamedElement)type).Name);
		if (isInAttributeContext && text.EndsWith("Attribute") && text.Length > "Attribute".Length)
		{
			text = text.Substring(0, text.Length - "Attribute".Length);
		}
		return (ICompletionData)(object)new CompletionData(text);
	}

	ICompletionData ICompletionDataFactory.CreateMemberCompletionData(IType type, IEntity member)
	{
		return (ICompletionData)(object)new CompletionData(((INamedElement)type).Name + "." + member.Name);
	}

	ICompletionData ICompletionDataFactory.CreateLiteralCompletionData(string title, string description, string insertText)
	{
		return (ICompletionData)(object)new CompletionData(title)
		{
			Description = description,
			CompletionText = (insertText ?? title),
			Image = CompletionImage.Literal.BaseImage,
			Priority = 2.0
		};
	}

	ICompletionData ICompletionDataFactory.CreateNamespaceCompletionData(INamespace name)
	{
		return (ICompletionData)(object)new CompletionData(name.Name)
		{
			Image = CompletionImage.NamespaceImage
		};
	}

	ICompletionData ICompletionDataFactory.CreateVariableCompletionData(IVariable variable)
	{
		return (ICompletionData)(object)new VariableCompletionData(variable);
	}

	ICompletionData ICompletionDataFactory.CreateVariableCompletionData(ITypeParameter parameter)
	{
		return (ICompletionData)(object)new CompletionData(parameter.Name);
	}

	ICompletionData ICompletionDataFactory.CreateEventCreationCompletionData(string varName, IType delegateType, IEvent evt, string parameterDefinition, IUnresolvedMember currentMember, IUnresolvedTypeDefinition currentType)
	{
		return (ICompletionData)(object)new CompletionData("TODO: event creation");
	}

	ICompletionData ICompletionDataFactory.CreateNewOverrideCompletionData(int declarationBegin, IUnresolvedTypeDefinition type, IMember m)
	{
		return (ICompletionData)(object)new OverrideCompletionData(declarationBegin, m, contextAtCaret);
	}

	ICompletionData ICompletionDataFactory.CreateNewPartialCompletionData(int declarationBegin, IUnresolvedTypeDefinition type, IUnresolvedMember m)
	{
		return (ICompletionData)(object)new CompletionData("TODO: partial completion");
	}

	IEnumerable<ICSharpCode.NRefactory.Completion.ICompletionData> ICompletionDataFactory.CreateCodeTemplateCompletionData()
	{
		yield break;
	}

	IEnumerable<ICSharpCode.NRefactory.Completion.ICompletionData> ICompletionDataFactory.CreatePreProcessorDefinesCompletionData()
	{
		yield return (ICompletionData)(object)new CompletionData("DEBUG");
		yield return (ICompletionData)(object)new CompletionData("TEST");
	}

	ICompletionData ICompletionDataFactory.CreateImportCompletionData(IType type, bool useFullName, bool addForTypeCreation)
	{
		ITypeDefinition definition = type.GetDefinition();
		if (definition != null)
		{
			return (ICompletionData)(object)new ImportCompletionData(definition, contextAtCaret, useFullName);
		}
		throw new InvalidOperationException("Should never happen");
	}

	ICompletionData ICompletionDataFactory.CreateFormatItemCompletionData(string format, string description, object example)
	{
		throw new NotImplementedException();
	}

	ICompletionData ICompletionDataFactory.CreateXmlDocCompletionData(string tag, string description = null, string tagInsertionText = null)
	{
		throw new NotImplementedException();
	}

	private IParameterDataProvider CreateMethodDataProvider(int startOffset, IEnumerable<IParameterizedMember> methods)
	{
		return (IParameterDataProvider)(object)new CSharpOverloadProvider(context, startOffset, from m in methods
			where m != null
			select new CSharpInsightItem(m));
	}

	IParameterDataProvider IParameterCompletionDataFactory.CreateConstructorProvider(int startOffset, IType type)
	{
		return CreateMethodDataProvider(startOffset, (IEnumerable<IParameterizedMember>)type.GetConstructors((Predicate<IUnresolvedMethod>)null, (GetMemberOptions)2));
	}

	IParameterDataProvider IParameterCompletionDataFactory.CreateConstructorProvider(int startOffset, IType type, AstNode thisInitializer)
	{
		return CreateMethodDataProvider(startOffset, (IEnumerable<IParameterizedMember>)type.GetConstructors((Predicate<IUnresolvedMethod>)null, (GetMemberOptions)2));
	}

	IParameterDataProvider IParameterCompletionDataFactory.CreateMethodDataProvider(int startOffset, IEnumerable<IMethod> methods)
	{
		return CreateMethodDataProvider(startOffset, (IEnumerable<IParameterizedMember>)methods);
	}

	IParameterDataProvider IParameterCompletionDataFactory.CreateDelegateDataProvider(int startOffset, IType type)
	{
		return CreateMethodDataProvider(startOffset, (IEnumerable<IParameterizedMember>)(object)new IMethod[1] { TypeSystemExtensions.GetDelegateInvokeMethod(type) });
	}

	public IParameterDataProvider CreateIndexerParameterDataProvider(int startOffset, IType type, IEnumerable<IProperty> accessibleIndexers, AstNode resolvedNode)
	{
		throw new NotImplementedException();
	}

	IParameterDataProvider IParameterCompletionDataFactory.CreateTypeParameterDataProvider(int startOffset, IEnumerable<IType> types)
	{
		return null;
	}

	public IParameterDataProvider CreateTypeParameterDataProvider(int startOffset, IEnumerable<IMethod> methods)
	{
		return CreateMethodDataProvider(startOffset, (IEnumerable<IParameterizedMember>)methods);
	}
}
