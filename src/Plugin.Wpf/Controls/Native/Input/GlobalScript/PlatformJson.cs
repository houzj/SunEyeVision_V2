using System.Text.Json;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;

/// <summary>
/// 原厂脚本窗口用 Apps.Json 的 JsonConvert（Newtonsoft 包装）读写 GlobalScript 的 json。
/// 本项目 rule-010 规定序列化统一用 System.Text.Json，故此处以同名的薄封装承接原调用点，
/// 实现体是 System.Text.Json；JsonInfo 是字段型 DTO，需 IncludeFields。
/// </summary>
internal static class JsonConvert
{
	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		IncludeFields = true,
		PropertyNameCaseInsensitive = true
	};

	public static T DeserializeObject<T>(string json)
	{
		return JsonSerializer.Deserialize<T>(json, Options);
	}

	public static object DeserializeObject(string json)
	{
		return JsonSerializer.Deserialize<object>(json, Options);
	}

	public static string SerializeObject(object value)
	{
		return JsonSerializer.Serialize(value, Options);
	}
}
