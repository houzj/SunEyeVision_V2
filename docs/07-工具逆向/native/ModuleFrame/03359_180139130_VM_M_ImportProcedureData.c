
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_ImportProcedureData(undefined4 param_1,char *param_2)

{
  longlong *plVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined4 *puVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_e8 [32];
  longlong local_c8;
  longlong *local_c0;
  char *local_b8;
  void *local_a8;
  undefined8 local_a0;
  undefined4 local_98;
  undefined4 local_94;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  longlong local_70 [2];
  undefined8 local_60;
  ulonglong local_58;
  longlong local_50 [2];
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
                    /* 0x139130  143  VM_M_ImportProcedureData */
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if (param_2 == (char *)0x0) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_c0 = (longlong *)CONCAT44(local_c0._4_4_,param_1);
      local_c8 = CONCAT44(local_c8._4_4_,0x179);
      local_b8 = param_2;
      FUN_180015b40(uVar4,2,"[%s@%d] VM_M_ImportProcedureData(nProcedureId=%d, pPath=%s)",
                    "VM_M_ImportProcedureData");
    }
    local_38 = 0xf;
    local_40 = 0;
    local_50[0]._0_1_ = 0;
    FUN_180006300(local_50,&DAT_18021cf35,0);
    local_58 = 0xf;
    local_60 = 0;
    local_70[0]._0_1_ = 0;
    FUN_180006300(local_70,&DAT_18021cf35,0);
    lVar7 = -1;
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    lVar8 = 0;
    if (*param_2 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (param_2[lVar8] != '\0');
    }
    FUN_180006300(&local_90,param_2,lVar8);
    FUN_18013cd80(&local_90,local_50,local_70);
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      plVar5 = local_50;
      if (0xf < local_38) {
        plVar5 = (longlong *)CONCAT71(local_50[0]._1_7_,(undefined1)local_50[0]);
      }
      uVar4 = FUN_18001db50();
      local_c8 = CONCAT44(local_c8._4_4_,0x180);
      local_c0 = plVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] procedure file path: %s","VM_M_ImportProcedureData");
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      plVar5 = local_70;
      if (0xf < local_58) {
        plVar5 = (longlong *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]);
      }
      uVar4 = FUN_18001db50();
      local_c8 = CONCAT44(local_c8._4_4_,0x181);
      local_c0 = plVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] attachments dir: %s","VM_M_ImportProcedureData");
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    _DAT_1802b2318 = 0x101;
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    FUN_180006470(&DAT_1802b22f8,local_70,0,0xffffffffffffffff);
    local_a8 = (void *)0x0;
    local_a0 = 0;
    local_98 = param_1;
    local_a8 = (void *)FUN_180079120(&local_a8);
    puVar6 = &local_98;
    do {
      local_c8 = FUN_180073700(&local_a8,puVar6);
      FUN_180073730(&local_a8,&local_90,0,local_c8 + 0x1c);
      puVar6 = puVar6 + 1;
    } while (puVar6 != &local_94);
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    cVar2 = *param_2;
    lVar8 = 0;
    while (cVar2 != '\0') {
      lVar7 = lVar7 + 1;
      lVar8 = lVar7;
      cVar2 = param_2[lVar7];
    }
    FUN_180006300(&local_90,param_2,lVar8);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar3 = FUN_180061970(&DAT_1802b22d0,&local_a8,&local_90);
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      plVar5 = (longlong *)FUN_18008f870(&local_90,uVar3);
      if (0xf < (ulonglong)plVar5[3]) {
        plVar5 = (longlong *)*plVar5;
      }
      uVar4 = FUN_18001db50();
      local_c8 = CONCAT44(local_c8._4_4_,0x189);
      local_c0 = plVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_ImportProcedureData");
      if (0xf < local_78) {
        operator_delete((void *)CONCAT71(uStack_8f,local_90));
      }
    }
    cVar2 = *(char *)((longlong)*(longlong **)((longlong)local_a8 + 8) + 0x19);
    plVar5 = *(longlong **)((longlong)local_a8 + 8);
    while (cVar2 == '\0') {
      FUN_18003c700(&local_a8,plVar5[2]);
      plVar1 = (longlong *)*plVar5;
      operator_delete(plVar5);
      plVar5 = plVar1;
      cVar2 = *(char *)((longlong)plVar1 + 0x19);
    }
    *(void **)((longlong)local_a8 + 8) = local_a8;
    *(void **)local_a8 = local_a8;
    *(void **)((longlong)local_a8 + 0x10) = local_a8;
    local_a0 = 0;
    operator_delete(local_a8);
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(local_70[0]._1_7_,(undefined1)local_70[0]));
    }
    local_60 = 0;
    local_70[0]._0_1_ = 0;
    local_58 = 0xf;
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(local_50[0]._1_7_,(undefined1)local_50[0]));
    }
  }
  return uVar3;
}

