
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_SetInputDouble(undefined4 param_1,longlong param_2,undefined4 param_3,undefined8 param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined4 uStack_94;
  undefined4 local_90;
  longlong local_88;
  undefined4 local_80;
  undefined8 local_78;
  undefined8 *local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x142d20  205  VM_M_SetInputDouble */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (DAT_1802b229e == '\0') {
    if (param_2 == 0) {
      uVar2 = 0xe0000001;
    }
    else {
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      local_98 = (int)param_4;
      uStack_94 = (int)((ulonglong)param_4 >> 0x20);
      uVar2 = FUN_18012bf40();
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        local_70 = (undefined8 *)FUN_18008f870(local_68,uVar2);
        if (0xf < (ulonglong)local_70[3]) {
          local_70 = (undefined8 *)*local_70;
        }
        uVar3 = FUN_18001db50();
        _local_98 = CONCAT44(uStack_94,0x813);
        local_90 = param_1;
        local_88 = param_2;
        local_80 = param_3;
        local_78 = param_4;
        FUN_180015b40(uVar3,2,
                      "[%s@%d] VM_M_SetInputDouble(nId=%d, szName=%s, nIndex=%d, value=%lf) return code: %s"
                      ,"VM_M_SetInputDouble");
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
      _local_98 = CONCAT44(uStack_94,0x80a);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_SetInputDouble");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

