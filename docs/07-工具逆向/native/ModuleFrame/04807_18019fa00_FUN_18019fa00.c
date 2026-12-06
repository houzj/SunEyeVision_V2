
ulonglong FUN_18019fa00(longlong param_1,longlong *param_2)

{
  int iVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  longlong *plVar5;
  ulonglong uVar6;
  int iVar7;
  
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  if ((((*(char *)(param_1 + 0x44) != '\0') &&
       (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x50) + 0x20) + 0x48) != '\0')) &&
      (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4) == 10)) &&
     (*(int *)(param_1 + 0x40) != 3)) {
    uVar6 = FUN_1801a00e0(param_1,param_2);
    return uVar6;
  }
  iVar7 = 1;
  if (*(int *)(param_1 + 0x40) == 3) {
    iVar3 = (**(code **)(*plVar5 + 0x28))();
  }
  else {
    cVar2 = (**(code **)(*plVar5 + 0x20))(plVar5,param_2,param_1);
    iVar3 = 0;
    if (cVar2 != '\0') {
      iVar3 = 1;
    }
  }
  uVar4 = FUN_18019fb30(param_1,param_2);
  uVar6 = (ulonglong)uVar4;
  cVar2 = FUN_180191e80(param_1);
  if (cVar2 == '\0') {
    iVar1 = *(int *)(param_1 + 0x3c);
    if (0x7f < (uint)(*(int *)(param_1 + 0x38) << 3)) {
      iVar7 = FUN_1801a6f90();
    }
    if (iVar1 == 10) {
      iVar7 = iVar7 * 2;
    }
    uVar6 = (ulonglong)(iVar7 * iVar3 + uVar4);
  }
  else if (0 < (int)uVar4) {
    iVar3 = iVar7;
    if (0x7f < (uint)(*(int *)(param_1 + 0x38) << 3)) {
      iVar3 = FUN_1801a6f90();
    }
    if (0x7f < uVar4) {
      iVar7 = FUN_1801a6f90(uVar4);
    }
    uVar6 = (ulonglong)(iVar3 + uVar4 + iVar7);
  }
  return uVar6;
}

