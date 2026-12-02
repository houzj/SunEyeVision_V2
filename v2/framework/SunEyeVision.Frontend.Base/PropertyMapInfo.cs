public class PropertyMapInfo
{
	public enum ValueType
	{
		String,
		Binary,
		Color,
		TableData,
		ImageData,
		OKNGData,
		Margin
	}

	public string SourceName { get; set; }

	public string TargetName { get; set; }

	public ValueType Type { get; set; }
}
