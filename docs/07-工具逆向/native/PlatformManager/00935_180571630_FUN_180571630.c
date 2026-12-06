
undefined8 FUN_180571630(longlong param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  
  piVar2 = *(int **)(param_1 + 0x28);
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(param_1 + 0x20);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(param_1 + 0x20) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)(param_1 + 0x24))) goto code_r0x000180571675;
  }
  func_0x0001806f5760(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
code_r0x000180571675:
  **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
  uVar3 = func_0x0001805790b0();
  *(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) =
       uVar3;
  *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
  return uVar3;
}

