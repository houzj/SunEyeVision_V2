
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetString(longlong param_1,longlong param_2,undefined4 param_3,undefined8 param_4,
              undefined4 param_5,undefined4 *param_6,undefined4 *param_7)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 auStack_b8 [32];
  undefined8 local_98;
  longlong local_90;
  undefined4 *local_88;
  undefined4 *local_80;
  undefined8 *local_78;
  undefined4 local_68;
  undefined4 local_64;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x130350  140  VM_M_GetString */
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_7 == (undefined4 *)0x0)) {
    uVar2 = 0xe0000001;
  }
  else {
    local_64 = 0;
    local_68 = 0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_80 = &local_68;
    local_88 = &local_64;
    local_90 = CONCAT44(local_90._4_4_,param_5);
    local_98 = param_4;
    uVar2 = FUN_18011d850(&DAT_1802b3b2c,param_1,param_2,param_3);
    if (param_6 != (undefined4 *)0x0) {
      *param_6 = local_64;
    }
    *param_7 = local_68;
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      local_78 = (undefined8 *)FUN_18008f870(local_60,uVar2);
      if (0xf < (ulonglong)local_78[3]) {
        local_78 = (undefined8 *)*local_78;
      }
      uVar3 = FUN_18001db50();
      local_80 = (undefined4 *)CONCAT44(local_80._4_4_,param_5);
      local_88 = (undefined4 *)CONCAT44(local_88._4_4_,param_3);
      local_98 = CONCAT44(local_98._4_4_,0x71);
      local_90 = param_2;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_GetString(szName=%s, nIndex=%d, nBuffLen=%d) return code: %s",
                    "VM_M_GetString");
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
  }
  return uVar2;
}

