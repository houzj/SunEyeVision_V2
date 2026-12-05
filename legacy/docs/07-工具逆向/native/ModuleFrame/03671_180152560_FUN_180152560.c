
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180152560(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined1 auStack_b8 [32];
  longlong local_98;
  longlong local_88;
  undefined8 local_78;
  ulonglong local_28;
  
  local_78 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  plVar1 = *(longlong **)(param_1 + 0x30);
  local_98 = param_1;
  local_88 = param_2;
  for (plVar2 = *(longlong **)(param_1 + 0x28); plVar2 != plVar1; plVar2 = plVar2 + 2) {
    if (*(int *)(*plVar2 + 8) <= *(int *)(param_2 + 0x10)) {
      (**(code **)(*(longlong *)*plVar2 + 8))((longlong *)*plVar2,param_2);
    }
  }
  if ((*(int *)(param_1 + 0x44) <= *(int *)(param_2 + 0x10)) && (*(int *)(param_2 + 0x10) != 6)) {
    FUN_180152620(param_1);
  }
  return;
}

