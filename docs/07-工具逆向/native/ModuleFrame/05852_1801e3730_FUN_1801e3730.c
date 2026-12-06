
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801e3730(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  lVar1 = FUN_1801e37f0(param_1,&DAT_1802387a4,0xffffffffffffffff,1);
  if ((lVar1 == -1) || (lVar1 + 1 == *(longlong *)(param_1 + 0x10))) {
    uVar3 = 0;
  }
  else {
    puVar2 = (undefined8 *)FUN_18008d0b0(param_1,local_38,lVar1 + 1,0xffffffffffffffff);
    if (param_2 != puVar2) {
      if (0xf < (ulonglong)param_2[3]) {
        operator_delete((void *)*param_2);
      }
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      FUN_18001f540(param_2,puVar2);
    }
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
    uVar3 = 1;
  }
  return uVar3;
}

