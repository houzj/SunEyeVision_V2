
void FUN_1800d3550(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1800d6a10(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800d3574. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

