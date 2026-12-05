
int FUN_180148b18(void)

{
  int iVar1;
  
  SetErrorMode(0x8003);
  FUN_180152a64();
  FUN_180152ec4();
  func_0x000180149b20();
  func_0x00018014cc20();
  func_0x00018014fc50();
  InitializeCriticalSection(0x18085de38);
  iVar1 = QueryPerformanceFrequency();
  uRam000000018085de60 = -(ulonglong)(iVar1 != 0) & uRam000000018085de60;
  return -iVar1;
}

