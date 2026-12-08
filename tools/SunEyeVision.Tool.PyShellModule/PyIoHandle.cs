using System;
using System.Collections.Generic;
using Python.Runtime;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// 脚本变量读写句柄（等价原厂 libShTool 原生扩展里的平台句柄）。
///
/// 原厂 libShTool.pyd 用平台 SDK 句柄直接读写模块端口；本产品由该托管对象承接同一组调用，
/// 脚本侧 libShTool.py 按 <see cref="Get"/> / <see cref="Set"/> 等名字转调，函数契约不变。
/// </summary>
public sealed class PyIoHandle
{
	private readonly Func<string, object> _read;

	private readonly Action<string, object> _write;

	private readonly Func<string, IReadOnlyDictionary<string, object>> _readFields;

	private readonly Action<string, IReadOnlyDictionary<string, object>> _writeFields;

	private readonly Func<int, string, object> _readGlobal;

	private readonly Action<int, string, object> _writeGlobal;

	private readonly Func<int, string, IReadOnlyDictionary<string, object>> _readGlobalFields;

	private readonly Action<int, string, IReadOnlyDictionary<string, object>> _writeGlobalFields;

	private readonly Action<string> _print;

	internal PyIoHandle(
		Func<string, object> read,
		Action<string, object> write,
		Func<string, IReadOnlyDictionary<string, object>> readFields,
		Action<string, IReadOnlyDictionary<string, object>> writeFields,
		Func<int, string, object> readGlobal,
		Action<int, string, object> writeGlobal,
		Func<int, string, IReadOnlyDictionary<string, object>> readGlobalFields,
		Action<int, string, IReadOnlyDictionary<string, object>> writeGlobalFields,
		Action<string> print)
	{
		_read = read;
		_write = write;
		_readFields = readFields;
		_writeFields = writeFields;
		_readGlobal = readGlobal;
		_writeGlobal = writeGlobal;
		_readGlobalFields = readGlobalFields;
		_writeGlobalFields = writeGlobalFields;
		_print = print;
	}

	/// <summary>读端口当前值（脚本侧 libShTool.GetXxxValue 调用）。</summary>
	public object Get(string name)
	{
		return _read(name);
	}

	/// <summary>
	/// 写端口值（脚本侧 libShTool.SetXxxValue 调用）。
	/// 重载按脚本侧值类型直接接收：pythonnet 对 string / long / double / bool / byte[] / 托管列表
	/// 都不需要走 PyObject.As&lt;object&gt; 转换，避免字符串转换时的原生访问违例。
	/// </summary>
	public void Set(string name, string value)
	{
		_write(name, value);
	}

	public void Set(string name, long value)
	{
		_write(name, value);
	}

	public void Set(string name, double value)
	{
		_write(name, value);
	}

	public void Set(string name, bool value)
	{
		_write(name, value);
	}

	public void Set(string name, byte[] value)
	{
		_write(name, value);
	}

	public void Set(string name, IList<object> value)
	{
		_write(name, value is null ? null : new List<object>(value).ToArray());
	}

	/// <summary>读组合类型端口字段。</summary>
	public PyDict GetFields(string name)
	{
		return PyValue.ToPyDict(_readFields(name));
	}

	/// <summary>写组合类型端口字段。</summary>
	public void SetFields(string name, PyObject value)
	{
		_writeFields(name, PyValue.ToFieldMap(value));
	}

	/// <summary>读全局变量或局部变量。</summary>
	public object GetGlobal(int moduleId, string name)
	{
		return _readGlobal(moduleId, name);
	}

	/// <summary>写全局变量或局部变量。</summary>
	public void SetGlobal(int moduleId, string name, string value)
	{
		_writeGlobal(moduleId, name, value);
	}

	public void SetGlobal(int moduleId, string name, long value)
	{
		_writeGlobal(moduleId, name, value);
	}

	public void SetGlobal(int moduleId, string name, double value)
	{
		_writeGlobal(moduleId, name, value);
	}

	public void SetGlobal(int moduleId, string name, IList<object> value)
	{
		_writeGlobal(moduleId, name, value is null ? null : new List<object>(value).ToArray());
	}

	/// <summary>读全局变量的组合类型字段。</summary>
	public PyDict GetGlobalFields(int moduleId, string name)
	{
		return PyValue.ToPyDict(_readGlobalFields(moduleId, name));
	}

	/// <summary>写全局变量的组合类型字段。</summary>
	public void SetGlobalFields(int moduleId, string name, PyObject value)
	{
		_writeGlobalFields(moduleId, name, PyValue.ToFieldMap(value));
	}

	/// <summary>输出调试信息到脚本编辑区。</summary>
	public void Print(string message)
	{
		_print(message);
	}
}

/// <summary>Python 与托管值之间的转换。</summary>
internal static class PyValue
{
	internal static PyDict ToPyDict(IReadOnlyDictionary<string, object> source)
	{
		PyDict dict = new PyDict();
		foreach (KeyValuePair<string, object> pair in source)
		{
			using PyObject key = pair.Key.ToPython();
			using PyObject value = (pair.Value ?? string.Empty).ToPython();
			dict.SetItem(key, value);
		}
		return dict;
	}

	/// <summary>把脚本侧数据对象的字段读成托管字典。</summary>
	internal static IReadOnlyDictionary<string, object> ToFieldMap(PyObject value)
	{
		Dictionary<string, object> map = new Dictionary<string, object>(StringComparer.Ordinal);
		if (value is null || value.IsNone())
		{
			return map;
		}
		foreach (string field in ScriptFields.Names(value))
		{
			using PyObject member = value.GetAttr(field);
			map[field] = FromPython(member, field);
		}
		return map;
	}

	/// <summary>
	/// 按 Python 类型取托管值。
	/// 不使用 <c>PyObject.As&lt;object&gt;()</c>：该路径在 .NET 10 + CPython 3.12 下转换字符串会原生访问违例。
	/// </summary>
	private static object FromPython(PyObject member, string field)
	{
		if (member.IsNone())
		{
			return null;
		}
		// 图像/点集的像素缓冲是 Python bytes（原厂 ImageData.buffer / PointSet.buffer），先于序列判断。
		string pythonType = member.GetPythonType().Name;
		if (pythonType == "bytes" || pythonType == "bytearray")
		{
			return member.As<byte[]>();
		}
		if (PyString.IsStringType(member))
		{
			return member.As<string>();
		}
		if (PyFloat.IsFloatType(member))
		{
			return member.As<double>();
		}
		if (PyInt.IsIntType(member))
		{
			return member.As<long>();
		}
		// 多边形顶点数组（point_x / point_y）与数组型叶子：按元素逐项转换。
		if (PySequence.IsSequenceType(member))
		{
			int length = (int)member.Length();
			object[] items = new object[length];
			for (int i = 0; i < length; i++)
			{
				using PyObject item = member.GetItem(i);
				items[i] = FromPython(item, field);
			}
			return items;
		}
		throw new NotSupportedException("脚本组合类型字段 " + field + " 的值类型暂不支持：" + pythonType);
	}
}

/// <summary>读取脚本数据对象暴露的字段名。</summary>
internal static class ScriptFields
{
	internal static IEnumerable<string> Names(PyObject value)
	{
		using PyList members = value.Dir();
		foreach (PyObject item in members)
		{
			string name;
			using (item)
			{
				name = item.As<string>();
			}
			if (string.IsNullOrEmpty(name) || name.StartsWith('_'))
			{
				continue;
			}
			yield return name;
		}
	}
}
