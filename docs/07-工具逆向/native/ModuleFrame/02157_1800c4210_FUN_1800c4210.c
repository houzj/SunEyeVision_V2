
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined2 * FUN_1800c4210(longlong param_1,undefined2 *param_2,longlong param_3)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined2 *puVar5;
  bool bVar6;
  undefined1 auStack_f8 [32];
  longlong local_d8;
  longlong local_c8;
  undefined4 local_c0;
  longlong local_b8;
  undefined8 local_b0;
  undefined2 local_a8;
  undefined6 uStack_a6;
  undefined8 local_98;
  ulonglong local_90;
  undefined2 local_88;
  undefined6 uStack_86;
  undefined8 local_78;
  ulonglong local_70;
  undefined2 local_68;
  undefined6 uStack_66;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_b0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_c0 = 0;
  local_b8 = param_1;
  iVar2 = _Mtx_lock();
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  lVar3 = *(longlong *)(param_1 + 0x50);
  local_c8 = FUN_1800ab0c0(param_1 + 0x50,param_3);
  if ((local_c8 == *(longlong *)(param_1 + 0x50)) ||
     (iVar2 = FUN_1800ab630(param_3,local_c8 + 0x20), iVar2 < 0)) {
    local_c8 = *(longlong *)(param_1 + 0x50);
  }
  if (local_c8 == lVar3) {
    local_70 = 7;
    local_78 = 0;
    local_88 = 0;
    FUN_18003f2e0(&local_88,&DAT_18021eee0,0);
    uVar4 = FUN_18008f6e0(&local_a8);
    cVar1 = FUN_1800c44b0(param_1,uVar4,param_3,&local_88);
    if (7 < local_90) {
      operator_delete((void *)CONCAT62(uStack_a6,local_a8));
    }
    bVar6 = cVar1 == '\0';
    if (bVar6) {
      local_50 = 7;
      local_58 = 0;
      local_68 = 0;
      FUN_18003f2e0(&local_68,&DAT_18021eee0,0);
      puVar5 = &local_68;
    }
    else {
      local_90 = 7;
      local_98 = 0;
      local_a8 = 0;
      FUN_18003efa0(&local_a8,&local_88,0,0xffffffffffffffff);
      puVar5 = &local_a8;
    }
    *(undefined8 *)(param_2 + 0xc) = 7;
    *(undefined8 *)(param_2 + 8) = 0;
    *param_2 = 0;
    FUN_18003ee10(param_2,puVar5);
    if (bVar6) {
      if (7 < local_50) {
        operator_delete((void *)CONCAT62(uStack_66,local_68));
      }
      local_50 = 7;
      local_58 = 0;
      local_68 = 0;
    }
    if (!bVar6) {
      if (7 < local_90) {
        operator_delete((void *)CONCAT62(uStack_a6,local_a8));
      }
      local_90 = 7;
      local_98 = 0;
      local_a8 = 0;
    }
    if (7 < local_70) {
      operator_delete((void *)CONCAT62(uStack_86,local_88));
    }
    local_70 = 7;
    local_78 = 0;
    local_88 = 0;
  }
  else {
    lVar3 = FUN_1800ab0c0(param_1 + 0x50,param_3);
    if ((lVar3 == *(longlong *)(param_1 + 0x50)) ||
       (iVar2 = FUN_1800ab630(param_3,lVar3 + 0x20), iVar2 < 0)) {
      local_c8 = param_3;
      local_d8 = FUN_1800c74e0(param_1 + 0x50);
      FUN_1800c7580(param_1 + 0x50,&local_c8,lVar3,local_d8 + 0x20);
      lVar3 = local_c8;
    }
    *(undefined8 *)(param_2 + 0xc) = 7;
    *(undefined8 *)(param_2 + 8) = 0;
    *param_2 = 0;
    FUN_18003efa0(param_2,lVar3 + 0x40,0,0xffffffffffffffff);
  }
  iVar2 = _Mtx_unlock(param_1);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  return param_2;
}

