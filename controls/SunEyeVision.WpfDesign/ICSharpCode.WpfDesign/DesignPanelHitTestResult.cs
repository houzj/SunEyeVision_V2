using System;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Describes the result of a <see cref="M:ICSharpCode.WpfDesign.IDesignPanel.HitTest(System.Windows.Point,System.Boolean,System.Boolean,ICSharpCode.WpfDesign.HitTestType)" /> call.
/// </summary>
public struct DesignPanelHitTestResult : IEquatable<DesignPanelHitTestResult>
{
	/// <summary>
	/// Represents the result that nothing was hit.
	/// </summary>
	public static readonly DesignPanelHitTestResult NoHit = default;

	private readonly Visual _visualHit;

	private AdornerPanel _adornerHit;

	private DesignItem _modelHit;

	/// <summary>
	/// The actual visual that was hit.
	/// </summary>
	public Visual VisualHit => _visualHit;

	/// <summary>
	/// The adorner panel containing the adorner that was hit.
	/// </summary>
	public AdornerPanel AdornerHit
	{
		get
		{
			return _adornerHit;
		}
		set
		{
			_adornerHit = value;
		}
	}

	/// <summary>
	/// The model item that was hit.
	/// </summary>
	public DesignItem ModelHit
	{
		get
		{
			return _modelHit;
		}
		set
		{
			_modelHit = value;
		}
	}

	/// <summary>
	/// Create a new DesignPanelHitTestResult instance.
	/// </summary>
	public DesignPanelHitTestResult(Visual visualHit)
	{
		_visualHit = visualHit;
		_adornerHit = null;
		_modelHit = null;
	}

	/// <summary>
	/// Tests if this hit test result equals the other result.
	/// </summary>
	public override bool Equals(object obj)
	{
		if (obj is DesignPanelHitTestResult)
		{
			return Equals((DesignPanelHitTestResult)obj);
		}
		return false;
	}

	/// <summary>
	/// Tests if this hit test result equals the other result.
	/// </summary>
	public bool Equals(DesignPanelHitTestResult other)
	{
		return _visualHit == other._visualHit && _adornerHit == other._adornerHit && _modelHit == other._modelHit;
	}

	/// <summary>
	/// Gets the hash code.
	/// </summary>
	public override int GetHashCode()
	{
		return ((_visualHit != null) ? _visualHit.GetHashCode() : 0) ^ ((_adornerHit != null) ? _adornerHit.GetHashCode() : 0) ^ ((_modelHit != null) ? _modelHit.GetHashCode() : 0);
	}

	/// <summary />
	public static bool operator ==(DesignPanelHitTestResult lhs, DesignPanelHitTestResult rhs)
	{
		return lhs.Equals(rhs);
	}

	/// <summary />
	public static bool operator !=(DesignPanelHitTestResult lhs, DesignPanelHitTestResult rhs)
	{
		return !lhs.Equals(rhs);
	}
}
