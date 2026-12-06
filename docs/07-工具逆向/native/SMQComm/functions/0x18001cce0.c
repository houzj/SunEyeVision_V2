// rea decompile_all
// name: FUN_18001cce0
// address: 0x18001cce0
// body: available
// range: 0x18001cce0-0x18001ce86 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001cce0(int param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  char cVar2;
  undefined1 auStack_98 [32];
  undefined8 local_78;
  undefined *local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 *puStack_50;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined8 *puStack_40;
  undefined *local_38 [2];
  ulonglong local_28;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_98;
  if (param_1 < 100) {
    if (param_1 < 10) {
      if (param_1 < 0) {
        local_68 = (undefined *)CONCAT44(local_68._4_4_,param_1);
        local_58 = DAT_18005d2d8;
        uVar1 = local_58;
        puStack_50 = local_38;
        local_38[0] = local_68;
        local_58._0_4_ = (undefined4)DAT_18005d2d8;
        local_58._4_4_ = (undefined4)((ulonglong)DAT_18005d2d8 >> 0x20);
        local_48 = (undefined4)local_58;
        uStack_44 = local_58._4_4_;
        local_68 = &DAT_180047a1c;
        uStack_60 = 5;
        local_78 = 0;
        local_58 = uVar1;
        puStack_40 = puStack_50;
        FUN_180006e00(&local_58,0x80047a1c,&local_68,&local_48);
        return;
      }
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      cVar2 = (char)param_1 + '0';
      *(undefined1 *)(param_2[2] + param_2[1]) = 0x30;
      param_2[2] = param_2[2] + 1;
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
    }
    else {
      cVar2 = (char)(param_1 / 10);
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      *(char *)(param_2[2] + param_2[1]) = cVar2 + '0';
      param_2[2] = param_2[2] + 1;
      cVar2 = (char)param_1 + cVar2 * -10 + '0';
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
        *(char *)(param_2[2] + param_2[1]) = cVar2;
        param_2[2] = param_2[2] + 1;
        return;
      }
    }
    *(char *)(param_2[2] + param_2[1]) = cVar2;
    param_2[2] = param_2[2] + 1;
  }
  else {
    FUN_18001cb90();
  }
  return;
}

