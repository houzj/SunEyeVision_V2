
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetModuleParamBindingList
          (undefined4 param_1,undefined4 param_2,undefined4 param_3,longlong param_4,
          undefined4 *param_5,undefined4 *param_6)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined4 *local_90;
  undefined4 *local_88;
  undefined4 local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x145e70  119  VM_M_GetModuleParamBindingList */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (DAT_1802b229e == '\0') {
    if (((param_4 == 0) || (param_5 == (undefined4 *)0x0)) || (param_6 == (undefined4 *)0x0)) {
      uVar2 = 0xe0000001;
    }
    else {
      uVar3 = FUN_18008ee80();
      local_88 = param_6;
      local_90 = param_5;
      local_98 = param_4;
      uVar2 = FUN_1800bde50(uVar3,param_1,param_2,param_3);
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_88 = (undefined4 *)CONCAT44(local_88._4_4_,*param_6);
        local_90 = (undefined4 *)CONCAT44(local_90._4_4_,*param_5);
        local_98 = CONCAT44(local_98._4_4_,0xa18);
        FUN_180015b40(uVar3,2,"[%s@%d] Return count: %d, total count:%d",
                      "VM_M_GetModuleParamBindingList");
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        local_78 = (undefined8 *)FUN_18008f870(local_68,uVar2);
        if (0xf < (ulonglong)local_78[3]) {
          local_78 = (undefined8 *)*local_78;
        }
        uVar3 = FUN_18001db50();
        local_88 = (undefined4 *)CONCAT44(local_88._4_4_,param_2);
        local_90 = (undefined4 *)CONCAT44(local_90._4_4_,param_1);
        local_98 = CONCAT44(local_98._4_4_,0xa19);
        local_80 = param_3;
        FUN_180015b40(uVar3,2,
                      "[%s@%d] VM_M_GetModuleParamBindingList(nModuleId=%d, nIndex=%d, nArrySize=%d) return code: %s"
                      ,"VM_M_GetModuleParamBindingList");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0xa0f);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_GetModuleParamBindingList");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

