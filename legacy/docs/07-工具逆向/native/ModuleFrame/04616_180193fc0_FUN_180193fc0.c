
void FUN_180193fc0(void)

{
  undefined8 *puVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  
  puVar1 = operator_new(8);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    lpCriticalSection = operator_new(0x28);
    *puVar1 = lpCriticalSection;
    InitializeCriticalSection(lpCriticalSection);
  }
  DAT_1802b15a0 = puVar1;
  FUN_1801940c0(FUN_180193e30);
  return;
}

