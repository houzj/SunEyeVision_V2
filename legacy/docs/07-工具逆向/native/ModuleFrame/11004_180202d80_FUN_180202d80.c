
void FUN_180202d80(void)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  FUN_18006f0c0(&DAT_1802b21b8,local_res8,*DAT_1802b21b8,DAT_1802b21b8);
  puVar1 = DAT_1802b21b8;
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,puVar1);
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,puVar1 + 1);
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,puVar1 + 2);
  FUN_180006880(local_res8);
  operator_delete(puVar1);
  return;
}

