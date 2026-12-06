
undefined8 * FUN_1801b1fc0(undefined8 *param_1)

{
  undefined8 uVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar1 = FUN_1801b3490();
  *param_1 = uVar1;
  param_1[2] = 0;
  param_1[3] = 0;
  uVar1 = FUN_1801b3490(param_1 + 2);
  param_1[2] = uVar1;
  param_1[4] = 0;
  param_1[5] = 0;
  uVar1 = FUN_1801b3440(param_1 + 4);
  param_1[4] = uVar1;
  return param_1;
}

