
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001cc50(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  undefined1 auStack_58 [32];
  undefined8 local_38;
  longlong local_30;
  undefined8 local_28;
  undefined1 local_20;
  undefined4 local_1c;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_1c = 0;
  if ((*(byte *)(param_3 + 0x10) & 1) != 0) {
    local_20 = 0x20;
    if ((*(byte *)(param_3 + 0x10) & 2) != 0) {
      local_20 = 0x2b;
    }
    local_1c = 1;
  }
  local_38 = param_1;
  local_30 = param_3;
  local_28 = param_2;
  FUN_18001a760(*(undefined1 *)(param_3 + 0x11),&local_38);
  return;
}

