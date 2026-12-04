using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.Editor;

namespace VM.CodeCompletion.DataItems;

public class CompletionData : ICompletionData, ICompletionData
{
	private readonly List<ICompletionData> overloadedData = new List<ICompletionData>();

	private double priority = 1.0;

	public string TriggerWord { get; set; }

	public int TriggerWordLength { get; set; }

	public CompletionCategory CompletionCategory { get; set; }

	public string DisplayText { get; set; }

	public virtual string Description { get; set; }

	public string CompletionText { get; set; }

	public DisplayFlags DisplayFlags
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool HasOverloads => overloadedData.Count > 0;

	public IEnumerable<ICompletionData> OverloadedData => overloadedData;

	public ImageSource Image { get; set; }

	public object Content => DisplayText;

	object ICompletionData.Description => Description;

	public virtual double Priority
	{
		get
		{
			return priority;
		}
		set
		{
			priority = value;
		}
	}

	public string Text => CompletionText;

	protected CompletionData()
	{
	}

	public CompletionData(string text)
	{
		DisplayText = (CompletionText = (Description = text));
	}

	public void AddOverload(ICompletionData data)
	{
		if (overloadedData.Count == 0)
		{
			overloadedData.Add((ICompletionData)(object)this);
		}
		overloadedData.Add(data);
	}

	public virtual void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		textArea.Document.Replace(completionSegment, CompletionText);
	}

	public override string ToString()
	{
		return DisplayText;
	}

	public override bool Equals(object obj)
	{
		return obj is CompletionData completionData && DisplayText == completionData.DisplayText;
	}

	public override int GetHashCode()
	{
		return DisplayText.GetHashCode();
	}
}
