namespace SunEyeVision.CodeBuild;

public sealed class ChooseSaveErrorResult
{
	public bool IsRetry { get; private set; }

	public bool IsIgnore { get; private set; }

	public bool IsSaveAlternative => AlternativeFileName != null;

	public FileName AlternativeFileName { get; private set; }
}
