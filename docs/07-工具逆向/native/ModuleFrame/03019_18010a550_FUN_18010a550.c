
void FUN_18010a550(undefined8 *param_1)

{
  if (0xf < (ulonglong)param_1[0xb]) {
    operator_delete((void *)param_1[8]);
  }
  param_1[0xb] = 0xf;
  param_1[10] = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  if (0xf < (ulonglong)param_1[7]) {
    operator_delete((void *)param_1[4]);
  }
  param_1[7] = 0xf;
  param_1[6] = 0;
  *(undefined1 *)(param_1 + 4) = 0;
  if (0xf < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return;
}

