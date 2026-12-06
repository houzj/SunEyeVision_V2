
void FUN_18008f0f0(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_180090e60(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x00018008f114. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

