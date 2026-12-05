
void FUN_1801a8380(undefined8 *param_1)

{
  FUN_1801ad7f0();
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a839d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free((void *)*param_1);
    return;
  }
  return;
}

