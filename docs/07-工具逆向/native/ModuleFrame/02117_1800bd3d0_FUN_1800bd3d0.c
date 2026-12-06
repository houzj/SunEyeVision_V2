
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800bd3d0(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  _DAT_1802b40d0 = CModuleParamBindingMgr::vftable;
  local_res8[0] = param_1;
  FUN_1800c1ea0(&DAT_1802b4110,local_res8,*DAT_1802b4110,DAT_1802b4110);
  operator_delete(DAT_1802b4110);
  _Mtx_destroy(&DAT_1802b4108);
  FUN_18009e820(&DAT_1802b40f8,local_res8,*DAT_1802b40f8,DAT_1802b40f8);
  operator_delete(DAT_1802b40f8);
  _Mtx_destroy(&DAT_1802b40f0);
  FUN_18007ddf0(&DAT_1802b40e0,local_res8,*DAT_1802b40e0,DAT_1802b40e0);
  operator_delete(DAT_1802b40e0);
                    /* WARNING: Could not recover jumptable at 0x0001800bd48d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b40d8);
  return;
}

