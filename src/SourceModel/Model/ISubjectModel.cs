using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public interface ISubjectModel
{
	IVmModule DepositModule { get; }

	void InitLoad();
}
