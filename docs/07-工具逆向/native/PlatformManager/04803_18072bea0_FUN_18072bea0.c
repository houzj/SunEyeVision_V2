
void FUN_18072bea0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  int iVar2;
  longlong *plVar3;
  int *piVar4;
  undefined8 *puVar5;
  
  puVar5 = (undefined8 *)FUN_18072d200();
  plVar3 = (longlong *)*puVar5;
  piVar4 = (int *)plVar3[2];
  if (piVar4 != (int *)0x0) {
    iVar2 = *piVar4;
    if (iVar2 < *(int *)((longlong)plVar3 + 0xc)) {
      if ((int)plVar3[1] < iVar2) {
        *(undefined8 *)(piVar4 + (longlong)iVar2 * 2 + 2) =
             *(undefined8 *)(piVar4 + (longlong)(int)plVar3[1] * 2 + 2);
      }
      *(undefined8 *)(piVar4 + (longlong)(int)plVar3[1] * 2 + 2) = param_3;
      *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
      *(int *)plVar3[2] = *(int *)plVar3[2] + 1;
      return;
    }
  }
  piVar4 = (int *)plVar3[2];
  if (piVar4 == (int *)0x0) {
code_r0x00018072bd12:
    func_0x0001806f5760(plVar3,*(int *)((longlong)plVar3 + 0xc) + 1);
  }
  else {
    iVar2 = (int)plVar3[1];
    if (iVar2 == *(int *)((longlong)plVar3 + 0xc)) goto code_r0x00018072bd12;
    iVar1 = *piVar4;
    if (iVar1 == *(int *)((longlong)plVar3 + 0xc)) {
      if ((*plVar3 == 0) &&
         (puVar5 = *(undefined8 **)(piVar4 + (longlong)iVar2 * 2 + 2), puVar5 != (undefined8 *)0x0))
      {
        (**(code **)*puVar5)(puVar5,1);
      }
      goto code_r0x00018072bd22;
    }
    if (iVar1 <= iVar2) {
      *piVar4 = iVar1 + 1;
      goto code_r0x00018072bd22;
    }
    *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2) =
         *(undefined8 *)(piVar4 + (longlong)iVar2 * 2 + 2);
  }
  *(int *)plVar3[2] = *(int *)plVar3[2] + 1;
code_r0x00018072bd22:
  *(undefined8 *)(plVar3[2] + 8 + (longlong)(int)plVar3[1] * 8) = param_3;
  *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
  return;
}

