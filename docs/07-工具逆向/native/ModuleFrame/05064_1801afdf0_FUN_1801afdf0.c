
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1801afdf0(undefined1 *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  undefined1 auStack_58 [32];
  undefined1 local_38;
  undefined4 local_34;
  undefined1 local_30 [32];
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_34 = 0;
  uVar1 = FUN_1801af8e0(param_2,local_30);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_1801aece0(param_1,local_30,uVar1,local_38);
  return param_1;
}

