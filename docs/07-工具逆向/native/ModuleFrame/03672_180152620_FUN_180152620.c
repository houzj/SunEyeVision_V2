
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180152620(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_68 [32];
  longlong local_48;
  undefined8 local_40;
  ulonglong local_10;
  
  local_40 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  local_48 = param_1;
  for (puVar2 = *(undefined8 **)(param_1 + 0x28); puVar2 != puVar1; puVar2 = puVar2 + 2) {
    (**(code **)(*(longlong *)*puVar2 + 0x10))();
  }
  return;
}

