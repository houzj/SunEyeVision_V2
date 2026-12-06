
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_18008f6e0(undefined8 *param_1)

{
  undefined8 uVar1;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 local_80;
  undefined2 local_78;
  undefined6 uStack_76;
  longlong local_68;
  ulonglong local_60;
  undefined2 local_58;
  undefined6 uStack_56;
  longlong local_48;
  ulonglong local_40;
  undefined2 local_38;
  undefined6 uStack_36;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_80 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_88 = 0;
  uVar1 = FUN_18008f5e0();
  local_60 = 7;
  local_68 = 0;
  local_78 = 0;
  FUN_18003efa0(&local_78,uVar1,0,0xffffffffffffffff);
  if (local_68 == 0) {
    FUN_18008f4e0(&local_58);
    if (local_48 == 0) {
      param_1[3] = 7;
      param_1[2] = 0;
      *(undefined2 *)param_1 = 0;
      FUN_18003f2e0(param_1,&DAT_18021eee0,0);
    }
    else {
      uVar1 = FUN_18003ece0(&local_38,&local_58,&DAT_18021dc58);
      FUN_18003e9c0(param_1,uVar1,L"Module(sp)");
      if (7 < local_20) {
        operator_delete((void *)CONCAT62(uStack_36,local_38));
      }
      local_20 = 7;
      local_28 = 0;
      local_38 = 0;
    }
    if (7 < local_40) {
      operator_delete((void *)CONCAT62(uStack_56,local_58));
    }
    local_58 = 0;
    local_48 = 0;
    local_40 = 7;
    if (7 < local_60) {
      operator_delete((void *)CONCAT62(uStack_76,local_78));
    }
  }
  else {
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (local_60 < 8) {
      if (local_68 + 1 != 0) {
        memmove(param_1,&local_78,(local_68 + 1) * 2);
      }
    }
    else {
      *param_1 = CONCAT62(uStack_76,local_78);
    }
    param_1[2] = local_68;
    param_1[3] = local_60;
  }
  return param_1;
}

