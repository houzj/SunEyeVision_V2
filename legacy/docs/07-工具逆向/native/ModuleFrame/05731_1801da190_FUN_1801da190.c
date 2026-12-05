
void FUN_1801da190(longlong param_1,undefined8 param_2)

{
  int iVar1;
  int *piVar2;
  
  piVar2 = *(int **)(param_1 + 0x10);
  if (piVar2 != (int *)0x0) {
    iVar1 = *piVar2;
    if (iVar1 < *(int *)(param_1 + 0xc)) {
      if (*(int *)(param_1 + 8) < iVar1) {
        *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar2 + (longlong)*(int *)(param_1 + 8) * 2 + 2);
      }
      *(undefined8 *)(piVar2 + (longlong)*(int *)(param_1 + 8) * 2 + 2) = param_2;
      *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + 1;
      **(int **)(param_1 + 0x10) = **(int **)(param_1 + 0x10) + 1;
      return;
    }
  }
  FUN_1801687d0(param_1);
  return;
}

