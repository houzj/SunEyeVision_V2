// rea decompile_all
// name: FUN_180030e40
// address: 0x180030e40
// body: available
// range: 0x180030e40-0x180030fcb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_180030e40(undefined1 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_138 [32];
  uint local_118;
  uint local_110;
  uint local_108;
  uint local_100;
  uint local_f8;
  uint local_f0;
  uint local_e8;
  uint local_e0;
  uint local_d8;
  uint local_d0;
  undefined4 local_c8;
  UUID local_c0;
  char local_a8 [128];
  ulonglong local_28;
  longlong lVar3;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_138;
  lVar2 = 0;
  local_c8 = 0;
  local_c0.Data1._0_1_ = 0;
  local_c0._1_8_ = 0;
  local_c0.Data4[1] = '\0';
  local_c0.Data4[2] = '\0';
  local_c0.Data4[3] = '\0';
  local_c0.Data4[4] = '\0';
  local_c0.Data4[5] = '\0';
  local_c0.Data4[6] = '\0';
  local_c0.Data4[7] = 0;
  UuidCreate(&local_c0);
  local_a8[0] = '\0';
  memset(local_a8 + 1,0,0x7f);
  local_e8 = (uint)local_c0.Data4._1_4_ >> 0x18;
  local_d0 = (uint)local_c0.Data4[7];
  local_d8 = (uint)local_c0.Data4[6];
  local_e0 = (uint)local_c0.Data4[5];
  local_f0 = (uint)local_c0.Data4._1_4_ >> 0x10 & 0xff;
  local_f8 = (uint)local_c0.Data4._1_4_ >> 8 & 0xff;
  local_100 = local_c0.Data4._1_4_ & 0xff;
  local_108 = (uint)local_c0.Data4[0];
  local_110 = (uint)local_c0.Data3;
  local_118 = (uint)local_c0.Data2;
  _snprintf(local_a8,0x7f,"%08X-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X");
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (local_a8[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_a8[lVar1] != '\0');
  }
  FUN_180006430(param_1,local_a8,lVar2);
  return param_1;
}

