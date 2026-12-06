
void FUN_1800fdd30(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  FUN_1800201d0(param_1 + 6,local_res8,*(undefined8 *)param_1[6],(undefined8 *)param_1[6]);
  operator_delete((void *)param_1[6]);
  FUN_18006ef40(param_1 + 4,local_res8,*(undefined8 *)param_1[4],(undefined8 *)param_1[4]);
  operator_delete((void *)param_1[4]);
  FUN_180090d60(param_1 + 2,local_res8,*(undefined8 *)param_1[2],(undefined8 *)param_1[2]);
  operator_delete((void *)param_1[2]);
  FUN_18006ef40(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800fddc6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

