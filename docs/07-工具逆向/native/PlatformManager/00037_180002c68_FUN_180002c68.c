
undefined8 FUN_180002c68(undefined8 *param_1)

{
  int iVar1;
  undefined8 uVar2;
  
  iVar1 = WaitForSingleObject(*param_1);
  uVar2 = 0;
  if (iVar1 != 0) {
    if (iVar1 == 0x80) {
      uVar2 = 0xcb021002;
    }
    else if (iVar1 == 0x102) {
      uVar2 = 0xcb021001;
    }
    else {
      uVar2 = 0xcb021003;
      if (iVar1 != -1) {
        uVar2 = 0xcb021000;
      }
    }
  }
  return uVar2;
}

