
void FUN_1806bb160(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  int iVar1;
  int *piVar2;
  undefined8 uVar3;
  undefined1 uStackX_8;
  
  uVar3 = (**(code **)(*param_1 + 0x88))(param_1,param_3);
  (**(code **)(*param_1 + 0x90))(param_1,param_3,uVar3);
  if (*param_2 == 0) {
    piVar2 = (int *)param_2[2];
    if (piVar2 != (int *)0x0) {
      iVar1 = *piVar2;
      if (iVar1 < *(int *)((longlong)param_2 + 0xc)) {
        if ((int)param_2[1] < iVar1) {
          *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2) =
               *(undefined8 *)(piVar2 + (longlong)(int)param_2[1] * 2 + 2);
        }
        *(undefined8 *)(piVar2 + (longlong)(int)param_2[1] * 2 + 2) = uVar3;
        *(int *)(param_2 + 1) = (int)param_2[1] + 1;
        *(int *)param_2[2] = *(int *)param_2[2] + 1;
        return;
      }
    }
  }
  else {
    func_0x0001806b9d60(*param_2,uVar3,uStackX_8);
  }
  FUN_1806ba0c0(param_2,uVar3);
  return;
}

