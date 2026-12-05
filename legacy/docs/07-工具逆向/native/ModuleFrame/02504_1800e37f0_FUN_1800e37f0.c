
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800e37f0(longlong *param_1)

{
  undefined8 ***pppuVar1;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined8 **local_30 [2];
  undefined4 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if (*param_1 != 0) {
    FUN_1800e3920(local_30);
    pppuVar1 = local_30;
    if (0xf < local_18) {
      pppuVar1 = (undefined8 ***)local_30[0];
    }
    (**(code **)(*(longlong *)*param_1 + 0x18))
              ((longlong *)*param_1,"ProcessItem",pppuVar1,local_20);
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
  }
  return 0;
}

