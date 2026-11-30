using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

[Flags]
public enum PropertyColumnStates : uint
{
	Default = 0u,
	StringType = 1u,
	IntegerType = 2u,
	DateType = StringType | IntegerType,
	TypeMask = 0xFu,
	OnByDefault = 0x10u,
	Slow = 0x20u,
	Extended = 0x40u,
	SecondaryUI = 0x80u,
	Hidden = 0x100u,
	PreferVariantCompare = 0x200u,
	PreferFormatForDisplay = 0x400u,
	NoSortByFolders = 0x800u,
	ViewOnly = 0x10000u,
	BatchRead = 0x20000u,
	NoGroupBy = 0x40000u,
	FixedWidth = 0x1000u,
	NoDpiScale = 0x2000u,
	FixedRatio = 0x4000u,
	DisplayMask = 0xF000u
}
