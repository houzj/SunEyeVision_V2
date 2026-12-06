
void FUN_18008f450(undefined8 *param_1)

{
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  FUN_1800917c0(param_1);
                    /* WARNING: Could not recover jumptable at 0x00018008f486. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

