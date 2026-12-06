
void FUN_180749570(void)

{
  longlong *plVar1;
  longlong lVar2;
  
  FUN_1805a6910();
  lVar2 = 0;
  func_0x0001807464e2(0);
  plVar1 = (longlong *)(*(longlong *)(lVar2 + 0x70) + 0x10);
  if (*plVar1 != 0) {
    WaitForSingleObject(*plVar1,0xffffffff);
    CloseHandle(*plVar1);
    *plVar1 = 0;
  }
  return;
}

