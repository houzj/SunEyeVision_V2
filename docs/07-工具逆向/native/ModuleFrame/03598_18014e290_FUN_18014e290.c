
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18014e290(undefined8 param_1,ushort param_2,longlong param_3)

{
  undefined1 auStack_58 [32];
  undefined8 local_38;
  longlong local_30;
  uint local_28;
  undefined1 local_24;
  undefined4 local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_28 = (uint)param_2;
  local_20 = 0;
  if ((*(byte *)(param_3 + 0x10) & 1) != 0) {
    local_24 = 0x20;
    if ((*(byte *)(param_3 + 0x10) & 2) != 0) {
      local_24 = 0x2b;
    }
    local_20 = 1;
  }
  local_38 = param_1;
  local_30 = param_3;
  FUN_18014c3d0(*(undefined1 *)(param_3 + 0x11),&local_38);
  return;
}

