using System.Text;

namespace Script.Algorithm;

public class ZmqDataContext
{
	public string ConnectionString { get; set; }

	public int RcvTimout { get; set; }

	public int WriteTimeOut { get; set; }

	public int ZmqType { get; set; }

	public bool ServerOrClient { get; set; }

	public Encoding Encod { get; set; }

	public bool StartReceiveTask { get; set; }

	public int IntervalTime { get; set; }
}
