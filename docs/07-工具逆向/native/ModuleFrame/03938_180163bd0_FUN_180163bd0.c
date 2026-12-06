
void FUN_180163bd0(undefined8 *param_1)

{
  if ((code *)*param_1 != (code *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180163bdf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)*param_1)();
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x000180163be2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)param_1[8])(param_1[7]);
  return;
}

