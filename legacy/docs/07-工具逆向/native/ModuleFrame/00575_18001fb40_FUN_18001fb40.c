
void FUN_18001fb40(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1800201d0(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x00018001fb64. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

