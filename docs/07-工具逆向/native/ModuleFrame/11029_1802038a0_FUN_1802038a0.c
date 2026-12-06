
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1802038a0(void)

{
  void *pvVar1;
  undefined1 local_res8 [32];
  
  if (0xf < DAT_1802a61b8) {
    pvVar1 = (void *)CONCAT71(DAT_1802a61a0._1_7_,(undefined1)DAT_1802a61a0);
    FUN_180006880(local_res8);
    FUN_1800016e0(local_res8,&DAT_1802a61a0);
    FUN_180006880(local_res8);
    operator_delete(pvVar1);
  }
  DAT_1802a61b8 = 0xf;
  _DAT_1802a61b0 = 0;
  DAT_1802a61a0._0_1_ = 0;
  return;
}

