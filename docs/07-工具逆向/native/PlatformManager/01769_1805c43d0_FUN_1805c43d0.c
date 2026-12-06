
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c43d0(undefined8 param_1,longlong param_2,longlong *param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6)

{
  longlong *plVar1;
  code *pcVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong lVar13;
  longlong **pplVar14;
  longlong *plVar15;
  longlong lVar16;
  ulonglong uVar17;
  longlong lVar18;
  char *pcVar19;
  ulonglong uVar20;
  ulonglong uVar21;
  undefined *puVar22;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined8 extraout_XMM0_Qa_04;
  undefined8 extraout_XMM0_Qa_05;
  undefined8 extraout_XMM0_Qa_06;
  undefined8 extraout_XMM0_Qa_07;
  undefined8 extraout_XMM0_Qa_08;
  undefined1 auStack_138 [32];
  undefined4 uStack_118;
  undefined *puStack_110;
  undefined4 uStack_108;
  undefined4 uStack_104;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  longlong *plStack_e8;
  ulonglong uStack_e0;
  longlong *plStack_d8;
  ulonglong uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_f0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  uStack_f8 = param_5;
  uStack_100 = param_6;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_118 = 0x218;
      FUN_18057a4b0(uVar6,4,&UNK_1807d1fe8,&UNK_1807d2010);
    }
  }
  else {
    lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d1fd8);
    if (lVar7 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c537b;
      uVar6 = FUN_18057a310();
      uStack_118 = 0x220;
      puVar22 = &UNK_1807d1fa8;
    }
    else {
      for (plVar12 = *(longlong **)(lVar7 + 0x28); plVar12 != (longlong *)0x0;
          plVar12 = (longlong *)plVar12[9]) {
        lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
        if (lVar7 != 0) {
          lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
          if (lVar7 != 0) {
            plVar12 = *(longlong **)(lVar7 + 0x28);
            goto joined_r0x0001805c44e8;
          }
          break;
        }
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c537b;
      uVar6 = FUN_18057a310();
      uStack_118 = 0x228;
      puVar22 = &UNK_1807d20c8;
    }
    FUN_18057a4b0(uVar6,4,puVar22,&UNK_1807d2010);
  }
  goto code_r0x0001805c537b;
joined_r0x0001805c44e8:
  if (plVar12 == (longlong *)0x0) goto code_r0x0001805c5306;
  lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
  if (lVar8 != 0) {
    lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar8 != 0) goto code_r0x0001805c4530;
    goto code_r0x0001805c5306;
  }
  plVar12 = (longlong *)plVar12[9];
  goto joined_r0x0001805c44e8;
code_r0x0001805c4530:
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  uStack_c8 = _UNK_1807ee870;
  uStack_c0 = _UNK_1807ee878;
  uStack_b8 = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807c90ad,0);
  FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  lVar13 = lVar8 + 0x50;
  for (lVar10 = *(longlong *)(lVar8 + 0x88); lVar10 != lVar13; lVar10 = *(longlong *)(lVar10 + 0x38)
      ) {
    lVar18 = 0;
    while (lVar16 = lVar18 + 1,
          *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar18) == (&UNK_1807d1d64)[lVar18]) {
      lVar18 = lVar16;
      if (lVar16 == 6) {
        if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805c528e;
        uVar4 = atoi();
        uStack_c8 = CONCAT44(uStack_c8._4_4_,uVar4);
        lVar10 = *(longlong *)(lVar8 + 0x88);
        goto code_r0x0001805c45d8;
      }
    }
  }
code_r0x0001805c528e:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_110 = &UNK_1807d1d64;
    uStack_118 = 0x23c;
    FUN_18057a4b0(uVar6,4,&UNK_1807d2048,&UNK_1807d2010);
  }
  goto code_r0x0001805c52cd;
