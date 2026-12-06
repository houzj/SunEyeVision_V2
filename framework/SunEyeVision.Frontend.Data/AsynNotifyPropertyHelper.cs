using System.Collections.Concurrent;
using System.Threading;

namespace SunEyeVision.Frontend.Data;

public static class AsynNotifyPropertyHelper
{
	public class NotifyPropertyInfo
	{
		public NotifyPropertyChangedBaseNode Sender;

		public string PropertyName;
	}

	private static ConcurrentQueue<NotifyPropertyInfo> ObjectQueue;

	static AsynNotifyPropertyHelper()
	{
		ObjectQueue = new ConcurrentQueue<NotifyPropertyInfo>();
		Thread thread = new Thread(DequeueNotifyPropertyInfo);
		thread.IsBackground = true;
		thread.Start();
	}

	private static void DequeueNotifyPropertyInfo()
	{
		while (true)
		{
			if (ObjectQueue.Count > 0)
			{
				if (ObjectQueue.TryDequeue(out var result))
				{
					result.Sender.OnPropertyChanged(result.PropertyName);
				}
			}
			else
			{
				Thread.Sleep(20);
			}
		}
	}

	public static void AsynNotifyProperty(this NotifyPropertyChangedBaseNode sender, string propertyName)
	{
		ObjectQueue.Enqueue(new NotifyPropertyInfo
		{
			Sender = sender,
			PropertyName = propertyName
		});
	}
}
