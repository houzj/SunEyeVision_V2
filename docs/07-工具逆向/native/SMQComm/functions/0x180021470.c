// rea decompile_all
// name: FUN_180021470
// address: 0x180021470
// body: available
// range: 0x180021470-0x1800216a4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180021470(undefined8 *param_1,undefined8 *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  undefined8 uStack_60;
  undefined2 local_58;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined4 local_38;
  undefined8 local_30;
  ulonglong local_28;
  
  local_30 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_88;
  switch(param_3[4] + -2) {
  case 0:
    FUN_1800220d0(param_2,param_1,*param_3);
    break;
  case 1:
    FUN_180022170(param_2,param_1,*param_3);
    break;
  case 2:
    FUN_180022200(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 3:
    if (param_2[2] == 0) {
      FUN_1800234f0(param_2,*(undefined8 *)param_3);
    }
    else {
      FUN_180022850();
    }
    *param_1 = *param_2;
    break;
  case 4:
    if ((param_2[2] == 0) || (*(char *)(param_2[2] + 0x11) == '\0')) {
      FUN_1800229b0(param_2,CONCAT71((int7)(int3)((uint)(param_3[4] + -2) >> 8),*param_3 != 0));
      *param_1 = *param_2;
    }
    else {
      FUN_1800220d0(param_2,param_1,*param_3 != 0);
    }
    break;
  case 5:
    FUN_1800222a0(param_2,param_1,(short)*param_3);
    break;
  case 6:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      local_68 = CONCAT26(local_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      local_58 = 0;
      puVar1 = &local_68;
    }
    else {
      local_48 = *puVar1;
      uStack_40 = puVar1[1];
      local_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &local_48;
    }
    FUN_180022b00(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 7:
    puVar1 = (undefined8 *)param_2[2];
    if (puVar1 == (undefined8 *)0x0) {
      local_68 = CONCAT26(local_68._6_2_,0x2000000000);
      uStack_60 = 0xffffffff00000000;
      local_58 = 0;
      puVar1 = &local_68;
    }
    else {
      local_48 = *puVar1;
      uStack_40 = puVar1[1];
      local_38 = *(undefined4 *)(puVar1 + 2);
      puVar1 = &local_48;
    }
    FUN_180022d40(param_2,*(undefined8 *)param_3,puVar1);
    *param_1 = *param_2;
    break;
  case 8:
    FUN_180021a10(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 9:
    local_68 = *(undefined8 *)param_3;
    uStack_60 = *(undefined8 *)(param_3 + 2);
    FUN_180021b00(param_2,param_1,&local_68);
    break;
  case 10:
    FUN_180021c80(param_2,param_1,*(undefined8 *)param_3);
    break;
  case 0xb:
    (**(code **)(param_3 + 2))(*(undefined8 *)param_3,param_2[3]);
    *param_1 = *param_2;
    break;
  default:
    *param_1 = *param_2;
  }
  return param_1;
}

