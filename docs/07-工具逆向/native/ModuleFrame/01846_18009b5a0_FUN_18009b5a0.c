
void FUN_18009b5a0(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  FUN_18009e920(&DAT_1802b3f10,local_res8,*DAT_1802b3f10,DAT_1802b3f10);
  operator_delete(DAT_1802b3f10);
  FUN_18009e820(&DAT_1802b3f00,local_res8,*DAT_1802b3f00,DAT_1802b3f00);
  operator_delete(DAT_1802b3f00);
  _Mtx_destroy(&DAT_1802b3ef8);
  FUN_18006f0c0(&DAT_1802b3ee8,local_res8,*DAT_1802b3ee8,DAT_1802b3ee8);
  operator_delete(DAT_1802b3ee8);
  FUN_18007ddf0(&DAT_1802b3ed8,local_res8,*DAT_1802b3ed8,DAT_1802b3ed8);
  operator_delete(DAT_1802b3ed8);
                    /* WARNING: Could not recover jumptable at 0x00018009b66d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b3ed0);
  return;
}

