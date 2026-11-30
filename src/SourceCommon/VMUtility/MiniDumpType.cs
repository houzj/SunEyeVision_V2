using System;

namespace SunEyeVision.SourceCommon.VMUtility;

[Flags]
public enum MiniDumpType : uint
{
	MiniDumpNormal = 0u,
	MiniDumpWithDataSegs = 1u,
	MiniDumpWithFullMemory = 2u,
	MiniDumpWithHandleData = 4u,
	MiniDumpFilterMemory = 8u,
	MiniDumpScanMemory = 0x10u,
	MiniDumpWithUnloadedModules = 0x20u,
	MiniDumpWithIndirectlyReferencedMemory = 0x40u,
	MiniDumpFilterModulePaths = 0x80u,
	MiniDumpWithProcessThreadData = 0x100u,
	MiniDumpWithPrivateReadWriteMemory = 0x200u,
	MiniDumpWithoutOptionalData = 0x400u,
	MiniDumpWithFullMemoryInfo = 0x800u,
	MiniDumpWithThreadInfo = 0x1000u,
	MiniDumpWithCodeSegs = 0x2000u,
	MiniDumpWithoutAuxiliaryState = 0x4000u,
	MiniDumpWithFullAuxiliaryState = 0x8000u,
	MiniDumpWithPrivateWriteCopyMemory = 0x10000u,
	MiniDumpIgnoreInaccessibleMemory = 0x20000u,
	MiniDumpValidTypeFlags = MiniDumpWithDataSegs | MiniDumpWithFullMemory | MiniDumpWithHandleData | MiniDumpFilterMemory | MiniDumpScanMemory | MiniDumpWithUnloadedModules | MiniDumpWithIndirectlyReferencedMemory | MiniDumpFilterModulePaths | MiniDumpWithProcessThreadData | MiniDumpWithPrivateReadWriteMemory | MiniDumpWithoutOptionalData | MiniDumpWithFullMemoryInfo | MiniDumpWithThreadInfo | MiniDumpWithCodeSegs | MiniDumpWithoutAuxiliaryState | MiniDumpWithFullAuxiliaryState | MiniDumpWithPrivateWriteCopyMemory | MiniDumpIgnoreInaccessibleMemory
}
