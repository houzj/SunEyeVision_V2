
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetModuleNodeState(undefined4 param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  int local_58;
  int local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13a290  215  VM_M_SetModuleNodeState */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (param_2 == (char *)0x0) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      cVar2 = param_2[1];
      cVar1 = *param_2;
      uVar4 = FUN_18001db50();
      local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_1);
      local_68 = 0x213;
      local_58 = (int)cVar1;
      local_50 = (int)cVar2;
      FUN_180015b40(uVar4,2,"[%s@%d] VM_M_SetModuleNodeState(moduleId=%d, enable=%d, uploadRst=%d)",
                    "VM_M_SetModuleNodeState");
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar3 = FUN_1800405f0();
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(local_48,uVar3);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar4 = FUN_18001db50();
      local_68 = 0x217;
      local_60 = puVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_SetModuleNodeState");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar3;
}

