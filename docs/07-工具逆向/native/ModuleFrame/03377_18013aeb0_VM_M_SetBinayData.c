
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_SetBinayData(undefined4 param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  undefined8 local_68;
  undefined4 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x13aeb0  180  VM_M_SetBinayData */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
    local_78 = 0x2a7;
    local_68 = param_2;
    local_60 = param_4;
    FUN_180015b40(uVar3,1,"[%s@%d] VM_M_SetBinayData(moduleId=%d, name=%s, dataLen=%d)",
                  "VM_M_SetBinayData");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  local_78 = param_4;
  uVar2 = FUN_180043110(&DAT_1802b22d0,param_1,param_2,param_3);
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_58,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_78 = 0x2ab;
    local_70 = puVar4;
    FUN_180015b40(uVar3,1,"[%s@%d] return code: %s","VM_M_SetBinayData");
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  return uVar2;
}

