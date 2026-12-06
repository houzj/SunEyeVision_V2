
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_BatchSetGlobalVarString
              (longlong param_1,longlong param_2,longlong param_3,undefined4 param_4,
              undefined1 param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  longlong local_70;
  undefined4 local_68;
  undefined8 *local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x134dd0  44  VM_M_BatchSetGlobalVarString */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_70 = CONCAT71(local_70._1_7_,param_5);
    local_78 = param_4;
    iVar2 = FUN_180127720();
    local_68 = param_4;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      local_60 = (undefined8 *)FUN_18008f870(local_58,0);
      if (0xf < (ulonglong)local_60[3]) {
        local_60 = (undefined8 *)*local_60;
      }
      uVar3 = FUN_18001db50();
      local_78 = 0x44d;
      local_70 = param_2;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_BatchSetGlobalVarString(szName=%s, nCount=%d) return code: %s",
                    "VM_M_BatchSetGlobalVarString");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      local_60 = (undefined8 *)FUN_18008f870(local_58,iVar2);
      if (0xf < (ulonglong)local_60[3]) {
        local_60 = (undefined8 *)*local_60;
      }
      uVar3 = FUN_18001db50();
      local_78 = 0x449;
      local_70 = param_2;
      FUN_180015b40(uVar3,4,
                    "[%s@%d] VM_M_BatchSetGlobalVarString(szName=%s, nCount=%d) return code: %s",
                    "VM_M_BatchSetGlobalVarString");
    }
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  return iVar2;
}

