
void FUN_1801a83f0(undefined8 *param_1)

{
  if ((void *)*param_1 != (void *)0x0) {
    if (param_1[3] == 0) {
      free((void *)*param_1);
    }
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

