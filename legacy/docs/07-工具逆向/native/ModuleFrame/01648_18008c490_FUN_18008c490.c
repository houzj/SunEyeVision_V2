
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18008c490(undefined4 *param_1)

{
  undefined8 uVar1;
  undefined4 *puVar2;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  undefined8 local_34;
  undefined8 local_2c;
  undefined8 local_24;
  undefined8 local_1c;
  undefined4 local_14;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if (param_1 == (undefined4 *)0x0) {
    return 0xe0000001;
  }
  local_38 = 0x3f000000;
  local_1c = 0;
  local_14 = 0;
  local_2c = 0x3f800000;
  local_34 = 0x3f8000003f000000;
  local_24 = 0;
  puVar2 = param_1;
  uVar1 = FUN_18008c420();
  if ((int)uVar1 == 0) {
    FUN_18008d0f0(puVar2 + 2,&local_38);
    *param_1 = 1;
    uVar1 = 0;
  }
  return uVar1;
}

