
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180014d60(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  undefined8 uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined1 auStack_208 [32];
  undefined4 uStack_1e8;
  int iStack_1e0;
  undefined4 uStack_1d8;
  undefined4 *puStack_1d0;
  undefined1 *puStack_1c8;
  undefined4 uStack_1b8;
  undefined4 uStack_1b4;
  undefined1 auStack_1a8 [80];
  undefined1 auStack_158 [208];
  undefined1 auStack_88 [64];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  uVar5 = func_0x000180014748(*(undefined8 *)(param_1 + 0x80));
  uStack_1b4 = func_0x000180014760(uVar5);
  uVar1 = *(undefined8 *)(param_1 + 0x78);
  lVar6 = func_0x000180014748(uVar1);
  iVar2 = func_0x000180014700(uVar1);
  iVar3 = FUN_1800147ac(*(undefined8 *)(param_1 + 0x68),0x1808536e0,8);
  if (iVar3 != 0) {
    uStack_1b8 = 0;
    iVar3 = FUN_1800147ac(*(undefined8 *)(param_1 + 0x68),0x1808536e8,9);
    if (iVar3 == 0) {
      iVar3 = FUN_1800147ac(*(undefined8 *)(param_1 + 0x68),0x1808536f8,9);
      if (iVar3 == 0) {
        iVar3 = FUN_1800147ac(*(undefined8 *)(param_1 + 0x68),0x180853710,9);
        if (iVar3 == 0) goto code_r0x000180014eec;
        iVar3 = 3;
      }
      else {
        iVar3 = 2;
      }
    }
    else {
      iVar3 = 1;
    }
    iVar4 = FUN_180013d40(param_2,param_3,auStack_1a8);
    if (iVar4 == 0) {
      lVar7 = (longlong)iVar3 * 0x80;
      (**(code **)(lVar7 + 0x1808525b8))(auStack_158);
      (**(code **)(lVar7 + 0x1808525c0))(auStack_158,uVar5,uStack_1b4);
      (**(code **)(lVar7 + 0x1808525c8))(auStack_158,auStack_88);
      puStack_1c8 = auStack_1a8;
      puStack_1d0 = &uStack_1b8;
      uStack_1d8 = 0;
      uStack_1e8 = 1;
      iStack_1e0 = iVar3;
      iVar2 = FUN_180014320(lVar6 + 1,iVar2 + -1,auStack_88,*(undefined4 *)(lVar7 + 0x18085256c));
      if (iVar2 == 0) {
        FUN_180013cf8(auStack_1a8);
      }
      else {
        FUN_180013cf8(auStack_1a8);
      }
    }
  }
code_r0x000180014eec:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_208);
  return;
}

