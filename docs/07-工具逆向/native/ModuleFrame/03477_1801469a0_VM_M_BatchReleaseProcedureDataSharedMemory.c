
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_BatchReleaseProcedureDataSharedMemory(void)

{
  char cVar1;
  undefined1 uVar2;
  undefined8 uVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x1469a0  38  VM_M_BatchReleaseProcedureDataSharedMemory */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0xa7d;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_BatchReleaseProcedureDataSharedMemory()",
                  "VM_M_BatchReleaseProcedureDataSharedMemory");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_1800587e0();
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0xa81;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_BatchReleaseProcedureDataSharedMemory");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

