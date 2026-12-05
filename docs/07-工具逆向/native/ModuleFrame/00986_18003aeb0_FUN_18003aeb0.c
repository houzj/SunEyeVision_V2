
undefined8 * FUN_18003aeb0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 7) {
    if (param_3 != (undefined8 *)0x0) {
      *param_3 = *param_1;
      param_3[1] = param_1[1];
      param_3[2] = param_1[2];
      param_3[3] = param_1[3];
      FUN_18003a650(param_3 + 4,param_1 + 4);
    }
    param_3 = param_3 + 7;
  }
  return param_3;
}

