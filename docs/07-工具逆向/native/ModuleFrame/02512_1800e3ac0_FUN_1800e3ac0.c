
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800e3ac0(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  _DAT_1802b4128 = CProcedureLinkage::vftable;
  local_res8[0] = param_1;
  _Mtx_destroy(&DAT_1802b4150);
  FUN_1800e4b20(&DAT_1802b4140,local_res8,*DAT_1802b4140,DAT_1802b4140);
  operator_delete(DAT_1802b4140);
  FUN_18009e920(&DAT_1802b4130,local_res8,*DAT_1802b4130,DAT_1802b4130);
                    /* WARNING: Could not recover jumptable at 0x0001800e3b38. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b4130);
  return;
}

