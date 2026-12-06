
undefined2 * FUN_1801484d0(undefined2 *param_1,undefined8 param_2,undefined2 param_3)

{
  undefined2 uVar1;
  undefined4 uVar2;
  
  func_0x000180746610(param_1,0,0x10);
  *param_1 = 2;
  uVar1 = htons(param_3);
  param_1[1] = uVar1;
  uVar2 = inet_addr(param_2);
  *(undefined4 *)(param_1 + 2) = uVar2;
  return param_1;
}

