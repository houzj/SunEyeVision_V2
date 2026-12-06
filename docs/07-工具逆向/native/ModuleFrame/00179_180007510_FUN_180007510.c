
undefined8 FUN_180007510(longlong param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  
  piVar2 = *(int **)(param_1 + 0x48);
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(param_1 + 0x40);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(param_1 + 0x40) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)(param_1 + 0x44))) goto LAB_180007555;
  }
  FUN_1801a3ee0(param_1 + 0x38,*(int *)(param_1 + 0x44) + 1);
LAB_180007555:
  **(int **)(param_1 + 0x48) = **(int **)(param_1 + 0x48) + 1;
  uVar3 = FUN_18000f560();
  *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)*(int *)(param_1 + 0x40) * 8) =
       uVar3;
  *(int *)(param_1 + 0x40) = *(int *)(param_1 + 0x40) + 1;
  return uVar3;
}

