using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.Frontend.Data;

public abstract class BindingDataProvider
{
	private List<IValve> _Valves;

	public Dictionary<string, string> CustomPropertyValue { get; set; }

	public object DataSource { get; set; }

	public IPropertyChanged Target { get; set; }

	public IParseDataPath ParseDataHelper { get; set; }

	public string TargetPropertyName { get; set; }

	public List<IValve> Valves
	{
		get
		{
			return _Valves;
		}
		set
		{
			RemoveValveEvent();
			_Valves = value;
			if (_Valves == null)
			{
				return;
			}
			foreach (IValve valve in _Valves)
			{
				valve.tr += Valve_tr;
				valve.CollectionDataEvent += Valve_CollectionData;
			}
		}
	}

	protected virtual void Valve_tr(IValve k)
	{
		if (_Valves != null)
		{
			_Valves.FirstOrDefault((IValve x) => x == k)?.Do(this);
		}
	}

	protected virtual void Valve_CollectionData(IValve k, RenderData renderData)
	{
		if (_Valves != null)
		{
			_Valves.FirstOrDefault((IValve x) => x == k)?.DoCollectionData(this, renderData);
		}
	}

	public abstract void SetDataToTarget();

	public virtual void Dispose()
	{
		RemoveValveEvent();
	}

	private void RemoveValveEvent()
	{
		if (_Valves == null)
		{
			return;
		}
		foreach (IValve valve in _Valves)
		{
			valve.tr -= Valve_tr;
			valve.CollectionDataEvent -= Valve_CollectionData;
		}
	}
}
