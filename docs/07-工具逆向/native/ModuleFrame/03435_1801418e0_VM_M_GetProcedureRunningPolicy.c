
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_GetProcedureRunningPolicy(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x1418e0  134  VM_M_GetProcedureRunningPolicy */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (param_1 == 0) {
    return -0x1fffffff;
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0x71f;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_GetProcedureRunningPolicy()",
                  "VM_M_GetProcedureRunningPolicy");
  }
  if ((DAT_1802b3df8 & 1) == 0) {
    DAT_1802b3df8 = DAT_1802b3df8 | 1;
    FUN_1800eca40();
    atexit(FUN_180203140);
  }
  iVar2 = FUN_1800ecec0(&DAT_1802b3e00,param_1);
  if (iVar2 == 0) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      local_40 = (undefined8 *)FUN_180107a70(local_38,param_1);
      if (0xf < (ulonglong)local_40[3]) {
        local_40 = (undefined8 *)*local_40;
      }
      uVar3 = FUN_18001db50();
      local_48 = 0x725;
      FUN_180015b40(uVar3,2,"[%s@%d] %s","VM_M_GetProcedureRunningPolicy");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,iVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0x728;
    local_40 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetProcedureRunningPolicy");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return iVar2;
}

