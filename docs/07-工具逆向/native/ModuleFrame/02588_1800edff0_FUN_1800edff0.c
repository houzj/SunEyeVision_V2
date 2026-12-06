
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800edff0(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_8f48 [32];
  undefined4 local_8f28;
  undefined4 local_8f24;
  undefined4 local_8f20;
  uint local_8f1c;
  undefined1 local_8f18 [36608];
  ulonglong local_18;
  undefined8 uStack_10;
  
  uStack_10 = 0x1800ee000;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_8f48;
  if (*(int *)(param_1 + 0x10) == 2) {
    memset(&local_8f28,0,0x8f0c);
    local_8f1c = Concurrency::details::_GetConcurrency();
    local_8f28 = 2;
    local_8f24 = 1;
    lVar1 = (longlong)(int)local_8f1c;
    if (0 < (int)local_8f1c) {
      puVar2 = local_8f18;
      for (; lVar1 != 0; lVar1 = lVar1 + -1) {
        *puVar2 = 1;
        puVar2 = puVar2 + 1;
      }
    }
    local_8f20 = param_2;
    FUN_1800ecaf0(param_1,&local_8f28);
  }
  return;
}

