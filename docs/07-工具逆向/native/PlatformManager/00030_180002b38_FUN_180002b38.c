
undefined4 FUN_180002b38(longlong param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  if (param_1 == 0) {
    uVar2 = 0xcb020001;
  }
  else {
    iVar1 = CloseHandle();
    if (iVar1 == 0) {
      iVar1 = GetLastError();
      uVar2 = 0xcb021000;
      if (iVar1 == 6) {
        uVar2 = 0xcb021009;
      }
    }
    else {
      uVar2 = 0;
    }
  }
  return uVar2;
}

