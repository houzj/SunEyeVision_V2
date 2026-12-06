
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801765a0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  char *param_5)

{
  longlong lVar1;
  undefined1 auStack_88 [32];
  undefined1 *local_68;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  if (*param_5 != '\0') {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (param_5[lVar1] != '\0');
  }
  FUN_180006300(&local_50);
  local_68 = &local_50;
  FUN_180176450(param_1,param_2,param_3,param_4);
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  return;
}

