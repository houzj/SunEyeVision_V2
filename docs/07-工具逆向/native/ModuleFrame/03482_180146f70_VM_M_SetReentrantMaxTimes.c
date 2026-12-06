
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 VM_M_SetReentrantMaxTimes(int param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x146f70  226  VM_M_SetReentrantMaxTimes */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    local_40 = (undefined8 *)CONCAT44(local_40._4_4_,param_1);
    local_48 = 0xabc;
    FUN_180015b40(uVar2,2,"[%s@%d] VM_M_SetReentrantMaxTimes(nMaxTimes=%d)",
                  "VM_M_SetReentrantMaxTimes");
  }
  if ((DAT_1802b4158 & 1) == 0) {
    DAT_1802b4158 = DAT_1802b4158 | 1;
    FUN_1800e88e0();
    atexit(thunk_FUN_18008ef40);
  }
  if (param_1 - 1U < 0x40) {
    uVar2 = 0;
    _DAT_1802b4218 = param_1;
  }
  else {
    uVar2 = 0xe0000001;
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar3 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar3[3]) {
      puVar3 = (undefined8 *)*puVar3;
    }
    uVar4 = FUN_18001db50();
    local_48 = 0xac0;
    local_40 = puVar3;
    FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_SetReentrantMaxTimes");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

