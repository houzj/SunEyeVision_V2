
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180203910(void)

{
  void *pvVar1;
  undefined1 local_res8 [32];
  
  if (0xf < DAT_1802a6190) {
    pvVar1 = (void *)CONCAT71(DAT_1802a6178._1_7_,(undefined1)DAT_1802a6178);
    FUN_180006880(local_res8);
    FUN_1800016e0(local_res8,&DAT_1802a6178);
    FUN_180006880(local_res8);
    operator_delete(pvVar1);
  }
  DAT_1802a6190 = 0xf;
  _DAT_1802a6188 = 0;
  DAT_1802a6178._0_1_ = 0;
  return;
}

