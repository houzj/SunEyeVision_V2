
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800e03c0(longlong param_1)

{
  undefined8 uVar1;
  ulonglong uVar2;
  undefined1 auStack_68 [48];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  uVar1 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  FUN_1800cbd70(uVar1,*(undefined4 *)(param_1 + 0x50));
  local_18 = 0xf;
  local_20 = 0;
  local_30 = 0;
  FUN_180006300(&local_30,"input",5);
  uVar2 = FUN_1800e07a0(param_1,param_1 + 0x150,&local_30);
  if (0xf < local_18) {
    operator_delete((void *)CONCAT71(uStack_2f,local_30));
    uVar2 = uVar2 & 0xffffffff;
  }
  return uVar2;
}

