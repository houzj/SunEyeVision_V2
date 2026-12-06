
void FUN_1801ce020(undefined8 *param_1)

{
  if ((void *)*param_1 == (void *)0x0) {
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801e8d34. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

