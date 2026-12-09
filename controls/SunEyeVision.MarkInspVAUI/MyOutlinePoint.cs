using SunEyeVision.Data;
using SunEyeVision.Data.Common;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Controls.RenderInterface;

using SunEyeVision.MarkInspUI;
using SunEyeVision.XmlUi;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.MarkInspVAUI;

public class MyOutlinePoint : Shape, IOutlinePoint, IShape, IShapeBase
{
	public byte[] OutLineInfo;

	private string ngColor;

	public string NgColorA
	{
		get
		{
			return ngColor;
		}
		set
		{
			if (ngColor != value)
			{
				ngColor = value;
				OnPropertyChanged("NgColorA");
			}
		}
	}

	public byte[] OutlineData => OutLineInfo;

	public string NgColor => NgColorA;
}
