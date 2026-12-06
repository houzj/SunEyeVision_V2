
int FUN_1801aba30(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  int *piVar3;
  int iVar4;
  longlong lVar5;
  int iVar6;
  
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (lVar1 == 0) {
    return 0;
  }
  piVar3 = *(int **)(lVar1 + 0x10);
  iVar4 = *(int *)(lVar1 + 0xc) << 3;
  if (piVar3 == (int *)0x0) {
    return iVar4;
  }
  iVar6 = 0;
  if (0 < *piVar3) {
    lVar5 = 0;
    do {
      iVar2 = (**(code **)(**(longlong **)(lVar5 + 8 + (longlong)piVar3) + 0x98))();
      iVar6 = iVar6 + 1;
      lVar5 = lVar5 + 8;
      iVar4 = iVar4 + iVar2;
      piVar3 = *(int **)(lVar1 + 0x10);
    } while (iVar6 < *piVar3);
  }
  return iVar4 + 8;
}

