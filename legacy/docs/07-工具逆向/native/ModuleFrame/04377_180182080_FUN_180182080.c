
void FUN_180182080(void)

{
  void *pvVar1;
  
  pvVar1 = DAT_1802b1548;
  if (DAT_1802b1548 != (void *)0x0) {
    FUN_180175880(DAT_1802b1548);
    operator_delete(pvVar1);
  }
  DAT_1802b1548 = (void *)0x0;
  return;
}

