
int FUN_1806e6da0(longlong param_1)

{
  int iVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  int iVar5;
  
  piVar2 = *(int **)(param_1 + 0x10);
  iVar3 = *(int *)(param_1 + 0xc) << 3;
  if (piVar2 == (int *)0x0) {
    return iVar3;
  }
  iVar5 = 0;
  if (0 < *piVar2) {
    lVar4 = 0;
    do {
      iVar1 = func_0x0001806ef6c0(*(undefined8 *)(lVar4 + 8 + (longlong)piVar2));
      iVar5 = iVar5 + 1;
      lVar4 = lVar4 + 8;
      iVar3 = iVar3 + iVar1 + 0x20;
      piVar2 = *(int **)(param_1 + 0x10);
    } while (iVar5 < *piVar2);
  }
  return iVar3 + 8;
}

