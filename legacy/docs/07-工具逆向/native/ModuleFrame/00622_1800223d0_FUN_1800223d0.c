
void FUN_1800223d0(undefined8 *param_1)

{
  FUN_180021190(param_1 + 4);
  if ((void *)*param_1 != (void *)0x0) {
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

