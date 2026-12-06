
void FUN_1800934b0(undefined8 *param_1)

{
  if (param_1[4] != 0) {
    FUN_180093590(param_1,param_1[4],param_1[5]);
    operator_delete((void *)param_1[4]);
    param_1[4] = 0;
    param_1[5] = 0;
    param_1[6] = 0;
  }
  if (0xf < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return;
}

