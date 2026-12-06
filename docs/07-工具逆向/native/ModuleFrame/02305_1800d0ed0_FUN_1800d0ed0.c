
undefined8 * FUN_1800d0ed0(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar1 = param_3;
  if (param_1 != param_2) {
    param_1[1] = param_2[1];
    param_2[1] = 0;
    uVar1 = *param_1;
    *param_1 = *param_2;
    *param_2 = uVar1;
    uVar1 = 0;
  }
  FUN_1800d1fb0(param_1 + 2,param_3,uVar1,param_3,0,0xfffffffffffffffe);
  return param_1;
}

