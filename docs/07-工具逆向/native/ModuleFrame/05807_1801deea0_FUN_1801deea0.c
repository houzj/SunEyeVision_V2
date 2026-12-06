
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_1801deea0(longlong *param_1)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  switch(*(undefined4 *)(&DAT_180210640 + (ulonglong)*(byte *)(param_1 + 1) * 4)) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    uVar1 = *(undefined4 *)*param_1;
    break;
  case 9:
  case 10:
    uVar1 = *(undefined4 *)(*param_1 + 8);
    break;
  default:
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x6a6);
    uVar2 = FUN_180193d70(uVar2,"Can\'t get here.");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
    uVar1 = 0;
  }
  return uVar1;
}

