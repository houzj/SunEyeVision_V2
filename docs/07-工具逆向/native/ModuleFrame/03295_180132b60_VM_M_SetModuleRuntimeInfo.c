
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetModuleRuntimeInfo(void)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x132b60  218  VM_M_SetModuleRuntimeInfo */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0x29d;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_SetModuleRuntimeInfo(...)","VM_M_SetModuleRuntimeInfo");
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar2 = FUN_1801249d0();
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0x2a1;
    FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_SetModuleRuntimeInfo");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

