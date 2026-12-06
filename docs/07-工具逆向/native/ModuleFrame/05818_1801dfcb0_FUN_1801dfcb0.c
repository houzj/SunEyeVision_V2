
undefined8 FUN_1801dfcb0(longlong param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  undefined4 local_30;
  undefined4 local_28 [2];
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined8 local_10;
  
  local_30 = 0;
  local_48 = 0;
  uStack_40 = 0;
  local_38 = 0;
  local_10 = 0;
  local_20 = 0;
  uStack_1c = 0;
  uStack_18 = 0;
  uStack_14 = 0;
  local_28[0] = param_2;
  lVar1 = FUN_1801dc3c0(0,local_28);
  FUN_1801dc6c0(param_1,&local_48,0,lVar1 + 0x20,lVar1);
  lVar1 = local_48;
  *(undefined8 *)(local_48 + 0x38) = param_4;
  if ((char)uStack_40 != '\0') {
    *(undefined1 *)(local_48 + 0x30) = param_3;
    *(undefined1 *)(local_48 + 0x31) = 0;
    uVar2 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0x10));
    *(undefined8 *)(lVar1 + 0x28) = uVar2;
  }
  *(byte *)(lVar1 + 0x32) = *(byte *)(lVar1 + 0x32) & 0xf0;
  return *(undefined8 *)(lVar1 + 0x28);
}

