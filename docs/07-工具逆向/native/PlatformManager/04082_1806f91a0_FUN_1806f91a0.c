
longlong FUN_1806f91a0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                      undefined8 *param_5)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = FUN_1806fe760();
  lVar1 = lVar3 + 0x10;
  if (lVar1 != 0) {
    uVar2 = *param_5;
    *(undefined4 *)(lVar3 + 0x18) = 0;
    FUN_1806fa900(lVar1,uVar2,param_3,param_4,lVar3,uVar4,lVar1,lVar1);
    *(undefined8 *)(lVar3 + 0x20) = 0;
  }
  return lVar3;
}

