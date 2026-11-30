using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Internal;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellProperties : IEnumerable<IShellProperty>, IEnumerable
{
	private List<IShellProperty> properties;

	private ShellObject ShellObject { get; set; }

	internal ShellProperties(ShellObject shellObject)
	{
		ShellObject = shellObject;
	}

	public IEnumerator<IShellProperty> GetEnumerator()
	{
		if (properties == null)
		{
			using ShellPropertyStore shellPropertyStore = ShellPropertyStore.Create(ShellObject);
			int count = shellPropertyStore.Count;
			properties = new List<IShellProperty>(count);
			for (uint num = 0u; num < count; num++)
			{
				ShellPropertyKey at = shellPropertyStore.GetAt(num);
				try
				{
					properties.Add(ShellPropertyFactory.Create(at, ShellObject));
				}
				catch (Exception)
				{
				}
			}
		}
		return properties.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
