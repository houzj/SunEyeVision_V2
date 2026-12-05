
void FUN_180193e30(void)

{
  undefined8 *puVar1;
  
  puVar1 = DAT_1802b15a0;
  if (DAT_1802b15a0 != (undefined8 *)0x0) {
    DeleteCriticalSection((LPCRITICAL_SECTION)*DAT_1802b15a0);
    operator_delete((void *)*puVar1);
    operator_delete(puVar1);
  }
  DAT_1802b15a0 = (undefined8 *)0x0;
  return;
}