code_r0x0001805c45d8:
  if (lVar10 == lVar13) goto code_r0x0001805c5262;
  iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1d70);
  if (iVar5 == 0) goto code_r0x0001805c45ff;
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto code_r0x0001805c45d8;
code_r0x0001805c45ff:
  if (*(longlong *)(lVar10 + 0x28) == -0x10) {
code_r0x0001805c5262:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c52cd;
    uVar6 = FUN_18057a310();
    puStack_110 = &UNK_1807d1d70;
    uStack_118 = 0x244;
  }
  else {
    puVar9 = (undefined1 *)FUN_1806ab400(&plStack_e8);
    if (&uStack_b0 != puVar9) {
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      FUN_180581c90(&uStack_b0,puVar9);
    }
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(plStack_e8);
    }
    lVar10 = *(longlong *)(lVar8 + 0x88);
    while( true ) {
      if (lVar10 == lVar13) goto code_r0x0001805c521a;
      iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10);
      if (iVar5 == 0) break;
      lVar10 = *(longlong *)(lVar10 + 0x38);
    }
    if (*(longlong *)(lVar10 + 0x28) != -0x10) {
      uVar4 = atoi();
      uStack_c8 = CONCAT44(uVar4,(undefined4)uStack_c8);
      for (lVar10 = *(longlong *)(lVar8 + 0x88); lVar10 != lVar13;
          lVar10 = *(longlong *)(lVar10 + 0x38)) {
        iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10);
        if (iVar5 == 0) {
          if (*(longlong *)(lVar10 + 0x28) != -0x10) {
            uVar4 = atoi();
            uStack_c0 = CONCAT44(uStack_c0._4_4_,uVar4);
            goto code_r0x0001805c4741;
          }
          break;
        }
      }
      cVar3 = FUN_18057a5b0();
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_110 = &UNK_1807d2170;
        uStack_118 = 0x255;
        FUN_18057a4b0(uVar6,3,&UNK_1807d2048,&UNK_1807d2010);
      }
      uStack_c0 = CONCAT44(uStack_c0._4_4_,100);
code_r0x0001805c4741:
      for (lVar10 = *(longlong *)(lVar8 + 0x88); lVar10 != lVar13;
          lVar10 = *(longlong *)(lVar10 + 0x38)) {
        lVar18 = 0;
        while (lVar16 = lVar18 + 1,
              *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar18) == (&UNK_1807d1de8)[lVar18]) {
          lVar18 = lVar16;
          if (lVar16 == 5) {
            pcVar19 = (char *)(*(longlong *)(lVar10 + 0x28) + 0x10);
            goto code_r0x0001805c478e;
          }
        }
      }
      pcVar19 = (char *)0x0;
code_r0x0001805c478e:
      if (pcVar19 == (char *)0x0) {
        puVar9 = (undefined1 *)FUN_18058c670(&plStack_e8);
        uVar6 = extraout_XMM0_Qa;
        if (&uStack_90 != puVar9) {
          if (0xf < uStack_78) {
            __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
          }
          uStack_78 = 0xf;
          uStack_80 = 0;
          uStack_90 = 0;
          uVar6 = FUN_180581c90(&uStack_90,puVar9);
        }
        if (0xf < uStack_d0) {
          uVar6 = __3_YAXPEAX_Z(plStack_e8);
        }
      }
      else {
        if (*pcVar19 == '\0') {
          lVar10 = 0;
        }
        else {
          lVar10 = -1;
          do {
            lVar10 = lVar10 + 1;
          } while (pcVar19[lVar10] != '\0');
        }
        uVar6 = FUN_180577de0(&uStack_90,pcVar19,lVar10);
      }
      for (lVar10 = *(longlong *)(lVar8 + 0x88); lVar10 != lVar13;
          lVar10 = *(longlong *)(lVar10 + 0x38)) {
        iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d2160);
        uVar6 = extraout_XMM0_Qa_00;
        if (iVar5 == 0) {
          if (*(longlong *)(lVar10 + 0x28) != -0x10) {
            uVar4 = atoi();
            uStack_c0 = CONCAT44(uVar4,(undefined4)uStack_c0);
            uVar6 = extraout_XMM0_Qa_01;
            goto code_r0x0001805c485f;
          }
          break;
        }
      }
      uStack_c0 = uStack_c0 & 0xffffffff;
