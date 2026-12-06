
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_BatchGetString(longlong param_1,longlong param_2,longlong param_3,int param_4,longlong param_5,
                   undefined4 *param_6)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 auStack_b8 [32];
  int local_98;
  longlong local_90;
  undefined4 *local_88;
  undefined4 local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x130c70  34  VM_M_BatchGetString */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((((param_1 == 0) || (param_2 == 0)) || (param_3 == 0)) ||
     ((param_6 == (undefined4 *)0x0 || (param_5 == 0)))) {
LAB_180130da5:
    uVar2 = 0xe0000001;
  }
  else {
    lVar3 = 0;
    if (0 < param_4) {
      do {
        if (*(longlong *)(param_3 + lVar3 * 8) == 0) goto LAB_180130da5;
        lVar3 = lVar3 + 1;
      } while (lVar3 < param_4);
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_88 = param_6;
    local_90 = param_5;
    local_98 = param_4;
    uVar2 = FUN_18011e0c0();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_78 = (undefined8 *)FUN_18008f870(local_68,uVar2);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar4 = FUN_18001db50();
      local_80 = *param_6;
      local_88 = (undefined4 *)CONCAT44(local_88._4_4_,param_4);
      local_98 = 0xfe;
      local_90 = param_2;
      FUN_180015b40(uVar4,0,
                    "[%s@%d] VM_M_BatchGetString(szName=%s, nCount=%d, pCount=%d) return code: %s",
                    "VM_M_BatchGetString");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  return uVar2;
}

