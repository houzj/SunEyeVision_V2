using System.Collections.Generic;
using ICSharpCode.AvalonEdit.CodeCompletion;

namespace SunEyeVision.CodeCompletion;

public class CodeCompletionResult
{
	public List<ICompletionData> CompletionData = new List<ICompletionData>();

	public ICompletionData SuggestedCompletionDataItem;

	public int TriggerWordLength;

	public string TriggerWord;

	public IOverloadProvider OverloadProvider;
}
