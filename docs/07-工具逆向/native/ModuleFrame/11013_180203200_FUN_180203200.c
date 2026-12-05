
void FUN_180203200(void)

{
  void *pvVar1;
  undefined8 *puVar2;
  undefined1 local_res8 [32];
  
  _Mtx_destroy(&DAT_1802b3f50);
  FUN_18006f0c0(&DAT_1802b3f40,local_res8,*DAT_1802b3f40,DAT_1802b3f40);
  puVar2 = DAT_1802b3f40;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(puVar2);
  FUN_1800b1430();
  pvVar1 = DAT_1802b3f30;
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  FUN_1800016e0();
  FUN_180006880(local_res8);
  operator_delete(pvVar1);
  return;
}

