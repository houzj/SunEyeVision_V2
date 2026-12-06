
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetDouble(longlong param_1,longlong param_2,undefined4 param_3,longlong param_4,
              longlong param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  longlong local_78;
  longlong local_70;
  undefined4 local_68;
  undefined8 *local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x1306d0  89  VM_M_GetDouble */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) || (param_5 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    uVar3 = FUN_18008e7b0();
    local_70 = param_5;
    local_78 = param_4;
    uVar2 = FUN_180120aa0(uVar3,param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_60 = (undefined8 *)FUN_18008f870(local_58,uVar2);
      if (0xf < (ulonglong)local_60[3]) {
        local_60 = (undefined8 *)*local_60;
      }
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,0xa0);
      local_70 = param_2;
      local_68 = param_3;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetDouble(szName=%s, nIndex=%d) return code: %s",
                    "VM_M_GetDouble");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  return uVar2;
}

