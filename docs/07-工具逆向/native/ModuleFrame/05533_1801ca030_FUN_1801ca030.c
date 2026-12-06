
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801ca030(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4)) {
  case 1:
  case 3:
  case 6:
  case 8:
    uVar1 = 4;
    break;
  case 2:
  case 4:
  case 5:
  case 9:
  case 10:
    uVar1 = 8;
    break;
  case 7:
    uVar1 = 1;
    break;
  default:
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\dynamic_message.cc"
                          ,0xbf);
    uVar1 = FUN_180193d70(uVar1,"Can\'t get here.");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
    uVar1 = 0;
  }
  return uVar1;
}

