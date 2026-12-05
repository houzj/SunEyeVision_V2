// rea decompile_all
// name: FUN_18000b820
// address: 0x18000b820
// body: available
// range: 0x18000b820-0x18000b8d9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18000b820(longlong param_1,char *param_2)

{
  undefined8 uVar1;
  rsize_t _MaxCount;
  undefined1 auStack_348 [32];
  char local_328 [780];
  undefined4 local_1c;
  ulonglong local_18;
  
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_348;
  memset(local_328,0,0x30c);
  _MaxCount = 0xffffffffffffffff;
  local_1c = 0xffffffff;
  do {
    _MaxCount = _MaxCount + 1;
  } while (param_2[_MaxCount] != '\0');
  strncpy_s(local_328,0x30c,param_2,_MaxCount);
  local_1c = (undefined4)
             ((longlong)(*(longlong *)(param_1 + 0x18) - *(ulonglong *)(param_1 + 0x10)) / 0x310);
  uVar1 = FUN_18000bb10((ulonglong *)(param_1 + 0x10),(undefined8 *)local_328);
  return CONCAT71((int7)((ulonglong)uVar1 >> 8),1);
}

