
void FUN_18008d500(undefined8 *param_1)

{
  if ((undefined8 *)*param_1 != param_1 + 1) {
                    /* WARNING: Could not recover jumptable at 0x00018008d50f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete__((undefined8 *)*param_1);
    return;
  }
  return;
}

