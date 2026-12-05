
void FUN_180202d00(undefined8 param_1)

{
  undefined8 *puVar1;
  undefined1 local_res8 [32];
  
  FUN_18003c620(param_1,local_res8,*DAT_1802b21a0,DAT_1802b21a0);
  puVar1 = DAT_1802b21a0;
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

