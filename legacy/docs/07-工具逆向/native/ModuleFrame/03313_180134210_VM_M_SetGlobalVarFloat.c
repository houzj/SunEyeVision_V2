
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_SetGlobalVarFloat(longlong param_1,longlong param_2,undefined4 param_3,float param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  float local_98;
  longlong local_90;
  undefined4 local_88;
  double local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x134210  193  VM_M_SetGlobalVarFloat */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((param_1 == 0) || (param_2 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_98 = param_4;
    iVar2 = FUN_180126b60();
    local_90 = param_2;
    local_88 = param_3;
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
      local_98 = 1.31862e-42;
      local_80 = (double)param_4;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_SetGlobalVarFloat(szName=%s, nIndex=%d, fValue=%.3f) return code: %s"
                    ,"VM_M_SetGlobalVarFloat");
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
      local_98 = 1.31302e-42;
      local_80 = (double)param_4;
      FUN_180015b40(uVar3,4,
                    "[%s@%d] VM_M_SetGlobalVarFloat(szName=%s, nIndex=%d, fValue=%.3f) return code: %s"
                    ,"VM_M_SetGlobalVarFloat");
    }
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return iVar2;
}

