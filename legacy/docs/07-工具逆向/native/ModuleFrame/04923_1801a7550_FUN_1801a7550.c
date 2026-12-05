
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001801a7589) */
/* WARNING: Removing unreachable block (ram,0x0001801a75e4) */

void FUN_1801a7550(longlong param_1,__uint64 param_2)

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
    FUN_1801a7630(param_1,param_2);
  }
  return;
}

