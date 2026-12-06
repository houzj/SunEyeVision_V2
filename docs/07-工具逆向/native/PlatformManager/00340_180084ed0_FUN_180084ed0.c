
undefined4 FUN_180084ed0(undefined8 param_1)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined4 auStackX_10 [2];
  undefined8 uStackX_18;
  
  auStackX_10[0] = 0x10000;
  uStackX_18 = 0xf0000;
  lVar2 = FUN_180084b48(&uStackX_18,auStackX_10);
  uVar1 = 0xffffffff;
  if (lVar2 != 0) {
    uVar1 = FUN_180084d70(lVar2,param_1);
    func_0x00018074608e(lVar2);
  }
  return uVar1;
}

