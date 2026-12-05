
void FUN_1806bb110(longlong *param_1,int *param_2,undefined8 param_3)

{
  undefined1 uVar1;
  
  uVar1 = (**(code **)(*param_1 + 0x88))(param_1,param_3);
  if (*param_2 == param_2[1]) {
    FUN_1806bd820(param_2,param_2[1] + 1);
  }
  *(undefined1 *)(*(longlong *)(param_2 + 2) + 8 + (longlong)*param_2) = uVar1;
  *param_2 = *param_2 + 1;
  return;
}

