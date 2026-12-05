
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetOutputPointset
          (longlong param_1,longlong param_2,undefined4 param_3,longlong param_4,undefined8 param_5,
          longlong param_6)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  longlong local_88;
  longlong local_80;
  longlong local_78;
  undefined8 *local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x136b60  128  VM_M_GetOutputPointset */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) || (param_6 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    FUN_18008e7b0();
    local_78 = param_6;
    local_80 = param_5;
    local_88 = param_4;
    uVar2 = FUN_18012b440();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_70 = (undefined8 *)FUN_18008f870(local_68,uVar2);
      if (0xf < (ulonglong)local_70[3]) {
        local_70 = (undefined8 *)*local_70;
      }
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,param_3);
      local_88 = CONCAT44(local_88._4_4_,0x5f8);
      local_80 = param_2;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetOutputPointset(szName=%s, nIndex=%d) return code: %s",
                    "VM_M_GetOutputPointset");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  return uVar2;
}

