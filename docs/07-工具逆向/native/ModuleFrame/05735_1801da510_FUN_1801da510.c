
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801da510(longlong param_1,undefined4 param_2,undefined1 *param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64 = 0;
  lVar1 = FUN_1801835b0(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_1 + 0x18),param_2);
  uVar4 = 0;
  if (lVar1 != 0) {
    *param_3 = (char)*(undefined4 *)(lVar1 + 0x3c);
    param_3[1] = *(int *)(lVar1 + 0x40) == 3;
    param_3[2] = *(undefined1 *)(*(longlong *)(lVar1 + 0x78) + 0x50);
    *(longlong *)(param_3 + 0x18) = lVar1;
    if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 10) {
      lVar2 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                        (*(longlong **)(param_1 + 0x10),*(undefined8 *)(lVar1 + 0x68));
      *(longlong *)(param_3 + 8) = lVar2;
      if (lVar2 == 0) {
        local_68[0] = 0;
        uVar3 = FUN_180193b80(local_58,3,
                              "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set_heavy.cc"
                              ,300);
        local_64 = 1;
        uVar4 = *(undefined8 *)(lVar1 + 8);
        uVar3 = FUN_180193d70(uVar3,"CHECK failed: output->message_prototype != NULL: ");
        uVar3 = FUN_180193d70(uVar3,
                              "Extension factory\'s GetPrototype() returned NULL for extension: ");
        uVar4 = FUN_180193cb0(uVar3,uVar4);
        FUN_180193ca0(local_68,uVar4);
        FUN_180193c40(local_58);
      }
    }
    else if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 8) {
      *(code **)(param_3 + 8) = FUN_1801dba80;
      *(undefined8 *)(param_3 + 0x10) = *(undefined8 *)(lVar1 + 0x70);
    }
    uVar4 = 1;
  }
  return uVar4;
}

