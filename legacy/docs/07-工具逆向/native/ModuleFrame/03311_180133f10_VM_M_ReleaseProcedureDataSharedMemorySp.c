
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 VM_M_ReleaseProcedureDataSharedMemorySp(void)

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
  
                    /* 0x133f10  165  VM_M_ReleaseProcedureDataSharedMemorySp */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0x37f;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_ReleaseProcedureDataSharedMemorySp()",
                  "VM_M_ReleaseProcedureDataSharedMemorySp");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  if (DAT_1802b24a0 != (void *)0x0) {
    operator_delete__(DAT_1802b24a0);
    DAT_1802b24a0 = (void *)0x0;
  }
  memset(&DAT_1802b2490,0,0x108);
  FUN_18006e690(&DAT_1802b2780,*(undefined8 *)(DAT_1802b2780 + 8));
  *(longlong *)(DAT_1802b2780 + 8) = DAT_1802b2780;
  *(longlong *)DAT_1802b2780 = DAT_1802b2780;
  *(longlong *)(DAT_1802b2780 + 0x10) = DAT_1802b2780;
  _DAT_1802b2788 = 0;
  uVar2 = FUN_1800587e0();
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar3 = FUN_18001db50();
    local_48 = 899;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_ReleaseProcedureDataSharedMemorySp");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

