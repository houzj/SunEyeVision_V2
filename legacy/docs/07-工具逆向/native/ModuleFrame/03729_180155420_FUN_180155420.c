
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180155420(int param_1,undefined8 *param_2)

{
  undefined1 *_Src;
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_58 [32];
  undefined1 local_38 [21];
  undefined1 local_23 [3];
  undefined1 *local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  lVar1 = (longlong)param_1;
  if (param_1 < 0) {
    lVar1 = -lVar1;
  }
  _Src = (undefined1 *)FUN_180158a10(local_38,lVar1);
  if (param_1 < 0) {
    _Src = _Src + -1;
    *_Src = 0x2d;
  }
  puVar2 = local_23 + (param_2[2] - (longlong)_Src);
  local_20 = _Src;
  if ((undefined1 *)param_2[3] < puVar2) {
    (**(code **)*param_2)(param_2,puVar2);
  }
  memmove((void *)(param_2[1] + param_2[2]),_Src,(size_t)(local_23 + -(longlong)_Src));
  param_2[2] = puVar2;
  return;
}

