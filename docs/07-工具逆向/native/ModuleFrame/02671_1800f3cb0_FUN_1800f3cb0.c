
undefined8 * FUN_1800f3cb0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  
  uVar1 = *param_1;
  uVar2 = param_1[3];
  param_2[1] = 0;
  *param_2 = uVar1;
  param_2[2] = uVar2;
  return param_2;
}

