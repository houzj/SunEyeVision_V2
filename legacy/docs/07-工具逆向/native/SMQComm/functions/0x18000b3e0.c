// rea decompile_all
// name: FUN_18000b3e0
// address: 0x18000b3e0
// body: available
// range: 0x18000b3e0-0x18000b56e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000b3e0(longlong *param_1)

{
  uint *puVar1;
  undefined1 uVar2;
  uint uVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  int iVar8;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  uint uStack_94;
  undefined4 local_90;
  longlong local_88;
  ulonglong uStack_80;
  undefined8 local_78;
  ulonglong local_70;
  longlong local_68;
  ulonglong uStack_60;
  undefined1 local_58;
  ulonglong local_50;
  undefined8 local_48;
  undefined4 local_40;
  undefined8 local_38;
  uint local_30;
  ulonglong local_28;
  
  local_78 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_b8;
  uVar7 = 0;
  uVar3 = *(uint *)(param_1 + 2) | 1;
  iVar8 = 0x1f;
  if (uVar3 != 0) {
    for (; uVar3 >> iVar8 == 0; iVar8 = iVar8 + -1) {
    }
  }
  uVar3 = (uint)((iVar8 + 1) * 0x4d1) >> 0xc;
  iVar8 = uVar3 - (*(uint *)(param_1 + 2) < *(uint *)(&DAT_180045140 + (ulonglong)uVar3 * 4));
  local_38 = *(undefined8 *)(*param_1 + 8);
  uVar4 = FUN_180006d20(&local_38,&local_98);
  plVar5 = (longlong *)FUN_180006840(uVar4);
  uVar2 = (**(code **)(*plVar5 + 0x20))(plVar5);
  if ((longlong *)CONCAT44(uStack_94,local_98) != (longlong *)0x0) {
    puVar6 = (undefined8 *)(**(code **)(*(longlong *)CONCAT44(uStack_94,local_98) + 0x10))();
    if (puVar6 != (undefined8 *)0x0) {
      (**(code **)*puVar6)(puVar6,1);
    }
  }
  uStack_94 = iVar8 / 3 + (iVar8 >> 0x1f) +
              (int)(((longlong)iVar8 / 3 + ((longlong)iVar8 >> 0x3f) & 0xffffffffU) >> 0x1f) +
              iVar8 + 1;
  local_98 = (undefined4)param_1[2];
  local_90 = CONCAT31(local_90._1_3_,uVar2);
  local_88 = (longlong)param_1 + 0x14;
  uStack_80 = (ulonglong)*(uint *)(param_1 + 3);
  puVar1 = (uint *)param_1[1];
  local_70 = uStack_94 + uStack_80;
  local_58 = (undefined1)puVar1[1];
  local_30 = puVar1[2];
  if (local_30 == 4) {
    uVar3 = *puVar1;
    if (local_70 < uVar3) {
      uVar7 = uVar3 - local_70;
      local_70 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_94 < (int)uVar3) {
      local_70 = uStack_80 + uVar3;
      uVar7 = (ulonglong)(uVar3 - uStack_94);
      local_58 = 0x30;
    }
  }
  local_38 = *(undefined8 *)puVar1;
  if (local_30 == 0) {
    local_30 = 2;
  }
  local_48 = CONCAT44(uStack_94,local_98);
  local_40 = local_90;
  local_68 = local_88;
  uStack_60 = uStack_80;
  local_50 = uVar7;
  FUN_18000c950(*param_1,&local_38,&local_70);
  return;
}

