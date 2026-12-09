using System;

namespace SunEyeVision.CodeBuild;

public interface IMessageService
{
	string ProductName { get; }

	void InformSaveError(FileName fileName, string message, string dialogName, Exception exceptionGot);

	ChooseSaveErrorResult ChooseSaveError(FileName fileName, string message, string dialogName, Exception exceptionGot, bool chooseLocationEnabled);
}
