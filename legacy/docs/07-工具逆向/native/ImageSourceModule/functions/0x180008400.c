// rea decompile_all
// name: FUN_180008400
// address: 0x180008400
// body: available
// range: 0x180008400-0x1800084e0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180008400(longlong param_1)

{
  undefined1 auStack_98 [32];
  uint local_78;
  uint local_70;
  uint local_68;
  uint local_60;
  uint local_58;
  uint local_50;
  uint local_48;
  uint local_40;
  uint local_38;
  uint local_30;
  GUID local_28;
  ulonglong local_18;
  
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_98;
  CoCreateGuid(&local_28);
  local_30 = (uint)local_28.Data4[7];
  local_38 = (uint)local_28.Data4[6];
  local_40 = (uint)local_28.Data4[5];
  local_48 = (uint)local_28.Data4[4];
  local_50 = (uint)local_28.Data4[3];
  local_58 = (uint)local_28.Data4[2];
  local_60 = (uint)local_28.Data4[1];
  local_68 = (uint)local_28.Data4[0];
  local_70 = (uint)local_28.Data3;
  local_78 = (uint)local_28.Data2;
  sprintf_s((char *)(param_1 + 0xc),0x40,"{%08X-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X}");
  return param_1 + 0xc;
}

