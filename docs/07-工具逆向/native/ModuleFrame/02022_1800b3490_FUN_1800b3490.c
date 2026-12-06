
void FUN_1800b3490(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1800b34c0(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800b34b4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

