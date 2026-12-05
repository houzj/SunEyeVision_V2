
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_RunProcedureContinuously(undefined4 param_1,undefined4 param_2,char *param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  char *pcVar5;
  undefined1 *puVar6;
  longlong lVar7;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  undefined4 local_78;
  undefined1 *local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13c480  173  VM_M_RunProcedureContinuously */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_50 = 0xf;
  pcVar5 = "";
  if (param_3 != (char *)0x0) {
    pcVar5 = param_3;
  }
  local_58 = 0;
  local_68 = 0;
  if (*pcVar5 != '\0') {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (pcVar5[lVar7] != '\0');
  }
  FUN_180006300(&local_68);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar6 = &local_68;
    if (0xf < local_50) {
      puVar6 = (undefined1 *)CONCAT71(uStack_67,local_68);
    }
    uVar3 = FUN_18001db50();
    local_80 = (undefined8 *)CONCAT44(local_80._4_4_,param_1);
    local_88 = 0x370;
    local_78 = param_2;
    local_70 = puVar6;
    FUN_180015b40(uVar3,2,
                  "[%s@%d] VM_M_RunProcedureContinuously(procedureId=%d, interval=%d, triggerCmd=%s)"
                  ,"VM_M_RunProcedureContinuously");
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_180043b90(&DAT_1802b22d0,param_1,param_2,&local_68);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_88 = 0x374;
    local_80 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_RunProcedureContinuously");
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  return uVar2;
}

