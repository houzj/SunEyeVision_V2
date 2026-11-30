using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class NullEnumerator : IEnumerator
{
	private static readonly NullEnumerator s_instance = new NullEnumerator();

	public static NullEnumerator Instance => s_instance;

	public object Current
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	private NullEnumerator()
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}
