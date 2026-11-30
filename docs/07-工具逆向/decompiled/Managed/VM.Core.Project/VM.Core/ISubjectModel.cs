using VMControls.Interface;

namespace VM.Core;

public interface ISubjectModel
{
	IVmModule DepositModule { get; }

	void InitLoad();
}
