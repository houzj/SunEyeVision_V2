
void FUN_1801da1e0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong *plVar4;
  
  plVar4 = (longlong *)FUN_1801db540();
  lVar2 = *plVar4;
  piVar3 = *(int **)(lVar2 + 0x10);
  if (piVar3 != (int *)0x0) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)(lVar2 + 0xc)) {
      if (*(int *)(lVar2 + 8) < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2);
      }
      *(undefined8 *)(piVar3 + (longlong)*(int *)(lVar2 + 8) * 2 + 2) = param_3;
      *(int *)(lVar2 + 8) = *(int *)(lVar2 + 8) + 1;
      **(int **)(lVar2 + 0x10) = **(int **)(lVar2 + 0x10) + 1;
      return;
    }
  }
  FUN_1801687d0(lVar2,param_3);
  return;
}

