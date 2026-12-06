
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801496f0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 local_70;
  undefined2 local_68;
  undefined6 uStack_66;
  undefined8 local_58;
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_70 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78 = 0;
  lVar1 = FUN_1800937b0(param_2,0x2e);
  if ((lVar1 - 1U < 0xfffffffffffffffe) && (lVar1 != *(longlong *)(param_2 + 0x10) + -1)) {
    uVar2 = FUN_1800937b0(param_2,0x5c);
    if ((uVar2 == 0xffffffffffffffff) || (uVar2 < lVar1 - 1U)) {
      uVar3 = FUN_18003ee80(param_2,local_48,lVar1,0xffffffffffffffff);
      uVar4 = FUN_18003ee80(param_2,&local_68,0,lVar1);
      FUN_180149690(param_1,uVar4,uVar3);
      if (7 < local_50) {
        operator_delete((void *)CONCAT62(uStack_66,local_68));
      }
      local_50 = 7;
      local_58 = 0;
      local_68 = 0;
      if (local_30 < 8) {
        return param_1;
      }
      goto LAB_18014983f;
    }
    local_50 = 7;
    local_58 = 0;
    local_68 = 0;
    FUN_180149610(param_1,param_2,&local_68);
  }
  else {
    local_50 = 7;
    local_58 = 0;
    local_68 = 0;
    FUN_180149610(param_1,param_2,&local_68);
  }
  if (local_50 < 8) {
    return param_1;
  }
  local_48[0] = (void *)CONCAT62(uStack_66,local_68);
LAB_18014983f:
  operator_delete(local_48[0]);
  return param_1;
}

