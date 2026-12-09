using System;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.Extensions;

internal interface IFrontendTabControlScrollMoveExtension
{
	event EventHandler<ScrollViewer> ScrollViewerLoaded;
}
