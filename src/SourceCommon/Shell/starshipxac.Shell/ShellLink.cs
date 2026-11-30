using System;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public class ShellLink : ShellFile
{
	private ShellProperty<string> titleProperty;

	private ShellProperty<string> targetLocation;

	private ShellProperty<string> linkArgumentsProperty;

	private ShellProperty<string> linkCommentProperty;

	private ShellProperty<string> commentProperty;

	internal static readonly string FileExtension = ".lnk";

	public string TargetLocation
	{
		get
		{
			if (targetLocation == null)
			{
				targetLocation = new ShellProperty<string>(this, new Guid("{B9B4B3FC-2B51-4A42-B5D8-324146AFCF25}"), 2u);
			}
			return targetLocation.Value;
		}
		set
		{
			if (targetLocation == null)
			{
				targetLocation = new ShellProperty<string>(this, new Guid("{B9B4B3FC-2B51-4A42-B5D8-324146AFCF25}"), 2u);
			}
			targetLocation.Value = value;
		}
	}

	public ShellObject Target => ShellFactory.FromParsingName(TargetLocation);

	public string Title
	{
		get
		{
			if (titleProperty == null)
			{
				titleProperty = new ShellProperty<string>(this, new Guid("{F29F85E0-4FF9-1068-AB91-08002B27B3D9}"), 2u);
			}
			return titleProperty.GetValue(string.Empty);
		}
	}

	public string Arguments
	{
		get
		{
			if (linkArgumentsProperty == null)
			{
				linkArgumentsProperty = new ShellProperty<string>(this, new Guid("{436F2667-14E2-4FEB-B30A-146C53B5B674}"), 100u);
			}
			return linkArgumentsProperty.GetValue(string.Empty);
		}
	}

	public string Comment
	{
		get
		{
			if (linkCommentProperty == null)
			{
				linkCommentProperty = new ShellProperty<string>(this, new Guid("{B9B4B3FC-2B51-4A42-B5D8-324146AFCF25}"), 5u);
			}
			if (linkCommentProperty.Value != null)
			{
				return linkCommentProperty.Value;
			}
			if (commentProperty == null)
			{
				commentProperty = new ShellProperty<string>(this, new Guid("{F29F85E0-4FF9-1068-AB91-08002B27B3D9}"), 6u);
			}
			return commentProperty.GetValue(string.Empty);
		}
	}

	internal ShellLink(ShellItem shellItem)
		: base(shellItem)
	{
	}
}
