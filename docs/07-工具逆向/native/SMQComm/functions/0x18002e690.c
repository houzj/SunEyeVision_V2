// rea decompile_all
// name: FUN_18002e690
// address: 0x18002e690
// body: available
// range: 0x18002e690-0x18002e7d8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_18002e690(undefined8 *param_1)

{
  undefined8 uVar1;
  HANDLE pvVar2;
  _FILETIME local_res10;
  
  *param_1 = CMQCommBase::vftable;
  param_1[1] = 0xffffffffffffffff;
  param_1[2] = 0xffffffffffffffff;
  param_1[3] = 0xffffffffffffffff;
  *(undefined4 *)(param_1 + 4) = 0;
  FUN_1800383d0(param_1 + 6);
  param_1[0xb] = 0;
  param_1[0xc] = 0;
  uVar1 = FUN_180030470();
  param_1[0xb] = uVar1;
  *(undefined4 *)(param_1 + 0xd) = 5000;
  param_1[0xe] = 0;
  *(undefined4 *)(param_1 + 0xf) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  param_1[0x11] = 0;
  param_1[0x12] = 0;
  *(undefined2 *)(param_1 + 0x14) = 0;
  FUN_1800383d0(param_1 + 0x15);
  param_1[0x1a] = 0;
  param_1[0x1b] = 0;
  uVar1 = FUN_1800304c0();
  param_1[0x1a] = uVar1;
  GetSystemTimeAsFileTime(&local_res10);
  param_1[0x13] = (longlong)local_res10 / 10 + -0x295e9648864000;
  pvVar2 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
  if (pvVar2 != (HANDLE)0x0) {
    param_1[5] = pvVar2;
  }
  uVar1 = FUN_180005ca0();
  uVar1 = FUN_18002cc70(uVar1,0x2800,param_1 + 0xf);
  param_1[0xe] = uVar1;
  return param_1;
}

