
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18007cc30(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  _DAT_1802b3d68 = CCustomOutputMapping::vftable;
  local_res8[0] = param_1;
  _Mtx_destroy(&DAT_1802b3d90);
  FUN_18007def0(&DAT_1802b3d80,local_res8,*DAT_1802b3d80,DAT_1802b3d80);
  operator_delete(DAT_1802b3d80);
  FUN_18007ddf0(&DAT_1802b3d70,local_res8,*DAT_1802b3d70,DAT_1802b3d70);
                    /* WARNING: Could not recover jumptable at 0x00018007cca8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b3d70);
  return;
}

