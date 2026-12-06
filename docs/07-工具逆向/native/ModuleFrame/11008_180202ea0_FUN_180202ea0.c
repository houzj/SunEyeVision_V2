
void FUN_180202ea0(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  FUN_18006ef40(&DAT_1802b3b38,local_res8,*DAT_1802b3b38,DAT_1802b3b38);
  puVar1 = DAT_1802b3b38;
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

