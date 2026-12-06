using System.Collections.Generic;

namespace SunEyeVision.Frontend.Interface;

public interface IViewLayoutData
{
	string DisplyTypeName { get; }

	string ViewBoxClassFullName { get; }

	bool IsGlobalParamsConfigData { get; }

	bool IsImageChart { get; }

	bool IsShowTitleBar { get; set; }

	string Guid { get; }

	string ViewBoxDataSourceClassFullName { get; }

	List<IViewBoxBindingParas> ChartConfigListA { get; }

	string IconFilePath { get; }

	IViewBox VB { get; set; }

	void Dispose();

	object Clone();
}
