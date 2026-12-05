
undefined8 * FUN_1801521b0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  
  for (; param_1 != param_2; param_1 = param_1 + 2) {
    if (param_3 != (undefined8 *)0x0) {
      uVar1 = param_1[1];
      *param_3 = *param_1;
      param_3[1] = uVar1;
      *(undefined4 *)(param_1 + 1) = 0;
    }
    param_3 = param_3 + 2;
  }
  return param_3;
}

