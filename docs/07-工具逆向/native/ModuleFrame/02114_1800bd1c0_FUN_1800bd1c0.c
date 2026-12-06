
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800bd1c0(longlong param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
  local_18 = 0xf;
  local_20 = 0;
  local_30 = 0;
  FUN_180006300(&local_30,param_2,0x110);
  puVar1 = *(undefined1 **)(param_1 + 0x28);
  if (puVar1 == DAT_1802b15e8) {
    FUN_180001ac0(param_1 + 0x28,&local_30);
  }
  else if (puVar1 != &local_30) {
    FUN_180006470(puVar1,&local_30,0,0xffffffffffffffff);
  }
  if (0xf < local_18) {
    operator_delete((void *)CONCAT71(uStack_2f,local_30));
  }
  return;
}

