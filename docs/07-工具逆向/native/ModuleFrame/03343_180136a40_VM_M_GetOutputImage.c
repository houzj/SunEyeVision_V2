
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetOutputImage(longlong param_1,longlong param_2,undefined4 param_3,longlong param_4,
                   longlong param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined8 *local_70;
  longlong local_68;
  undefined8 *local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
                    /* 0x136a40  126  VM_M_GetOutputImage */
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_4 == 0)) || (param_5 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    local_58 = 0;
    FUN_18008e7b0();
    local_70 = &local_58;
    local_68 = param_5;
    local_78 = param_4;
    uVar2 = FUN_18012b240();
    *(undefined4 *)(param_4 + 8) = (undefined4)local_58;
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_60 = (undefined8 *)FUN_18008f870(local_50,uVar2);
      if (0xf < (ulonglong)local_60[3]) {
        local_60 = (undefined8 *)*local_60;
      }
      uVar3 = FUN_18001db50();
      local_68 = CONCAT44(local_68._4_4_,param_3);
      local_78 = CONCAT44(local_78._4_4_,0x5e9);
      local_70 = (undefined8 *)param_2;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetOutputImage(szName=%s, nIndex=%d) return code: %s",
                    "VM_M_GetOutputImage");
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  return uVar2;
}

