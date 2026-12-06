
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001aab0(undefined8 param_1,int param_2,longlong param_3)

{
  undefined1 auStack_58 [32];
  undefined8 local_38;
  longlong local_30;
  int local_28;
  undefined1 local_24;
  undefined4 local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_20 = 0;
  if (param_2 < 0) {
    local_28 = -param_2;
    local_24 = 0x2d;
  }
  else {
    local_28 = param_2;
    if ((*(byte *)(param_3 + 0x10) & 1) == 0) goto LAB_18001ab0e;
    local_24 = 0x20;
    if ((*(byte *)(param_3 + 0x10) & 2) != 0) {
      local_24 = 0x2b;
    }
  }
  local_20 = 1;
LAB_18001ab0e:
  local_38 = param_1;
  local_30 = param_3;
  FUN_180019330(*(undefined1 *)(param_3 + 0x11),&local_38);
  return;
}

