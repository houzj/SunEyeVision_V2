
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018000f3d9) */
/* WARNING: Removing unreachable block (ram,0x00018000f434) */

void FUN_18000f3a0(longlong param_1,__uint64 param_2)

{
  undefined1 auStack_78 [36];
  undefined4 local_54;
  undefined8 local_50;
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (param_1 == 0) {
    operator_new(param_2);
  }
  else {
    FUN_18000f720(param_1,param_2);
  }
  return;
}

