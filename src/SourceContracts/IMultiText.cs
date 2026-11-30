using System.Collections.Generic;

namespace SunEyeVision.SourceContracts;

public interface IMultiText : IShape, IShapeBase
{
	List<IText> Texts { get; }
}
