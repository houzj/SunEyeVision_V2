
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801b0860(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined1 auStack_98 [32];
  undefined1 local_78;
  undefined1 local_68 [8];
  undefined1 local_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  undefined4 local_30;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  ulonglong local_18;
  
  local_58 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  FUN_180006470(&local_50,param_2,0,0xffffffffffffffff);
  local_30 = *(undefined4 *)(param_2 + 0x20);
  local_28 = *param_3;
  uStack_24 = param_3[1];
  uStack_20 = param_3[2];
  uStack_1c = param_3[3];
  local_78 = DAT_1802b1659;
  FUN_1801b16c0(param_1,local_68,0,&local_50);
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  return local_60;
}

