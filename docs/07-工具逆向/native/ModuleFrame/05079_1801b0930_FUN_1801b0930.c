
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801b0930(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  undefined1 auStack_88 [32];
  undefined1 local_68;
  undefined1 local_58 [8];
  undefined1 local_50;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  undefined4 local_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  ulonglong local_10;
  
  local_48 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_28 = 0xf;
  local_30 = 0;
  local_40 = 0;
  FUN_180006470(&local_40,param_2,0,0xffffffffffffffff);
  local_20 = *param_3;
  uStack_1c = param_3[1];
  uStack_18 = param_3[2];
  uStack_14 = param_3[3];
  local_68 = DAT_1802b1659;
  FUN_1801b1a20(param_1,local_58,0,&local_40);
  if (0xf < local_28) {
    operator_delete((void *)CONCAT71(uStack_3f,local_40));
  }
  return local_50;
}

