
void FUN_1801085d0(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  FUN_18006ef40(&DAT_1802b2890,local_res8,*DAT_1802b2890,DAT_1802b2890);
                    /* WARNING: Could not recover jumptable at 0x000180108602. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b2890);
  return;
}

