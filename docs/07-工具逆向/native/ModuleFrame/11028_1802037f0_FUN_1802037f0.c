
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1802037f0(void)

{
  void *pvVar1;
  undefined1 local_res8 [8];
  
  if (7 < DAT_1802b4648) {
    pvVar1 = (void *)CONCAT62(DAT_1802b4630._2_6_,(undefined2)DAT_1802b4630);
    FUN_180006880(local_res8);
    FUN_1800016e0();
    FUN_180006880(local_res8);
    operator_delete(pvVar1);
  }
  DAT_1802b4648 = 7;
  _DAT_1802b4640 = 0;
  DAT_1802b4630._0_2_ = 0;
  if (7 < DAT_1802b4628) {
    pvVar1 = (void *)CONCAT62(DAT_1802b4610._2_6_,(undefined2)DAT_1802b4610);
    FUN_180006880(local_res8);
    FUN_1800016e0();
    FUN_180006880(local_res8);
    operator_delete(pvVar1);
  }
  DAT_1802b4628 = 7;
  _DAT_1802b4620 = 0;
  DAT_1802b4610._0_2_ = 0;
  return;
}

