
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1800194b0(undefined8 *param_1,undefined8 *param_2,undefined4 param_3)

{
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined8 *local_30;
  longlong local_28;
  undefined4 local_20;
  undefined1 local_1c;
  undefined4 local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_28 = param_1[2];
  if (local_28 == 0) {
    FUN_180019420(param_1,param_3);
  }
  else {
    local_18 = 0;
    if ((*(byte *)(local_28 + 0x10) & 1) != 0) {
      local_1c = 0x20;
      if ((*(byte *)(local_28 + 0x10) & 2) != 0) {
        local_1c = 0x2b;
      }
      local_18 = 1;
    }
    local_30 = param_1;
    local_20 = param_3;
    FUN_180019330(*(undefined1 *)(local_28 + 0x11),&local_30);
  }
  *param_2 = *param_1;
  return param_2;
}

