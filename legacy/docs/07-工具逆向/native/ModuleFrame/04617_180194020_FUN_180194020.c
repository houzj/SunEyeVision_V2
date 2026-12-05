
void FUN_180194020(void)

{
  undefined8 *puVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  
  DAT_1802b15b0 = operator_new(0x18);
  if (DAT_1802b15b0 != (undefined8 *)0x0) {
    *DAT_1802b15b0 = 0;
    DAT_1802b15b0[1] = 0;
    DAT_1802b15b0[2] = 0;
  }
  puVar1 = operator_new(8);
  if (puVar1 == (undefined8 *)0x0) {
    DAT_1802b15b8 = (undefined8 *)0x0;
  }
  else {
    lpCriticalSection = operator_new(0x28);
    *puVar1 = lpCriticalSection;
    InitializeCriticalSection(lpCriticalSection);
    DAT_1802b15b8 = puVar1;
  }
  return;
}

