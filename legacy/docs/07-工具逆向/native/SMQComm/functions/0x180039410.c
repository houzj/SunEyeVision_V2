// rea decompile_all
// name: FUN_180039410
// address: 0x180039410
// body: available
// range: 0x180039410-0x1800394ae inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180039410(void)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  BOOL BVar3;
  longlong lVar4;
  undefined1 auStack_48 [32];
  LARGE_INTEGER local_28;
  LARGE_INTEGER local_20 [2];
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_48;
  BVar3 = QueryPerformanceFrequency(&local_28);
  if ((BVar3 != 0) && (local_28.QuadPart != 1000)) {
    BVar3 = QueryPerformanceCounter(local_20);
    if (BVar3 != 0) {
      uVar1 = (ulonglong)(local_20[0].QuadPart * 1000000) / (ulonglong)local_28.QuadPart + 500;
      auVar2._8_8_ = 0;
      auVar2._0_8_ = uVar1;
      lVar4 = SUB168(ZEXT816(0x624dd2f1a9fbe77) * auVar2,8);
      return lVar4 + (uVar1 - lVar4 >> 1) >> 9;
    }
  }
  _ftime64(local_20);
  return 0;
}

