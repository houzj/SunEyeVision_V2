
undefined8 FUN_1800ff470(longlong param_1)

{
  int *piVar1;
  BOOL BVar2;
  
  LOCK();
  piVar1 = (int *)(*(longlong *)(param_1 + 8) + 0x20);
  *piVar1 = *piVar1 + -1;
  UNLOCK();
  BVar2 = SetEvent(*(HANDLE *)(*(longlong *)(param_1 + 8) + 0x48));
  if (BVar2 == 0) {
    GetLastError();
  }
  return 0;
}

