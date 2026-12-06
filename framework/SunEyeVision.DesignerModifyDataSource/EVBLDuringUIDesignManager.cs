namespace SunEyeVision.DesignerModifyDataSource;

public class EVBLDuringUIDesignManager : ViewBoxLayoutDataDicBase
{
	private static EVBLDuringUIDesignManager m_intance;

	private static readonly object synObj = new object();

	public static EVBLDuringUIDesignManager Instance
	{
		get
		{
			lock (synObj)
			{
				if (m_intance == null)
				{
					m_intance = new EVBLDuringUIDesignManager();
				}
				return m_intance;
			}
		}
	}

	private EVBLDuringUIDesignManager()
	{
	}
}
