using System.Collections.Generic;

namespace SunEyeVision.Controls.RenderInterface;

public interface IMultiText : IShape, IShapeBase
{
	List<IText> Texts { get; }
}
