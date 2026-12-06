
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180202f30(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  _DAT_1802b3c10 = CModuleInputCache::vftable;
  _Mtx_destroy(&DAT_1802b3cd0);
  FUN_18006ef40(&DAT_1802b3cc0,local_res8,*DAT_1802b3cc0,DAT_1802b3cc0);
  puVar1 = DAT_1802b3cc0;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(puVar1);
  FUN_1800c9470(&DAT_1802b3c10);
  return;
}

