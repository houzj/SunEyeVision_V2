
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062cf10(longlong param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  char *pcVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  code *pcVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  ulonglong uVar16;
  longlong lVar17;
  undefined1 uVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar19;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  undefined *puStack_e0;
  undefined1 uStack_d8;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  longlong *plStack_b8;
  longlong lStack_b0;
  undefined4 auStack_a8 [2];
  undefined8 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  ulonglong uStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  plStack_80 = param_6;
  lStack_88 = param_4;
  lStack_70 = param_1;
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_e8 = 0x1935;
    puStack_e0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar9,2,&UNK_1807e24d8,&UNK_1807e24f8);
  }
  puStack_d0 = (undefined8 *)0x0;
  puStack_c8 = (undefined8 *)0x0;
  lVar17 = 0;
  uStack_c0 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  lVar10 = lVar17;
  if (*pcVar1 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (pcVar1[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_60,pcVar1,lVar10);
  FUN_18058cf50(&uStack_60,&UNK_1807d5258,&puStack_d0);
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  puVar15 = puStack_c8;
  puVar14 = puStack_d0;
  if ((longlong)puStack_c8 - (longlong)puStack_d0 >> 5 == 0) {
    iVar8 = -0x1fffffff;
    puVar11 = puStack_d0;
    if (puStack_d0 != (undefined8 *)0x0) {
      for (; puVar11 != puVar15; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      goto code_r0x00018062d5ee;
    }
  }
  else {
    puVar11 = puStack_d0;
    if (0xf < (ulonglong)puStack_d0[3]) {
      puVar11 = (undefined8 *)*puStack_d0;
    }
    iVar8 = atoi(puVar11);
    uVar18 = iVar8 == 0;
    lStack_b0 = 0;
    uStack_d8 = uVar18;
    plStack_b8 = (longlong *)FUN_1805a18b0(extraout_XMM0_Da,0,0);
    if (!(bool)uVar18) {
      puStack_a0 = (undefined8 *)0x0;
      puStack_98 = (undefined8 *)0x0;
      uStack_90 = 0;
      FUN_18058cf50(puVar14 + 4,&UNK_1807db468,&puStack_a0);
      puVar11 = puStack_a0;
      uVar16 = 0;
      uStack_78 = (longlong)puStack_98 - (longlong)puStack_a0 >> 5;
      puVar13 = puStack_a0;
      if (uStack_78 != 0) {
        do {
          puVar12 = puVar13;
          if (0xf < (ulonglong)puVar13[3]) {
            puVar12 = (undefined8 *)*puVar13;
          }
          auStack_a8[0] = atoi(puVar12);
          lVar10 = FUN_1805a2b50(extraout_XMM0_Da_00,plStack_b8,plStack_b8[1],auStack_a8);
          if (lVar17 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          lVar17 = lVar17 + 1;
          plStack_b8[1] = lVar10;
          **(longlong **)(lVar10 + 8) = lVar10;
          uVar16 = uVar16 + 1;
          puVar13 = puVar13 + 4;
          uVar18 = uStack_d8;
          lStack_b0 = lVar17;
        } while (uVar16 < uStack_78);
      }
      if (*(int *)(lStack_70 + 0x7fc38) == 2) {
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
        plVar4 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar14 = puStack_d0;
          puVar15 = puStack_c8;
          puVar11 = puStack_a0;
        }
        if (lVar10 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar4 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            puVar14 = puStack_d0;
            puVar15 = puStack_c8;
            puVar11 = puStack_a0;
            if ((int)*plVar5 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar14 = puStack_d0;
              puVar15 = puStack_c8;
              puVar11 = puStack_a0;
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                puVar14 = puStack_d0;
                puVar15 = puStack_c8;
                puVar11 = puStack_a0;
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar10 + 0x40);
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar4 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          puVar14 = puStack_d0;
          puVar15 = puStack_c8;
          puVar11 = puStack_a0;
          if (iVar8 < 3) {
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
            uStack_e8 = 0x1951;
            FUN_18057a4b0(0x180879360,2,&UNK_1807e24b0,&UNK_1807e24f8);
            puVar14 = puStack_d0;
            puVar15 = puStack_c8;
            puVar11 = puStack_a0;
          }
        }
        uVar18 = 1;
        uStack_d8 = 1;
      }
      else if (*(int *)(lStack_70 + 0x7fc38) == 3) {
        cVar7 = FUN_18057a5b0(2);
        uVar19 = extraout_XMM0_Da_01;
        if (cVar7 != '\0') {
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
          uStack_e8 = 0x1956;
          uVar19 = FUN_18057a4b0(0x180879360,2,&UNK_1807e2488,&UNK_1807e24f8);
        }
        FUN_18062d830(uVar19,&plStack_b8);
      }
      param_4 = lStack_88;
      if (puVar11 != (undefined8 *)0x0) {
        puVar13 = puVar11;
        if (puVar11 != puStack_98) {
          do {
            if (0xf < (ulonglong)puVar13[3]) {
              __3_YAXPEAX_Z(*puVar13);
            }
            puVar13[3] = 0xf;
            puVar13[2] = 0;
            *(undefined1 *)puVar13 = 0;
            puVar13 = puVar13 + 4;
          } while (puVar13 != puStack_98);
        }
        __3_YAXPEAX_Z(puVar11);
        param_4 = lStack_88;
        uVar18 = uStack_d8;
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar8 = FUN_1805f19f0(0x180879580,uVar18,&plStack_b8);
    plVar4 = plStack_b8;
    if (iVar8 == 0) {
      plVar5 = (longlong *)*plStack_b8;
      *plStack_b8 = (longlong)plStack_b8;
      plStack_b8[1] = (longlong)plStack_b8;
      while (plVar5 != plVar4) {
        plVar5 = (longlong *)*plVar5;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(plVar4);
      for (puVar11 = puVar14; puVar11 != puVar15; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar14);
      _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
      goto code_r0x00018062d69f;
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
    plVar4 = plRam0000000180879370;
    lVar10 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar14 = puStack_d0;
      puVar15 = puStack_c8;
    }
    if (lVar10 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar4 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        puVar14 = puStack_d0;
        puVar15 = puStack_c8;
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar14 = puStack_d0;
          puVar15 = puStack_c8;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            puVar14 = puStack_d0;
            puVar15 = puStack_c8;
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar10 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar4 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      puVar14 = puStack_d0;
      puVar15 = puStack_c8;
      if (iVar3 < 5) {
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
        puStack_e0 = &UNK_1807e25c8;
        uStack_e8 = 0x195c;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e24f8);
        puVar14 = puStack_d0;
        puVar15 = puStack_c8;
      }
    }
    plVar5 = plStack_b8;
    plVar4 = (longlong *)*plStack_b8;
    *plStack_b8 = (longlong)plStack_b8;
    plStack_b8[1] = (longlong)plStack_b8;
    while (plVar4 != plVar5) {
      plVar4 = (longlong *)*plVar4;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(plVar5);
    for (puVar11 = puVar14; puVar11 != puVar15; puVar11 = puVar11 + 4) {
      if (0xf < (ulonglong)puVar11[3]) {
        __3_YAXPEAX_Z(*puVar11);
      }
      puVar11[3] = 0xf;
      puVar11[2] = 0;
      *(undefined1 *)puVar11 = 0;
    }
code_r0x00018062d5ee:
    __3_YAXPEAX_Z(puVar14);
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar8);
code_r0x00018062d69f:
  lVar10 = -1;
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_4 + lVar10) != '\0');
  *plStack_80 = lVar10;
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
  plVar4 = plRam0000000180879370;
  lVar10 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar10 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar4 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar8 = *(int *)(lVar10 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar4 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar8 < 3) {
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
      uStack_e8 = 0x195f;
      FUN_18057a4b0(0x180879360,2,&UNK_1807cbb78,&UNK_1807e24f8);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
  return;
}

