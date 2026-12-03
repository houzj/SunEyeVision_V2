using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public interface IPlacementBehavior
{
	bool CanPlace(IEnumerable<IExtensionItem> childItems, PlacementType type, PlacementAlignment position);

	void BeginPlacement(PlacementOperation operation);

	void EndPlacement(PlacementOperation operation);

	Rect GetPosition(PlacementOperation operation, IExtensionItem child);

	void BeforeSetPosition(PlacementOperation operation);

	void SetPosition(PlacementInformation info);

	bool CanLeaveContainer(PlacementOperation operation);

	void LeaveContainer(PlacementOperation operation);

	bool CanEnterContainer(PlacementOperation operation, bool shouldAlwaysEnter);

	void EnterContainer(PlacementOperation operation);

	Point PlacePoint(Point point);
}
