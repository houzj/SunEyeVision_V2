
void FUN_180039b00(undefined8 param_1,undefined8 *param_2)

{
  if ((void *)param_2[3] != (void *)0x0) {
    operator_delete((void *)param_2[3]);
    param_2[3] = 0;
    param_2[4] = 0;
    param_2[5] = 0;
  }
  if ((void *)*param_2 != (void *)0x0) {
    operator_delete((void *)*param_2);
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
  }
  return;
}

