using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public interface ISubjectModel
{
	IVmModule DepositModule { get; }

	void InitLoad();
}
