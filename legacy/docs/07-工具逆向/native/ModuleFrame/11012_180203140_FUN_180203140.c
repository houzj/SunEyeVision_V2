
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180203140(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  _DAT_1802b3e00 = CRunningPolicy::vftable;
  FUN_18006f0c0(&DAT_1802b3e18,local_res8,*DAT_1802b3e18,DAT_1802b3e18);
  puVar1 = DAT_1802b3e18;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(puVar1);
                    /* WARNING: Could not recover jumptable at 0x0001802031c5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b3e08);
  return;
}

