
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002df00(undefined8 param_1)

{
  longlong lVar1;
  undefined1 auStack_68 [32];
  char local_48 [56];
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  do {
    sprintf(local_48,"Sheet%d");
    lVar1 = FUN_18002dfa0(param_1,local_48);
  } while (lVar1 == 0);
  return;
}

