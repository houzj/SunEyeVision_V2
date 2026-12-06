
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180633870(undefined8 param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  char *pcVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  int iVar5;
  char cVar6;
  undefined4 uVar7;
  uint uVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined *puVar12;
  longlong *plVar13;
  longlong *plVar14;
  ulonglong uVar15;
  longlong lVar16;
  longlong lVar17;
  longlong *plVar19;
  ulonglong uVar20;
  longlong *plVar21;
  longlong lVar22;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_228 [32];
  longlong *plStack_208;
  undefined *puStack_200;
  longlong *plStack_1f8;
  uint uStack_1f0;
  longlong *plStack_1e8;
  longlong lStack_1e0;
  undefined8 *puStack_1d8;
  undefined8 *puStack_1d0;
  undefined8 uStack_1c8;
  longlong lStack_1c0;
  longlong *plStack_1b8;
  undefined8 uStack_1b0;
  undefined1 uStack_1a8;
  undefined7 uStack_1a7;
  undefined8 uStack_198;
  ulonglong uStack_190;
  undefined1 uStack_188;
  undefined7 uStack_187;
  undefined8 uStack_178;
  ulonglong uStack_170;
  undefined1 uStack_168;
  undefined7 uStack_167;
  undefined8 uStack_158;
  ulonglong uStack_150;
  char acStack_148 [256];
  ulonglong uStack_48;
  longlong lVar18;
  
  uStack_1b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_228;
  plStack_1b8 = param_6;
  lStack_1c0 = param_4;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1ccf);
    puStack_200 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar9,2,&UNK_1807e3060,&UNK_1807e2f70);
  }
  uVar20 = 0;
  puStack_1d8 = (undefined8 *)0x0;
  puStack_1d0 = (undefined8 *)0x0;
  uStack_1c8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_150 = 0xf;
  uStack_158 = 0;
  uStack_168 = 0;
  lVar22 = -1;
  uVar15 = uVar20;
  if (*pcVar1 != '\0') {
    uVar15 = 0xffffffffffffffff;
    do {
      uVar15 = uVar15 + 1;
    } while (pcVar1[uVar15] != '\0');
  }
  FUN_180577de0(&uStack_168,pcVar1,uVar15);
  FUN_18058cf50(&uStack_168,&UNK_1807cc60c,&puStack_1d8);
  if (0xf < uStack_150) {
    __3_YAXPEAX_Z(CONCAT71(uStack_167,uStack_168));
  }
  if ((ulonglong)((longlong)puStack_1d0 - (longlong)puStack_1d8 >> 5) < 4) {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar13 = plRam0000000180879370;
    lVar17 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar17 == 0) {
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar19 = plVar13 + 1;
        *(int *)plVar19 = (int)*plVar19 + -1;
        UNLOCK();
        if ((int)*plVar19 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar2 = (int *)((longlong)plVar13 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar17 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar19 = plVar13 + 1;
        *(int *)plVar19 = (int)*plVar19 + -1;
        UNLOCK();
        if ((int)*plVar19 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar2 = (int *)((longlong)plVar13 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
      if (iVar5 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        puStack_200 = &UNK_1807e2f58;
        plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1cd6);
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e2f70);
      }
    }
    puVar3 = puStack_1d0;
    uVar20 = 0xe0000001;
    puVar11 = puStack_1d8;
    if (puStack_1d8 != (undefined8 *)0x0) {
      for (; puVar11 != puVar3; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
code_r0x000180634301:
      __3_YAXPEAX_Z(puStack_1d8);
    }
  }
  else {
    puVar11 = puStack_1d8;
    if (0xf < (ulonglong)puStack_1d8[3]) {
      puVar11 = (undefined8 *)*puStack_1d8;
    }
    uVar7 = atoi(puVar11);
    plStack_1e8 = (longlong *)0x0;
    lStack_1e0 = 0;
    plStack_1e8 = (longlong *)FUN_180596c10(extraout_XMM0_Da,0,0);
    FUN_180636e60(param_1,uVar7,puStack_1d8 + 4,&plStack_1e8);
    puVar11 = puStack_1d8;
    if (lStack_1e0 == 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        puStack_200 = &UNK_1807e3040;
        plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1cdd);
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e2f70);
      }
      uVar20 = 0xe000031b;
      plVar13 = (longlong *)*plStack_1e8;
      *plStack_1e8 = (longlong)plStack_1e8;
      plStack_1e8[1] = (longlong)plStack_1e8;
      lStack_1e0 = 0;
      if (plVar13 != plStack_1e8) {
        do {
          plVar19 = (longlong *)*plVar13;
          if (0xf < (ulonglong)plVar13[6]) {
            __3_YAXPEAX_Z(plVar13[3]);
          }
          plVar13[6] = 0xf;
          plVar13[5] = 0;
          *(undefined1 *)(plVar13 + 3) = 0;
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar19;
        } while (plVar19 != plStack_1e8);
      }
      __3_YAXPEAX_Z();
      puVar3 = puStack_1d0;
      puVar11 = puStack_1d8;
      if (puStack_1d8 != (undefined8 *)0x0) {
        for (; puVar11 != puVar3; puVar11 = puVar11 + 4) {
          if (0xf < (ulonglong)puVar11[3]) {
            __3_YAXPEAX_Z(*puVar11);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
        }
        goto code_r0x000180634301;
      }
    }
    else {
      plVar19 = puStack_1d8 + 0xc;
      uStack_170 = 0xf;
      uStack_178 = 0;
      uStack_188 = 0;
      uStack_190 = 0xf;
      uStack_198 = 0;
      uStack_1a8 = 0;
      FUN_180577de0(&uStack_1a8,&UNK_1807e3028,0x16);
      acStack_148[0] = '\0';
      func_0x000180746610(acStack_148 + 1,0,0xff);
      plVar4 = plStack_1e8;
      plVar13 = (longlong *)*plStack_1e8;
      if (puStack_1d8[10] == 0) {
        for (; plVar13 != plVar4; plVar13 = (longlong *)*plVar13) {
          plVar14 = plVar13 + 3;
          plStack_208 = plVar14;
          if (0xf < (ulonglong)plVar13[6]) {
            plStack_208 = (longlong *)*plVar14;
          }
          _snprintf(acStack_148,0xff,&UNK_1807e3018,(int)plVar13[2]);
          if (acStack_148[0] == '\0') {
            lVar16 = 0;
          }
          else {
            lVar17 = -1;
            do {
              lVar16 = lVar17 + 1;
              lVar18 = lVar17 + 1;
              lVar17 = lVar16;
            } while (acStack_148[lVar18] != '\0');
          }
          FUN_180581e20(&uStack_1a8,acStack_148,lVar16);
          plVar21 = plVar14;
          if (0xf < (ulonglong)plVar13[6]) {
            plVar21 = (longlong *)*plVar14;
          }
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          uVar9 = func_0x000180577f10(plVar19);
          plStack_208 = (longlong *)&uStack_188;
          uVar8 = FUN_1805e1500(0x180879580,(int)plVar13[2],plVar21,uVar9);
          uVar20 = (ulonglong)uVar8;
          if ((uVar8 != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
            if (0xf < (ulonglong)plVar13[6]) {
              plVar14 = (longlong *)*plVar14;
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            puStack_200 = (undefined *)CONCAT44(puStack_200._4_4_,(int)plVar13[2]);
            plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1cec);
            plStack_1f8 = plVar14;
            uStack_1f0 = uVar8;
            FUN_18057a4b0(0x180879360,4,&UNK_1807e30f8,&UNK_1807e2f70);
          }
        }
      }
      else {
        puVar3 = puStack_1d8 + 8;
        param_4 = lStack_1c0;
        for (; lStack_1c0 = param_4, plVar13 != plVar4; plVar13 = (longlong *)*plVar13) {
          lVar17 = 0;
          plStack_208 = (longlong *)func_0x000180577f10(puVar3);
          _snprintf(acStack_148,0xff,&UNK_1807e3018,(int)plVar13[2]);
          if (acStack_148[0] != '\0') {
            lVar18 = -1;
            do {
              lVar17 = lVar18 + 1;
              lVar16 = lVar18 + 1;
              lVar18 = lVar17;
            } while (acStack_148[lVar16] != '\0');
          }
          FUN_180581e20(&uStack_1a8,acStack_148,lVar17);
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          uVar9 = func_0x000180577f10(plVar19);
          uVar10 = func_0x000180577f10(puVar3);
          plStack_208 = (longlong *)&uStack_188;
          uVar8 = FUN_1805e1500(0x180879580,(int)plVar13[2],uVar10,uVar9);
          uVar20 = (ulonglong)uVar8;
          if ((uVar8 != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            plStack_1f8 = (longlong *)func_0x000180577f10(puVar3);
            puStack_200 = (undefined *)CONCAT44(puStack_200._4_4_,(int)plVar13[2]);
            plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1cfa);
            uStack_1f0 = uVar8;
            FUN_18057a4b0(0x180879360,4,&UNK_1807e30f8,&UNK_1807e2f70);
          }
          param_4 = lStack_1c0;
        }
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plVar13 = plRam0000000180879370;
      lVar17 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar17 == 0) {
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar19 = plVar13 + 1;
          *(int *)plVar19 = (int)*plVar19 + -1;
          UNLOCK();
          if ((int)*plVar19 == 0) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar2 = (int *)((longlong)plVar13 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
      }
      else {
        iVar5 = *(int *)(lVar17 + 0x40);
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar13 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar2 = (int *)((longlong)plVar13 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
        if (iVar5 < 3) {
          if (0xf < (ulonglong)puVar11[0xf]) {
            plVar19 = (longlong *)*plVar19;
          }
          puVar12 = &uStack_1a8;
          if (0xf < uStack_190) {
            puVar12 = (undefined *)CONCAT71(uStack_1a7,uStack_1a8);
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          plStack_208 = (longlong *)CONCAT44(plStack_208._4_4_,0x1cff);
          puStack_200 = puVar12;
          plStack_1f8 = plVar19;
          FUN_18057a4b0(0x180879360,2,&UNK_1807e30e0,&UNK_1807e2f70);
        }
      }
      if (0xf < uStack_190) {
        __3_YAXPEAX_Z(CONCAT71(uStack_1a7,uStack_1a8));
      }
      uStack_190 = 0xf;
      uStack_198 = 0;
      uStack_1a8 = 0;
      if (0xf < uStack_170) {
        __3_YAXPEAX_Z(CONCAT71(uStack_187,uStack_188));
      }
      uStack_170 = 0xf;
      uStack_178 = 0;
      uStack_188 = 0;
      plVar13 = (longlong *)*plStack_1e8;
      *plStack_1e8 = (longlong)plStack_1e8;
      plStack_1e8[1] = (longlong)plStack_1e8;
      lStack_1e0 = 0;
      if (plVar13 != plStack_1e8) {
        do {
          plVar19 = (longlong *)*plVar13;
          if (0xf < (ulonglong)plVar13[6]) {
            __3_YAXPEAX_Z(plVar13[3]);
          }
          plVar13[6] = 0xf;
          plVar13[5] = 0;
          *(undefined1 *)(plVar13 + 3) = 0;
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar19;
        } while (plVar19 != plStack_1e8);
      }
      __3_YAXPEAX_Z();
      if (puStack_1d8 != (undefined8 *)0x0) {
        __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_1d8);
        puVar3 = puStack_1d0;
        for (puVar11 = puStack_1d8; puVar11 != puVar3; puVar11 = puVar11 + 4) {
          if (0xf < (ulonglong)puVar11[3]) {
            __3_YAXPEAX_Z(*puVar11);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
        }
        __3_YAXPEAX_Z(puStack_1d8);
      }
      if ((int)uVar20 == 0) {
        _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
        goto code_r0x000180634330;
      }
    }
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,uVar20);
code_r0x000180634330:
  do {
    lVar22 = lVar22 + 1;
  } while (*(char *)(param_4 + lVar22) != '\0');
  *plStack_1b8 = lVar22;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_228);
  return;
}

