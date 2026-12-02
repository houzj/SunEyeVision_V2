using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public interface ISubjectModel
{
	ISevModule DepositModule { get; }

	void InitLoad();
}
