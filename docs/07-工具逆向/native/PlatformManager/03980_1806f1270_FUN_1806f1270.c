
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint FUN_1806f1270(longlong param_1,longlong *param_2)

{
  char cVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  longlong *plVar5;
  int iVar6;
  
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  if ((((*(char *)(param_1 + 0x44) != '\0') &&
       (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x50) + 0x20) + 0x48) != '\0')) &&
      (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_1 + 0x3c) * 4) == 10)) &&
     (*(int *)(param_1 + 0x40) != 3)) {
    plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    iVar6 = _UNK_180769314;
    iVar4 = 1;
    if (*(uint *)(param_1 + 0x38) < 0x80) {
      iVar2 = 1;
    }
    else {
      iVar2 = func_0x0001806f88b0();
    }
    plVar5 = (longlong *)(**(code **)(*plVar5 + 0xd0))(plVar5,param_2,param_1,0);
    uVar3 = (**(code **)(*plVar5 + 0x58))(plVar5);
    if (0x7f < uVar3) {
      iVar4 = func_0x0001806f88b0(uVar3);
    }
    return iVar4 + uVar3 + iVar6 + iVar2;
  }
  iVar6 = 1;
  if (*(int *)(param_1 + 0x40) == 3) {
    iVar4 = (**(code **)(*plVar5 + 0x28))();
  }
  else {
    cVar1 = (**(code **)(*plVar5 + 0x20))(plVar5,param_2,param_1);
    iVar4 = 0;
    if (cVar1 != '\0') {
      iVar4 = 1;
    }
  }
  uVar3 = FUN_1806f13a0(param_1,param_2);
  cVar1 = func_0x0001806e38b0(param_1);
  if (cVar1 == '\0') {
    iVar2 = *(int *)(param_1 + 0x3c);
    if (0x7f < (uint)(*(int *)(param_1 + 0x38) << 3)) {
      iVar6 = func_0x0001806f88b0();
    }
    if (iVar2 == 10) {
      iVar6 = iVar6 * 2;
    }
    uVar3 = iVar6 * iVar4 + uVar3;
  }
  else if (0 < (int)uVar3) {
    iVar4 = iVar6;
    if (0x7f < (uint)(*(int *)(param_1 + 0x38) << 3)) {
      iVar4 = func_0x0001806f88b0();
    }
    if (0x7f < uVar3) {
      iVar6 = func_0x0001806f88b0(uVar3);
    }
    uVar3 = iVar4 + uVar3 + iVar6;
  }
  return uVar3;
}

