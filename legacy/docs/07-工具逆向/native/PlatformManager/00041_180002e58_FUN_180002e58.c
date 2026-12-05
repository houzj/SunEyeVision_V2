
undefined8 FUN_180002e58(void)

{
  uint uVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar1 = func_0x000180002d1c();
  if (uVar1 < 0x80) {
    lVar2 = (longlong)(int)uVar1;
    *(undefined8 *)(lVar2 * 0x10 + 0x18085d230) = 0;
    *(undefined4 *)(lVar2 * 0x10 + 0x18085d238) = 0;
    *(undefined4 *)(lVar2 * 0x10 + 0x18085d23c) = 0;
    uVar3 = 0;
  }
  else {
    uVar3 = 0xcb020001;
  }
  return uVar3;
}

