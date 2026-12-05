
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_GetBufferNodeNum(undefined4 *param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined4 local_50;
  undefined8 *local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x147170  81  VM_M_GetBufferNodeNum */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  *param_1 = DAT_1802a6688;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    local_48 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)local_48[3]) {
      local_48 = (undefined8 *)*local_48;
    }
    uVar2 = FUN_18001db50();
    local_50 = *param_1;
    local_58 = 0xad6;
    FUN_180015b40(uVar2,2,"[%s@%d] VM_M_GetBufferNodeNum value = %d, return code: %s",
                  "VM_M_GetBufferNodeNum");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

