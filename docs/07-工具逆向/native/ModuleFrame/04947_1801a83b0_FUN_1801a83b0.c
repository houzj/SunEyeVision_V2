
void FUN_1801a83b0(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_1801add90(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a83db. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free((void *)*param_1);
    return;
  }
  return;
}

