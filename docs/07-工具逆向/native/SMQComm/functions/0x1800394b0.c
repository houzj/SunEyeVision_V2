// rea decompile_all
// name: FUN_1800394b0
// address: 0x1800394b0
// body: available
// range: 0x1800394b0-0x18003959d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18003959d with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800394b0(char *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  code *pcVar1;
  int iVar2;
  undefined8 local_res10;
  undefined8 local_res18;
  undefined8 local_res20;
  undefined1 auStack_1438 [32];
  undefined8 local_1418;
  char acStack_1410 [5112];
  ulonglong local_18;
  undefined8 uStack_10;
  
  uStack_10 = 0x1800394cf;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_1438;
  local_1418 = local_1418 & 0xffffffffffffff00;
  local_res10 = param_2;
  local_res18 = param_3;
  local_res20 = param_4;
  memset((void *)((longlong)&local_1418 + 1),0,0x13ff);
  iVar2 = _vsnprintf((char *)&local_1418,0x13fe,param_1,(va_list)&local_res10);
  if (iVar2 < 0) {
    builtin_strncpy(acStack_1410 + 0x28,"g!!!",5);
    local_1418._0_1_ = 'H';
    local_1418._1_1_ = 'P';
    local_1418._2_1_ = 'R';
    local_1418._3_1_ = '_';
    local_1418._4_1_ = 'O';
    local_1418._5_1_ = 'u';
    local_1418._6_1_ = 't';
    local_1418._7_1_ = 'p';
    builtin_strncpy(acStack_1410,"utDebug error,input parameter is too lon",0x28);
  }
  else {
    *(undefined1 *)((longlong)&local_1418 + (longlong)iVar2) = 10;
    if (0x13ff < (ulonglong)(longlong)(iVar2 + 1)) {
      __report_rangecheckfailure();
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    *(undefined1 *)((longlong)&local_1418 + (longlong)(iVar2 + 1)) = 0;
  }
  OutputDebugStringA((LPCSTR)&local_1418);
  return;
}

