
undefined8 * FUN_180079060(undefined8 *param_1,undefined8 *param_2)

{
  if (param_1 != param_2) {
    if (0xf < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    FUN_18001f540(param_1,param_2);
  }
  return param_1;
}

