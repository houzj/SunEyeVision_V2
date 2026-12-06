
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetModuleNodeState(undefined4 param_1)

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
  
                    /* 0x13a3d0  117  VM_M_GetModuleNodeState */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_40 = (undefined8 *)CONCAT44(local_40._4_4_,param_1);
    local_48 = 0x21f;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetModuleNodeState(moduleId=%d)","VM_M_GetModuleNodeState");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_180040c30();
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0x223;
    local_40 = puVar4;
    FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_GetModuleNodeState");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

