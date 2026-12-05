
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_1801b2f70(longlong param_1,longlong *param_2,undefined8 param_3,undefined4 param_4)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined1 auStack_98 [32];
  longlong local_78 [2];
  undefined4 uStack_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_30;
  
  local_60 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78[0] = CONCAT44(local_78[0]._4_4_,param_4);
  lVar2 = FUN_1801b1ee0(local_58,param_3,local_78);
  local_78[1] = 0;
  uStack_68 = 0;
  lVar3 = FUN_1801b35a0(param_1 + 0x20,lVar2);
  if (((lVar3 == *(longlong *)(param_1 + 0x20)) ||
      (iVar1 = FUN_180020a60(lVar2,lVar3 + 0x20), iVar1 < 0)) ||
     ((iVar1 = FUN_180020a60(lVar3 + 0x20,lVar2), local_78[0] = lVar3, -1 < iVar1 &&
      (*(int *)(lVar2 + 0x20) < *(int *)(lVar3 + 0x40))))) {
    local_78[0] = *(longlong *)(param_1 + 0x20);
  }
  if (local_78[0] == *(longlong *)(param_1 + 0x20)) {
    plVar4 = local_78 + 1;
  }
  else {
    plVar4 = (longlong *)(local_78[0] + 0x48);
  }
  lVar2 = plVar4[1];
  *param_2 = *plVar4;
  param_2[1] = lVar2;
  if (0xf < local_40) {
    operator_delete(local_58[0]);
  }
  return param_2;
}

