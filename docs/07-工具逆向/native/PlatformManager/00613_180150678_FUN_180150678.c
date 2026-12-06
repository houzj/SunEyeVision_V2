
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150678(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  ulonglong uVar9;
  undefined8 uStack_28;
  undefined8 uStack_20;
  
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffdffff;
  uVar7 = _UNK_1807c496c;
  uVar6 = _UNK_1807c4968;
  uVar5 = _UNK_1807c4964;
  uVar8 = _UNK_1807c4960;
  uVar2 = *(uint *)(param_2 + 0x38);
  uVar3 = *(undefined8 *)(param_2 + 0xe8);
  uVar4 = *(undefined8 *)(param_2 + 0xf0);
  *(undefined4 *)(param_2 + 0xe8) = _UNK_1807c4960;
  *(undefined4 *)(param_2 + 0xec) = uVar5;
  *(undefined4 *)(param_2 + 0xf0) = uVar6;
  *(undefined4 *)(param_2 + 0xf4) = uVar7;
  if (*(int *)(param_3 + 0x20) < 0) {
    if (((uVar2 >> 8 & 1) == 0) || (*(longlong *)(param_2 + 0xe0) == 0)) {
      FUN_180148494(uVar8,0x2733);
      uVar9 = 0;
    }
    else {
      piVar1 = (int *)(param_2 + 100);
      *piVar1 = *piVar1 + -1;
      *(uint *)(param_2 + 0x38) = uVar2 & 0xfffffeff;
      if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
         (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffffebf, (uVar2 & 0x20) != 0)) {
        piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
        *piVar1 = *piVar1 + -1;
      }
      uVar8 = func_0x000180152d20(*(undefined4 *)(param_3 + 0x20));
      FUN_180148494(param_1,uVar8);
      uVar9 = 0xffffffffffffffff;
    }
  }
  else {
    uVar9 = (ulonglong)*(uint *)(param_3 + 0x28);
    if (*(uint *)(param_3 + 0x28) == 0) {
      FUN_180148494(uVar8,0x2733);
    }
  }
  uStack_28 = uVar3;
  uStack_20 = uVar4;
  (**(code **)(param_2 + 0x50))(param_2,uVar9,&uStack_28);
  if (((*(uint *)(param_2 + 0x38) & 0x100) != 0) && ((*(uint *)(param_2 + 0x38) & 0x20000) == 0)) {
    func_0x00018014ffa0(param_1,param_2);
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

