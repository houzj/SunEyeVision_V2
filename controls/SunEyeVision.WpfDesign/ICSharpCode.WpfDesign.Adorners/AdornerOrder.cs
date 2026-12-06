using System;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// Describes where an Adorner is positioned on the Z-Layer.
/// </summary>
public struct AdornerOrder : IComparable<AdornerOrder>, IEquatable<AdornerOrder>
{
	/// <summary>
	/// The adorner is in the background layer.
	/// </summary>
	public static readonly AdornerOrder Background = new AdornerOrder(100);

	/// <summary>
	/// The adorner is in the content layer.
	/// </summary>
	public static readonly AdornerOrder Content = new AdornerOrder(200);

	/// <summary>
	/// The adorner is in the layer behind the foreground but above the content. This layer
	/// is used for the gray-out effect.
	/// </summary>
	public static readonly AdornerOrder BehindForeground = new AdornerOrder(280);

	/// <summary>
	/// The adorner is in the foreground layer.
	/// </summary>
	public static readonly AdornerOrder Foreground = new AdornerOrder(300);

	/// <summary>
	/// The adorner is in the before foreground layer.
	/// </summary>
	public static readonly AdornerOrder BeforeForeground = new AdornerOrder(400);

	private int i;

	internal AdornerOrder(int i)
	{
		this.i = i;
	}

	/// <summary />
	public override int GetHashCode()
	{
		return i.GetHashCode();
	}

	/// <summary />
	public override bool Equals(object obj)
	{
		if (!(obj is AdornerOrder))
		{
			return false;
		}
		return this == (AdornerOrder)obj;
	}

	/// <summary />
	public bool Equals(AdornerOrder other)
	{
		return i == other.i;
	}

	/// <summary>
	/// Compares the <see cref="T:ICSharpCode.WpfDesign.Adorners.AdornerOrder" /> to another AdornerOrder.
	/// </summary>
	public int CompareTo(AdornerOrder other)
	{
		return i.CompareTo(other.i);
	}

	/// <summary />
	public static bool operator ==(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i == rightHandSide.i;
	}

	/// <summary />
	public static bool operator !=(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i != rightHandSide.i;
	}

	/// <summary />
	public static bool operator <(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i < rightHandSide.i;
	}

	/// <summary />
	public static bool operator <=(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i <= rightHandSide.i;
	}

	/// <summary />
	public static bool operator >(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i > rightHandSide.i;
	}

	/// <summary />
	public static bool operator >=(AdornerOrder leftHandSide, AdornerOrder rightHandSide)
	{
		return leftHandSide.i >= rightHandSide.i;
	}
}
