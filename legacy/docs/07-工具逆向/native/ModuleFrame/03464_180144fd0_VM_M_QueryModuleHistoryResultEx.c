
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_QueryModuleHistoryResultEx(undefined4 param_1,undefined4 *param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  undefined4 local_58;
  undefined4 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x144fd0  156  VM_M_QueryModuleHistoryResultEx */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (DAT_1802b229e == '\0') {
    if ((param_2 == (undefined4 *)0x0) || (param_3 == 0)) {
      uVar2 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_50 = param_2[1];
        local_58 = *param_2;
        local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_1);
        local_68 = 0x964;
        FUN_180015b40(uVar3,2,
                      "[%s@%d] VM_M_QueryModuleHistoryResult(nModuleId=%d, index=%d, requestNum=%d)"
                      ,"VM_M_QueryModuleHistoryResultEx");
      }
      FUN_18008e6b0();
      uVar3 = FUN_18008e7e0(0);
      uVar2 = FUN_1800ce290(uVar3,param_1,param_2,param_3);
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_68 = 0x968;
        local_60 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_QueryModuleHistoryResultEx");
        if (0xf < local_30) {
          operator_delete(local_48[0]);
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_68 = 0x95d;
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_QueryModuleHistoryResultEx");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

