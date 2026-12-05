
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetOwnerProcedureRunningParam(longlong param_1,longlong param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x1360b0  130  VM_M_GetOwnerProcedureRunningParam */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if ((param_1 == 0) || (param_2 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_48 = 0x568;
      local_40 = (undefined8 *)param_1;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetOwnerProcedureRunningParam(hModule=0x%x)",
                    "VM_M_GetOwnerProcedureRunningParam");
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar2 = FUN_180129a00();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_48 = 0x56c;
      local_40 = puVar4;
      FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_GetOwnerProcedureRunningParam");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  return uVar2;
}

