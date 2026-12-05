// rea decompile_all
// name: FUN_180024c80
// address: 0x180024c80
// body: available
// range: 0x180024c80-0x180024d83 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

short * FUN_180024c80(short *param_1,uint param_2,int param_3)

{
  char cVar1;
  uint uVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  char *pcVar6;
  short *psVar7;
  char *pcVar8;
  char local_28 [16];
  ulonglong local_18;
  
  pcVar6 = local_28;
  local_18 = DAT_18005c000 ^ (ulonglong)local_28;
  pcVar8 = local_28 + param_3;
  pcVar3 = pcVar8;
  uVar4 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar4 / 100);
    uVar2 = ((int)uVar4 + param_2 * -100) * 2;
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2 + 1];
    pcVar3[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2];
    pcVar3 = pcVar3 + -2;
    uVar4 = uVar4 / 100;
  }
  if (param_2 < 10) {
    pcVar3[-1] = (char)param_2 + '0';
  }
  else {
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [param_2 * 2 + 1];
    pcVar3[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [param_2 * 2];
  }
  lVar5 = (longlong)pcVar8 - (longlong)local_28;
  if (pcVar8 < local_28) {
    lVar5 = 0;
  }
  if (lVar5 != 0) {
    psVar7 = param_1;
    do {
      cVar1 = *pcVar6;
      pcVar6 = pcVar6 + 1;
      param_1 = psVar7 + 1;
      *psVar7 = (short)cVar1;
      psVar7 = param_1;
    } while ((longlong)pcVar6 - (longlong)local_28 != lVar5);
  }
  return param_1;
}

