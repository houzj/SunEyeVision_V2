
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180176450(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 local_80;
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  plVar1 = *(longlong **)(param_1 + 0x10);
  if (plVar1 == (longlong *)0x0) {
    if (*(char *)(param_1 + 0x30) == '\0') {
      local_78[0] = 0;
      uVar2 = FUN_180193b80(local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                            0xcb0);
      uVar2 = FUN_180193d70(uVar2,"Invalid proto descriptor for file \"");
      uVar2 = FUN_180193cb0(uVar2,param_1 + 0x38);
      uVar2 = FUN_180193d70(uVar2,&DAT_18020cc2c);
      FUN_180193ca0(local_78,uVar2);
      FUN_180193c40(local_68);
    }
    local_78[0] = 0;
    uVar2 = FUN_180193b80(local_68,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0xcb3);
    uVar2 = FUN_180193d70(uVar2,&DAT_18020cc30);
    uVar2 = FUN_180193cb0(uVar2,param_2);
    uVar2 = FUN_180193d70(uVar2,&DAT_18022ff24);
    uVar2 = FUN_180193cb0(uVar2,param_5);
    FUN_180193ca0(local_78,uVar2);
    FUN_180193c40(local_68);
  }
  else {
    local_80 = param_5;
    local_88 = param_4;
    (**(code **)(*plVar1 + 8))(plVar1,param_1 + 0x38,param_2,param_3);
  }
  *(undefined1 *)(param_1 + 0x30) = 1;
  return;
}

