// rea decompile_all
// name: FUN_180006be0
// address: 0x180006be0
// body: available
// range: 0x180006be0-0x180006d15 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180006be0(longlong param_1,_Locinfo *param_2)

{
  char *pcVar1;
  undefined1 *puVar2;
  char *pcVar3;
  char *pcVar4;
  longlong lVar5;
  longlong lVar6;
  __uint64 _Var7;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined8 local_90;
  _Cvtvec local_88;
  _Cvtvec local_58;
  ulonglong local_28;
  
  local_90 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_b8;
  local_98 = param_1;
  std::_Locinfo::_Getlconv(param_2);
  std::_Locinfo::_Getcvt(param_2,&local_58);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  std::_Locinfo::_Getcvt(param_2,&local_88);
  puVar2 = operator_new(1);
  *puVar2 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar2;
  pcVar3 = std::_Locinfo::_Getfalse(param_2);
  lVar6 = -1;
  do {
    lVar5 = lVar6;
    lVar6 = lVar5 + 1;
  } while (pcVar3[lVar6] != '\0');
  _Var7 = lVar5 + 2;
  pcVar4 = operator_new(_Var7);
  pcVar1 = pcVar4;
  for (; _Var7 != 0; _Var7 = _Var7 - 1) {
    *pcVar1 = *pcVar3;
    pcVar1 = pcVar1 + 1;
    pcVar3 = pcVar3 + 1;
  }
  *(char **)(param_1 + 0x20) = pcVar4;
  pcVar3 = std::_Locinfo::_Gettrue(param_2);
  lVar6 = -1;
  do {
    lVar5 = lVar6;
    lVar6 = lVar5 + 1;
  } while (pcVar3[lVar6] != '\0');
  _Var7 = lVar5 + 2;
  pcVar4 = operator_new(_Var7);
  pcVar1 = pcVar4;
  for (; _Var7 != 0; _Var7 = _Var7 - 1) {
    *pcVar1 = *pcVar3;
    pcVar1 = pcVar1 + 1;
    pcVar3 = pcVar3 + 1;
  }
  *(char **)(param_1 + 0x28) = pcVar4;
  *(undefined2 *)(param_1 + 0x18) = 0x2c2e;
  return;
}

