
ulonglong FUN_180084a64(undefined8 param_1)

{
  uint uVar1;
  ulonglong uVar2;
  
  uVar1 = 0;
  if (iRam000000018085db60 == 0) {
    uVar2 = CoInitializeEx(0,0);
    if (((int)uVar2 < 0) && ((int)uVar2 != -0x7ffefefa)) {
      return uVar2;
    }
    uVar1 = FUN_180084870(0x18085db68);
    if (uVar1 == 0) {
      iRam000000018085db60 = 1;
    }
    CoUninitialize();
  }
  func_0x000180746604(param_1,0x18085db68,0x10);
  return (ulonglong)uVar1;
}

