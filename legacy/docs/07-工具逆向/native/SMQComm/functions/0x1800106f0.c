// rea decompile_all
// name: FUN_1800106f0
// address: 0x1800106f0
// body: available
// range: 0x1800106f0-0x180010806 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

wchar_t * FUN_1800106f0(char *param_1,undefined8 param_2,_Cvtvec *param_3)

{
  undefined1 auVar1 [16];
  int iVar2;
  __uint64 _Var3;
  wchar_t *pwVar4;
  longlong lVar5;
  ulonglong uVar6;
  size_t sVar7;
  longlong lVar8;
  size_t sVar10;
  char *pcVar11;
  wchar_t *pwVar12;
  undefined1 auStackY_88 [32];
  mbstate_t local_58;
  wchar_t local_54 [2];
  mbstate_t local_50 [2];
  ulonglong local_48;
  longlong lVar9;
  
  local_48 = DAT_18005c000 ^ (ulonglong)auStackY_88;
  lVar5 = 0;
  local_58 = 0;
  lVar8 = -1;
  do {
    lVar9 = lVar8;
    lVar8 = lVar9 + 1;
  } while (param_1[lVar8] != '\0');
  sVar10 = lVar9 + 2;
  sVar7 = sVar10;
  pcVar11 = param_1;
  while ((sVar7 != 0 && (iVar2 = _Mbrtowc(local_54,pcVar11,sVar7,&local_58,param_3), 0 < iVar2))) {
    lVar5 = lVar5 + 1;
    pcVar11 = pcVar11 + iVar2;
    sVar7 = sVar7 - (longlong)iVar2;
  }
  uVar6 = lVar5 + 1;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar6;
  _Var3 = SUB168(ZEXT816(2) * auVar1,0);
  if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
    _Var3 = 0xffffffffffffffff;
  }
  pwVar4 = operator_new(_Var3);
  local_50[0] = 0;
  pwVar12 = pwVar4;
  while ((uVar6 != 0 && (iVar2 = _Mbrtowc(pwVar12,param_1,sVar10,local_50,param_3), 0 < iVar2))) {
    pwVar12 = pwVar12 + 1;
    param_1 = param_1 + iVar2;
    uVar6 = uVar6 - 1;
  }
  *pwVar12 = L'\0';
  return pwVar4;
}

