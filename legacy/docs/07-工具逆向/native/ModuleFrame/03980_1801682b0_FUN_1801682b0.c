
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 *
FUN_1801682b0(longlong *param_1,undefined1 *param_2,undefined8 param_3,undefined4 param_4)

{
  undefined8 uVar1;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_48 = 0;
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  uVar1 = (**(code **)(*param_1 + 0x18))(param_1,param_3,param_4,&local_38);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006470(param_2,uVar1,0,0xffffffffffffffff);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(uStack_37,local_38));
  }
  return param_2;
}

