
void FUN_1806b9ae0(longlong *param_1,longlong *param_2)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  longlong lVar4;
  undefined8 uVar5;
  
  lVar4 = (**(code **)(*param_2 + 0x28))(param_2);
  lVar2 = *param_1;
  if ((lVar2 == lVar4) && (piVar3 = (int *)param_1[2], piVar3 != (int *)0x0)) {
    iVar1 = *piVar3;
    if (iVar1 < *(int *)((longlong)param_1 + 0xc)) {
      if ((int)param_1[1] < iVar1) {
        *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2) =
             *(undefined8 *)(piVar3 + (longlong)(int)param_1[1] * 2 + 2);
      }
      *(longlong **)(piVar3 + (longlong)(int)param_1[1] * 2 + 2) = param_2;
      *(int *)(param_1 + 1) = (int)param_1[1] + 1;
      *(int *)param_1[2] = *(int *)param_1[2] + 1;
      return;
    }
  }
  uVar5 = (**(code **)(*param_2 + 0x20))(param_2);
  FUN_1806e6270(param_1,param_2,uVar5,lVar2);
  return;
}

