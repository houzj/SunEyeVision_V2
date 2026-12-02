namespace SunEyeVision.GateWay.Interface.GeneralFrameworkRender.Data;

public interface IImageBox
{
	int GridRow { get; set; }

	int GridColumn { get; set; }

	int GridRowSpan { get; set; }

	int GridColumnSpan { get; set; }
}