code_r0x0001805c485f:
      for (lVar10 = *(longlong *)(lVar8 + 0x88); lVar10 != lVar13;
          lVar10 = *(longlong *)(lVar10 + 0x38)) {
        iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d2150);
        uVar6 = extraout_XMM0_Qa_02;
        if (iVar5 == 0) {
          if (*(longlong *)(lVar10 + 0x28) != -0x10) {
            uStack_b8 = atoi();
            uVar6 = extraout_XMM0_Qa_03;
            goto code_r0x0001805c48af;
          }
          break;
        }
      }
      uStack_b8 = 0;
code_r0x0001805c48af:
      lVar13 = *param_3;
      lVar10 = FUN_1805d2890(uVar6,lVar13,*(undefined8 *)(lVar13 + 8),&uStack_c8);
      if (param_3[1] == 0x276276276276275) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      param_3[1] = param_3[1] + 1;
      *(longlong *)(lVar13 + 8) = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      for (plVar12 = *(longlong **)(lVar8 + 0x48); plVar12 != (longlong *)0x0;
          plVar12 = (longlong *)plVar12[9]) {
        lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
        if (lVar8 != 0) {
          lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
          goto code_r0x0001805c492d;
        }
      }
      lVar8 = 0;
code_r0x0001805c492d:
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
      }
      uStack_78 = 0xf;
      uStack_80 = 0;
      uStack_90 = 0;
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      if (lVar8 == 0) goto code_r0x0001805c4968;
      goto code_r0x0001805c4530;
    }
code_r0x0001805c521a:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c52cd;
    uVar6 = FUN_18057a310();
    puStack_110 = &UNK_1807d2030;
    uStack_118 = 0x24d;
  }
  FUN_18057a4b0(uVar6,4,&UNK_1807d2048,&UNK_1807d2010);
code_r0x0001805c52cd:
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
  }
  goto code_r0x0001805c537b;
