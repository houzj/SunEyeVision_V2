
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800a4bd0(longlong param_1)

{
  ulonglong uVar1;
  undefined1 auStack_78 [48];
  undefined4 local_48;
  undefined8 local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_48 = 0;
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  FUN_180006300(&local_38,"input",5);
  uVar1 = FUN_1800a4c60(param_1,param_1 + 0x170,&local_38);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(uStack_37,local_38));
    uVar1 = uVar1 & 0xffffffff;
  }
  return uVar1;
}

