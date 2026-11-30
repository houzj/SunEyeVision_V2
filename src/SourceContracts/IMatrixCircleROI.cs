using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface IMatrixCircleROI : IRectROI, IROI, INotifyPropertyChanged
{
	uint M { get; set; }

	uint N { get; set; }

	double Radius { get; set; }

	double MinRadius { get; set; }
}
