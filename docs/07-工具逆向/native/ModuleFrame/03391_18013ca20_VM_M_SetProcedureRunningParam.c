
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetProcedureRunningParam(undefined4 param_1,undefined4 *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  undefined4 local_68;
  int local_60;
  undefined4 local_58;
  undefined8 *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13ca20  224  VM_M_SetProcedureRunningParam */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (param_2 == (undefined4 *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      local_50 = (undefined8 *)FUN_18008f870(local_48,param_2[2]);
      if (0xf < (ulonglong)local_50[3]) {
        local_50 = (undefined8 *)*local_50;
      }
      cVar1 = *(char *)((longlong)param_2 + 5);
      uVar3 = FUN_18001db50();
      local_58 = param_2[3];
      local_68 = *param_2;
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x3b1;
      local_60 = (int)cVar1;
      FUN_180015b40(uVar3,2,
                    "[%s@%d] VM_M_SetProcedureRunningParam(procedureId=%d, running interval=%d, stopWhenNG=%d, waitTime=%d, flag=%s)"
                    ,"VM_M_SetProcedureRunningParam");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180045610();
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_78 = 0x3b5;
      local_70 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetProcedureRunningParam");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

