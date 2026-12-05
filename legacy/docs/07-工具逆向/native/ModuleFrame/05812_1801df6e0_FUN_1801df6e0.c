
ulonglong FUN_1801df6e0(undefined8 param_1,undefined4 param_2,undefined8 param_3,longlong *param_4)

{
  longlong lVar1;
  longlong local_48;
  ulonglong uStack_40;
  undefined8 local_38;
  undefined4 local_30 [2];
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 local_18;
  
  local_48 = 0;
  uStack_40 = 0;
  local_38 = 0;
  local_28 = 0;
  uStack_24 = 0;
  uStack_20 = 0;
  uStack_1c = 0;
  local_18 = 0;
  local_30[0] = param_2;
  lVar1 = FUN_1801dc3c0(0,local_30);
  FUN_1801dc6c0(param_1,&local_48,0,lVar1 + 0x20,lVar1);
  *param_4 = local_48 + 0x28;
  *(undefined8 *)(local_48 + 0x38) = param_3;
  return uStack_40 & 0xff;
}

