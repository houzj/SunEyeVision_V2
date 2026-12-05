
void FUN_18010d900(undefined8 *param_1)

{
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  FUN_18011b9a0(param_1);
                    /* WARNING: Could not recover jumptable at 0x00018010d936. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

