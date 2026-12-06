
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062f370(undefined8 param_1,longlong param_2,undefined8 *param_3,longlong *param_4)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  char cVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong lVar14;
  longlong lVar15;
  undefined1 *puVar16;
  longlong lVar17;
  undefined4 uVar18;
  undefined1 auStack_328 [32];
  undefined4 uStack_308;
  undefined8 *puStack_300;
  undefined8 *puStack_2f8;
  longlong *plStack_2e8;
  undefined8 uStack_2e0;
  undefined4 auStack_2d8 [2];
  longlong *plStack_2d0;
  longlong lStack_2c8;
  undefined8 *puStack_2c0;
  longlong *plStack_2b8;
  undefined8 uStack_2b0;
  undefined1 uStack_2a8;
  undefined7 uStack_2a7;
  longlong lStack_298;
  ulonglong uStack_290;
  undefined1 uStack_288;
  undefined7 uStack_287;
  undefined8 uStack_278;
  ulonglong uStack_270;
  undefined8 auStack_268 [3];
  ulonglong uStack_250;
  char acStack_248 [512];
  ulonglong uStack_48;
  
  uStack_2b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_328;
  plStack_2d0 = param_4;
  lStack_2c8 = param_2;
  puStack_2c0 = param_3;
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_308 = 0x1a98;
    FUN_18057a4b0(uVar9,2,&UNK_1807e2938,&UNK_1807e2818);
  }
  uStack_290 = 0xf;
  lStack_298 = 0;
  uStack_2a8 = 0;
  uVar18 = FUN_180577de0(&uStack_2a8,&UNK_1807c90ad,0);
  uStack_2e0 = 0;
  plStack_2e8 = (longlong *)FUN_18058c5d0(uVar18,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_18069b0f0(0x1808f6a10,&plStack_2e8);
  acStack_248[0] = '\0';
  func_0x000180746610(acStack_248 + 1,0,0x1ff);
  plVar12 = plStack_2e8;
  lVar17 = -1;
  for (plVar13 = (longlong *)*plStack_2e8; plVar13 != plVar12; plVar13 = (longlong *)*plVar13) {
    if (plVar13 != (longlong *)*plVar12) {
      FUN_180581e20(&uStack_2a8,&UNK_1807cc60c,1);
    }
    auStack_2d8[0] = 2;
    plVar4 = (longlong *)plVar13[2];
    plStack_2b8 = plVar4;
    puVar10 = (undefined8 *)(**(code **)(*plVar4 + 0x100))(plVar4,auStack_268);
    puVar11 = (undefined8 *)(**(code **)(*plVar4 + 0x78))(plVar4,&uStack_288,auStack_2d8);
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    if (0xf < (ulonglong)puVar11[3]) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar18 = (**(code **)(*plVar4 + 0x68))(plVar4);
    uVar8 = (**(code **)(*plStack_2b8 + 0x58))();
    uStack_308 = uVar18;
    puStack_300 = puVar11;
    puStack_2f8 = puVar10;
    _snprintf(acStack_248,0x1ff,&UNK_1807db400,uVar8);
    if (0xf < uStack_270) {
      __3_YAXPEAX_Z(CONCAT71(uStack_287,uStack_288));
    }
    uStack_270 = 0xf;
    uStack_278 = 0;
    uStack_288 = 0;
    if (0xf < uStack_250) {
      __3_YAXPEAX_Z(auStack_268[0]);
    }
    lVar15 = 0;
    if (acStack_248[0] != '\0') {
      lVar14 = -1;
      do {
        lVar6 = lVar14 + 1;
        lVar15 = lVar14 + 1;
        lVar14 = lVar14 + 1;
      } while (acStack_248[lVar6] != '\0');
    }
    FUN_180581e20(&uStack_2a8,acStack_248,lVar15);
    param_3 = puStack_2c0;
    param_2 = lStack_2c8;
  }
  puVar10 = (undefined8 *)(lStack_298 + 4);
  if (param_3 < puVar10) {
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
      plVar12 = plStack_2e8;
    }
    if (lVar17 == 0) {
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar13 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar12 = plStack_2e8;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar12 = plStack_2e8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
            plVar12 = plStack_2e8;
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar17 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar13 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
      plVar12 = plStack_2e8;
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
        uStack_308 = 0x1ab1;
        puStack_300 = param_3;
        puStack_2f8 = puVar10;
        FUN_18057a4b0(0x180879360,4,&UNK_1807e2910,&UNK_1807e2818);
        plVar12 = plStack_2e8;
      }
    }
    *plStack_2d0 = (longlong)puVar10;
    plVar13 = (longlong *)*plVar12;
    *plVar12 = (longlong)plVar12;
    plVar12[1] = (longlong)plVar12;
    if (plVar13 != plVar12) {
      do {
        plVar4 = (longlong *)*plVar13;
        plVar5 = (longlong *)plVar13[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar12 = plStack_2e8;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar12 = plStack_2e8;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar12 = plStack_2e8;
            }
          }
        }
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar4;
      } while (plVar4 != plVar12);
    }
    __3_YAXPEAX_Z(plVar12);
  }
  else {
    puVar16 = &uStack_2a8;
    if (0xf < uStack_290) {
      puVar16 = (undefined1 *)CONCAT71(uStack_2a7,uStack_2a8);
    }
    _snprintf(param_2,(longlong)param_3 + -1,&UNK_1807e12b0,puVar16);
    plVar13 = (longlong *)*plVar12;
    *plVar12 = (longlong)plVar12;
    plVar12[1] = (longlong)plVar12;
    if (plVar13 != plVar12) {
      do {
        plVar4 = (longlong *)*plVar13;
        plVar5 = (longlong *)plVar13[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar12 = plStack_2e8;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar12 = plStack_2e8;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar12 = plStack_2e8;
            }
          }
        }
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar4;
        param_2 = lStack_2c8;
      } while (plVar4 != plVar12);
    }
    __3_YAXPEAX_Z(plVar12);
    do {
      lVar17 = lVar17 + 1;
    } while (*(char *)(param_2 + lVar17) != '\0');
    *plStack_2d0 = lVar17;
  }
  if (0xf < uStack_290) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2a7,uStack_2a8));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_328);
  return;
}

