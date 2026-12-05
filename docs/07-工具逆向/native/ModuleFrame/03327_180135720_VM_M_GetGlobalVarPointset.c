
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_GetGlobalVarPointset
              (longlong param_1,undefined4 param_2,longlong param_3,undefined4 param_4,
              longlong param_5,longlong param_6,longlong param_7)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  longlong local_90;
  longlong local_88;
  longlong local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x135720  99  VM_M_GetGlobalVarPointset */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((((param_1 == 0) || (param_3 == 0)) || (param_5 == 0)) || ((param_6 == 0 || (param_7 == 0))))
  {
    iVar2 = -0x1fffffff;
  }
  else {
    FUN_18008e7b0();
    local_80 = param_7;
    local_88 = param_6;
    local_90 = param_5;
    local_98 = param_4;
    iVar2 = FUN_180127ee0();
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_68,0);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_80 = CONCAT44(local_80._4_4_,param_2);
      local_88 = CONCAT44(local_88._4_4_,param_4);
      local_98 = 0x4da;
      local_90 = param_3;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_GetGlobalVarPointset(szName=%s, nIndex=%d, nSrcModuleId=%d) return code: %s"
                    ,"VM_M_GetGlobalVarPointset");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_68,iVar2);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_80 = CONCAT44(local_80._4_4_,param_2);
      local_88 = CONCAT44(local_88._4_4_,param_4);
      local_98 = 0x4d6;
      local_90 = param_3;
      FUN_180015b40(uVar3,4,
                    "[%s@%d] VM_M_GetGlobalVarPointset(szName=%s, nIndex=%d, nSrcModuleId=%d) return code: %s"
                    ,"VM_M_GetGlobalVarPointset");
    }
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return iVar2;
}

