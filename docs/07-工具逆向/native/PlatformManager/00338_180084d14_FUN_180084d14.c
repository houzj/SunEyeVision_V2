
undefined4 FUN_180084d14(undefined8 param_1,uint param_2,undefined8 param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uStackX_8;
  uint auStackX_10 [2];
  
  uStackX_8 = param_1;
  auStackX_10[0] = param_2;
  lVar2 = FUN_180084b48(&uStackX_8,auStackX_10);
  lVar3 = ((int)param_1 - (int)uStackX_8) + lVar2;
  uVar1 = FUN_180084adc(lVar3,lVar3 + (ulonglong)param_2,param_3);
  func_0x00018074608e(lVar2);
  return uVar1;
}

