
undefined8 FUN_180076190(longlong param_1)

{
  int *piVar1;
  BOOL BVar2;
  
  LOCK();
  piVar1 = (int *)(*(longlong *)(param_1 + 8) + 0x540);
  *piVar1 = *piVar1 + -1;
  UNLOCK();
  if (*piVar1 == 0) {
    BVar2 = SetEvent(*(HANDLE *)(*(longlong *)(param_1 + 8) + 0x548));
    if (BVar2 == 0) {
      GetLastError();
    }
  }
  return 0;
}

