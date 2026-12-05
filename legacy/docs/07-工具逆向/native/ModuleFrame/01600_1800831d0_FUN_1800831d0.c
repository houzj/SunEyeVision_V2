
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800831d0(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  _DAT_1802b4088 = CFrameRuntimeInfo::vftable;
  local_res8[0] = param_1;
  FUN_18006ef40(&DAT_1802b40b0,local_res8,*DAT_1802b40b0,DAT_1802b40b0);
  operator_delete(DAT_1802b40b0);
  FUN_18006ef40(&DAT_1802b40a0,local_res8,*DAT_1802b40a0,DAT_1802b40a0);
  operator_delete(DAT_1802b40a0);
  FUN_18006ef40(&DAT_1802b4090,local_res8,*DAT_1802b4090,DAT_1802b4090);
                    /* WARNING: Could not recover jumptable at 0x000180083266. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b4090);
  return;
}

