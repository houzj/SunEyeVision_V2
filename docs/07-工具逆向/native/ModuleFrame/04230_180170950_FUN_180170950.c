
longlong FUN_180170950(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  lVar1 = FUN_18018caf0();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if (lVar1 + 0x20 != 0) {
    FUN_18016e3f0(lVar1 + 0x20,param_2,param_3,param_4,uVar2);
  }
  return lVar1;
}

