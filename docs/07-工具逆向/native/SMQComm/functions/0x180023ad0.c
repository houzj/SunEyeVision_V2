// rea decompile_all
// name: FUN_180023ad0
// address: 0x180023ad0
// body: available
// range: 0x180023ad0-0x180023c61 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180023ad0(longlong *param_1)

{
  uint *puVar1;
  longlong lVar2;
  undefined2 uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  uint uVar9;
  int iVar10;
  undefined1 auStack_b8 [32];
  longlong *local_98;
  uint local_90;
  longlong *local_88;
  ulonglong uStack_80;
  undefined8 local_78;
  ulonglong local_70;
  longlong *local_68;
  ulonglong uStack_60;
  undefined2 local_58;
  ulonglong local_50;
  undefined4 local_48;
  undefined4 uStack_44;
  uint uStack_40;
  undefined4 uStack_3c;
  undefined8 local_38;
  uint uStack_30;
  undefined4 uStack_2c;
  ulonglong local_28;
  
  local_78 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_b8;
  uVar8 = 0;
  uVar4 = param_1[2] | 1;
  lVar2 = 0x3f;
  if (uVar4 != 0) {
    for (; uVar4 >> lVar2 == 0; lVar2 = lVar2 + -1) {
    }
  }
  uVar9 = (uint)(((int)lVar2 + 1) * 0x4d1) >> 0xc;
  iVar10 = uVar9 - ((ulonglong)param_1[2] < *(ulonglong *)(&DAT_1800450a0 + (ulonglong)uVar9 * 8));
  local_38 = *(undefined8 *)(*param_1 + 8);
  uVar5 = FUN_180006d20(&local_38,&local_98);
  plVar6 = (longlong *)FUN_18001ea50(uVar5);
  uVar3 = (**(code **)(*plVar6 + 0x20))(plVar6);
  if (local_98 != (longlong *)0x0) {
    puVar7 = (undefined8 *)(**(code **)(*local_98 + 0x10))();
    if (puVar7 != (undefined8 *)0x0) {
      (**(code **)*puVar7)(puVar7,1);
    }
  }
  uStack_40 = iVar10 / 3 + (iVar10 >> 0x1f) +
              (int)(((longlong)iVar10 / 3 + ((longlong)iVar10 >> 0x3f) & 0xffffffffU) >> 0x1f) +
              iVar10 + 1;
  lVar2 = param_1[2];
  uStack_2c = CONCAT22(uStack_2c._2_2_,uVar3);
  local_88 = param_1 + 3;
  uStack_80 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  puVar1 = (uint *)param_1[1];
  local_70 = uStack_40 + uStack_80;
  local_58 = (undefined2)puVar1[1];
  local_90 = puVar1[2];
  if (local_90 == 4) {
    uVar9 = *puVar1;
    if (local_70 < uVar9) {
      uVar8 = uVar9 - local_70;
      local_70 = (ulonglong)uVar9;
    }
  }
  else {
    uVar9 = puVar1[3];
    if ((int)uStack_40 < (int)uVar9) {
      local_70 = uStack_80 + uVar9;
      uVar8 = (ulonglong)(uVar9 - uStack_40);
      local_58 = 0x30;
    }
  }
  local_98 = *(longlong **)puVar1;
  if (local_90 == 0) {
    local_90 = 2;
  }
  local_38._0_4_ = (undefined4)lVar2;
  local_38._4_4_ = (undefined4)((ulonglong)lVar2 >> 0x20);
  local_48 = (undefined4)local_38;
  uStack_44 = local_38._4_4_;
  uStack_3c = uStack_2c;
  local_68 = local_88;
  uStack_60 = uStack_80;
  local_50 = uVar8;
  local_38 = lVar2;
  uStack_30 = uStack_40;
  FUN_1800255d0(*param_1,&local_98,&local_70);
  return;
}

