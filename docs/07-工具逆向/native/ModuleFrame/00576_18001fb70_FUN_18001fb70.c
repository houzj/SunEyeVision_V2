
void FUN_18001fb70(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  *param_1 = CAbstractUserInput::vftable;
  FUN_1801e5300();
  FUN_1800201d0(param_1 + 1,local_res8,*(undefined8 *)param_1[1],(undefined8 *)param_1[1]);
                    /* WARNING: Could not recover jumptable at 0x00018001fbae. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)param_1[1]);
  return;
}

