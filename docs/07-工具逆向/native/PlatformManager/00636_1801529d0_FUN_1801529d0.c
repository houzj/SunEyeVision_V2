
int FUN_1801529d0(void)

{
  int iVar1;
  
  InitializeCriticalSection(0x18085de38);
  iVar1 = QueryPerformanceFrequency();
  uRam000000018085de60 = -(ulonglong)(iVar1 != 0) & uRam000000018085de60;
  return -iVar1;
}

