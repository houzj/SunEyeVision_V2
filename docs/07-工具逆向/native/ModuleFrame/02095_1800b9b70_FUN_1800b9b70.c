
undefined8 FUN_1800b9b70(longlong param_1)

{
  BOOL BVar1;
  
  FUN_18001e4e0(param_1,0);
  BVar1 = SetEvent(*(HANDLE *)(param_1 + 0x128));
  if (BVar1 == 0) {
    GetLastError();
  }
  return 0;
}

