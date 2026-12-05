
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180177aa0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 local_70;
  undefined1 local_68 [8];
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  plVar1 = *(longlong **)(param_1 + 0x10);
  if (plVar1 == (longlong *)0x0) {
    local_68[0] = 0;
    uVar2 = FUN_180193b80(local_58,1,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0xce6);
    uVar2 = FUN_180193cb0(uVar2,param_1 + 0x38);
    uVar2 = FUN_180193d70(uVar2,&DAT_18020cd84);
    uVar2 = FUN_180193cb0(uVar2,param_2);
    uVar2 = FUN_180193d70(uVar2,&DAT_18022ff24);
    uVar2 = FUN_180193cb0(uVar2,param_5);
    FUN_180193ca0(local_68,uVar2);
    FUN_180193c40(local_58);
  }
  else {
    local_70 = param_5;
    local_78 = param_4;
    (**(code **)(*plVar1 + 0x10))(plVar1,param_1 + 0x38,param_2,param_3);
  }
  return;
}

