// rea decompile_all
// name: FUN_180001360
// address: 0x180001360
// body: available
// range: 0x180001360-0x180001407 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180001360(void)

{
  longlong *plVar1;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined2 local_60 [8];
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined2 local_38;
  undefined6 uStack_36;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_88;
  local_68 = 0;
  local_20 = 7;
  local_28 = 0;
  local_38 = 0;
  FUN_180001410((ulonglong *)&local_38);
  local_48 = 7;
  local_50 = 0;
  local_60[0] = 0;
  plVar1 = (longlong *)local_60;
  FUN_180001f70(plVar1,(longlong *)&local_38,0,0xffffffffffffffff);
  FUN_180001680(plVar1,(undefined8 *)local_60);
  if (7 < local_20) {
    operator_delete((void *)CONCAT62(uStack_36,local_38));
  }
  return &DAT_18003cee0;
}

