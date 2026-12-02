using System;

namespace SunEyeVision.GateWay.Util;

[Flags]
public enum MiniDumpType
{
	MiniDumpNormal = 0,
	MiniDumpWithDataSegs = 1,
	MiniDumpWithFullMemory = 2,
	MiniDumpWithHandleData = 4,
	MiniDumpFilterMemory = 8,
	MiniDumpScanMemory = 0x10,
	MiniDumpWithUnloadedModules = 0x20,
	MiniDumpWithIndirectlyReferencedMemory = 0x40,
	MiniDumpFilterModulePaths = 0x80,
	MiniDumpWithProcessThreadData = 0x100,
	MiniDumpWithPrivateReadWriteMemory = 0x200,
	MiniDumpWithoutOptionalData = 0x400,
	MiniDumpWithFullMemoryInfo = 0x800,
	MiniDumpWithThreadInfo = 0x1000,
	MiniDumpWithCodeSegs = 0x2000,
	MiniDumpWithoutAuxiliaryState = 0x4000,
	MiniDumpWithFullAuxiliaryState = 0x8000,
	MiniDumpWithPrivateWriteCopyMemory = 0x10000,
	MiniDumpIgnoreInaccessibleMemory = 0x20000,
	MiniDumpWithTokenInformation = 0x40000,
	MiniDumpWithModuleHeaders = 0x80000,
	MiniDumpFilterTriage = 0x100000,
	MiniDumpValidTypeFlags = MiniDumpWithDataSegs | MiniDumpWithFullMemory | MiniDumpWithHandleData | MiniDumpFilterMemory | MiniDumpScanMemory | MiniDumpWithUnloadedModules | MiniDumpWithIndirectlyReferencedMemory | MiniDumpFilterModulePaths | MiniDumpWithProcessThreadData | MiniDumpWithPrivateReadWriteMemory | MiniDumpWithoutOptionalData | MiniDumpWithFullMemoryInfo | MiniDumpWithThreadInfo | MiniDumpWithCodeSegs | MiniDumpWithoutAuxiliaryState | MiniDumpWithFullAuxiliaryState | MiniDumpWithPrivateWriteCopyMemory | MiniDumpIgnoreInaccessibleMemory | MiniDumpWithTokenInformation | MiniDumpWithModuleHeaders | MiniDumpFilterTriage
}
