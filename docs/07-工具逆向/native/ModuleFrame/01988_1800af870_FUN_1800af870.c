
void FUN_1800af870(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  FUN_1800b1430(param_1,local_res8,*DAT_1802b3f30,DAT_1802b3f30);
                    /* WARNING: Could not recover jumptable at 0x0001800af89b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b3f30);
  return;
}

