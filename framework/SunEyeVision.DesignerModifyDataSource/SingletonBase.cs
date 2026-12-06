using System;
using System.ComponentModel;
using System.Reflection;
using SunEyeVision.Xml;

namespace SunEyeVision.DesignerModifyDataSource;

public abstract class SingletonBase<T> : BaseNode, INotifyPropertyChanged where T : class
{
	private static T m_intance;

	private static readonly object synObj = new object();

	public static T Instance
	{
		get
		{
			lock (synObj)
			{
				if (m_intance == null)
				{
					Type typeFromHandle = typeof(T);
					ConstructorInfo[] constructors = typeFromHandle.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					ConstructorInfo[] array = constructors;
					foreach (ConstructorInfo constructorInfo in array)
					{
						ParameterInfo[] parameters = constructorInfo.GetParameters();
						if (parameters.Length == 0)
						{
							m_intance = (T)constructorInfo.Invoke(null);
							break;
						}
					}
					if (m_intance == null)
					{
						throw new NotSupportedException("No  constructor without 0 parameter");
					}
				}
				return m_intance;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public static void Destroy()
	{
		m_intance = null;
	}

	public static bool IsInitInstance()
	{
		return m_intance != null;
	}

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
