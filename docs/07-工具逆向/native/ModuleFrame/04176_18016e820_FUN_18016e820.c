
undefined8 FUN_18016e820(undefined8 *param_1,undefined8 param_2)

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
    goto LAB_18016e86f;
  }
  FUN_1801a3ee0(param_1,*(int *)((longlong)param_1 + 0xc) + 1);
LAB_18016e86f:
  *(int *)param_1[2] = *(int *)param_1[2] + 1;
  uVar3 = FUN_180187730(param_2,*param_1);
  *(undefined8 *)(param_1[2] + 8 + (longlong)*(int *)(param_1 + 1) * 8) = uVar3;
  *(int *)(param_1 + 1) = *(int *)(param_1 + 1) + 1;
  return uVar3;
}

