
void FUN_1801ce130(undefined8 *param_1)

{
  if ((*(char *)((longlong)param_1 + 0x15) == '\0') && (0 < *(int *)(param_1 + 2))) {
    (**(code **)(*(longlong *)*param_1 + 0x10))();
  }
  if (0xf < (ulonglong)param_1[6]) {
    operator_delete((void *)param_1[3]);
  }
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 3) = 0;
  return;
}

