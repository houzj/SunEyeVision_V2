
longlong FUN_1806c25e0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                      undefined8 *param_5)

{
  longlong lVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  lVar1 = FUN_1806deb10();
  if (lVar1 + 0x10 != 0) {
    FUN_180581460(lVar1 + 0x10,*param_5,param_3,param_4,lVar1,uVar2);
    *(undefined8 *)(lVar1 + 0x30) = 0;
  }
  return lVar1;
}

