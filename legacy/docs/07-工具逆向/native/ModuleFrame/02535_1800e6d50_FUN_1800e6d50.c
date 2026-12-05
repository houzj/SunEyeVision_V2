
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined2 * FUN_1800e6d50(undefined8 param_1,undefined2 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined1 auStack_478 [32];
  undefined8 ***local_458;
  undefined8 *local_450;
  undefined4 local_448;
  undefined8 local_440;
  undefined8 ***local_438 [3];
  ulonglong local_420;
  wchar_t local_418;
  undefined1 local_416 [1022];
  ulonglong local_18;
  
  local_440 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_478;
  lVar1 = 0;
  local_448 = 0;
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  FUN_1800c4210(&DAT_1802b3fe0,local_438,param_3);
  local_418 = L'\0';
  memset(local_416,0,0x3fe);
  if (7 < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  local_458 = local_438;
  if (7 < local_420) {
    local_458 = local_438[0];
  }
  local_450 = param_3;
  _snwprintf_s(&local_418,0x200,0xffffffffffffffff,L"%s/%sAlgorithm.xml");
  *(undefined8 *)(param_2 + 0xc) = 7;
  *(undefined8 *)(param_2 + 8) = 0;
  *param_2 = 0;
  if (local_418 != L'\0') {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (*(short *)(local_416 + lVar1 * 2 + -2) != 0);
  }
  FUN_18003f2e0(param_2,&local_418,lVar1);
  if (7 < local_420) {
    operator_delete(local_438[0]);
  }
  return param_2;
}

