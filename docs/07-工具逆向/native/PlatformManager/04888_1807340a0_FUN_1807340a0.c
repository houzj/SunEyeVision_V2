
void FUN_1807340a0(undefined8 param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  longlong lVar1;
  longlong lStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 auStack_38 [2];
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined8 uStack_20;
  
  uStack_40 = 0;
  lStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  uStack_20 = 0;
  auStack_38[0] = param_2;
  lVar1 = FUN_18072e5c0(0,auStack_38);
  FUN_18072e8c0(param_1,&lStack_58,0,lVar1 + 0x20,lVar1);
  *(undefined8 *)(lStack_58 + 0x38) = param_5;
  if ((char)uStack_50 != '\0') {
    *(undefined1 *)(lStack_58 + 0x30) = param_3;
    *(undefined1 *)(lStack_58 + 0x31) = 0;
  }
  *(byte *)(lStack_58 + 0x32) = *(byte *)(lStack_58 + 0x32) & 0xf0;
  *(undefined8 *)(lStack_58 + 0x28) = param_4;
  return;
}

