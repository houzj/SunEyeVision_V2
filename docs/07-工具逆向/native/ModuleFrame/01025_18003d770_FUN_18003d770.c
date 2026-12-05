
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18003d770(undefined8 param_1)

{
  int iVar1;
  undefined8 *puVar2;
  undefined1 auStack_98 [32];
  undefined2 local_78 [8];
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  FUN_18003cf70(local_50,param_1);
  local_60 = 7;
  local_68 = 0;
  local_78[0] = 0;
  FUN_18003efa0(local_78,local_50,0,0xffffffffffffffff);
  puVar2 = (undefined8 *)FUN_1800dabb0(local_30,local_78,1);
  if (0xf < (ulonglong)puVar2[3]) {
    puVar2 = (undefined8 *)*puVar2;
  }
  iVar1 = FUN_1800daa40(puVar2);
  if (0xf < local_18) {
    operator_delete(local_30[0]);
  }
  if (iVar1 == -1) {
    _errno();
  }
  if (7 < local_38) {
    operator_delete(local_50[0]);
  }
  return;
}

