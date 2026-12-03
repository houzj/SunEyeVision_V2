using System;
using System.Collections;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class LevelMapping : IOptionHandler
{
	private Hashtable m_entriesMap = new Hashtable();

	private LevelMappingEntry[] m_entries;

	public void Add(LevelMappingEntry entry)
	{
		if (m_entriesMap.ContainsKey(entry.Level))
		{
			m_entriesMap.Remove(entry.Level);
		}
		m_entriesMap.Add(entry.Level, entry);
	}

	public LevelMappingEntry Lookup(Level level)
	{
		if (m_entries != null)
		{
			LevelMappingEntry[] entries = m_entries;
			foreach (LevelMappingEntry levelMappingEntry in entries)
			{
				if (level >= levelMappingEntry.Level)
				{
					return levelMappingEntry;
				}
			}
		}
		return null;
	}

	public void ActivateOptions()
	{
		Level[] array = new Level[m_entriesMap.Count];
		LevelMappingEntry[] array2 = new LevelMappingEntry[m_entriesMap.Count];
		m_entriesMap.Keys.CopyTo(array, 0);
		m_entriesMap.Values.CopyTo(array2, 0);
		Array.Sort(array, array2, 0, array.Length, null);
		Array.Reverse(array2, 0, array2.Length);
		LevelMappingEntry[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].ActivateOptions();
		}
		m_entries = array2;
	}
}
