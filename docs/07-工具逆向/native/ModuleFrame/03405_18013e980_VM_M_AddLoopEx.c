
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_AddLoopEx(undefined4 *param_1)

{
  undefined4 uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  undefined4 local_48;
  undefined4 *local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13e980  15  VM_M_AddLoopEx */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18001db50();
    local_48 = param_1[1];
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,*param_1);
    local_58 = 0x50a;
    local_40 = param_1 + 2;
    FUN_180015b40(uVar4,2,"[%s@%d] VM_M_AddLoopEx(procedureId=%d, loopId=%d, guid=%s)",
                  "VM_M_AddLoopEx");
  }
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  if (*(char *)(param_1 + 2) != '\0') {
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (*(char *)((longlong)(param_1 + 2) + lVar6) != '\0');
  }
  FUN_180006300(&local_38);
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar3 = param_1[1];
  uVar1 = *param_1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar3 = FUN_180110070(&DAT_1802b2890,uVar1,uVar3,&local_38);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(uStack_37,local_38));
  }
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    puVar5 = (undefined8 *)FUN_18008f870(&local_38,uVar3);
    if (0xf < (ulonglong)puVar5[3]) {
      puVar5 = (undefined8 *)*puVar5;
    }
    uVar4 = FUN_18001db50();
    local_58 = 0x50e;
    local_50 = puVar5;
    FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_AddLoopEx");
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
    }
  }
  return uVar3;
}

