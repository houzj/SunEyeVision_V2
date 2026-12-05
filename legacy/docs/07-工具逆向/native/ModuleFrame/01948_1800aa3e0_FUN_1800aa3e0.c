
void FUN_1800aa3e0(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1800aafc0(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800aa404. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

