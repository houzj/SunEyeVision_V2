
void FUN_1806f9db0(undefined8 *param_1)

{
  undefined1 auStackX_8 [32];
  
  FUN_1806ff730(param_1,auStackX_8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
  if (param_1[2] == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806f9ddb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(*param_1);
    return;
  }
  return;
}

