
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_RunProcedureOnce(undefined4 param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 *puVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  undefined1 *local_68;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13c180  174  VM_M_RunProcedureOnce */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  pcVar3 = "";
  if (param_2 != (char *)0x0) {
    pcVar3 = param_2;
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  if (*pcVar3 == '\0') {
    lVar7 = 0;
  }
  else {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (pcVar3[lVar7] != '\0');
  }
  FUN_180006300(&local_58,pcVar3,lVar7);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar6 = &local_58;
    if (0xf < local_40) {
      puVar6 = (undefined1 *)CONCAT71(uStack_57,local_58);
    }
    uVar4 = FUN_18001db50();
    local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
    local_78 = 0x357;
    local_68 = puVar6;
    FUN_180015b40(uVar4,2,"[%s@%d] [Run once]VM_M_RunProcedureOnce(procedureId=%d, triggerCmd=%s)",
                  "VM_M_RunProcedureOnce");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  iVar2 = FUN_180058190(&DAT_1802b22d0);
  if (iVar2 == 0) {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_68 = (undefined1 *)((ulonglong)local_68 & 0xffffffffffffff00);
    local_70 = (undefined8 *)0x0;
    local_78 = 0;
    iVar2 = FUN_1801285e0();
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar5 = (undefined8 *)FUN_18008f870(local_38,iVar2);
    if (0xf < (ulonglong)puVar5[3]) {
      puVar5 = (undefined8 *)*puVar5;
    }
    uVar4 = FUN_18001db50();
    local_78 = 0x35b;
    local_70 = puVar5;
    FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_RunProcedureOnce");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  return iVar2;
}

