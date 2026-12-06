
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_RelaseSharedMemory(longlong param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  longlong local_50;
  undefined8 *local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x144960  158  VM_M_RelaseSharedMemory */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_1 == 0) {
    return 0xe0000001;
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_180067e30(&DAT_1802b22d0,param_1);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    local_48 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)local_48[3]) {
      local_48 = (undefined8 *)*local_48;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0x915;
    local_50 = param_1;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_RelaseSharedMemory(mem=%s) return code: %s",
                  "VM_M_RelaseSharedMemory");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

