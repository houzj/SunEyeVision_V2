
undefined8 * FUN_18016e3f0(undefined8 *param_1,undefined8 *param_2)

{
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  if ((ulonglong)param_2[3] < 0x10) {
    if (param_2[2] + 1 != 0) {
      memmove(param_1,param_2,param_2[2] + 1);
    }
  }
  else {
    *param_1 = *param_2;
    *param_2 = 0;
  }
  param_1[2] = param_2[2];
  param_1[3] = param_2[3];
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  param_1[4] = param_2[4];
  return param_1;
}

