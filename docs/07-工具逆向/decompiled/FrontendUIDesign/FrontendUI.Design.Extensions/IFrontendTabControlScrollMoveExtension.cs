using System;
using System.Windows.Controls;

namespace FrontendUI.Design.Extensions;

internal interface IFrontendTabControlScrollMoveExtension
{
	event EventHandler<ScrollViewer> ScrollViewerLoaded;
}
