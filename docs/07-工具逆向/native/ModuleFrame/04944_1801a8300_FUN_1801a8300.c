
void FUN_1801a8300(undefined8 *param_1)

{
  if ((void *)param_1[3] != (void *)0x0) {
    if (param_1[6] == 0) {
      free((void *)param_1[3]);
    }
    param_1[3] = 0;
    param_1[4] = 0;
    param_1[5] = 0;
  }
  FUN_1801ad7f0(param_1);
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a8344. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free((void *)*param_1);
    return;
  }
  return;
}

