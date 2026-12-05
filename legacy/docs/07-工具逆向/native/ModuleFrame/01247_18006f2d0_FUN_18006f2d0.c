
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18006f2d0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auStack_48 [32];
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_28 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  local_20 = 0xffffffffffffffff;
  do {
    local_20 = local_20 + 1;
  } while (*(char *)(param_3 + local_20) != '\0');
  local_18 = param_3 | 0x405000000000000;
  local_20 = local_20 & 0xffffffff;
  FUN_180071d10(param_1,param_2,&local_20);
  return param_2;
}

