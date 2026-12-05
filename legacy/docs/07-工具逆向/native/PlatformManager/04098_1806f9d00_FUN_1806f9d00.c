
void FUN_1806f9d00(undefined8 *param_1)

{
  if (param_1[3] != 0) {
    if (param_1[6] == 0) {
      free();
    }
    param_1[3] = 0;
    param_1[4] = 0;
    param_1[5] = 0;
  }
  FUN_1806ff190(param_1);
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806f9d44. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(*param_1);
    return;
  }
  return;
}

