
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetModuleNodeInfoEx(undefined4 param_1,longlong param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined4 local_50;
  undefined8 *local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x142530  116  VM_M_GetModuleNodeInfoEx */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  if (param_2 == 0) {
    uVar2 = 0xe0000001;
  }
  else {
    uVar2 = FUN_180058670(param_1,param_2);
  }
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    local_48 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)local_48[3]) {
      local_48 = (undefined8 *)*local_48;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0x7ad;
    local_50 = param_1;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetModuleNodeInfoEx(nModuleId=%d) return code: %s",
                  "VM_M_GetModuleNodeInfoEx");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

