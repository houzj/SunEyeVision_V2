
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetGroupIOReportMode(undefined4 param_1,longlong param_2,int param_3,undefined8 param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_98 [32];
  undefined8 local_78;
  undefined8 *local_70;
  int local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x140080  101  VM_M_GetGroupIOReportMode */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((param_3 < 1) || (param_2 != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = CONCAT44(local_78._4_4_,0x5fc);
      local_68 = param_3;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_GetGroupIOReportMode(nGroupId=%d, nSize=%d)",
                    "VM_M_GetGroupIOReportMode");
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_78 = param_4;
    uVar2 = FUN_180046700();
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_58,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,0x600);
      local_70 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetGroupIOReportMode");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  else {
    uVar2 = 0xe0000001;
  }
  return uVar2;
}

