using System;
using System.Collections;
using System.Globalization;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.ObjectRenderer;

public class RendererMap
{
	private static readonly Type declaringType = typeof(RendererMap);

	private Hashtable m_map;

	private Hashtable m_cache = new Hashtable();

	private static IObjectRenderer s_defaultRenderer = new DefaultRenderer();

	public IObjectRenderer DefaultRenderer => s_defaultRenderer;

	public RendererMap()
	{
		m_map = Hashtable.Synchronized(new Hashtable());
	}

	public string FindAndRender(object obj)
	{
		if (obj is string result)
		{
			return result;
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		FindAndRender(obj, stringWriter);
		return stringWriter.ToString();
	}

	public void FindAndRender(object obj, TextWriter writer)
	{
		if (obj == null)
		{
			writer.Write(SystemInfo.NullText);
			return;
		}
		if (obj is string value)
		{
			writer.Write(value);
			return;
		}
		try
		{
			Get(obj.GetType()).RenderObject(this, obj, writer);
		}
		catch (Exception ex)
		{
			LogLog.Error(declaringType, "Exception while rendering object of type [" + obj.GetType().FullName + "]", ex);
			string text = "";
			if (obj != null && obj.GetType() != null)
			{
				text = obj.GetType().FullName;
			}
			writer.Write("<SunEyeVision.SourceCommon.BaseLog.Error>Exception rendering object type [" + text + "]");
			if (ex != null)
			{
				string text2 = null;
				try
				{
					text2 = ex.ToString();
				}
				catch
				{
				}
				writer.Write("<stackTrace>" + text2 + "</stackTrace>");
			}
			writer.Write("</SunEyeVision.SourceCommon.BaseLog.Error>");
		}
	}

	public IObjectRenderer Get(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		return Get(obj.GetType());
	}

	public IObjectRenderer Get(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		IObjectRenderer objectRenderer = null;
		objectRenderer = (IObjectRenderer)m_cache[type];
		if (objectRenderer == null)
		{
			Type type2 = type;
			while (type2 != null)
			{
				objectRenderer = SearchTypeAndInterfaces(type2);
				if (objectRenderer != null)
				{
					break;
				}
				type2 = type2.BaseType;
			}
			if (objectRenderer == null)
			{
				objectRenderer = s_defaultRenderer;
			}
			m_cache[type] = objectRenderer;
		}
		return objectRenderer;
	}

	private IObjectRenderer SearchTypeAndInterfaces(Type type)
	{
		IObjectRenderer objectRenderer = (IObjectRenderer)m_map[type];
		if (objectRenderer != null)
		{
			return objectRenderer;
		}
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			objectRenderer = SearchTypeAndInterfaces(type2);
			if (objectRenderer != null)
			{
				return objectRenderer;
			}
		}
		return null;
	}

	public void Clear()
	{
		m_map.Clear();
		m_cache.Clear();
	}

	public void Put(Type typeToRender, IObjectRenderer renderer)
	{
		m_cache.Clear();
		if (typeToRender == null)
		{
			throw new ArgumentNullException("typeToRender");
		}
		if (renderer == null)
		{
			throw new ArgumentNullException("renderer");
		}
		m_map[typeToRender] = renderer;
	}
}
