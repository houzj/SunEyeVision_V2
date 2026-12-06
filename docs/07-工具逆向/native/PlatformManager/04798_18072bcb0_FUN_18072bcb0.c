
void FUN_18072bcb0(longlong *param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  int *piVar3;
  undefined8 *puVar4;
  
  piVar3 = (int *)param_1[2];
  if (piVar3 == (int *)0x0) {
code_r0x00018072bd12:
    func_0x0001806f5760(param_1,*(int *)((longlong)param_1 + 0xc) + 1);
  }
  else {
    iVar1 = (int)param_1[1];
    if (iVar1 == *(int *)((longlong)param_1 + 0xc)) goto code_r0x00018072bd12;
    iVar2 = *piVar3;
    if (iVar2 == *(int *)((longlong)param_1 + 0xc)) {
      if ((*param_1 == 0) &&
         (puVar4 = *(undefined8 **)(piVar3 + (longlong)iVar1 * 2 + 2), puVar4 != (undefined8 *)0x0))
      {
        (**(code **)*puVar4)(puVar4,1);
      }
      goto code_r0x00018072bd22;
    }
    if (iVar2 <= iVar1) {
      *piVar3 = iVar2 + 1;
      goto code_r0x00018072bd22;
    }
    *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2) =
         *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
  }
  *(int *)param_1[2] = *(int *)param_1[2] + 1;
code_r0x00018072bd22:
  *(undefined8 *)(param_1[2] + 8 + (longlong)(int)param_1[1] * 8) = param_2;
  *(int *)(param_1 + 1) = (int)param_1[1] + 1;
  return;
}

