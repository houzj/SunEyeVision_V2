
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800edf80(longlong param_1)

{
  undefined1 auStack_8f48 [32];
  undefined4 local_8f28 [9156];
  ulonglong local_18;
  undefined8 uStack_10;
  
  uStack_10 = 0x1800edf8c;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_8f48;
  *(undefined4 *)(param_1 + 0x10) = 1;
  FUN_180070280(param_1 + 0x18);
  local_8f28[0] = *(undefined4 *)(param_1 + 0x10);
  FUN_1800ecaf0(param_1,local_8f28);
  return;
}

