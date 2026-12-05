
undefined8 FUN_180578700(longlong param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  
  piVar2 = *(int **)(param_1 + 0x10);
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(param_1 + 8);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(param_1 + 8) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)(param_1 + 0xc))) goto code_r0x000180578743;
  }
  func_0x0001806f5760(param_1,*(int *)(param_1 + 0xc) + 1);
code_r0x000180578743:
  **(int **)(param_1 + 0x10) = **(int **)(param_1 + 0x10) + 1;
  uVar3 = func_0x000180579510();
  *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 8 + (longlong)*(int *)(param_1 + 8) * 8) = uVar3;
  *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + 1;
  return uVar3;
}

