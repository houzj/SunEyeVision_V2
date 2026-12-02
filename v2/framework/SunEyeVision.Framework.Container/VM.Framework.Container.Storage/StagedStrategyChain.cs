using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Storage;

public class StagedStrategyChain<TStrategyType, TStageEnum> : IStagedStrategyChain<TStrategyType, TStageEnum>, IEnumerable<TStrategyType>, IEnumerable
{
	private static readonly int _size = typeof(TStageEnum).GetTypeInfo().DeclaredFields.Count((FieldInfo f) => f.IsPublic && f.IsStatic);

	private readonly object _lockObject = new object();

	private readonly StagedStrategyChain<TStrategyType, TStageEnum> _innerChain;

	private readonly IList<TStrategyType>[] _stages = new IList<TStrategyType>[_size];

	private TStrategyType[] _cache;

	public event EventHandler<EventArgs> Invalidated;

	public StagedStrategyChain()
		: this((StagedStrategyChain<TStrategyType, TStageEnum>)null)
	{
	}

	public StagedStrategyChain(StagedStrategyChain<TStrategyType, TStageEnum> innerChain)
	{
		if (innerChain != null)
		{
			_innerChain = innerChain;
			_innerChain.Invalidated += OnParentInvalidated;
		}
		for (int i = 0; i < _stages.Length; i++)
		{
			_stages[i] = new List<TStrategyType>();
		}
	}

	private void OnParentInvalidated(object sender, EventArgs e)
	{
		lock (_lockObject)
		{
			_cache = null;
		}
	}

	private IEnumerable<TStrategyType> Enumerate(int i)
	{
		return (_innerChain?.Enumerate(i) ?? Enumerable.Empty<TStrategyType>()).Concat(_stages[i]);
	}

	public void Add(TStrategyType strategy, TStageEnum stage)
	{
		lock (_lockObject)
		{
			_stages[Convert.ToInt32(stage)].Add(strategy);
			_cache = null;
			Invalidated?.Invoke(this, new EventArgs());
		}
	}

	public TStrategyType[] ToArray()
	{
		TStrategyType[] cache = _cache;
		if (cache != null)
		{
			return cache;
		}
		lock (_lockObject)
		{
			if (_cache == null)
			{
				_cache = Enumerable.Range(0, _stages.Length).SelectMany(Enumerate).ToArray();
			}
			return _cache;
		}
	}

	public IEnumerator<TStrategyType> GetEnumerator()
	{
		TStrategyType[] cache = _cache;
		if (cache == null)
		{
			lock (_lockObject)
			{
				if (_cache == null)
				{
					_cache = Enumerable.Range(0, _stages.Length).SelectMany(Enumerate).ToArray();
				}
				cache = _cache;
			}
		}
		TStrategyType[] array = cache;
		for (int i = 0; i < array.Length; i++)
		{
			yield return array[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