code_r0x0001805c4a13:
  for (plVar15 = (longlong *)plVar12[0x11]; plVar15 != plVar12 + 10;
      plVar15 = (longlong *)plVar15[7]) {
    lVar13 = 0;
    while (lVar10 = lVar13 + 1, *(char *)(plVar15[4] + 0x10 + lVar13) == (&UNK_1807d1d64)[lVar13]) {
      lVar13 = lVar10;
      if (lVar10 == 6) {
        if (plVar15[5] == -0x10) goto code_r0x0001805c4b49;
        uStack_104 = atoi();
        lVar13 = FUN_1805a2b50();
        if (uVar20 == 0xaaaaaaaaaaaaaa9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        uVar20 = uVar20 + 1;
        plVar11[1] = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        uStack_e0 = uVar20;
        goto code_r0x0001805c4aa0;
      }
    }
  }
code_r0x0001805c4b49:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_110 = &UNK_1807d1d64;
    uStack_118 = 0x2a0;
    FUN_18057a4b0(uVar6,4,&UNK_1807d1e28,&UNK_1807d2010);
  }
  plVar12 = (longlong *)*plVar11;
  *plVar11 = (longlong)plVar11;
  plVar11[1] = (longlong)plVar11;
  while (plVar12 != plVar11) {
    plVar12 = (longlong *)*plVar12;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(plVar11);
  goto code_r0x0001805c537b;
  while (lVar13 = (**(code **)(*plVar12 + 0x30))(plVar12), lVar13 == 0) {
code_r0x0001805c4aa0:
    plVar12 = (longlong *)plVar12[9];
    if (plVar12 == (longlong *)0x0) goto code_r0x0001805c4acc;
  }
  plVar12 = (longlong *)(**(code **)(*plVar12 + 0x30))(plVar12);
  if (plVar12 == (longlong *)0x0) goto code_r0x0001805c4acc;
  goto code_r0x0001805c4a13;
code_r0x0001805c4acc:
  if ((uVar20 != 0) && (pplVar14 = (longlong **)FUN_18059f550(param_4), pplVar14 != &plStack_e8)) {
    FUN_1805a2030(pplVar14);
  }
code_r0x0001805c4af6:
  lVar8 = FUN_1806ac7a0(lVar8);
  plVar12 = (longlong *)*plVar11;
  *plVar11 = (longlong)plVar11;
  plVar11[1] = (longlong)plVar11;
  uStack_e0 = 0;
  while (plVar12 != plVar11) {
    plVar12 = (longlong *)*plVar12;
    __3_YAXPEAX_Z();
  }
  __3_YAXPEAX_Z(plVar11);
  goto code_r0x0001805c498e;
joined_r0x0001805c4ced:
  if (plVar15 != (longlong *)0x0) {
    for (plVar1 = (longlong *)plVar15[0x11]; plVar1 != plVar15 + 10; plVar1 = (longlong *)plVar1[7])
    {
      lVar13 = 0;
      while (lVar10 = lVar13 + 1, *(char *)(plVar1[4] + 0x10 + lVar13) == (&UNK_1807d1d64)[lVar13])
      {
        lVar13 = lVar10;
        if (lVar10 == 6) {
          if (plVar1[5] == -0x10) goto code_r0x0001805c4f49;
          uStack_108 = atoi();
          lVar13 = FUN_1805a2b50(extraout_XMM0_Qa_07,plVar12,plVar12[1],&uStack_108);
          if (uVar21 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            pcVar2 = (code *)swi(3);
            (*pcVar2)();
            return;
          }
          uVar21 = uVar21 + 1;
          plVar12[1] = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          uStack_e0 = uVar21;
          goto code_r0x0001805c4d99;
        }
      }
    }
code_r0x0001805c4f49:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c506c;
    uVar6 = FUN_18057a310();
    puStack_110 = &UNK_1807d1d64;
    uStack_118 = 0x2d8;
    puVar22 = &UNK_1807d1e28;
    goto code_r0x0001805c5056;
  }
  goto code_r0x0001805c4dc5;
  while (lVar13 = (**(code **)(*plVar15 + 0x30))(plVar15), lVar13 == 0) {
code_r0x0001805c4d99:
    plVar15 = (longlong *)plVar15[9];
    if (plVar15 == (longlong *)0x0) goto code_r0x0001805c4dc5;
  }
  plVar15 = (longlong *)(**(code **)(*plVar15 + 0x30))();
  goto joined_r0x0001805c4ced;
code_r0x0001805c4dc5:
  lVar13 = FUN_1806ac6c0(lVar8,&UNK_1807d1e10);
  if (lVar13 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_110 = &UNK_1807d1e10;
      uStack_118 = 0x2e4;
      FUN_18057a4b0(uVar6,4,&UNK_1807d1e60,&UNK_1807d2010);
    }
code_r0x0001805c506c:
    FUN_18059dc80(&plStack_e8);
    goto code_r0x0001805c537b;
  }
  plVar12 = *(longlong **)(lVar13 + 0x28);
joined_r0x0001805c4de7:
  if (plVar12 != (longlong *)0x0) {
    lVar13 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar13 == 0) goto code_r0x0001805c4dfe;
    lVar13 = (**(code **)(*plVar12 + 0x30))();
