
void FUN_180168710(longlong *param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  int *piVar3;
  undefined8 *puVar4;
  
  piVar3 = (int *)param_1[2];
  if (piVar3 == (int *)0x0) {
LAB_180168797:
    FUN_1801a3ee0(param_1,*(int *)((longlong)param_1 + 0xc) + 1);
  }
  else {
    iVar1 = (int)param_1[1];
    if (iVar1 == *(int *)((longlong)param_1 + 0xc)) goto LAB_180168797;
    iVar2 = *piVar3;
    if (iVar2 == *(int *)((longlong)param_1 + 0xc)) {
      if ((*param_1 == 0) &&
         (puVar4 = *(undefined8 **)(piVar3 + (longlong)iVar1 * 2 + 2), puVar4 != (undefined8 *)0x0))
      {
        if (0xf < (ulonglong)puVar4[3]) {
          operator_delete((void *)*puVar4);
        }
        puVar4[3] = 0xf;
        puVar4[2] = 0;
        *(undefined1 *)puVar4 = 0;
        operator_delete(puVar4);
      }
      goto LAB_1801687a7;
    }
    if (iVar2 <= iVar1) {
      *piVar3 = iVar2 + 1;
      goto LAB_1801687a7;
    }
    *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2) =
         *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
  }
  *(int *)param_1[2] = *(int *)param_1[2] + 1;
LAB_1801687a7:
  *(undefined8 *)(param_1[2] + 8 + (longlong)(int)param_1[1] * 8) = param_2;
  *(int *)(param_1 + 1) = (int)param_1[1] + 1;
  return;
}

