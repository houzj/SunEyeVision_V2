
void FUN_1800fcd00(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  _Mtx_destroy(param_1 + 4);
  FUN_18006f0c0(param_1 + 2,local_res8,*(undefined8 *)param_1[2],(undefined8 *)param_1[2]);
  operator_delete((void *)param_1[2]);
  FUN_18006ef40(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800fcd5c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

