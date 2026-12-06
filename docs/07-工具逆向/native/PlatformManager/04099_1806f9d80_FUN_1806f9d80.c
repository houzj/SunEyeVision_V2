
void FUN_1806f9d80(undefined8 *param_1)

{
  FUN_1806ff190();
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806f9d9d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(*param_1);
    return;
  }
  return;
}

