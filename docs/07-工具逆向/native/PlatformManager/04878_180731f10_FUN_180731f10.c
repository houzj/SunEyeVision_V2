
undefined8 FUN_180731f10(longlong param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined4 uStack_30;
  undefined4 auStack_28 [2];
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined8 uStack_10;
  
  uStack_30 = 0;
  lStack_48 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_10 = 0;
  uStack_20 = 0;
  uStack_1c = 0;
  uStack_18 = 0;
  uStack_14 = 0;
  auStack_28[0] = param_2;
  lVar1 = FUN_18072e5c0(0,auStack_28);
  FUN_18072e8c0(param_1,&lStack_48,0,lVar1 + 0x20,lVar1);
  lVar1 = lStack_48;
  *(undefined8 *)(lStack_48 + 0x38) = param_4;
  if ((char)uStack_40 != '\0') {
    *(undefined1 *)(lStack_48 + 0x30) = param_3;
    *(undefined1 *)(lStack_48 + 0x31) = 0;
    uVar2 = FUN_180578400(*(undefined8 *)(param_1 + 0x10));
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
  }
  *(byte *)(lVar1 + 0x32) = *(byte *)(lVar1 + 0x32) & 0xf0;
  return *(undefined8 *)(lVar1 + 0x28);
}

