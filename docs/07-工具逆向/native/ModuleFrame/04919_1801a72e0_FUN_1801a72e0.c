
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a72e0(undefined8 param_1,uint param_2)

{
  byte *pbVar1;
  undefined1 auStack_38 [32];
  byte local_18 [8];
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  pbVar1 = local_18;
  for (; 0x7f < param_2; param_2 = param_2 >> 7) {
    *pbVar1 = (byte)param_2 | 0x80;
    pbVar1 = pbVar1 + 1;
  }
  *pbVar1 = (byte)param_2;
  FUN_1801a71c0(param_1,local_18,((int)pbVar1 - (int)local_18) + 1);
  return;
}

