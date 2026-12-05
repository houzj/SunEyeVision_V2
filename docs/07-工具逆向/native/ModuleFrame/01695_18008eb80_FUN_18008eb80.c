
void FUN_18008eb80(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  FUN_18006ef40(&DAT_1802b3dc0,local_res8,*DAT_1802b3dc0,DAT_1802b3dc0);
  operator_delete(DAT_1802b3dc0);
  FUN_18006ef40(&DAT_1802b3db0,local_res8,*DAT_1802b3db0,DAT_1802b3db0);
  operator_delete(DAT_1802b3db0);
                    /* WARNING: Could not recover jumptable at 0x00018008ebea. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b3da8);
  return;
}

