
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_TryRunProcedureOnce(undefined8 param_1,char *param_2)

{
  char cVar1;
  undefined4 uVar2;
  char *pcVar3;
  undefined8 uVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  longlong *local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x132050  235  VM_M_TryRunProcedureOnce */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  pcVar3 = "";
  if (param_2 != (char *)0x0) {
    pcVar3 = param_2;
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  if (*pcVar3 != '\0') {
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (pcVar3[lVar6] != '\0');
  }
  FUN_180006300(&local_58,pcVar3);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    plVar5 = (longlong *)&local_58;
    if (0xf < local_40) {
      plVar5 = (longlong *)CONCAT71(uStack_57,local_58);
    }
    uVar4 = FUN_18001db50();
    local_68 = 0x20e;
    local_60 = plVar5;
    FUN_180015b40(uVar4,2,"[%s@%d] VM_M_TryRunProcedureOnce(strTriggerCmd=%s)",
                  "VM_M_TryRunProcedureOnce");
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar2 = FUN_180123b00();
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    plVar5 = (longlong *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)plVar5[3]) {
      plVar5 = (longlong *)*plVar5;
    }
    uVar4 = FUN_18001db50();
    local_68 = 0x212;
    local_60 = plVar5;
    FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_TryRunProcedureOnce");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  return uVar2;
}

