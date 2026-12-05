
longlong FUN_18014a250(undefined8 param_1,undefined4 *param_2)

{
  int iVar1;
  longlong lVar2;
  
  lVar2 = CreateFileW(param_1,0xc0000000,0,0,3,0x40000000,0);
  if (lVar2 == -1) {
    iVar1 = GetLastError();
    if ((iVar1 == 5) && (lVar2 = CreateFileW(param_1,0x80000100,0,0,3,0x40000000,0), lVar2 != -1)) {
      *param_2 = 0x8000;
      return lVar2;
    }
    iVar1 = GetLastError();
    if ((iVar1 == 5) && (lVar2 = CreateFileW(param_1,0x40000080,0,0,3,0x40000000,0), lVar2 != -1)) {
      *param_2 = 0x10000;
      return lVar2;
    }
    lVar2 = -1;
  }
  else {
    *param_2 = 0x18000;
  }
  return lVar2;
}

