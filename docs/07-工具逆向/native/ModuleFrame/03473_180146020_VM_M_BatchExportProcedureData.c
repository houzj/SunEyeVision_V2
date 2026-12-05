
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_BatchExportProcedureData(longlong param_1,uint param_2,char *param_3)

{
  longlong *plVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  ulonglong uVar7;
  longlong lVar8;
  char *pcVar9;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  longlong *local_d0;
  char *local_c8;
  void *local_b8;
  undefined8 local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  char local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  longlong local_68 [2];
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x146020  30  VM_M_BatchExportProcedureData */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  uVar7 = (ulonglong)param_2;
  if (((param_1 == 0) || ((int)param_2 < 1)) || (param_3 == (char *)0x0)) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,param_2);
      local_d8 = 0xa26;
      local_c8 = param_3;
      FUN_180015b40(uVar4,2,"[%s@%d] VM_M_BatchExportProcedureData(nProcedureNum=%d, pPath=%s)",
                    "VM_M_BatchExportProcedureData");
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68[0]._0_1_ = 0;
    FUN_180006300(local_68,&DAT_18021cf35,0);
    local_70 = 0xf;
    local_78 = 0;
    local_88 = '\0';
    FUN_180006300(&local_88,&DAT_18021cf35,0);
    lVar8 = -1;
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    lVar5 = 0;
    if (*param_3 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_3[lVar5] != '\0');
    }
    FUN_180006300(&local_a8,param_3,lVar5);
    FUN_18013cd80(&local_a8,local_68,&local_88);
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      pcVar9 = &local_88;
      if (0xf < local_70) {
        pcVar9 = (char *)CONCAT71(uStack_87,local_88);
      }
      plVar6 = local_68;
      if (0xf < local_50) {
        plVar6 = (longlong *)CONCAT71(local_68[0]._1_7_,(undefined1)local_68[0]);
      }
      uVar4 = FUN_18001db50();
      local_d8 = 0xa2d;
      local_d0 = plVar6;
      local_c8 = pcVar9;
      FUN_180015b40(uVar4,2,"[%s@%d] procedure file path: %s, attachments dir: %s",
                    "VM_M_BatchExportProcedureData");
    }
    lVar5 = FUN_18008e6b0();
    *(undefined2 *)(lVar5 + 0x48) = 0x101;
    lVar5 = FUN_18008e6b0();
    if ((char *)(lVar5 + 0x28) != &local_88) {
      FUN_180006470((char *)(lVar5 + 0x28),&local_88,0,0xffffffffffffffff);
    }
    local_b8 = (void *)0x0;
    local_b0 = 0;
    local_b8 = (void *)FUN_180079120(&local_b8);
    if (0 < (int)param_2) {
      do {
        local_d8 = CONCAT31(local_d8._1_3_,DAT_1802b2205);
        FUN_180071bb0(&local_b8,&local_a8,0,param_1);
        param_1 = param_1 + 4;
        uVar7 = uVar7 - 1;
      } while (uVar7 != 0);
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    cVar2 = *param_3;
    lVar5 = 0;
    while (cVar2 != '\0') {
      lVar8 = lVar8 + 1;
      lVar5 = lVar8;
      cVar2 = param_3[lVar8];
    }
    FUN_180006300(&local_a8,param_3,lVar5);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar3 = FUN_180061680(&DAT_1802b22d0,&local_b8,&local_a8);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      plVar6 = (longlong *)FUN_18008f870(&local_a8,uVar3);
      if (0xf < (ulonglong)plVar6[3]) {
        plVar6 = (longlong *)*plVar6;
      }
      uVar4 = FUN_18001db50();
      local_d8 = 0xa3c;
      local_d0 = plVar6;
      FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_BatchExportProcedureData");
      if (0xf < local_90) {
        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
      }
    }
    cVar2 = *(char *)((longlong)*(longlong **)((longlong)local_b8 + 8) + 0x19);
    plVar6 = *(longlong **)((longlong)local_b8 + 8);
    while (cVar2 == '\0') {
      FUN_18003c700(&local_b8,plVar6[2]);
      plVar1 = (longlong *)*plVar6;
      operator_delete(plVar6);
      plVar6 = plVar1;
      cVar2 = *(char *)((longlong)plVar1 + 0x19);
    }
    *(void **)((longlong)local_b8 + 8) = local_b8;
    *(void **)local_b8 = local_b8;
    *(void **)((longlong)local_b8 + 0x10) = local_b8;
    local_b0 = 0;
    operator_delete(local_b8);
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_78 = 0;
    local_88 = '\0';
    local_70 = 0xf;
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(local_68[0]._1_7_,(undefined1)local_68[0]));
    }
  }
  return uVar3;
}

