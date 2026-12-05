
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a62b0(longlong *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined1 auStack_38 [32];
  undefined8 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  if ((uint)((int)param_1[1] - (int)*param_1) < 8) {
    uVar1 = FUN_1801a5e10(param_1,&local_18,8);
    if ((char)uVar1 == '\0') {
      return uVar1;
    }
    puVar2 = &local_18;
  }
  else {
    puVar2 = (undefined8 *)*param_1;
    *param_1 = (longlong)(puVar2 + 1);
  }
  uVar1 = *puVar2;
  *param_2 = uVar1;
  return CONCAT71((int7)((ulonglong)uVar1 >> 8),1);
}

