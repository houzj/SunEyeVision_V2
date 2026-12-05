
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_BatchSetInt(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined1 auStack_a8 [32];
  int local_88;
  longlong local_80;
  int local_78;
  undefined8 *local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x131940  45  VM_M_BatchSetInt */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 == 0)) {
    uVar3 = 0xe0000001;
  }
  else {
    iVar2 = FUN_18001f8c0();
    if ((iVar2 == 0) && (uVar6 = 0, uVar7 = uVar6, 0 < param_4)) {
      do {
        cVar1 = FUN_18001dbc0(0);
        if (cVar1 != '\0') {
          uVar4 = FUN_18001db50();
          local_70 = (undefined8 *)CONCAT44(local_70._4_4_,*(undefined4 *)(param_3 + uVar6 * 4));
          local_88 = 0x1b1;
          local_80 = param_2;
          local_78 = (int)uVar7;
          FUN_180015b40(uVar4,0,"[%s@%d] set %s[%d]=%d","VM_M_BatchSetInt");
        }
        uVar6 = uVar6 + 1;
        uVar7 = (ulonglong)((int)uVar7 + 1);
      } while ((longlong)uVar6 < (longlong)param_4);
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_88 = param_4;
    uVar3 = FUN_1801235a0();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(local_68,uVar3);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar4 = FUN_18001db50();
      local_88 = 0x1b7;
      local_80 = param_2;
      local_78 = param_4;
      local_70 = puVar5;
      FUN_180015b40(uVar4,0,"[%s@%d] VM_M_BatchSetInt(szName=%s, count=%d) return code: %s",
                    "VM_M_BatchSetInt");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  return uVar3;
}

