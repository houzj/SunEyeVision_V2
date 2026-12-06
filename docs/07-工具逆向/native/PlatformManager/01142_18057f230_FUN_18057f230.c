
/* WARNING: Removing unreachable block (ram,0x00018057f603) */
/* WARNING: Removing unreachable block (ram,0x00018057f742) */
/* WARNING: Removing unreachable block (ram,0x0001805800da) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057f230(longlong param_1,longlong *param_2,char *param_3,undefined8 param_4,
                  longlong param_5,int *param_6,int *param_7,longlong *param_8)

{
  code *pcVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  int *piVar6;
  char cVar7;
  int iVar8;
  int iVar9;
  undefined2 *puVar10;
  undefined8 uVar11;
  undefined2 *puVar12;
  longlong lVar13;
  short *psVar14;
  undefined2 *puVar15;
  char *pcVar16;
  undefined1 *puVar17;
  short *psVar18;
  char *pcVar19;
  ulonglong uVar20;
  ulonglong uVar21;
  longlong *plVar22;
  undefined4 uVar23;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_1f8 [32];
  longlong lStack_1d8;
  longlong lStack_1d0;
  undefined8 uStack_1c8;
  int iStack_1b8;
  longlong *plStack_1b0;
  longlong lStack_1a8;
  int iStack_1a0;
  int iStack_19c;
  int aiStack_198 [2];
  undefined8 *puStack_190;
  undefined8 *puStack_188;
  undefined8 uStack_180;
  int iStack_178;
  int iStack_174;
  undefined8 uStack_170;
  longlong lStack_168;
  longlong *plStack_160;
  int *piStack_158;
  longlong lStack_150;
  undefined8 uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined2 uStack_120;
  undefined6 uStack_11e;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined2 uStack_100;
  undefined6 uStack_fe;
  ulonglong uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined1 uStack_df;
  undefined6 uStack_de;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  longlong lStack_b0;
  ulonglong uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined2 uStack_80;
  undefined6 uStack_7e;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  lStack_168 = param_5;
  piStack_158 = param_7;
  plStack_160 = param_8;
  plStack_1b0 = param_2;
  lStack_150 = param_1;
  if (((*param_2 == 0) || (param_3 == (char *)0x0)) || (param_7 == (int *)0x0)) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd06);
      FUN_18057a4b0(uVar11,4,&UNK_1807c9af8,&UNK_1807c9ac8);
    }
    goto code_r0x000180580216;
  }
  puVar15 = (undefined2 *)(param_1 + 8);
  FUN_180582c10(puVar15,&UNK_1807c92c0,0);
  FUN_180582c10(param_1 + 0x28,&UNK_1807c92c0,0);
  puStack_190 = (undefined8 *)0x0;
  puStack_188 = (undefined8 *)0x0;
  uVar20 = 0;
  uStack_180 = 0;
  FUN_180581b10(&puStack_190);
  uStack_108 = 7;
  uStack_110 = 0;
  uStack_120 = 0;
  uVar23 = FUN_180582c10(&uStack_120,&UNK_1807c92c0,0);
  puVar10 = (undefined2 *)FUN_18057b460(uVar23,&uStack_e0,param_3);
  if (&uStack_120 != puVar10) {
    if (7 < uStack_108) {
      __3_YAXPEAX_Z(CONCAT62(uStack_11e,uStack_120));
    }
    uStack_108 = 7;
    uStack_110 = 0;
    uStack_120 = 0;
    FUN_180582320(&uStack_120,puVar10);
  }
  if (7 < uStack_c8) {
    __3_YAXPEAX_Z(CONCAT62(uStack_de,CONCAT11(uStack_df,uStack_e0)));
  }
  uStack_c8 = 7;
  uStack_d0 = 0;
  uStack_e0 = 0;
  uStack_df = 0;
  FUN_180582500(&uStack_e0,&uStack_120,0,0xffffffffffffffff);
  iVar8 = FUN_18057b070(param_1,&uStack_e0,&puStack_190);
  iStack_1b8 = iVar8;
  if (iVar8 != 0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar8);
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd1b);
      FUN_18057a4b0(uVar11,4,&UNK_1807c9b28,&UNK_1807c9ac8);
    }
    if (7 < uStack_108) {
      __3_YAXPEAX_Z(CONCAT62(uStack_11e,uStack_120));
    }
    puVar4 = puStack_188;
    uStack_108 = 7;
    uStack_110 = 0;
    uStack_120 = 0;
    puVar2 = puStack_190;
    if (puStack_190 != (undefined8 *)0x0) {
      for (; puVar2 != puVar4; puVar2 = puVar2 + 4) {
        if (7 < (ulonglong)puVar2[3]) {
          __3_YAXPEAX_Z(*puVar2);
        }
        puVar2[3] = 7;
        puVar2[2] = 0;
        *(undefined2 *)puVar2 = 0;
      }
      __3_YAXPEAX_Z(puStack_190);
    }
    goto code_r0x000180580216;
  }
  uStack_e8 = 7;
  uStack_f0 = 0;
  uStack_100 = 0;
  FUN_180582500(&uStack_100,&uStack_120,0,0xffffffffffffffff);
  if (uStack_f0 <= uStack_f0 - 1) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  puVar10 = (undefined2 *)CONCAT62(uStack_fe,uStack_100);
  puVar12 = &uStack_100;
  if (7 < uStack_e8) {
    puVar12 = puVar10;
  }
  if (puVar12[uStack_f0 - 1] == 0x5c) {
    uVar11 = FUN_1805818d0(&uStack_100,&uStack_e0,0);
    FUN_180581790(puVar15,uVar11);
    if (7 < uStack_c8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_de,CONCAT11(uStack_df,uStack_e0)));
    }
    lVar13 = FUN_1805828b0(puVar15,&UNK_1807c92bc);
  }
  else {
    if (puVar15 != &uStack_100) {
      FUN_180582500(puVar15,&uStack_100,0,0xffffffffffffffff);
      puVar10 = (undefined2 *)CONCAT62(uStack_fe,uStack_100);
    }
    uVar21 = uStack_e8;
    if (uStack_f0 != 0) {
      puVar15 = &uStack_100;
      if (7 < uStack_e8) {
        puVar15 = puVar10;
      }
      psVar18 = puVar15 + (uStack_f0 - 1);
      while( true ) {
        lVar13 = 1;
        psVar14 = (short *)&UNK_1807c92bc;
        do {
          if (*psVar14 == *psVar18) {
            puVar15 = &uStack_100;
            if (7 < uVar21) {
              puVar15 = puVar10;
            }
            lVar13 = (longlong)psVar18 - (longlong)puVar15 >> 1;
            goto code_r0x00018057f672;
          }
          psVar14 = psVar14 + 1;
          lVar13 = lVar13 + -1;
        } while (lVar13 != 0);
        psVar14 = (short *)func_0x0001805818c0(&uStack_100);
        if (psVar18 == psVar14) break;
        psVar18 = psVar18 + -1;
      }
    }
    lVar13 = -1;
code_r0x00018057f672:
    puVar15 = &uStack_100;
  }
  uVar11 = FUN_1805818d0(puVar15,&uStack_e0,lVar13 + 1,0xffffffffffffffff);
  FUN_180581790(param_1 + 0x28,uVar11);
  if (7 < uStack_c8) {
    __3_YAXPEAX_Z(CONCAT62(uStack_de,CONCAT11(uStack_df,uStack_e0)));
  }
  lStack_1a8 = 0;
  uStack_170 = 0;
  uStack_88 = 0xf;
  uStack_90 = 0;
  uStack_a0 = 0;
  uStack_a8 = 0xf;
  lStack_b0 = 0;
  uStack_c0 = 0;
  uVar21 = uVar20;
  if (*param_3 != '\0') {
    uVar21 = 0xffffffffffffffff;
    do {
      uVar21 = uVar21 + 1;
    } while (param_3[uVar21] != '\0');
  }
  FUN_180577de0(&uStack_c0,param_3,uVar21);
  if (lStack_b0 == 0) {
code_r0x00018057f8a7:
    FUN_180577de0(&uStack_a0,&UNK_1807c95a8,0xc);
    FUN_180581e20(&uStack_a0,&UNK_1807c95b8,1);
  }
  else {
    puVar17 = &uStack_c0;
    if (0xf < uStack_a8) {
      puVar17 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
    }
    pcVar19 = puVar17 + lStack_b0 + -1;
    while (lVar13 = memchr(&UNK_1807c9448,(int)*pcVar19,2), lVar13 == 0) {
      pcVar16 = (char *)func_0x000180577f10(&uStack_c0);
      if (pcVar19 == pcVar16) goto code_r0x00018057f8a7;
      pcVar19 = pcVar19 + -1;
    }
    puVar17 = &uStack_c0;
    if (0xf < uStack_a8) {
      puVar17 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
    }
    if ((longlong)pcVar19 - (longlong)puVar17 == -1) goto code_r0x00018057f8a7;
    uVar11 = FUN_1805815f0(&uStack_c0,auStack_60,((longlong)pcVar19 - (longlong)puVar17) + 1,
                           0xffffffffffffffff);
    puVar17 = (undefined1 *)FUN_180583260(&uStack_e0,uVar11,&UNK_1807c95b8);
    if (&uStack_a0 != puVar17) {
      if (0xf < uStack_88) {
        __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
      }
      uStack_88 = 0xf;
      uStack_90 = 0;
      uStack_a0 = 0;
      FUN_180581c90(&uStack_a0,puVar17);
    }
    if (0xf < uStack_c8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_de,CONCAT11(uStack_df,uStack_e0)));
    }
    uStack_c8 = 0xf;
    uStack_d0 = 0;
    uStack_e0 = 0;
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(auStack_60[0]);
    }
  }
  uStack_128 = 0xf;
  uStack_130 = 0;
  uStack_140 = 0;
  if (param_6 != (int *)0x0) {
    cVar7 = FUN_18057a5b0(2);
    uVar21 = uVar20;
    lVar13 = lStack_168;
    plVar22 = plStack_1b0;
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd58);
      FUN_18057a4b0(uVar11,2,&UNK_1807c9b60,&UNK_1807c9ac8);
      lVar13 = lStack_168;
      plVar22 = plStack_1b0;
    }
    while (iVar8 = (int)uVar21, iVar8 < *param_6) {
      puVar17 = (undefined1 *)
                FUN_180583670(auStack_60,&uStack_a0,param_6 + (longlong)iVar8 * 0x20 + 1);
      uVar23 = extraout_XMM0_Da;
      if (&uStack_140 != puVar17) {
        if (0xf < uStack_128) {
          __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
        }
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
        uVar23 = FUN_180581c90(&uStack_140,puVar17);
      }
      if (0xf < uStack_48) {
        uVar23 = __3_YAXPEAX_Z(auStack_60[0]);
      }
      iVar9 = FUN_18057e000(uVar23,param_6 + (longlong)iVar8 * 0x20 + 0x11,&lStack_1a8);
      uVar23 = extraout_XMM0_Da_00;
      iStack_1b8 = iVar9;
      if (iVar9 != 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar11 = FUN_18057a310();
          lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar9);
          lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd60);
          FUN_18057a4b0(uVar11,4,&UNK_1807c95c0);
        }
        iStack_174 = iVar9;
        uVar23 = func_0x0001807464e2(&iStack_174,&UNK_18084e2c8);
      }
      lVar3 = lStack_1a8;
      uStack_1c8 = uStack_170;
      lStack_1d0 = lStack_1a8;
      lStack_1d8 = lVar13;
      iVar9 = FUN_18057da80(uVar23,plVar22);
      iStack_1b8 = iVar9;
      if (iVar9 != 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar11 = FUN_18057a310();
          lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar9);
          lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd67);
          FUN_18057a4b0(uVar11,4);
        }
        iStack_19c = iVar9;
        func_0x0001807464e2(&iStack_19c,&UNK_18084e2c8);
      }
      if (lVar3 != 0) {
        ___V_YAXPEAX_Z(lVar3);
        lStack_1a8 = 0;
      }
      uVar21 = (ulonglong)(iVar8 + 1);
    }
    cVar7 = FUN_18057a5b0(2);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd71);
      FUN_18057a4b0(uVar11,2,&UNK_1807c9b98,&UNK_1807c9ac8);
    }
  }
  cVar7 = FUN_18057a5b0(2);
  uVar21 = uVar20;
  lVar13 = lStack_168;
  if (cVar7 != '\0') {
    uVar11 = FUN_18057a310();
    lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd75);
    FUN_18057a4b0(uVar11,2,&UNK_1807c9bd0,&UNK_1807c9ac8);
    lVar13 = lStack_168;
  }
  while (piVar6 = piStack_158, iVar8 = (int)uVar21, iVar8 < *piStack_158) {
    puVar17 = (undefined1 *)
              FUN_180583670(auStack_60,&uStack_a0,piStack_158 + (longlong)iVar8 * 0x14 + 6);
    if (&uStack_140 != puVar17) {
      if (0xf < uStack_128) {
        __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
      }
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      FUN_180581c90(&uStack_140,puVar17);
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(auStack_60[0]);
    }
    lStack_1d0 = *(longlong *)(piVar6 + (longlong)iVar8 * 0x14 + 2);
    uStack_1c8 = *(undefined8 *)(piVar6 + (longlong)iVar8 * 0x14 + 4);
    lStack_1d8 = lVar13;
    iVar9 = FUN_18057da80(lStack_1d0,plStack_1b0);
    iStack_1b8 = iVar9;
    if (iVar9 != 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar11 = FUN_18057a310();
        lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar9);
        lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd7e);
        FUN_18057a4b0(uVar11,4);
      }
      iStack_178 = iVar9;
      func_0x0001807464e2(&iStack_178,&UNK_18084e2c8);
    }
    uVar21 = (ulonglong)(iVar8 + 1);
  }
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar11 = FUN_18057a310();
    lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd82);
    FUN_18057a4b0(uVar11,2,&UNK_1807c9c38,&UNK_1807c9ac8);
  }
  plVar5 = plStack_160;
  plVar22 = plStack_1b0;
  if ((plStack_160 != (longlong *)0x0) && (*plStack_160 != 0)) {
    cVar7 = FUN_18057a5b0(2);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd87);
      FUN_18057a4b0(uVar11,2,&UNK_1807c9c60,&UNK_1807c9ac8);
    }
    puVar17 = (undefined1 *)FUN_180583670(auStack_60,&uStack_a0,plVar5 + 1);
    uVar23 = extraout_XMM0_Da_01;
    if (&uStack_140 != puVar17) {
      if (0xf < uStack_128) {
        __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
      }
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      uVar23 = FUN_180581c90(&uStack_140,puVar17);
    }
    if (0xf < uStack_48) {
      uVar23 = __3_YAXPEAX_Z(auStack_60[0]);
    }
    plVar22 = plStack_1b0;
    puVar17 = &uStack_140;
    if (0xf < uStack_128) {
      puVar17 = (undefined1 *)CONCAT71(uStack_13f,uStack_140);
    }
    lStack_1d0 = *plVar5;
    lStack_1d8 = lVar13;
    iVar8 = FUN_180580b00(uVar23,plStack_1b0,puVar17);
    iStack_1b8 = iVar8;
    if (iVar8 != 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar11 = FUN_18057a310();
        lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar8);
        lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd8c);
        FUN_18057a4b0(uVar11,4,&UNK_1807c9c98,&UNK_1807c9ac8);
      }
      aiStack_198[0] = iVar8;
      func_0x0001807464e2(aiStack_198,&UNK_18084e2c8);
    }
    cVar7 = FUN_18057a5b0(2);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd8f);
      FUN_18057a4b0(uVar11,2,&UNK_1807c9cd0,&UNK_1807c9ac8);
    }
  }
  lVar3 = lStack_150;
  uStack_68 = 7;
  uStack_70 = 0;
  uStack_80 = 0;
  while (iVar8 = (int)uVar20, iVar8 < (int)((longlong)puStack_188 - (longlong)puStack_190 >> 5)) {
    uStack_c8 = 7;
    uStack_d0 = 0;
    uStack_e0 = 0;
    uStack_df = 0;
    FUN_180582500(&uStack_e0,puStack_190 + (longlong)iVar8 * 4,0,0xffffffffffffffff);
    uVar23 = FUN_18057d1d0(lVar3,&uStack_e0,&uStack_80);
    lStack_1d0 = lVar13;
    iVar9 = FUN_18057d2a0(uVar23,plVar22);
    iStack_1b8 = iVar9;
    if (iVar9 != 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar11 = FUN_18057a310();
        lStack_1d0 = CONCAT44(lStack_1d0._4_4_,iVar9);
        lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd9b);
        FUN_18057a4b0(uVar11,4);
      }
      iStack_1a0 = iVar9;
      func_0x0001807464e2(&iStack_1a0,&UNK_18084e2c8);
    }
    uVar20 = (ulonglong)(iVar8 + 1);
  }
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar11 = FUN_18057a310();
    lStack_1d8 = CONCAT44(lStack_1d8._4_4_,0xd9f);
    FUN_18057a4b0(uVar11,2,&UNK_1807c9d40,&UNK_1807c9ac8);
  }
  if (7 < uStack_68) {
    __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
  }
  uStack_68 = 7;
  uStack_70 = 0;
  uStack_80 = 0;
  if (0xf < uStack_128) {
    __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
  }
  uStack_128 = 0xf;
  uStack_130 = 0;
  uStack_140 = 0;
  if (0xf < uStack_a8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
  }
  uStack_a8 = 0xf;
  lStack_b0 = 0;
  uStack_c0 = 0;
  if (0xf < uStack_88) {
    __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
  }
  if (7 < uStack_e8) {
    __3_YAXPEAX_Z(CONCAT62(uStack_fe,uStack_100));
  }
  uStack_e8 = 7;
  uStack_f0 = 0;
  uStack_100 = 0;
  if (7 < uStack_108) {
    __3_YAXPEAX_Z(CONCAT62(uStack_11e,uStack_120));
  }
  uStack_108 = 7;
  uStack_110 = 0;
  uStack_120 = 0;
  FUN_180582a40(&puStack_190);
code_r0x000180580216:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_1f8);
  return;
}

