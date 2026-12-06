
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SelectModuleResult(longlong param_1,int param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  undefined4 local_58;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x144a70  178  VM_M_SelectModuleResult */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if ((param_1 == 0) || (param_2 < 1)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_68 = 0x922;
      FUN_180015b40(uVar3,1,"[%s@%d] VM_M_SelectModuleResult()","VM_M_SelectModuleResult");
    }
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_68 = 0x923;
      FUN_180015b40(uVar3,1,"[%s@%d] Selected module id:","VM_M_SelectModuleResult");
    }
    uVar5 = 0;
    uVar6 = uVar5;
    if (0 < param_2) {
      do {
        cVar1 = FUN_18001dbc0(1);
        if (cVar1 != '\0') {
          uVar3 = FUN_18001db50();
          local_58 = *(undefined4 *)(param_1 + uVar5 * 8);
          local_60 = (undefined8 *)CONCAT44(local_60._4_4_,(int)uVar6);
          local_68 = 0x926;
          FUN_180015b40(uVar3,1,"[%s@%d] [%d]-->%d","VM_M_SelectModuleResult");
        }
        uVar5 = uVar5 + 1;
        uVar6 = (ulonglong)((int)uVar6 + 1);
      } while ((longlong)uVar5 < (longlong)param_2);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar3 = FUN_18008ec00();
    uVar2 = FUN_1800ec8f0(uVar3,param_1,param_2);
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_68 = 0x92b;
      local_60 = puVar4;
      FUN_180015b40(uVar3,1,"[%s@%d] return code: %s","VM_M_SelectModuleResult");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

