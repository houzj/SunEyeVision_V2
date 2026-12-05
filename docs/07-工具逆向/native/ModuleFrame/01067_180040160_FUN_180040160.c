
void FUN_180040160(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_18006ec20(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x000180040184. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

