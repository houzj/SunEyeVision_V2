
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_DelGlobalVar(longlong param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  longlong local_50;
  undefined8 *local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x135a40  64  VM_M_DelGlobalVar */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((param_1 == 0) || (param_2 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    iVar2 = FUN_180128240();
    local_50 = param_2;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      local_48 = (undefined8 *)FUN_18008f870(local_38,0);
      if (0xf < (ulonglong)local_48[3]) {
        local_48 = (undefined8 *)*local_48;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x505;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_DelGlobalVar(szName=%s) return code: %s",
                    "VM_M_DelGlobalVar");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      local_48 = (undefined8 *)FUN_18008f870(local_38,iVar2);
      if (0xf < (ulonglong)local_48[3]) {
        local_48 = (undefined8 *)*local_48;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x501;
      FUN_180015b40(uVar3,4,"[%s@%d] VM_M_DelGlobalVar(szName=%s) return code: %s",
                    "VM_M_DelGlobalVar");
    }
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return iVar2;
}

