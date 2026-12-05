
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180054800(longlong param_1,undefined8 *param_2,int param_3,undefined8 param_4)

{
  undefined4 uVar1;
  char cVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  char *pcVar7;
  longlong lVar8;
  undefined8 uVar9;
  ulonglong uVar10;
  undefined4 *puVar11;
  longlong *plVar12;
  ulonglong uVar13;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  undefined4 local_170;
  ulonglong local_168;
  ulonglong *local_158;
  undefined8 *local_150;
  undefined8 *local_148;
  undefined8 local_138;
  void *local_130;
  void *local_128;
  undefined8 uStack_120;
  undefined8 local_118;
  undefined8 local_110;
  undefined4 local_108;
  undefined8 local_100;
  undefined4 local_f8;
  undefined8 local_e8;
  undefined1 local_e0 [24];
  ulonglong local_c8;
  ulonglong uStack_c0;
  longlong *local_b8;
  longlong *plStack_b0;
  undefined8 local_a8;
  void *pvStack_a0;
  void *local_98;
  ulonglong *puStack_90;
  undefined8 local_88;
  undefined8 local_80;
  int local_78;
  int iStack_74;
  undefined8 uStack_70;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_e8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  FUN_18006e2f0(param_1 + 0x3e0);
  local_c8 = 0;
  plVar12 = (longlong *)0x0;
  uStack_c0 = 0;
  local_b8 = (longlong *)0x0;
  plStack_b0 = (longlong *)0x0;
  local_a8 = 0;
  pvStack_a0 = (void *)0x0;
  local_98 = (void *)0x0;
  puStack_90 = (ulonglong *)0x0;
  local_88 = 0;
  local_80 = 0x400;
  local_78 = 0;
  uStack_70 = 0;
  plVar3 = operator_new(0x28);
  local_b8 = plVar12;
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    local_b8 = plVar3;
  }
  if (7 < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  plStack_b0 = local_b8;
  local_150 = (undefined8 *)FUN_1800dab80(&local_68,param_2);
  if (0xf < (ulonglong)local_150[3]) {
    local_150 = (undefined8 *)*local_150;
  }
  local_138 = local_a8;
  local_130 = (void *)0x0;
  local_128 = (void *)0x0;
  uStack_120 = 0;
  local_118 = 0;
  local_110 = 0x100;
  local_108 = 0;
  local_100 = 0;
  local_f8 = 2;
  local_158 = &local_c8;
  local_148 = local_150;
  piVar4 = (int *)FUN_180075290(&local_138,local_e0,&local_150,&local_c8);
  local_78 = *piVar4;
  iStack_74 = piVar4[1];
  uStack_70 = *(undefined8 *)(piVar4 + 2);
  puVar5 = puStack_90;
  if ((local_78 == 0) && (puVar5 = puStack_90 + -2, &local_c8 != puVar5)) {
    local_c8 = *puVar5;
    uStack_c0 = puStack_90[-1];
    *(undefined2 *)((longlong)puStack_90 + -2) = 0;
  }
  puStack_90 = puVar5;
  FUN_180074f60(&local_c8);
  free(local_128);
  operator_delete(local_130);
  if (0xf < local_50) {
    operator_delete((void *)CONCAT44(uStack_64,local_68));
  }
  uVar13 = local_c8 & 0xffffffff;
  uVar6 = uStack_c0 & 0xffffffffffff;
  plVar3 = (longlong *)FUN_18006f2d0(&local_c8,&local_158);
  if (*plVar3 != uVar13 * 0x20 + uVar6) {
    pcVar7 = (char *)FUN_180071770(&local_c8,"sharedMemory");
    if ((*(ushort *)(pcVar7 + 0xe) & 0x1000) == 0) {
      pcVar7 = (char *)(*(ulonglong *)(pcVar7 + 8) & 0xffffffffffff);
    }
    if (*pcVar7 != '\0') {
      plVar12 = (longlong *)0xffffffffffffffff;
      do {
        plVar12 = (longlong *)((longlong)plVar12 + 1);
      } while (pcVar7[(longlong)plVar12] != '\0');
    }
    FUN_180006300(param_4,pcVar7,plVar12);
  }
  if (((param_3 == 7) &&
      (uVar13 = local_c8 & 0xffffffff, uVar6 = uStack_c0 & 0xffffffffffff,
      plVar3 = (longlong *)FUN_18006f2d0(&local_c8,&local_158), *plVar3 != uVar13 * 0x20 + uVar6))
     && (lVar8 = FUN_180071770(&local_c8,"globalModule"), *(short *)(lVar8 + 0xe) == 4)) {
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 != '\0') {
      uVar9 = FUN_18001db50();
      local_178 = 0xf69;
      FUN_180015b40(uVar9,1,"[%s@%d] global module list:","CControlDelegate::ParseSaveFileStr");
    }
    FUN_18006e680(lVar8,&local_158);
    uVar6 = local_158[1] & 0xffffffffffff;
    uVar13 = (ulonglong)(uint)*local_158 * 0x10 + uVar6;
    for (; uVar6 != uVar13; uVar6 = uVar6 + 0x10) {
      cVar2 = FUN_18001dbc0(1);
      if (cVar2 != '\0') {
        uVar10 = FUN_180071770(uVar6,"moduleName");
        if ((*(ushort *)(uVar10 + 0xe) & 0x1000) == 0) {
          uVar10 = *(ulonglong *)(uVar10 + 8) & 0xffffffffffff;
        }
        puVar11 = (undefined4 *)FUN_180071770(uVar6,"moduleId");
        uVar1 = *puVar11;
        uVar9 = FUN_18001db50();
        local_178 = 0xf6c;
        local_170 = uVar1;
        local_168 = uVar10;
        FUN_180015b40(uVar9,1,"[%s@%d] (%d, %s)","CControlDelegate::ParseSaveFileStr");
      }
      pcVar7 = (char *)FUN_180071770(uVar6,"moduleName");
      if ((*(ushort *)(pcVar7 + 0xe) & 0x1000) == 0) {
        pcVar7 = (char *)(*(ulonglong *)(pcVar7 + 8) & 0xffffffffffff);
      }
      puVar11 = (undefined4 *)FUN_180071770(uVar6,"moduleId");
      local_68 = *puVar11;
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      if (*pcVar7 != '\0') {
        lVar8 = -1;
        do {
          lVar8 = lVar8 + 1;
        } while (pcVar7[lVar8] != '\0');
      }
      FUN_180006300(&local_60,pcVar7);
      FUN_18006e220(param_1 + 0x3e0,&local_68);
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
    }
  }
  plVar3 = plStack_b0;
  if (plStack_b0 != (longlong *)0x0) {
    if (*plStack_b0 == 0) {
LAB_180054c11:
      lVar8 = *plVar3;
      if ((lVar8 != 0) && (lVar8 == plVar3[2])) {
        *(undefined8 *)(lVar8 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar3 == plVar3[2]) goto LAB_180054c11;
        lVar8 = *(longlong *)(*plVar3 + 0x10);
        free((void *)*plVar3);
        *plVar3 = lVar8;
      } while (lVar8 != 0);
    }
    operator_delete((void *)plVar3[4]);
    operator_delete(plVar3);
  }
  free(local_98);
  operator_delete(pvStack_a0);
  return 0;
}

