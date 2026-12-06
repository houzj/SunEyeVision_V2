
longlong FUN_1806a5b40(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1806a5ea0();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  lVar1 = lVar2 + 0x20;
  if (lVar1 != 0) {
    FUN_1806a6250(lVar1,param_2,param_3,param_4,uVar3,lVar1);
  }
  return lVar2;
}

