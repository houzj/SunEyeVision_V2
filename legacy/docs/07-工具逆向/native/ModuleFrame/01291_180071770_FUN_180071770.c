
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_180071770(uint *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined1 auStack_58 [32];
  longlong local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_38[1] = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar1 = 0xffffffffffffffff;
  do {
    uVar1 = uVar1 + 1;
  } while (*(char *)(param_2 + uVar1) != '\0');
  local_20 = param_2 | 0x405000000000000;
  local_38[2] = uVar1 & 0xffffffff;
  FUN_180071d10(param_1,local_38,local_38 + 2);
  if (local_38[0] == (*(ulonglong *)(param_1 + 2) & 0xffffffffffff) + (ulonglong)*param_1 * 0x20) {
    DAT_1802b2288 = 0;
    _DAT_1802b2290 = 0;
    puVar2 = &DAT_1802b2288;
  }
  else {
    puVar2 = (undefined8 *)(local_38[0] + 0x10);
  }
  return puVar2;
}

