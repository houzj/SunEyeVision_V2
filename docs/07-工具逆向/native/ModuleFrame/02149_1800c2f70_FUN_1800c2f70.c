
void FUN_1800c2f70(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1800c6280(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800c2f94. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