joined_r0x0001805c4e1b:
    if (lVar13 != 0) {
      for (lVar10 = *(longlong *)(lVar13 + 0x88); lVar10 != lVar13 + 0x50;
          lVar10 = *(longlong *)(lVar10 + 0x38)) {
        lVar18 = 0;
        while (lVar16 = lVar18 + 1,
              *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar18) == (&UNK_1807d1d64)[lVar18]) {
          lVar18 = lVar16;
          if (lVar16 == 6) {
            if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805c4f91;
            uStack_108 = atoi();
            lVar13 = FUN_1805a2b50(extraout_XMM0_Qa_08,plVar11,plVar11[1],&uStack_108);
            if (uVar20 == 0xaaaaaaaaaaaaaa9) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            uVar20 = uVar20 + 1;
            plVar11[1] = lVar13;
            **(longlong **)(lVar13 + 8) = lVar13;
            uStack_d0 = uVar20;
            lVar13 = FUN_1806ac7a0();
            goto joined_r0x0001805c4e1b;
          }
        }
      }
code_r0x0001805c4f91:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_110 = &UNK_1807d1d64;
        uStack_118 = 0x2ef;
        puVar22 = &UNK_1807d1f00;
        goto code_r0x0001805c5056;
      }
      goto code_r0x0001805c506c;
    }
  }
  pplVar14 = (longlong **)FUN_18059f490(uStack_f8);
  if (pplVar14 != &plStack_e8) {
    FUN_1805a2030(pplVar14);
  }
  if (pplVar14 + 2 != &plStack_d8) {
    FUN_1805a2030();
  }
  lVar8 = FUN_1806ac7a0(lVar8);
  uVar6 = FUN_18059dc80();
  if (lVar8 == 0) goto code_r0x0001805c507d;
  goto code_r0x0001805c4c30;
code_r0x0001805c4dfe:
  plVar12 = (longlong *)plVar12[9];
  goto joined_r0x0001805c4de7;
code_r0x0001805c5306:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_118 = 0x231;
    FUN_18057a4b0(uVar6,4,&UNK_1807d2088,&UNK_1807d2010);
  }
  goto code_r0x0001805c537b;
code_r0x0001805c4968:
  lVar7 = FUN_1806ac7a0(lVar7);
  if (lVar7 != 0) {
    uStack_108 = 0;
    lVar8 = FUN_1806ac680(lVar7);
code_r0x0001805c498e:
    uVar20 = 0;
    if (lVar8 != 0) {
      for (lVar13 = *(longlong *)(lVar8 + 0x88); lVar13 != lVar8 + 0x50;
          lVar13 = *(longlong *)(lVar13 + 0x38)) {
        uVar21 = uVar20;
        while (uVar17 = uVar21 + 1,
              *(char *)(*(longlong *)(lVar13 + 0x20) + 0x10 + uVar21) == (&UNK_1807d1d64)[uVar21]) {
          uVar21 = uVar17;
          if (uVar17 == 6) {
            if (*(longlong *)(lVar13 + 0x28) == -0x10) goto code_r0x0001805c4bb8;
            uStack_108 = atoi();
            uStack_e0 = 0;
            plVar11 = (longlong *)FUN_1805a18b0(extraout_XMM0_Qa_04,0);
            plStack_e8 = plVar11;
            plVar12 = (longlong *)FUN_1806ac680(lVar8);
            if (plVar12 == (longlong *)0x0) goto code_r0x0001805c4af6;
            goto code_r0x0001805c4a13;
          }
        }
      }
code_r0x0001805c4bb8:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_110 = &UNK_1807d1d64;
        uStack_118 = 0x293;
        FUN_18057a4b0(uVar6,4,&UNK_1807d2100,&UNK_1807d2010);
      }
      goto code_r0x0001805c537b;
    }
    lVar7 = FUN_1806ac7a0(lVar7);
    if (lVar7 == 0) goto code_r0x0001805c537b;
    uStack_104 = 0;
    lVar8 = FUN_1806ac680();
    uVar6 = extraout_XMM0_Qa_05;
    if (lVar8 != 0) {
code_r0x0001805c4c30:
      uVar20 = 0;
      uStack_e0 = 0;
      plVar12 = (longlong *)FUN_1805a18b0(uVar6,0,0);
      plStack_d8 = (longlong *)0x0;
      uStack_d0 = 0;
      plStack_e8 = plVar12;
      plVar11 = (longlong *)FUN_1805a18b0(extraout_XMM0_Qa_06,0,0);
      for (lVar13 = *(longlong *)(lVar8 + 0x88); plStack_d8 = plVar11, lVar13 != lVar8 + 0x50;
          lVar13 = *(longlong *)(lVar13 + 0x38)) {
        lVar10 = 0;
        while (lVar18 = lVar10 + 1,
              *(char *)(*(longlong *)(lVar13 + 0x20) + 0x10 + lVar10) == (&UNK_1807d1d64)[lVar10]) {
          lVar10 = lVar18;
          if (lVar18 == 6) {
            if (*(longlong *)(lVar13 + 0x28) == -0x10) goto code_r0x0001805c502c;
            uStack_104 = atoi();
            lVar13 = FUN_1806ac6c0(lVar8,&UNK_1807d1e90);
            if (lVar13 != 0) {
              plVar15 = (longlong *)FUN_1806ac680();
              uVar21 = uVar20;
              goto joined_r0x0001805c4ced;
            }
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 == '\0') goto code_r0x0001805c506c;
            uVar6 = FUN_18057a310();
            puStack_110 = &UNK_1807d1e90;
            uStack_118 = 0x2cd;
            puVar22 = &UNK_1807d1e60;
            goto code_r0x0001805c5056;
          }
        }
      }
