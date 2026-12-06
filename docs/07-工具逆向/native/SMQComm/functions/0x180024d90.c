// rea decompile_all
// name: FUN_180024d90
// address: 0x180024d90
// body: available
// range: 0x180024d90-0x180024ead inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

short * FUN_180024d90(short *param_1,ulonglong param_2,int param_3)

{
  char cVar1;
  undefined1 auVar2 [16];
  uint uVar3;
  char *pcVar4;
  char *pcVar5;
  longlong lVar6;
  char *pcVar7;
  short *psVar8;
  int iVar9;
  char local_38 [32];
  ulonglong local_18;
  
  pcVar5 = local_38;
  local_18 = DAT_18005c000 ^ (ulonglong)local_38;
  pcVar7 = local_38 + param_3;
  pcVar4 = pcVar7;
  while (iVar9 = (int)param_2, 99 < param_2) {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    lVar6 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar2,8);
    param_2 = (param_2 - lVar6 >> 1) + lVar6 >> 6;
    uVar3 = (iVar9 + (int)param_2 * -100) * 2;
    pcVar4[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar3 + 1];
    pcVar4[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar3];
    pcVar4 = pcVar4 + -2;
  }
  if (param_2 < 10) {
    pcVar4[-1] = (char)param_2 + '0';
  }
  else {
    uVar3 = iVar9 * 2;
    pcVar4[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar3 + 1];
    pcVar4[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar3];
  }
  lVar6 = (longlong)pcVar7 - (longlong)local_38;
  if (pcVar7 < local_38) {
    lVar6 = 0;
  }
  if (lVar6 != 0) {
    psVar8 = param_1;
    do {
      cVar1 = *pcVar5;
      pcVar5 = pcVar5 + 1;
      param_1 = psVar8 + 1;
      *psVar8 = (short)cVar1;
      psVar8 = param_1;
    } while ((longlong)pcVar5 - (longlong)local_38 != lVar6);
  }
  return param_1;
}

