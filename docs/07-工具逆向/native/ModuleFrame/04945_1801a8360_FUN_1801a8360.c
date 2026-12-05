
void FUN_1801a8360(undefined8 *param_1)

{
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a836a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free((void *)*param_1);
    return;
  }
  return;
}

