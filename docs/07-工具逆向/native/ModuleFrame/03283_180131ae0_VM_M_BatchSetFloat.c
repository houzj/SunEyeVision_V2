
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_BatchSetFloat(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  float fVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 auStack_b8 [32];
  int local_98;
  longlong local_90;
  int local_88;
  undefined8 *local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
                    /* 0x131ae0  41  VM_M_BatchSetFloat */
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 == 0)) {
    uVar4 = 0xe0000001;
  }
  else {
    iVar3 = FUN_18001f8c0();
    if ((iVar3 == 0) && (uVar7 = 0, uVar8 = uVar7, 0 < param_4)) {
      do {
        cVar2 = FUN_18001dbc0(0);
        if (cVar2 != '\0') {
          fVar1 = *(float *)(param_3 + uVar7 * 4);
          uVar5 = FUN_18001db50();
          local_98 = 0x1c8;
          local_90 = param_2;
          local_88 = (int)uVar8;
          local_80 = (undefined8 *)(double)fVar1;
          FUN_180015b40(uVar5,0,"[%s@%d] set %s[%d]=%f","VM_M_BatchSetFloat");
        }
        uVar7 = uVar7 + 1;
        uVar8 = (ulonglong)((int)uVar8 + 1);
      } while ((longlong)uVar7 < (longlong)param_4);
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_98 = param_4;
    uVar4 = FUN_180123710();
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      puVar6 = (undefined8 *)FUN_18008f870(local_78,uVar4);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      uVar5 = FUN_18001db50();
      local_98 = 0x1ce;
      local_90 = param_2;
      local_88 = param_4;
      local_80 = puVar6;
      FUN_180015b40(uVar5,0,"[%s@%d] VM_M_BatchSetFloat(szName=%s, count=%d) return code: %s",
                    "VM_M_BatchSetFloat");
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
    }
  }
  return uVar4;
}

