
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetInputState(undefined4 param_1,undefined8 *param_2,int param_3,longlong param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined4 local_80;
  undefined8 local_78;
  int local_70;
  undefined8 *local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x143460  105  VM_M_GetInputState */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (DAT_1802b229e == '\0') {
    if (((param_2 == (undefined8 *)0x0) || (param_4 == 0)) || (param_3 < 1)) {
      uVar2 = 0xe0000001;
    }
    else {
      FUN_18008e7b0();
      local_88 = param_4;
      uVar2 = FUN_18012d620();
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        local_68 = (undefined8 *)FUN_18008f870(local_58,uVar2);
        if (0xf < (ulonglong)local_68[3]) {
          local_68 = (undefined8 *)*local_68;
        }
        uVar3 = FUN_18001db50();
        local_78 = *param_2;
        local_88 = CONCAT44(local_88._4_4_,0x867);
        local_80 = param_1;
        local_70 = param_3;
        FUN_180015b40(uVar3,2,
                      "[%s@%d] VM_M_GetInputState(id=%d, name=%s ..., size=%d) return code: %s",
                      "VM_M_GetInputState");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x85e);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_GetInputState");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

