
void FUN_1801e1e40(undefined8 param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  longlong lVar1;
  longlong local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40;
  undefined4 local_38 [2];
  undefined4 local_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined8 local_20;
  
  local_40 = 0;
  local_58 = 0;
  uStack_50 = 0;
  local_48 = 0;
  local_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  local_20 = 0;
  local_38[0] = param_2;
  lVar1 = FUN_1801dc3c0(0,local_38);
  FUN_1801dc6c0(param_1,&local_58,0,lVar1 + 0x20,lVar1);
  *(undefined8 *)(local_58 + 0x38) = param_5;
  if ((char)uStack_50 != '\0') {
    *(undefined1 *)(local_58 + 0x30) = param_3;
    *(undefined1 *)(local_58 + 0x31) = 0;
  }
  *(byte *)(local_58 + 0x32) = *(byte *)(local_58 + 0x32) & 0xf0;
  *(undefined8 *)(local_58 + 0x28) = param_4;
  return;
}

