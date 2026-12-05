
void FUN_18075e44f(undefined8 *param_1,longlong param_2)

{
  undefined4 uVar1;
  
  *(undefined8 **)(param_2 + 0x28) = param_1;
  uVar1 = *(undefined4 *)*param_1;
  *(undefined4 *)(param_2 + 0x24) = uVar1;
  func_0x000180746748(uVar1,param_1);
  return;
}

