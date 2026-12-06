
void FUN_1800b4720(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  FUN_18006ef40(&DAT_1802b3e30,local_res8,*DAT_1802b3e30,DAT_1802b3e30);
                    /* WARNING: Could not recover jumptable at 0x0001800b4752. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b3e30);
  return;
}

