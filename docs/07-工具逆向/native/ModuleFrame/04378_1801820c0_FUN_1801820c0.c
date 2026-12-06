
void FUN_1801820c0(void)

{
  void *pvVar1;
  
  if (DAT_1802b1558 != (undefined8 *)0x0) {
    (**(code **)*DAT_1802b1558)(DAT_1802b1558,1);
  }
  pvVar1 = DAT_1802b1560;
  DAT_1802b1558 = (undefined8 *)0x0;
  if (DAT_1802b1560 != (void *)0x0) {
    FUN_180175800(DAT_1802b1560);
    operator_delete(pvVar1);
  }
  DAT_1802b1560 = (void *)0x0;
  return;
}

