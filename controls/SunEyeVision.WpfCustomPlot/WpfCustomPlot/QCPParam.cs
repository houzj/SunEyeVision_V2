namespace SunEyeVision.WpfCustomPlot;

public class QCPParam
{
	public static readonly QCPParam _instrance;

	private double _pm;

	private double _halfThickness;

	public double pm => _pm;

	public double halfThickness => _halfThickness;

	static QCPParam()
	{
		if (_instrance == null)
		{
			_instrance = new QCPParam();
		}
	}

	public void SetParam(double pm, double halfThickness)
	{
		_pm = pm;
		_halfThickness = halfThickness;
	}
}
