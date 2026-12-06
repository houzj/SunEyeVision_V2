
ulonglong FUN_180731940(undefined8 param_1,undefined4 param_2,undefined8 param_3,longlong *param_4)

{
  longlong lVar1;
  longlong lStack_48;
  ulonglong uStack_40;
  undefined8 uStack_38;
  undefined4 auStack_30 [2];
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  
  lStack_48 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  uStack_20 = 0;
  uStack_1c = 0;
  uStack_18 = 0;
  auStack_30[0] = param_2;
  lVar1 = FUN_18072e5c0(0,auStack_30);
  FUN_18072e8c0(param_1,&lStack_48,0,lVar1 + 0x20,lVar1);
  *param_4 = lStack_48 + 0x28;
  *(undefined8 *)(lStack_48 + 0x38) = param_3;
  return uStack_40 & 0xff;
}

