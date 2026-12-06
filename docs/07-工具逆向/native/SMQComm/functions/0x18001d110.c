// rea decompile_all
// name: FUN_18001d110
// address: 0x18001d110
// body: available
// range: 0x18001d110-0x18001d239 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001d110(uint param_1,undefined8 *param_2)

{
  undefined1 auVar1 [16];
  uint uVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  char *_Src;
  int iVar6;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined8 local_30;
  undefined8 local_28;
  char *local_20;
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_58;
  uVar4 = (ulonglong)param_1;
  local_38 = 0;
  local_30 = 0;
  local_28 = 0;
  pcVar3 = (char *)((longlong)&local_28 + 5);
  while (iVar6 = (int)uVar4, 99 < uVar4) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar4;
    lVar5 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar1,8);
    uVar4 = (uVar4 - lVar5 >> 1) + lVar5 >> 6;
    uVar2 = (iVar6 + (int)uVar4 * -100) * 2;
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2 + 1];
    pcVar3[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2];
    pcVar3 = pcVar3 + -2;
  }
  if (uVar4 < 10) {
    _Src = pcVar3 + -1;
    *_Src = (char)uVar4 + '0';
  }
  else {
    uVar2 = iVar6 * 2;
    _Src = pcVar3 + -2;
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2 + 1];
    *_Src = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
            [uVar2];
  }
  uVar4 = (longlong)&local_28 + (param_2[2] - (longlong)_Src) + 5;
  local_20 = _Src;
  if ((ulonglong)param_2[3] < uVar4) {
    (**(code **)*param_2)(param_2,uVar4);
  }
  memmove((void *)(param_2[1] + param_2[2]),_Src,(longlong)&local_28 + (5 - (longlong)_Src));
  param_2[2] = uVar4;
  return;
}

