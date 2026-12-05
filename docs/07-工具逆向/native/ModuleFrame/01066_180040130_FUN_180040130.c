
void FUN_180040130(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_18006ef40(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x000180040154. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

