
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_RunProcedureOnceEx(undefined4 param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13c360  175  VM_M_RunProcedureOnceEx */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
    local_58 = 0x362;
    FUN_180015b40(uVar3,2,"[%s@%d] [Run once]VM_M_RunProcedureOnceEx(procedureId=%d)",
                  "VM_M_RunProcedureOnceEx");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_180043920(&DAT_1802b22d0,param_1,param_2,param_3);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0x366;
    local_50 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_RunProcedureOnceEx");
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  return uVar2;
}

