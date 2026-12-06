
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_GetGlobalVarString
              (longlong param_1,longlong param_2,undefined4 param_3,undefined8 param_4,
              undefined4 param_5,undefined4 *param_6,undefined4 *param_7)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined4 *local_90;
  undefined4 *local_88;
  undefined4 local_80;
  undefined8 *local_78;
  undefined4 local_68;
  undefined4 local_64;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x135370  100  VM_M_GetGlobalVarString */
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_7 == (undefined4 *)0x0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    local_64 = 0;
    local_68 = 0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_88 = &local_68;
    local_90 = &local_64;
    local_98 = param_5;
    iVar2 = FUN_180127b50(param_1,param_2,param_3,param_4);
    if (param_6 != (undefined4 *)0x0) {
      *param_6 = local_64;
    }
    *param_7 = local_68;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_60,0);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_80 = param_5;
      local_88 = (undefined4 *)CONCAT44(local_88._4_4_,param_3);
      local_98 = 0x4ab;
      local_90 = (undefined4 *)param_2;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_GetGlobalVarString(szName=%s, nIndex=%d, nBuffLen=%d) return code: %s"
                    ,"VM_M_GetGlobalVarString");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_60,iVar2);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_80 = param_5;
      local_88 = (undefined4 *)CONCAT44(local_88._4_4_,param_3);
      local_98 = 0x4a7;
      local_90 = (undefined4 *)param_2;
      FUN_180015b40(uVar3,4,
                    "[%s@%d] VM_M_GetGlobalVarString(szName=%s, nIndex=%d, nBuffLen=%d) return code: %s"
                    ,"VM_M_GetGlobalVarString");
    }
    if (0xf < local_48) {
      operator_delete(local_60[0]);
    }
  }
  return iVar2;
}