code_r0x0001805c502c:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_110 = &UNK_1807d1d64;
        uStack_118 = 0x2c5;
        puVar22 = &UNK_1807d1da8;
code_r0x0001805c5056:
        FUN_18057a4b0(uVar6,4,puVar22,&UNK_1807d2010);
      }
      goto code_r0x0001805c506c;
    }
code_r0x0001805c507d:
    lVar7 = FUN_1806ac7a0(lVar7);
    if (lVar7 != 0) {
      uStack_d0 = 0xf;
      plStack_d8 = (longlong *)0x0;
      plStack_e8 = (longlong *)((ulonglong)plStack_e8 & 0xffffffffffffff00);
      FUN_180577de0(&plStack_e8,&UNK_1807c90ad,0);
      lVar7 = FUN_1806ac680(lVar7);
      uVar6 = uStack_100;
      for (; lVar7 != 0; lVar7 = FUN_1806ac7a0(lVar7)) {
        lVar8 = *(longlong *)(lVar7 + 0x88);
        while( true ) {
          if (lVar8 == lVar7 + 0x50) goto code_r0x0001805c5191;
          iVar5 = func_0x0001807466d6(*(longlong *)(lVar8 + 0x20) + 0x10,&UNK_1807d1ef0);
          if (iVar5 == 0) break;
          lVar8 = *(longlong *)(lVar8 + 0x38);
        }
        if (*(longlong *)(lVar8 + 0x28) == -0x10) {
code_r0x0001805c5191:
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_110 = &UNK_1807d1ef0;
            uStack_118 = 0x30d;
            FUN_18057a4b0(uVar6,4,&UNK_1807d1eb0,&UNK_1807d2010);
          }
          if (0xf < uStack_d0) {
            __3_YAXPEAX_Z(plStack_e8);
          }
          goto code_r0x0001805c537b;
        }
        pplVar14 = (longlong **)FUN_1806ab400(auStack_68);
        if (&plStack_e8 != pplVar14) {
          if (0xf < uStack_d0) {
            __3_YAXPEAX_Z(plStack_e8);
          }
          uStack_d0 = 0xf;
          plStack_d8 = (longlong *)0x0;
          plStack_e8 = (longlong *)((ulonglong)plStack_e8 & 0xffffffffffffff00);
          FUN_180581c90(&plStack_e8,pplVar14);
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(auStack_68[0]);
        }
        FUN_18059f1d0(uVar6,&plStack_e8);
      }
      if (0xf < uStack_d0) {
        __3_YAXPEAX_Z(plStack_e8);
      }
    }
  }
code_r0x0001805c537b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_138);
  return;
}

