
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetGroupIOReportMode(undefined4 param_1,longlong param_2,int param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  int local_58;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13ff50  200  VM_M_SetGroupIOReportMode */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if ((param_3 < 1) || (param_2 != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_1);
      local_68 = 0x5ec;
      local_58 = param_3;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetGroupIOReportMode(nGroupId=%d, nSize=%d)",
                    "VM_M_SetGroupIOReportMode");
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180046350();
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_68 = 0x5f0;
      local_60 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetGroupIOReportMode");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  else {
    uVar2 = 0xe0000001;
  }
  return uVar2;
}

