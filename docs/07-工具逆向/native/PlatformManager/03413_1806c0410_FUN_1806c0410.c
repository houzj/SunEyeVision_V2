
undefined8 FUN_1806c0410(undefined8 *param_1,undefined8 param_2)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  
  piVar2 = (int *)param_1[2];
  if (piVar2 != (int *)0x0) {
    iVar1 = *(int *)(param_1 + 1);
    if (iVar1 < *piVar2) {
      uVar3 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(param_1 + 1) = iVar1 + 1;
      return uVar3;
    }
    if ((piVar2 != (int *)0x0) && (*piVar2 != *(int *)((longlong)param_1 + 0xc)))
    goto code_r0x0001806c045f;
  }
  func_0x0001806f5760(param_1,*(int *)((longlong)param_1 + 0xc) + 1);
code_r0x0001806c045f:
  *(int *)param_1[2] = *(int *)param_1[2] + 1;
  uVar3 = func_0x0001806d9990(param_2,*param_1);
  *(undefined8 *)(param_1[2] + 8 + (longlong)*(int *)(param_1 + 1) * 8) = uVar3;
  *(int *)(param_1 + 1) = *(int *)(param_1 + 1) + 1;
  return uVar3;
}

