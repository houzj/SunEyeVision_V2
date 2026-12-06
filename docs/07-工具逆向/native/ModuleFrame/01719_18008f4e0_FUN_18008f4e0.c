
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_18008f4e0(undefined8 *param_1)

{
  longlong lVar1;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 local_40;
  void *local_38 [2];
  longlong local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_48 = 0;
  FUN_1800da690(local_38);
  lVar1 = FUN_1800937b0(local_38,0x5c);
  if ((lVar1 == -1) && (lVar1 = FUN_1800937b0(local_38,0x2f), lVar1 == -1)) {
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (local_20 < 8) {
      if (local_28 + 1 != 0) {
        memmove(param_1,local_38,(local_28 + 1) * 2);
      }
    }
    else {
      *param_1 = local_38[0];
    }
    param_1[2] = local_28;
    param_1[3] = local_20;
  }
  else {
    FUN_18003ee80(local_38,param_1,0,lVar1);
    if (7 < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return param_1;
}

