using System.Collections.ObjectModel;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

public interface ITriggerConfig
{
	ObservableCollection<object> CommEventTriggerA { get; set; }

	ObservableCollection<object> CommStrTriggerA { get; set; }

	bool IsLoading { get; }

	void RemoveItem(object item);
}
