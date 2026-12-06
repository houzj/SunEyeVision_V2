// rea decompile_all
// name: FUN_18001f400
// address: 0x18001f400
// body: available
// range: 0x18001f400-0x18001f55a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001f400(ulonglong param_1,_Locinfo *param_2)

{
  undefined1 *puVar1;
  char *pcVar2;
  undefined8 uVar3;
  undefined1 auStackY_c8 [32];
  _Cvtvec local_90;
  char local_60 [8];
  wchar_t local_58 [4];
  ulonglong local_50;
  _Cvtvec local_48;
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStackY_c8;
  local_50 = param_1;
  std::_Locinfo::_Getlconv(param_2);
  std::_Locinfo::_Getcvt(param_2,&local_48);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  std::_Locinfo::_Getcvt(param_2,&local_90);
  puVar1 = operator_new(1);
  *puVar1 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar1;
  pcVar2 = std::_Locinfo::_Getfalse(param_2);
  uVar3 = FUN_1800106f0(pcVar2);
  *(undefined8 *)(param_1 + 0x20) = uVar3;
  pcVar2 = std::_Locinfo::_Gettrue(param_2);
  uVar3 = FUN_1800106f0(pcVar2);
  *(undefined8 *)(param_1 + 0x28) = uVar3;
  local_60[0] = '.';
  local_58[0] = L'\0';
  local_50 = local_50 & 0xffffffff00000000;
  _Mbrtowc(local_58,local_60,1,(mbstate_t *)&local_50,&local_48);
  *(wchar_t *)(param_1 + 0x18) = local_58[0];
  local_60[0] = ',';
  local_58[0] = L'\0';
  local_50 = local_50 & 0xffffffff00000000;
  _Mbrtowc(local_58,local_60,1,(mbstate_t *)&local_50,&local_48);
  *(wchar_t *)(param_1 + 0x1a) = local_58[0];
  return;
}

