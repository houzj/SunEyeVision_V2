
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_180170460(undefined1 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined1 auStack_48 [32];
  undefined4 local_28;
  undefined8 local_20;
  ulonglong local_18;
  
  local_20 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  local_28 = 1;
  FUN_180170380(*param_2,param_2[1],param_3,param_1);
  return param_1;
}

