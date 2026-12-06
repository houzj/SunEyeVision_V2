
void FUN_1801a85e0(undefined8 *param_1)

{
  if ((*(int *)(param_1 + 1) == 9) &&
     (param_1 = (undefined8 *)*param_1, param_1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    operator_delete(param_1);
    return;
  }
  return;
}

