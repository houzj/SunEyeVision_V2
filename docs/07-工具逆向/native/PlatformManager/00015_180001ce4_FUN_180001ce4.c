
longlong FUN_180001ce4(undefined8 param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = FUN_180001128();
  if (lVar1 != 0) {
    *(undefined4 *)(lVar1 + 0x18) = 4;
    uVar2 = FUN_1800010d8(param_1);
    *(undefined8 *)(lVar1 + 0x20) = uVar2;
  }
  return lVar1;
}

