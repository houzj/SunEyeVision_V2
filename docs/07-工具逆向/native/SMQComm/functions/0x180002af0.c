// rea decompile_all
// name: FUN_180002af0
// address: 0x180002af0
// body: available
// range: 0x180002af0-0x180002be5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180002b84 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180002af0(longlong param_1,int param_2,char *param_3,undefined8 param_4)

{
  code *pcVar1;
  uint uVar2;
  undefined8 local_res20;
  undefined1 auStack_498 [32];
  undefined8 local_478;
  undefined4 uStack_470;
  undefined4 uStack_46c;
  undefined8 local_468;
  undefined4 local_458;
  undefined4 uStack_454;
  undefined4 uStack_450;
  undefined4 uStack_44c;
  undefined8 local_448;
  undefined8 local_438;
  char local_428 [1024];
  ulonglong local_28;
  
  local_438 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_498;
  if ((*(longlong *)(param_1 + 8) != 0) && (*(int *)(*(longlong *)(param_1 + 8) + 0x40) <= param_2))
  {
    local_res20 = param_4;
    uVar2 = _vsnprintf(local_428,0x3fe,param_3,(va_list)&local_res20);
    if (uVar2 < 0x3ff) {
      local_428[(int)uVar2] = '\n';
      if (0x3ff < (ulonglong)(longlong)(int)(uVar2 + 1)) {
        __report_rangecheckfailure();
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      local_428[(int)(uVar2 + 1)] = '\0';
    }
    else {
      local_428[0x3fe] = '\n';
      local_428[0x3ff] = '\0';
    }
    local_478 = 0;
    uStack_470 = 0;
    local_468 = 0;
    local_458 = 0;
    uStack_454 = 0;
    uStack_450 = 0;
    uStack_44c = uStack_46c;
    local_448 = 0;
    FUN_180002560(*(undefined8 *)(param_1 + 8),&local_458,param_2,local_428);
  }
  return;
}

