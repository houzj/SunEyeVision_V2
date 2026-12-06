
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_BatchRunModuleSelf(longlong param_1,int param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  int local_58;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13c850  39  VM_M_BatchRunModuleSelf */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_2);
    local_68 = 0x394;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_BatchRunModuleSelf, nModuleNum = [%d]",
                  "VM_M_BatchRunModuleSelf");
  }
  if ((param_1 == 0) || (param_2 < 1)) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_68 = 0x398;
      local_60 = (undefined8 *)param_1;
      local_58 = param_2;
      FUN_180015b40(uVar3,4,"[%s@%d] VM_M_BatchRunModuleSelf pModuleIds = [%p] || nModuleNum = [%d]"
                    ,"VM_M_BatchRunModuleSelf");
    }
    uVar2 = 0xe0000001;
  }
  else {
    lVar5 = 0;
    if (0 < param_2) {
      do {
        cVar1 = FUN_18001dbc0(2);
        if (cVar1 != '\0') {
          uVar3 = FUN_18001db50();
          local_60 = (undefined8 *)CONCAT44(local_60._4_4_,*(undefined4 *)(param_1 + lVar5 * 4));
          local_68 = 0x39e;
          FUN_180015b40(uVar3,2,"[%s@%d]     %d","VM_M_BatchRunModuleSelf");
        }
        lVar5 = lVar5 + 1;
      } while (lVar5 < param_2);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_1800442e0(&DAT_1802b22d0,param_1,param_2);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_68 = 0x3a3;
      local_60 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_BatchRunModuleSelf");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

