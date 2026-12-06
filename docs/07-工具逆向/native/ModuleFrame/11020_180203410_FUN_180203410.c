
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180203410(void)

{
  void *pvVar1;
  undefined1 local_res8 [32];
  
  if (7 < DAT_1802b4518) {
    pvVar1 = (void *)CONCAT62(DAT_1802b4500._2_6_,(undefined2)DAT_1802b4500);
    FUN_180006880(local_res8);
    FUN_1800016e0();
    FUN_180006880(local_res8);
    operator_delete(pvVar1);
  }
  DAT_1802b4518 = 7;
  _DAT_1802b4510 = 0;
  DAT_1802b4500._0_2_ = 0;
  return;
}

