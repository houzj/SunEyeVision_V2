
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001d750(longlong param_1,undefined8 param_2)

{
  FILE *pFVar1;
  undefined1 auStack_e8 [32];
  undefined8 local_c8;
  __time64_t local_b8;
  tm local_b0;
  tm local_88;
  char local_58 [64];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if (*(longlong *)(param_1 + 0x60) == 0) {
    local_b8 = _time64((__time64_t *)0x0);
    _localtime64_s(&local_b0,&local_b8);
    local_88.tm_sec = local_b0.tm_sec;
    local_88.tm_min = local_b0.tm_min;
    local_88.tm_hour = local_b0.tm_hour;
    local_88.tm_mday = local_b0.tm_mday;
    local_88.tm_mon = local_b0.tm_mon;
    local_88.tm_year = local_b0.tm_year;
    local_88.tm_wday = local_b0.tm_wday;
    local_88.tm_yday = local_b0.tm_yday;
    local_88.tm_isdst = local_b0.tm_isdst;
    strftime(local_58,0x40,"%Y-%m-%d %H:%M:%S",&local_88);
    pFVar1 = __iob_func();
    local_c8 = param_2;
    FUN_18001d5e0(pFVar1 + 2);
  }
  else {
    if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_function_call();
    }
    (**(code **)(**(longlong **)(param_1 + 0x60) + 0x10))();
  }
  return;
}

