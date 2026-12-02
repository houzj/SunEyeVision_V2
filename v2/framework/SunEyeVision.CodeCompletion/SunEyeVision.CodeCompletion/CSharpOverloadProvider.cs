using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.NRefactory.CSharp.Completion;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.Editor;

namespace SunEyeVision.CodeCompletion;

public class CSharpOverloadProvider : INotifyPropertyChanged, IOverloadProvider, IParameterDataProvider
{
	private readonly CSharpCompletionContext context;

	private readonly int startOffset;

	internal readonly IList<CSharpInsightItem> items;

	private int selectedIndex;

	public bool RequestClose { get; set; }

	public int Count => items.Count;

	public object CurrentContent => items[selectedIndex].Content;

	public object CurrentHeader => items[selectedIndex].Header;

	public string CurrentIndexText => selectedIndex + 1 + " of " + Count;

	public int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			selectedIndex = value;
			if (selectedIndex >= items.Count)
			{
				selectedIndex = items.Count - 1;
			}
			if (selectedIndex < 0)
			{
				selectedIndex = 0;
			}
			OnPropertyChanged("SelectedIndex");
			OnPropertyChanged("CurrentIndexText");
			OnPropertyChanged("CurrentHeader");
			OnPropertyChanged("CurrentContent");
		}
	}

	int IParameterDataProvider.StartOffset => startOffset;

	public event PropertyChangedEventHandler PropertyChanged;

	public CSharpOverloadProvider(CSharpCompletionContext context, int startOffset, IEnumerable<CSharpInsightItem> items)
	{
		this.context = context;
		this.startOffset = startOffset;
		selectedIndex = 0;
		this.items = items.ToList();
		Update(context);
	}

	public void Update(IDocument document, int offset)
	{
		CSharpCompletionContext completionContext = new CSharpCompletionContext(document, offset, context.ProjectContent, context.OriginalUsings, context.OriginalVariables, context.OriginalNamespace);
		Update(completionContext);
	}

	public void Update(CSharpCompletionContext completionContext)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		CSharpCompletionDataFactory cSharpCompletionDataFactory = new CSharpCompletionDataFactory(completionContext.TypeResolveContextAtCaret, completionContext);
		CSharpParameterCompletionEngine val = new CSharpParameterCompletionEngine(completionContext.Document, completionContext.CompletionContextProvider, (IParameterCompletionDataFactory)(object)cSharpCompletionDataFactory, completionContext.ProjectContent, completionContext.TypeResolveContextAtCaret);
		char charAt = ((ITextSource)completionContext.Document).GetCharAt(completionContext.Offset - 1);
		string text = completionContext.Document.Text;
		int parameterIndex = ((CSharpCompletionEngineBase)val).GetCurrentParameterIndex(startOffset, completionContext.Offset);
		if (parameterIndex < 0)
		{
			RequestClose = true;
			return;
		}
		if (parameterIndex > items[selectedIndex].Method.Parameters.Count)
		{
			CSharpInsightItem item = items.FirstOrDefault((CSharpInsightItem i) => parameterIndex <= i.Method.Parameters.Count);
			SelectedIndex = items.IndexOf(item);
		}
		if (parameterIndex > 0)
		{
			parameterIndex--;
		}
		foreach (CSharpInsightItem item2 in items)
		{
			item2.HighlightParameter(parameterIndex);
		}
	}

	string IParameterDataProvider.GetHeading(int overload, string[] parameterDescription, int currentParameter)
	{
		throw new NotImplementedException();
	}

	string IParameterDataProvider.GetDescription(int overload, int currentParameter)
	{
		throw new NotImplementedException();
	}

	string IParameterDataProvider.GetParameterDescription(int overload, int paramIndex)
	{
		throw new NotImplementedException();
	}

	string IParameterDataProvider.GetParameterName(int overload, int currentParameter)
	{
		throw new NotImplementedException();
	}

	int IParameterDataProvider.GetParameterCount(int overload)
	{
		throw new NotImplementedException();
	}

	bool IParameterDataProvider.AllowParameterList(int overload)
	{
		throw new NotImplementedException();
	}

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
		if (PropertyChanged != null)
		{
			PropertyChanged(this, e);
		}
	}
}
