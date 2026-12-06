
void FUN_180174a20(undefined8 param_1,undefined8 *param_2)

{
  if (0xf < (ulonglong)param_2[7]) {
    operator_delete((void *)param_2[4]);
  }
  param_2[7] = 0xf;
  param_2[6] = 0;
  *(undefined1 *)(param_2 + 4) = 0;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  return;
}

