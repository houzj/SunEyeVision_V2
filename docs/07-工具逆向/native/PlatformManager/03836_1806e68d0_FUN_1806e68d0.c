
undefined8 FUN_1806e68d0(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  *(int *)(param_1 + 1) = (int)param_1[1] + -1;
  piVar1 = (int *)param_1[2];
  uVar2 = *(undefined8 *)(piVar1 + (longlong)(int)param_1[1] * 2 + 2);
  *piVar1 = *piVar1 + -1;
  piVar1 = (int *)param_1[2];
  if ((int)param_1[1] < *piVar1) {
    *(undefined8 *)(piVar1 + (longlong)(int)param_1[1] * 2 + 2) =
         *(undefined8 *)(piVar1 + (longlong)*piVar1 * 2 + 2);
  }
  if (*param_1 == 0) {
    return uVar2;
  }
  uVar3 = func_0x0001806bcab0(uVar2,0,param_1,param_4,0);
  func_0x0001806bc360(uVar2,uVar3);
  return uVar3;
}

