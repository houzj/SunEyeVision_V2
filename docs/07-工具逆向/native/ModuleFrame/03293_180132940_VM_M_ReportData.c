
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_ReportData(void)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined4 in_R9D;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x132940  168  VM_M_ReportData */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,in_R9D);
    local_68 = 0x285;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_ReportData(nDataLen=%d)","VM_M_ReportData");
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  local_68 = in_R9D;
  uVar2 = FUN_1801245d0();
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_58,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_68 = 0x289;
    local_60 = puVar4;
    FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_ReportData");
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  return uVar2;
}

