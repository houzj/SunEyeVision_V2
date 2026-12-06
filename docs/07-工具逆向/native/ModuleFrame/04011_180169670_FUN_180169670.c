
void FUN_180169670(longlong *param_1,int *param_2,undefined8 param_3)

{
  undefined4 uVar1;
  
  uVar1 = (**(code **)(*param_1 + 0x88))(param_1,param_3);
  if (*param_2 == param_2[1]) {
    FUN_18000ee00(param_2,param_2[1] + 1);
  }
  *(undefined4 *)(*(longlong *)(param_2 + 2) + 8 + (longlong)*param_2 * 4) = uVar1;
  *param_2 = *param_2 + 1;
  return;
}

