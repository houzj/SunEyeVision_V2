
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetFloat(longlong param_1,longlong param_2,undefined4 param_3,float param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  float local_98;
  longlong local_90;
  undefined4 local_88;
  double local_80;
  undefined8 *local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x131330  189  VM_M_SetFloat */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((param_1 == 0) || (param_2 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_98 = param_4;
    uVar2 = FUN_180122c10();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_78 = (undefined8 *)FUN_18008f870(local_68,uVar2);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_98 = 4.83448e-43;
      local_90 = param_2;
      local_88 = param_3;
      local_80 = (double)param_4;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_SetFloat(szName=%s, nIndex=%d, value=%f) return code: %s",
                    "VM_M_SetFloat");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  return uVar2;
}

