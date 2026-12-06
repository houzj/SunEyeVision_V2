
undefined8 FUN_180007330(longlong param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  
  piVar2 = *(int **)(param_1 + 0x60);
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(param_1 + 0x58);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(param_1 + 0x58) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)(param_1 + 0x5c))) goto LAB_180007375;
  }
  FUN_1801a3ee0(param_1 + 0x50,*(int *)(param_1 + 0x5c) + 1);
LAB_180007375:
  **(int **)(param_1 + 0x60) = **(int **)(param_1 + 0x60) + 1;
  uVar3 = FUN_18000f480();
  *(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)*(int *)(param_1 + 0x58) * 8) =
       uVar3;
  *(int *)(param_1 + 0x58) = *(int *)(param_1 + 0x58) + 1;
  return uVar3;
}

