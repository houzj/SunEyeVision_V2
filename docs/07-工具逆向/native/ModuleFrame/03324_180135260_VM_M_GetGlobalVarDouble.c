
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetGlobalVarDouble
          (longlong param_1,longlong param_2,undefined4 param_3,undefined8 *param_4,longlong param_5
          )

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined8 *local_88;
  longlong local_80;
  undefined4 local_78;
  undefined8 local_70;
  undefined8 *local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x135260  95  VM_M_GetGlobalVarDouble */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == (undefined8 *)0x0)) || (param_5 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    uVar3 = FUN_18008e7b0();
    local_80 = param_5;
    local_88 = param_4;
    uVar2 = FUN_180127570(uVar3,param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_68 = (undefined8 *)FUN_18008f870(local_58,uVar2);
      if (0xf < (ulonglong)local_68[3]) {
        local_68 = (undefined8 *)*local_68;
      }
      uVar3 = FUN_18001db50();
      local_70 = *param_4;
      local_88 = (undefined8 *)CONCAT44(local_88._4_4_,0x489);
      local_80 = param_2;
      local_78 = param_3;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_GetGlobalVarDouble(szName=%s, nIndex=%d, value=%.15f) return code: %s"
                    ,"VM_M_GetGlobalVarDouble");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  return uVar2;
}

