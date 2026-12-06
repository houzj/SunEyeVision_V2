
undefined8 FUN_180002d7c(longlong param_1,uint param_2)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  
  uVar3 = 0;
  if ((param_1 != 0) && (uVar1 = func_0x000180002d1c(param_1,0), uVar1 < 0x80)) {
    while( true ) {
      iVar2 = func_0x000180002d0c((longlong)(int)uVar1 * 0x10 + 0x18085d23c,0,2);
      if (iVar2 == 2) {
        return 0;
      }
      if (param_2 <= uVar3) break;
      Sleep(100);
      uVar3 = uVar3 + 100;
    }
    return 0xcb021001;
  }
  return 0xcb020001;
}

