
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18015cdf0(undefined8 *param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  wchar_t *pwVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined1 auStack_68 [32];
  uint local_48;
  wchar_t local_38 [4];
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  uVar3 = 0;
  local_28 = param_1;
  if (param_1[2] != 0) {
    do {
      puVar1 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar1 = (undefined8 *)*param_1;
      }
      if (*(short *)((longlong)puVar1 + uVar3 * 2) == 0x2f) {
        pwVar2 = L"\\";
      }
      else {
        local_38[0] = L'\0';
        local_38[1] = L'\0';
        puVar1 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar1 = (undefined8 *)*param_1;
        }
        local_48 = (uint)*(ushort *)((longlong)puVar1 + uVar3 * 2);
        _snwprintf_s(local_38,2,0xffffffffffffffff,L"%c");
        if (local_38[0] != L'\0') {
          lVar4 = -1;
          do {
            lVar4 = lVar4 + 1;
          } while (local_38[lVar4] != L'\0');
        }
        pwVar2 = local_38;
      }
      FUN_18003eb70(param_2,pwVar2);
      uVar3 = uVar3 + 1;
    } while (uVar3 < (ulonglong)param_1[2]);
  }
  if (7 < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  return 0;
}

