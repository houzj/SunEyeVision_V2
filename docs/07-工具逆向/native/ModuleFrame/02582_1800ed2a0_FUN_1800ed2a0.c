
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800ed2a0(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_8f48 [32];
  undefined4 uStack_8f28;
  undefined4 uStack_8f24;
  undefined4 uStack_8f20;
  uint uStack_8f1c;
  undefined1 auStack_8f18 [36608];
  ulonglong uStack_18;
  undefined8 uStack_10;
  
  if (*(int *)(param_1 + 0x10) != 2) {
    return;
  }
  uStack_10 = 0x1800ee000;
  uStack_18 = DAT_1802a6230 ^ (ulonglong)auStack_8f48;
  if (*(int *)(param_1 + 0x10) == 2) {
    memset(&uStack_8f28,0,0x8f0c);
    uStack_8f1c = Concurrency::details::_GetConcurrency();
    uStack_8f28 = 2;
    uStack_8f24 = 1;
    lVar1 = (longlong)(int)uStack_8f1c;
    if (0 < (int)uStack_8f1c) {
      puVar2 = auStack_8f18;
      for (; lVar1 != 0; lVar1 = lVar1 + -1) {
        *puVar2 = 1;
        puVar2 = puVar2 + 1;
      }
    }
    uStack_8f20 = param_2;
    FUN_1800ecaf0(param_1,&uStack_8f28);
  }
  return;
}

