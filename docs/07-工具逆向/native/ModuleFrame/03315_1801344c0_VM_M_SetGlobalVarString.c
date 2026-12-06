
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_SetGlobalVarString(longlong param_1,longlong param_2,undefined4 param_3,longlong param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  longlong local_88;
  longlong local_80;
  undefined4 local_78;
  longlong local_70;
  undefined8 *local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x1344c0  198  VM_M_SetGlobalVarString */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_88 = param_4;
    iVar2 = FUN_180126dd0();
    local_80 = param_2;
    local_78 = param_3;
    local_70 = param_4;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      local_68 = (undefined8 *)FUN_18008f870(local_58,0);
      if (0xf < (ulonglong)local_68[3]) {
        local_68 = (undefined8 *)*local_68;
      }
      uVar3 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x3cf);
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_SetGlobalVarString(szName=%s, nIndex=%d, value=%s) return code: %s"
                    ,"VM_M_SetGlobalVarString");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      local_68 = (undefined8 *)FUN_18008f870(local_58,iVar2);
      if (0xf < (ulonglong)local_68[3]) {
        local_68 = (undefined8 *)*local_68;
      }
      uVar3 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x3cb);
      FUN_180015b40(uVar3,4,
                    "[%s@%d] VM_M_SetGlobalVarString(szName=%s, nIndex=%d, value=%s) return code: %s"
                    ,"VM_M_SetGlobalVarString");
    }
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  return iVar2;
}

