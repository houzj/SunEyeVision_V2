
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180053d77) */
/* WARNING: Removing unreachable block (ram,0x000180053c11) */
/* WARNING: Removing unreachable block (ram,0x000180053c4a) */
/* WARNING: Removing unreachable block (ram,0x000180053dba) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

DWORD FUN_180053930(longlong param_1,undefined8 *param_2,int param_3)

{
  LARGE_INTEGER *pLVar1;
  uint uVar2;
  double dVar3;
  LARGE_INTEGER LVar4;
  double dVar5;
  char cVar6;
  BOOL BVar7;
  undefined4 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  int *piVar11;
  ulonglong *puVar12;
  ulonglong uVar13;
  longlong *plVar14;
  undefined8 uVar15;
  double *pdVar16;
  longlong lVar17;
  ulonglong uVar18;
  undefined4 *puVar19;
  char *pcVar20;
  uint *puVar21;
  int iVar22;
  LARGE_INTEGER LVar23;
  undefined1 *puVar24;
  int *piVar25;
  LARGE_INTEGER LVar26;
  LARGE_INTEGER LVar27;
  ushort uVar28;
  int *piVar29;
  ulonglong uVar30;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar31;
  undefined1 auStack_1d8 [32];
  longlong local_1b8;
  double local_1b0;
  ulonglong local_1a8;
  ulonglong local_1a0;
  LARGE_INTEGER local_198;
  LARGE_INTEGER local_190;
  int local_188;
  LARGE_INTEGER *local_180;
  undefined8 local_178;
  void *local_170;
  void *local_168;
  undefined8 uStack_160;
  undefined8 local_158;
  undefined8 local_150;
  undefined4 local_148;
  undefined8 local_140;
  undefined4 local_138;
  undefined8 local_128;
  LARGE_INTEGER local_120;
  undefined8 local_118;
  LARGE_INTEGER local_110;
  undefined8 local_108;
  ulonglong local_f8;
  ulonglong uStack_f0;
  undefined8 *local_e8;
  undefined8 *puStack_e0;
  undefined8 local_d8;
  void *pvStack_d0;
  void *local_c8;
  ulonglong *puStack_c0;
  undefined8 local_b8;
  undefined8 local_b0;
  int local_a8;
  int iStack_a4;
  undefined8 uStack_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined4 local_88;
  undefined4 uStack_84;
  undefined1 local_80;
  undefined7 uStack_7f;
  ulonglong local_70;
  ulonglong local_68;
  ulonglong local_60;
  
  local_128 = 0xfffffffffffffffe;
  local_60 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  pLVar1 = (LARGE_INTEGER *)(param_1 + 0x3d0);
  local_188 = param_3;
  local_180 = pLVar1;
  FUN_18006e740(pLVar1,*(undefined8 *)(pLVar1->QuadPart + 8));
  *(LONGLONG *)(pLVar1->QuadPart + 8) = pLVar1->QuadPart;
  *(LONGLONG *)*(LONGLONG *)pLVar1 = *(LONGLONG *)pLVar1;
  *(LONGLONG *)(pLVar1->QuadPart + 0x10) = pLVar1->QuadPart;
  puVar10 = (undefined8 *)0x0;
  *(undefined8 *)(param_1 + 0x3d8) = 0;
  local_198.QuadPart = param_1 + 0x3e0;
  FUN_18006e2f0();
  local_f8 = 0;
  uStack_f0 = 0;
  local_e8 = (undefined8 *)0x0;
  puStack_e0 = (undefined8 *)0x0;
  local_d8 = 0;
  pvStack_d0 = (void *)0x0;
  local_c8 = (void *)0x0;
  puStack_c0 = (ulonglong *)0x0;
  local_b8 = 0;
  local_b0 = 0x400;
  local_a8 = 0;
  uStack_a0 = 0;
  puVar9 = operator_new(0x28);
  if (puVar9 != (undefined8 *)0x0) {
    *puVar9 = 0;
    puVar9[1] = 0x10000;
    puVar9[2] = 0;
    puVar9[3] = 0;
    puVar9[4] = 0;
    puVar10 = puVar9;
  }
  if (7 < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  local_e8 = puVar10;
  puStack_e0 = puVar10;
  local_98 = (undefined8 *)FUN_1800dab80(&local_88,param_2);
  if (0xf < (ulonglong)local_98[3]) {
    local_98 = (undefined8 *)*local_98;
  }
  local_178 = local_d8;
  local_170 = (void *)0x0;
  local_168 = (void *)0x0;
  uStack_160 = 0;
  local_158 = 0;
  local_150 = 0x100;
  local_148 = 0;
  local_140 = 0;
  local_138 = 2;
  local_120.QuadPart = (LONGLONG)&local_f8;
  local_90 = local_98;
  piVar11 = (int *)FUN_180075290(&local_178,&local_110,&local_98,&local_f8);
  local_a8 = *piVar11;
  iStack_a4 = piVar11[1];
  uStack_a0 = *(undefined8 *)(piVar11 + 2);
  puVar12 = puStack_c0;
  if ((local_a8 == 0) && (puVar12 = puStack_c0 + -2, &local_f8 != puVar12)) {
    local_f8 = *puVar12;
    uStack_f0 = puStack_c0[-1];
    *(undefined2 *)((longlong)puStack_c0 + -2) = 0;
  }
  puStack_c0 = puVar12;
  FUN_180074f60(&local_f8);
  free(local_168);
  operator_delete(local_170);
  if (0xf < local_70) {
    operator_delete((void *)CONCAT44(uStack_84,local_88));
  }
  uVar30 = local_f8 & 0xffffffff;
  uVar13 = uStack_f0 & 0xffffffffffff;
  plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_120,"dataAddr");
  if ((*plVar14 == uVar30 * 0x20 + uVar13) ||
     (uVar30 = local_f8 & 0xffffffff, uVar13 = uStack_f0 & 0xffffffffffff,
     plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_120,"dataLen"),
     *plVar14 == uVar30 * 0x20 + uVar13)) {
    uVar8 = 0xe0000204;
  }
  else {
    local_118 = 0x405000180221b38;
    local_120.QuadPart = 8;
    piVar11 = (int *)(uStack_f0 & 0xffffffffffff);
    uVar13 = local_f8 & 0xffffffff;
    if (piVar11 != piVar11 + uVar13 * 8) {
      do {
        local_98 = (undefined8 *)0x0;
        local_90 = (undefined8 *)0x1f6000000000000;
        cVar6 = FUN_180075450(piVar11,&local_98);
        if (cVar6 == '\0') {
          uVar28 = *(ushort *)((longlong)piVar11 + 0xe) & 0x1000;
          if (uVar28 == 0) {
            iVar22 = *piVar11;
          }
          else {
            iVar22 = 0xd - *(char *)((longlong)piVar11 + 0xd);
          }
          if (iVar22 == 8) {
            piVar29 = piVar11;
            if (uVar28 == 0) {
              piVar29 = (int *)(*(ulonglong *)(piVar11 + 2) & 0xffffffffffff);
            }
            if ((piVar29 == (int *)"dataAddr") ||
               (iVar22 = memcmp("dataAddr",piVar29,8), iVar22 == 0)) {
              uVar13 = local_f8 & 0xffffffff;
              break;
            }
          }
        }
        piVar11 = piVar11 + 8;
        uVar13 = local_f8 & 0xffffffff;
      } while (piVar11 != (int *)(uVar13 * 0x20 + (uStack_f0 & 0xffffffffffff)));
    }
    piVar25 = (int *)(uStack_f0 & 0xffffffffffff);
    piVar29 = (int *)&DAT_1802b2288;
    if (piVar11 == piVar25 + uVar13 * 8) {
      DAT_1802b2288 = 0;
      _DAT_1802b2290 = 0;
      pdVar16 = (double *)&DAT_1802b2288;
    }
    else {
      pdVar16 = (double *)(piVar11 + 4);
    }
    dVar3 = *pdVar16;
    local_118 = 0x405000180221b48;
    local_120.QuadPart = 7;
    if (piVar25 != piVar25 + uVar13 * 8) {
      do {
        local_110.QuadPart = 0;
        local_108 = 0x1f6000000000000;
        cVar6 = FUN_180075450(piVar25,&local_110);
        if (cVar6 == '\0') {
          uVar28 = *(ushort *)((longlong)piVar25 + 0xe) & 0x1000;
          if (uVar28 == 0) {
            iVar22 = *piVar25;
          }
          else {
            iVar22 = 0xd - *(char *)((longlong)piVar25 + 0xd);
          }
          if (iVar22 == 7) {
            piVar11 = piVar25;
            if (uVar28 == 0) {
              piVar11 = (int *)(*(ulonglong *)(piVar25 + 2) & 0xffffffffffff);
            }
            if ((piVar11 == (int *)"dataLen") || (iVar22 = memcmp("dataLen",piVar11,7), iVar22 == 0)
               ) {
              uVar13 = local_f8 & 0xffffffff;
              break;
            }
          }
        }
        piVar25 = piVar25 + 8;
        uVar13 = local_f8 & 0xffffffff;
      } while (piVar25 != (int *)(uVar13 * 0x20 + (uStack_f0 & 0xffffffffffff)));
    }
    if (piVar25 == (int *)(uVar13 * 0x20 + (uStack_f0 & 0xffffffffffff))) {
      DAT_1802b2288 = 0;
      _DAT_1802b2290 = 0;
    }
    else {
      piVar29 = piVar25 + 4;
    }
    iVar22 = *piVar29;
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_1a8 = CONCAT44(local_1a8._4_4_,iVar22);
      local_1b8 = CONCAT44(local_1b8._4_4_,0xef9);
      local_1b0 = dVar3;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] After parse, dataAddr=0x%llx, dataLen=%d",
                    "CControlDelegate::ParseFrameDataFromAddrStr");
    }
    BVar7 = QueryPerformanceFrequency(&local_190);
    dVar5 = 0.0;
    if ((BVar7 != 0) && (BVar7 = QueryPerformanceCounter(&local_110), dVar5 = 0.0, BVar7 != 0)) {
      dVar5 = ((double)local_110.QuadPart /
              (double)CONCAT44(local_190.s.HighPart,local_190.s.LowPart)) * DAT_18023a738;
    }
    iVar22 = local_188;
    uVar15 = FUN_1800615c0(param_1,local_188);
    uVar8 = FUN_180052b50(extraout_XMM0_Da,dVar3,uVar15);
    local_190.s.LowPart = uVar8;
    if ((uVar8 == 0) && (iVar22 == 0)) {
      uVar30 = local_f8 & 0xffffffff;
      uVar13 = uStack_f0 & 0xffffffffffff;
      plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_198,"globalDataAddr");
      if ((*plVar14 == uVar30 * 0x20 + uVar13) ||
         (uVar30 = local_f8 & 0xffffffff, uVar13 = uStack_f0 & 0xffffffffffff,
         plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_198,"globalDataLen"),
         *plVar14 == uVar30 * 0x20 + uVar13)) {
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf0e);
          FUN_180015b40(uVar15,2,"[%s@%d] It do not contain any global var data",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
      }
      else {
        pdVar16 = (double *)FUN_180071770(&local_f8,"globalDataAddr");
        dVar3 = *pdVar16;
        piVar11 = (int *)FUN_180071770(&local_f8,"globalDataLen");
        iVar22 = *piVar11;
        cVar6 = FUN_18001dbc0(2);
        uVar31 = extraout_XMM0_Da_00;
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1a8 = CONCAT44(local_1a8._4_4_,iVar22);
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf05);
          local_1b0 = dVar3;
          uVar31 = FUN_180015b40(uVar15,2,
                                 "[%s@%d] After parse, global var dataAddr=0x%llx, dataLen=%d",
                                 "CControlDelegate::ParseFrameDataFromAddrStr");
        }
        if ((dVar3 != 0.0) && (0 < iVar22)) {
          uVar8 = FUN_180053560(uVar31,dVar3,iVar22,param_1 + 0x60);
        }
      }
      uVar30 = local_f8 & 0xffffffff;
      uVar13 = uStack_f0 & 0xffffffffffff;
      plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_198,"solConfigDataAddr");
      if ((*plVar14 == uVar30 * 0x20 + uVar13) ||
         (uVar30 = local_f8 & 0xffffffff, uVar13 = uStack_f0 & 0xffffffffffff,
         plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_198,"solConfigDataLen"),
         *plVar14 == uVar30 * 0x20 + uVar13)) {
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf26);
          FUN_180015b40(uVar15,2,"[%s@%d] It do not contain any solution config data",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
      }
      else {
        pdVar16 = (double *)FUN_180071770(&local_f8,"solConfigDataAddr");
        dVar3 = *pdVar16;
        piVar11 = (int *)FUN_180071770(&local_f8,"solConfigDataLen");
        iVar22 = *piVar11;
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1a8 = CONCAT44(local_1a8._4_4_,iVar22);
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf18);
          local_1b0 = dVar3;
          FUN_180015b40(uVar15,2,"[%s@%d] After parse, solution config dataAddr=0x%llx, dataLen=%d",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
        if ((((dVar3 != 0.0) && (0 < iVar22)) &&
            (cVar6 = FUN_1801a47e0(param_1 + 0x510,dVar3,iVar22), cVar6 == '\0')) &&
           (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
          uVar15 = FUN_18001db50();
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf1e);
          FUN_180015b40(uVar15,4,"[%s@%d] Parse solution config data failed, maybe data error",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
      }
    }
    else if (iVar22 - 1U < 2) {
      uVar30 = local_f8 & 0xffffffff;
      uVar13 = uStack_f0 & 0xffffffffffff;
      plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_120);
      if ((*plVar14 != uVar30 * 0x20 + uVar13) &&
         (lVar17 = FUN_180071770(&local_f8,"moduleMapping"), *(short *)(lVar17 + 0xe) == 4)) {
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf31);
          FUN_180015b40(uVar15,1,"[%s@%d] Module mapping info:",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
        FUN_18006e680(lVar17,&local_110);
        pLVar1 = local_180;
        uVar13 = *(ulonglong *)(local_110.QuadPart + 8) & 0xffffffffffff;
        uVar30 = (ulonglong)*(uint *)local_110 * 0x10 + uVar13;
        for (; uVar8 = local_190.s.LowPart, uVar13 != uVar30; uVar13 = uVar13 + 0x10) {
          cVar6 = FUN_18001dbc0(1);
          if (cVar6 != '\0') {
            uVar18 = FUN_180071770(uVar13,"oriModuleGuid");
            if ((*(ushort *)(uVar18 + 0xe) & 0x1000) == 0) {
              uVar18 = *(ulonglong *)(uVar18 + 8) & 0xffffffffffff;
            }
            puVar19 = (undefined4 *)FUN_180071770(uVar13,"oriModuleId");
            uVar8 = *puVar19;
            puVar19 = (undefined4 *)FUN_180071770(uVar13,"moduleId");
            uVar31 = *puVar19;
            uVar15 = FUN_18001db50();
            local_1a8 = CONCAT44(local_1a8._4_4_,uVar8);
            local_1b0 = (double)CONCAT44(local_1b0._4_4_,uVar31);
            local_1b8 = CONCAT44(local_1b8._4_4_,0xf34);
            local_1a0 = uVar18;
            FUN_180015b40(uVar15,1,"[%s@%d] %d -> (%d, %s)",
                          "CControlDelegate::ParseFrameDataFromAddrStr");
          }
          pcVar20 = (char *)FUN_180071770(uVar13,"oriModuleGuid");
          if ((*(ushort *)(pcVar20 + 0xe) & 0x1000) == 0) {
            pcVar20 = (char *)(*(ulonglong *)(pcVar20 + 8) & 0xffffffffffff);
          }
          puVar21 = (uint *)FUN_180071770(uVar13,"oriModuleId");
          uVar2 = *puVar21;
          piVar11 = (int *)FUN_180071770(uVar13,"moduleId");
          iVar22 = *piVar11;
          local_110.QuadPart._0_4_ = iVar22;
          LVar4 = (LARGE_INTEGER)pLVar1->QuadPart;
          cVar6 = *(char *)(((LARGE_INTEGER *)(LVar4.QuadPart + 8))->QuadPart + 0x19);
          LVar27 = LVar4;
          LVar26.QuadPart = ((LARGE_INTEGER *)(LVar4.QuadPart + 8))->QuadPart;
          while (cVar6 == '\0') {
            if ((int)*(uint *)(LVar26.QuadPart + 0x20) < iVar22) {
              LVar23 = (LARGE_INTEGER)((LARGE_INTEGER *)(LVar26.QuadPart + 0x10))->QuadPart;
              LVar26 = LVar27;
            }
            else {
                    /* WARNING: Load size is inaccurate */
              LVar23.s = *LVar26.s;
            }
            LVar27 = LVar26;
            LVar26 = LVar23;
            cVar6 = *(char *)(LVar23.QuadPart + 0x19);
          }
          if ((LVar27.QuadPart == LVar4.QuadPart) ||
             (iVar22 < (int)*(uint *)(LVar27.QuadPart + 0x20))) {
            local_180 = &local_110;
            local_1b8 = FUN_180072340(pLVar1,iVar22,&local_180);
            FUN_180072390(pLVar1,&local_120,LVar27.QuadPart,local_1b8 + 0x20);
            LVar27 = local_120;
          }
          *(uint *)(LVar27.QuadPart + 0x28) = uVar2;
          if (*pcVar20 != '\0') {
            lVar17 = -1;
            do {
              lVar17 = lVar17 + 1;
            } while (pcVar20[lVar17] != '\0');
          }
          FUN_180006300((ulonglong *)(LVar27.QuadPart + 0x30),pcVar20);
        }
      }
      if (((local_188 == 2) &&
          (uVar30 = local_f8 & 0xffffffff, uVar13 = uStack_f0 & 0xffffffffffff,
          plVar14 = (longlong *)FUN_18006f2d0(&local_f8,&local_120),
          *plVar14 != uVar30 * 0x20 + uVar13)) &&
         (lVar17 = FUN_180071770(&local_f8,"globalModule"), *(short *)(lVar17 + 0xe) == 4)) {
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          uVar15 = FUN_18001db50();
          local_1b8 = CONCAT44(local_1b8._4_4_,0xf42);
          FUN_180015b40(uVar15,1,"[%s@%d] global module list:",
                        "CControlDelegate::ParseFrameDataFromAddrStr");
        }
        FUN_18006e680(lVar17,&local_120);
        uVar13 = *(ulonglong *)(local_120.QuadPart + 8) & 0xffffffffffff;
        uVar30 = (ulonglong)*(uint *)local_120 * 0x10 + uVar13;
        if (uVar13 != uVar30) {
          do {
            cVar6 = FUN_18001dbc0(1);
            if (cVar6 != '\0') {
              uVar18 = FUN_180071770(uVar13,"moduleName");
              if ((*(ushort *)(uVar18 + 0xe) & 0x1000) == 0) {
                uVar18 = *(ulonglong *)(uVar18 + 8) & 0xffffffffffff;
              }
              puVar19 = (undefined4 *)FUN_180071770(uVar13,"moduleId");
              uVar8 = *puVar19;
              if ((DAT_1802b2218 & 1) == 0) {
                DAT_1802b2218 = DAT_1802b2218 | 1;
                _DAT_1802b2230 = 1;
                DAT_1802b2238 = 0;
                DAT_1802b2240 = 0;
                uRam00000001802b2248 = 0;
                DAT_1802b2250 = 0;
                uRam00000001802b2258 = 0;
                DAT_1802b2260 = 0;
                uRam00000001802b2268 = 0;
                _DAT_1802b2270 = 0;
                atexit(thunk_FUN_18001da80);
              }
              local_1b0 = (double)CONCAT44(local_1b0._4_4_,uVar8);
              local_1b8 = CONCAT44(local_1b8._4_4_,0xf45);
              local_1a8 = uVar18;
              FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] (%d, %s)",
                            "CControlDelegate::ParseFrameDataFromAddrStr");
            }
            pcVar20 = (char *)FUN_180071770(uVar13,"moduleName");
            if ((*(ushort *)(pcVar20 + 0xe) & 0x1000) == 0) {
              pcVar20 = (char *)(*(ulonglong *)(pcVar20 + 8) & 0xffffffffffff);
            }
            puVar19 = (undefined4 *)FUN_180071770(uVar13,"moduleId");
            local_88 = *puVar19;
            local_68 = 0xf;
            local_70 = 0;
            local_80 = 0;
            lVar17 = 0;
            if (*pcVar20 != '\0') {
              lVar17 = -1;
              do {
                lVar17 = lVar17 + 1;
              } while (pcVar20[lVar17] != '\0');
            }
            FUN_180006300(&local_80,pcVar20,lVar17);
            LVar4 = local_198;
            puVar19 = *(undefined4 **)(local_198.QuadPart + 8);
            if ((&local_88 < puVar19) && (*(undefined4 **)local_198 <= &local_88)) {
              lVar17 = ((longlong)&local_88 - (longlong)*(undefined4 **)local_198) / 0x28;
              if (puVar19 == *(undefined4 **)(local_198.QuadPart + 0x10)) {
                FUN_18006e7d0(local_198.QuadPart);
              }
              puVar19 = *(undefined4 **)(LVar4.QuadPart + 8);
              if (puVar19 != (undefined4 *)0x0) {
                puVar24 = (undefined1 *)(*(ulonglong *)LVar4 + (lVar17 * 5 + 1) * 8);
                uVar8 = *(undefined4 *)(*(ulonglong *)LVar4 + lVar17 * 0x28);
LAB_1800546cf:
                *puVar19 = uVar8;
                *(undefined8 *)(puVar19 + 8) = 0xf;
                *(undefined8 *)(puVar19 + 6) = 0;
                *(undefined1 *)(puVar19 + 2) = 0;
                FUN_18001f540(puVar19 + 2,puVar24);
              }
            }
            else {
              if (puVar19 == *(undefined4 **)(local_198.QuadPart + 0x10)) {
                FUN_18006e7d0(local_198.QuadPart);
              }
              puVar19 = *(undefined4 **)(LVar4.QuadPart + 8);
              if (puVar19 != (undefined4 *)0x0) {
                puVar24 = &local_80;
                uVar8 = local_88;
                goto LAB_1800546cf;
              }
            }
            *(ulonglong *)(LVar4.QuadPart + 8) = *(ulonglong *)(LVar4.QuadPart + 8) + 0x28;
            if (0xf < local_68) {
              operator_delete((void *)CONCAT71(uStack_7f,local_80));
            }
            uVar13 = uVar13 + 0x10;
            uVar8 = local_190.s.LowPart;
          } while (uVar13 != uVar30);
        }
      }
    }
    BVar7 = QueryPerformanceFrequency(&local_120);
    dVar3 = 0.0;
    if ((BVar7 != 0) && (BVar7 = QueryPerformanceCounter(&local_198), dVar3 = 0.0, BVar7 != 0)) {
      dVar3 = ((double)local_198.QuadPart / (double)local_120.QuadPart) * DAT_18023a738;
    }
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar15 = FUN_18001db50();
      local_1b8 = CONCAT44(local_1b8._4_4_,0xf4e);
      local_1b0 = dVar3 - dVar5;
      FUN_180015b40(uVar15,2,"[%s@%d] [time] Parse module data used %.3fms",
                    "CControlDelegate::ParseFrameDataFromAddrStr");
    }
  }
  if (puStack_e0 != (undefined8 *)0x0) {
    FUN_18006ebb0();
  }
  free(local_c8);
  operator_delete(pvStack_d0);
  return uVar8;
}

