
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_SelectAllModuleResult(void)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x144c40  177  VM_M_SelectAllModuleResult */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    local_48 = 0x933;
    FUN_180015b40(uVar2,1,"[%s@%d] VM_M_SelectAllModuleResult()","VM_M_SelectAllModuleResult");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  lVar3 = FUN_18008ec00();
  *(undefined1 *)(lVar3 + 2) = 0;
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar2 = FUN_18001db50();
    local_48 = 0x937;
    FUN_180015b40(uVar2,1,"[%s@%d] return code: %s","VM_M_SelectAllModuleResult");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

