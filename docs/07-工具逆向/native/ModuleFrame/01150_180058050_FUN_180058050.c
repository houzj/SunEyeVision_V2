
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_180058050(undefined8 param_1,undefined8 param_2)

{
  undefined1 uVar1;
  undefined8 *puVar2;
  undefined1 auStack_78 [32];
  undefined2 local_58 [8];
  undefined8 local_48;
  undefined8 local_40;
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_40 = 7;
  local_48 = 0;
  local_58[0] = 0;
  FUN_18003efa0(local_58,param_2,0,0xffffffffffffffff);
  puVar2 = (undefined8 *)FUN_1800dabb0(local_30,local_58,1);
  if (0xf < (ulonglong)puVar2[3]) {
    puVar2 = (undefined8 *)*puVar2;
  }
  uVar1 = FUN_1800dac60(puVar2);
  if (0xf < local_18) {
    operator_delete(local_30[0]);
  }
  return uVar1;
}

