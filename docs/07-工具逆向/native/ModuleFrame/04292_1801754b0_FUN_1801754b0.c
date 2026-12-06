
void FUN_1801754b0(undefined8 *param_1)

{
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  FUN_1801901b0(param_1);
  operator_delete((void *)*param_1);
  return;
}

