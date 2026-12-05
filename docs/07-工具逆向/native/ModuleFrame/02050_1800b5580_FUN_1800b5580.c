
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800b5580(undefined8 param_1)

{
  undefined8 local_res8 [4];
  
  _DAT_1802b3ad0 = CModuleLoader::vftable;
  local_res8[0] = param_1;
  FUN_18006e930(&DAT_1802b3ad8,DAT_1802b3ad8[1]);
  DAT_1802b3ad8[1] = DAT_1802b3ad8;
  *DAT_1802b3ad8 = DAT_1802b3ad8;
  DAT_1802b3ad8[2] = DAT_1802b3ad8;
  _DAT_1802b3ae0 = 0;
  FUN_180092660(&DAT_1802b3b18,local_res8,*DAT_1802b3b18,DAT_1802b3b18);
  operator_delete(DAT_1802b3b18);
  _Mtx_destroy(&DAT_1802b3b10);
  _Mtx_destroy(&DAT_1802b3b08);
  FUN_1800201d0(&DAT_1802b3af8,local_res8,*DAT_1802b3af8,DAT_1802b3af8);
  operator_delete(DAT_1802b3af8);
  FUN_18006f0c0(&DAT_1802b3ae8,local_res8,*DAT_1802b3ae8,DAT_1802b3ae8);
  operator_delete(DAT_1802b3ae8);
  FUN_18006ef40(&DAT_1802b3ad8,local_res8,*DAT_1802b3ad8,DAT_1802b3ad8);
                    /* WARNING: Could not recover jumptable at 0x0001800b569d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b3ad8);
  return;
}

