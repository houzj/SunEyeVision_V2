namespace SunEyeVision.DesignerModifyDataSource;

public class EVBLDataManager : EVBLDataSerializer
{
	private static EVBLDataManager m_intance;

	private static readonly object synObj = new object();

	public static EVBLDataManager Instance
	{
		get
		{
			lock (synObj)
			{
				if (m_intance == null)
				{
					m_intance = new EVBLDataManager();
				}
				return m_intance;
			}
		}
	}

	private EVBLDataManager()
	{
	}
}
