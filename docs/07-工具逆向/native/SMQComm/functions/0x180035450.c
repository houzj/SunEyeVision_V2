// rea decompile_all
// name: FUN_180035450
// address: 0x180035450
// body: available
// range: 0x180035450-0x18003552c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180035450(longlong param_1,undefined8 param_2,int param_3,void *param_4)

{
  ulonglong uVar1;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined8 local_48;
  void *local_40;
  void *local_38;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_78;
  if (param_3 == 0) {
    FUN_1800282a0(param_1 + 0x240);
    local_40 = param_4;
    local_38 = param_4;
    local_58 = FUN_180034210(param_1 + 0x270,&local_40);
    FUN_180034250(param_1 + 0x270,&local_40);
    FUN_1800283f0(param_1 + 0x240);
    uVar1 = 0;
  }
  else {
    local_28 = 0xf;
    local_30 = 0;
    local_40 = (void *)((ulonglong)local_40 & 0xffffffffffffff00);
    FUN_180006430(&local_40,param_2,param_3);
    uVar1 = FUN_180035110(param_1,&local_40,param_4);
    if (0xf < local_28) {
      operator_delete(local_40);
      uVar1 = uVar1 & 0xffffffff;
    }
  }
  return uVar1;
}

