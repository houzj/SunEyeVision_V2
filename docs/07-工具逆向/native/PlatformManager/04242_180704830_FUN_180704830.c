
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180704830(longlong param_1,undefined4 *param_2,undefined8 param_3,undefined4 param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined1 auStack_98 [32];
  longlong alStack_78 [2];
  undefined4 uStack_68;
  undefined8 uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_30;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  alStack_78[0] = CONCAT44(alStack_78[0]._4_4_,param_4);
  lVar4 = FUN_1807037e0(auStack_58,param_3,alStack_78);
  alStack_78[1] = 0;
  uStack_68 = 0;
  lVar5 = FUN_180704e60(param_1 + 0x20,lVar4);
  if (((lVar5 == *(longlong *)(param_1 + 0x20)) ||
      (iVar3 = FUN_1805b2b90(lVar4,lVar5 + 0x20), iVar3 < 0)) ||
     ((iVar3 = FUN_1805b2b90(lVar5 + 0x20,lVar4), alStack_78[0] = lVar5, -1 < iVar3 &&
      (*(int *)(lVar4 + 0x20) < *(int *)(lVar5 + 0x40))))) {
    alStack_78[0] = *(longlong *)(param_1 + 0x20);
  }
  if (alStack_78[0] == *(longlong *)(param_1 + 0x20)) {
    plVar6 = alStack_78 + 1;
  }
  else {
    plVar6 = (longlong *)(alStack_78[0] + 0x48);
  }
  uVar1 = *(undefined4 *)((longlong)plVar6 + 4);
  lVar4 = plVar6[1];
  uVar2 = *(undefined4 *)((longlong)plVar6 + 0xc);
  *param_2 = (int)*plVar6;
  param_2[1] = uVar1;
  param_2[2] = (int)lVar4;
  param_2[3] = uVar2;
  if (0xf < uStack_40) {
    func_0x000180745cac(auStack_58[0]);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

