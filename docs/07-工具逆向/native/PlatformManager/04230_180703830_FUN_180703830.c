
undefined8 * FUN_180703830(undefined8 *param_1,undefined8 *param_2,undefined4 *param_3)

{
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  if ((ulonglong)param_2[3] < 0x10) {
    if (param_2[2] != -1) {
      memmove();
    }
  }
  else {
    *param_1 = *param_2;
    *param_2 = 0;
  }
  param_1[2] = param_2[2];
  param_1[3] = param_2[3];
  param_2[2] = 0;
  param_2[3] = 0xf;
  *(undefined1 *)param_2 = 0;
  *(undefined4 *)(param_1 + 4) = *param_3;
  return param_1;
}

