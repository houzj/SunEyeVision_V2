
void FUN_1806e6270(longlong *param_1,undefined8 *param_2,longlong param_3,longlong param_4)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int *piVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 unaff_RDI;
  
  puVar6 = param_2;
  if ((param_4 == 0) || (param_3 != 0)) {
    if (param_4 != param_3) {
      puVar6 = (undefined8 *)func_0x0001806bcab0(param_2,param_4);
      func_0x0001806bc360(param_2,puVar6);
      if ((param_3 == 0) && (param_2 != (undefined8 *)0x0)) {
        (**(code **)*param_2)(param_2,1);
      }
    }
  }
  else {
    func_0x0001805783e0(param_4);
  }
  piVar4 = (int *)param_1[2];
  if (piVar4 == (int *)0x0) {
code_r0x00018072bd12:
    func_0x0001806f5760(param_1,*(int *)((longlong)param_1 + 0xc) + 1);
  }
  else {
    iVar1 = (int)param_1[1];
    iVar2 = *(int *)((longlong)param_1 + 0xc);
    if (iVar1 == iVar2) goto code_r0x00018072bd12;
    iVar3 = *piVar4;
    if (iVar3 == iVar2) {
      if ((*param_1 == 0) &&
         (puVar5 = *(undefined8 **)(piVar4 + (longlong)iVar1 * 2 + 2), puVar5 != (undefined8 *)0x0))
      {
        (**(code **)*puVar5)(puVar5,1,piVar4,iVar2,unaff_RDI);
      }
      goto code_r0x00018072bd22;
    }
    if (iVar3 <= iVar1) {
      *piVar4 = iVar3 + 1;
      goto code_r0x00018072bd22;
    }
    *(undefined8 *)(piVar4 + (longlong)iVar3 * 2 + 2) =
         *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
  }
  *(int *)param_1[2] = *(int *)param_1[2] + 1;
code_r0x00018072bd22:
  *(undefined8 **)(param_1[2] + 8 + (longlong)(int)param_1[1] * 8) = puVar6;
  *(int *)(param_1 + 1) = (int)param_1[1] + 1;
  return;
}

