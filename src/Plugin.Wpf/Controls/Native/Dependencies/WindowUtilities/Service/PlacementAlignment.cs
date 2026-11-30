using System;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public struct PlacementAlignment : IEquatable<PlacementAlignment>
{
	private readonly HorizontalAlignment horizontal;

	private readonly VerticalAlignment vertical;

	public static readonly PlacementAlignment TopLeft = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Top);

	public static readonly PlacementAlignment Top = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Top);

	public static readonly PlacementAlignment TopRight = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Top);

	public static readonly PlacementAlignment Left = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Center);

	public static readonly PlacementAlignment Center = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Center);

	public static readonly PlacementAlignment Right = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Center);

	public static readonly PlacementAlignment BottomLeft = new PlacementAlignment(HorizontalAlignment.Left, VerticalAlignment.Bottom);

	public static readonly PlacementAlignment Bottom = new PlacementAlignment(HorizontalAlignment.Center, VerticalAlignment.Bottom);

	public static readonly PlacementAlignment BottomRight = new PlacementAlignment(HorizontalAlignment.Right, VerticalAlignment.Bottom);

	public HorizontalAlignment Horizontal => horizontal;

	public VerticalAlignment Vertical => vertical;

	public PlacementAlignment(HorizontalAlignment horizontal, VerticalAlignment vertical)
	{
		if (horizontal == HorizontalAlignment.Stretch)
		{
			throw new ArgumentException("Strech is not a valid value", "horizontal");
		}
		if (vertical == VerticalAlignment.Stretch)
		{
			throw new ArgumentException("Strech is not a valid value", "vertical");
		}
		this.horizontal = horizontal;
		this.vertical = vertical;
	}

	public override bool Equals(object obj)
	{
		if (obj is PlacementAlignment)
		{
			return Equals((PlacementAlignment)obj);
		}
		return false;
	}

	public bool Equals(PlacementAlignment other)
	{
		return horizontal == other.horizontal && vertical == other.vertical;
	}

	public override int GetHashCode()
	{
		return horizontal.GetHashCode() * 27 + vertical.GetHashCode();
	}

	public static bool operator ==(PlacementAlignment lhs, PlacementAlignment rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(PlacementAlignment lhs, PlacementAlignment rhs)
	{
		return !lhs.Equals(rhs);
	}
}
