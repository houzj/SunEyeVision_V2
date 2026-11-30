using System;
using System.Collections;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.ObjectRenderer;

public sealed class DefaultRenderer : IObjectRenderer
{
	public void RenderObject(RendererMap rendererMap, object obj, TextWriter writer)
	{
		if (rendererMap == null)
		{
			throw new ArgumentNullException("rendererMap");
		}
		if (obj == null)
		{
			writer.Write(SystemInfo.NullText);
		}
		else if (obj is Array array)
		{
			RenderArray(rendererMap, array, writer);
		}
		else if (obj is IEnumerable enumerable)
		{
			if (obj is ICollection { Count: 0 })
			{
				writer.Write("{}");
			}
			else if (obj is IDictionary dictionary)
			{
				RenderEnumerator(rendererMap, dictionary.GetEnumerator(), writer);
			}
			else
			{
				RenderEnumerator(rendererMap, enumerable.GetEnumerator(), writer);
			}
		}
		else if (obj is IEnumerator enumerator)
		{
			RenderEnumerator(rendererMap, enumerator, writer);
		}
		else if (obj is DictionaryEntry)
		{
			RenderDictionaryEntry(rendererMap, (DictionaryEntry)obj, writer);
		}
		else
		{
			string text = obj.ToString();
			writer.Write((text == null) ? SystemInfo.NullText : text);
		}
	}

	private void RenderArray(RendererMap rendererMap, Array array, TextWriter writer)
	{
		if (array.Rank != 1)
		{
			writer.Write(array.ToString());
			return;
		}
		writer.Write(array.GetType().Name + " {");
		int length = array.Length;
		if (length > 0)
		{
			rendererMap.FindAndRender(array.GetValue(0), writer);
			for (int i = 1; i < length; i++)
			{
				writer.Write(", ");
				rendererMap.FindAndRender(array.GetValue(i), writer);
			}
		}
		writer.Write("}");
	}

	private void RenderEnumerator(RendererMap rendererMap, IEnumerator enumerator, TextWriter writer)
	{
		writer.Write("{");
		if (enumerator != null && enumerator.MoveNext())
		{
			rendererMap.FindAndRender(enumerator.Current, writer);
			while (enumerator.MoveNext())
			{
				writer.Write(", ");
				rendererMap.FindAndRender(enumerator.Current, writer);
			}
		}
		writer.Write("}");
	}

	private void RenderDictionaryEntry(RendererMap rendererMap, DictionaryEntry entry, TextWriter writer)
	{
		rendererMap.FindAndRender(entry.Key, writer);
		writer.Write("=");
		rendererMap.FindAndRender(entry.Value, writer);
	}
}
