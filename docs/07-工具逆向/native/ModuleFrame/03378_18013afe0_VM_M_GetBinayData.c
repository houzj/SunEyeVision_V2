
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetBinayData(undefined4 param_1,longlong param_2,undefined8 param_3,int param_4,
                 undefined4 *param_5)

{
  undefined4 uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 auStack_98 [32];
  int local_78;
  undefined8 *local_70;
  longlong local_68;
  int local_60;
  undefined4 local_58 [2];
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
                    /* 0x13afe0  80  VM_M_GetBinayData */
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((param_2 == 0) || (param_4 < 0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_68 = CONCAT44(local_68._4_4_,param_4);
      local_78 = 0x2b5;
      local_70 = (undefined8 *)param_2;
      FUN_180015b40(uVar4,4,"[%s@%d] pszName = %p, nDataBuffLen = %d","VM_M_GetBinayData");
    }
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x2b9;
      local_68 = param_2;
      local_60 = param_4;
      FUN_180015b40(uVar4,1,"[%s@%d] VM_M_GetBinayData(moduleId=%d, name=%s, bufferLen=%d)",
                    "VM_M_GetBinayData");
    }
    local_58[0] = 0;
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_70 = (undefined8 *)local_58;
    local_78 = param_4;
    uVar3 = FUN_1800434c0(&DAT_1802b22d0,param_1,param_2,param_3);
    uVar1 = local_58[0];
    if (param_5 != (undefined4 *)0x0) {
      *param_5 = local_58[0];
    }
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,uVar1);
      local_78 = 0x2c3;
      FUN_180015b40(uVar4,1,"[%s@%d] Real data len: %d","VM_M_GetBinayData");
    }
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(local_50,uVar3);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar4 = FUN_18001db50();
      local_78 = 0x2c4;
      local_70 = puVar5;
      FUN_180015b40(uVar4,1,"[%s@%d] return code: %s","VM_M_GetBinayData");
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  return uVar3;
}

