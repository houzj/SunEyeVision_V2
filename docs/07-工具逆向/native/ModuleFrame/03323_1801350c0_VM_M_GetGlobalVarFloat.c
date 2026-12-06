
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_GetGlobalVarFloat
              (longlong param_1,longlong param_2,undefined4 param_3,float *param_4,longlong param_5)

{
  float fVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStack_b8 [32];
  float *local_98;
  longlong local_90;
  undefined4 local_88;
  double local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x1350c0  96  VM_M_GetGlobalVarFloat */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == (float *)0x0)) || (param_5 == 0)) {
    iVar3 = -0x1fffffff;
  }
  else {
    FUN_18008e7b0();
    local_90 = param_5;
    local_98 = param_4;
    iVar3 = FUN_1801279d0();
    local_88 = param_3;
    if (iVar3 == 0) {
      cVar2 = FUN_18001dbc0(0);
      if (cVar2 == '\0') {
        return 0;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_68,0);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      fVar1 = *param_4;
      uVar4 = FUN_18001db50();
      local_98 = (float *)CONCAT44(local_98._4_4_,0x479);
      local_90 = param_2;
      local_80 = (double)fVar1;
      FUN_180015b40(uVar4,0,
                    "[%s@%d] VM_M_GetGlobalVarFloat(szName=%s, nIndex=%d, value=%f) return code: %s"
                    ,"VM_M_GetGlobalVarFloat");
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 == '\0') {
        return iVar3;
      }
      local_78 = (undefined8 *)FUN_18008f870(local_68,iVar3);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      fVar1 = *param_4;
      uVar4 = FUN_18001db50();
      local_98 = (float *)CONCAT44(local_98._4_4_,0x475);
      local_90 = param_2;
      local_80 = (double)fVar1;
      FUN_180015b40(uVar4,4,
                    "[%s@%d] VM_M_GetGlobalVarFloat(szName=%s, nIndex=%d, value=%f) return code: %s"
                    ,"VM_M_GetGlobalVarFloat");
    }
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return iVar3;
}

