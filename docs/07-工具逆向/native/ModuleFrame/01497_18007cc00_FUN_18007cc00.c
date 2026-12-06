
void FUN_18007cc00(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_18007def0(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x00018007cc24. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

