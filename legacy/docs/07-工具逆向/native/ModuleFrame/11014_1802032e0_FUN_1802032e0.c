
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1802032e0(void)

{
  void *pvVar1;
  undefined1 local_res8 [32];
  
  _DAT_1802b3f80 = CGlobalVarBindingHandler::vftable;
  if (DAT_1802b3fa8 != (void *)0x0) {
    FUN_1800016e0();
    FUN_180006880(local_res8);
    operator_delete(DAT_1802b3fa8);
    DAT_1802b3fa8 = (void *)0x0;
    _DAT_1802b3fb0 = 0;
    uRam00000001802b3fb8 = 0;
  }
  FUN_18009ae60(&DAT_1802b3f98);
  pvVar1 = DAT_1802b3f98;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(pvVar1);
                    /* WARNING: Could not recover jumptable at 0x000180203380. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b3f88);
  return;
}

