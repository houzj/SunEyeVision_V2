
undefined2 * FUN_18014852c(undefined2 *param_1,undefined8 param_2,undefined2 param_3)

{
  undefined2 uVar1;
  
  func_0x000180746610(param_1,0,0x1c);
  *param_1 = 0x17;
  uVar1 = htons(param_3);
  param_1[1] = uVar1;
  func_0x000180148450(0x17,param_2,param_1 + 4);
  return param_1;
}

