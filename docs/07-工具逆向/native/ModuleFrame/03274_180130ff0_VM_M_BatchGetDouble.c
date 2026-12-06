
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_BatchGetDouble(longlong param_1,longlong param_2,undefined4 param_3,longlong param_4,
                   undefined4 *param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined4 *local_80;
  undefined4 local_78;
  undefined4 local_70;
  undefined8 *local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x130ff0  31  VM_M_BatchGetDouble */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) || (param_5 == (undefined4 *)0x0)) {
    uVar2 = 0xe0000001;
  }
  else {
    FUN_18008e7b0();
    local_80 = param_5;
    local_88 = param_4;
    uVar2 = FUN_180121290();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_68 = (undefined8 *)FUN_18008f870(local_58,uVar2);
      if (0xf < (ulonglong)local_68[3]) {
        local_68 = (undefined8 *)*local_68;
      }
      uVar3 = FUN_18001db50();
      local_70 = *param_5;
      local_88 = CONCAT44(local_88._4_4_,0x12d);
      local_80 = (undefined4 *)param_2;
      local_78 = param_3;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_BatchGetDouble(szName=%s, nCount=%d, pCount=%d) return code: %s",
                    "VM_M_BatchGetDouble");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  return uVar2;
}

