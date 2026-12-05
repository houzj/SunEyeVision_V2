// rea decompile_all
// name: FUN_180020cb0
// address: 0x180020cb0
// body: available
// range: 0x180020cb0-0x180020e09 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

short * FUN_180020cb0(longlong *param_1,short *param_2,short *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  undefined1 auStack_98 [32];
  longlong local_78;
  longlong local_70;
  undefined4 *local_68;
  longlong *local_60;
  undefined1 local_58 [8];
  undefined4 local_50;
  undefined2 local_4c;
  undefined4 local_48;
  undefined4 local_44;
  undefined2 local_40;
  undefined4 *local_38;
  longlong *local_30;
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_98;
  lVar2 = (longlong)param_2 - *param_1 >> 1;
  *param_1 = *param_1 + lVar2 * 2;
  param_1[1] = param_1[1] - lVar2;
  switch((int)param_1[0xb]) {
  default:
    local_44 = 0xffffffff;
    local_4c = 0x20;
    local_38 = &local_50;
    local_28 = (undefined4)param_1[0xb];
    local_50 = 0;
    local_48 = 0;
    local_40 = 0;
    local_30 = param_1;
    if (((param_2 == param_3) ||
        (param_2 = (short *)FUN_1800216e0(param_2,param_3,&local_38), param_2 == param_3)) ||
       (*param_2 != 0x7d)) {
      FUN_1800023b0();
    }
    lVar2 = (longlong)param_2 - *param_1 >> 1;
    *param_1 = *param_1 + lVar2 * 2;
    param_1[1] = param_1[1] - lVar2;
    local_78 = param_1[3];
    local_70 = param_1[6];
    local_68 = &local_50;
    local_60 = param_1;
    plVar1 = (longlong *)FUN_180021470(local_58,&local_78,param_1 + 9);
    param_1[3] = *plVar1;
    break;
  case 0xd:
    (*(code *)param_1[10])(param_1[9],param_1);
    param_2 = (short *)*param_1;
  }
  return param_2;
}

