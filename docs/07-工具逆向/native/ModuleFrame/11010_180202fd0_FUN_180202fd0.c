
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180202fd0(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  _DAT_1802b3ce0 = CSubscribeMappingMgr::vftable;
  FUN_1801e5300(&DAT_1802b3d00);
  _Mtx_destroy(&DAT_1802b3cf8);
  FUN_18006ef40(&DAT_1802b3ce8,local_res8,*DAT_1802b3ce8,DAT_1802b3ce8);
  puVar1 = DAT_1802b3ce8;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(puVar1);
  return;
}

