
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_SelectNoneModuleResult(void)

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
  
                    /* 0x144d40  179  VM_M_SelectNoneModuleResult */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    local_48 = 0x93f;
    FUN_180015b40(uVar2,1,"[%s@%d] VM_M_SelectNoneModuleResult()","VM_M_SelectNoneModuleResult");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  lVar3 = FUN_18008ec00();
  FUN_1801e5810(lVar3 + 0x18);
  FUN_180070280(lVar3 + 8);
  *(undefined1 *)(lVar3 + 2) = 1;
  FUN_1801e5770(lVar3 + 0x18);
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar2 = FUN_18001db50();
    local_48 = 0x943;
    FUN_180015b40(uVar2,1,"[%s@%d] return code: %s","VM_M_SelectNoneModuleResult");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

