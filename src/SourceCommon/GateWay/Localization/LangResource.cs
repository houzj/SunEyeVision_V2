using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceCommon.GateWay.Localization;

public class LangResource : MarkupExtension, INotifyPropertyChanged, IWeakEventListener
{
	private string _Value;

	private static readonly PropertyChangedEventArgs valueChangedEventArgs = new PropertyChangedEventArgs("Value");

	public string Key { get; set; }

	public string Value
	{
		get
		{
			if (Key != null)
			{
				string result = null;
				try
				{
					result = AppLocalizationService.GetLang(Key);
				}
				catch
				{
				}
				return result;
			}
			return _Value;
		}
		set
		{
			_Value = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LangResource(string key)
		: this()
	{
		Key = key;
		RenderingEventManager.AddListener(this);
	}

	public LangResource()
	{
	}

	~LangResource()
	{
		RenderingEventManager.RemoveListener(this);
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		if ((serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget).TargetObject is Setter)
		{
			return new Binding("Value")
			{
				Source = this,
				Mode = BindingMode.OneWay
			};
		}
		return new Binding("Value")
		{
			Source = this,
			Mode = BindingMode.OneWay
		}.ProvideValue(serviceProvider);
	}

	protected void NotifyValueChanged()
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, valueChangedEventArgs);
		}
	}

	private void Language_Event(object sender, EventArgs e)
	{
		NotifyValueChanged();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		NotifyValueChanged();
		return true;
	}
}
