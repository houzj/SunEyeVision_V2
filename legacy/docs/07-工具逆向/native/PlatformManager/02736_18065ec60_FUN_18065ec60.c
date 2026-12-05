
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065ec60(undefined8 param_1,longlong *param_2,int param_3,undefined4 param_4,
                  undefined8 param_5,undefined8 param_6)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined1 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong lVar16;
  longlong lVar17;
  longlong lVar18;
  longlong lVar19;
  undefined1 auStack_578 [32];
  undefined8 *puStack_558;
  longlong lStack_550;
  longlong lStack_548;
  undefined1 auStack_538 [8];
  undefined8 *puStack_530;
  undefined8 uStack_528;
  undefined1 auStack_520 [4];
  int iStack_51c;
  int iStack_518;
  int iStack_514;
  longlong *plStack_510;
  undefined8 uStack_508;
  longlong lStack_500;
  longlong *plStack_4f8;
  longlong *plStack_4f0;
  longlong *plStack_4e8;
  longlong *plStack_4e0;
  longlong *plStack_4d8;
  undefined8 *puStack_4d0;
  int *piStack_4c8;
  undefined8 *puStack_4c0;
  int *piStack_4b8;
  undefined1 auStack_4b0 [8];
  undefined1 auStack_4a8 [8];
  undefined8 uStack_4a0;
  undefined1 auStack_498 [16];
  undefined1 auStack_488 [16];
  undefined8 auStack_478 [3];
  ulonglong uStack_460;
  undefined8 auStack_458 [3];
  ulonglong uStack_440;
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uVar7 = param_6;
  uStack_4a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_578;
  lVar19 = 0;
  puStack_530 = (undefined8 *)0x0;
  uStack_528 = 0;
  puStack_530 = (undefined8 *)FUN_1805a1d90(&puStack_530);
  if (param_3 == 0x14) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_4e0,param_4);
    if (plStack_4e0 == (longlong *)0x0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar7 = FUN_18057a310();
        lStack_550 = CONCAT44(lStack_550._4_4_,param_4);
        puStack_558 = (undefined8 *)CONCAT44(puStack_558._4_4_,0x4ef);
        FUN_18057a4b0(uVar7,4,&UNK_1807da6b8,&UNK_1807e6cc0);
      }
      plVar15 = plStack_4d8;
      if (plStack_4d8 != (longlong *)0x0) {
        LOCK();
        plVar10 = plStack_4d8 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plStack_4d8)(plStack_4d8);
          LOCK();
          piVar1 = (int *)((longlong)plVar15 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_4d8 + 8))();
          }
        }
      }
      goto code_r0x00018065f4ec;
    }
    iStack_518 = (**(code **)(*plStack_4e0 + 0x58))(plStack_4e0);
    puVar8 = (undefined8 *)(**(code **)(*plStack_4e0 + 0x100))(plStack_4e0,auStack_478);
    cVar6 = *(char *)((longlong)puStack_530[1] + 0x19);
    puVar11 = (undefined8 *)puStack_530[1];
    puVar14 = puStack_530;
    while (puVar13 = puVar11, cVar6 == '\0') {
      if (*(int *)(puVar13 + 4) < iStack_518) {
        puVar11 = (undefined8 *)puVar13[2];
        puVar13 = puVar14;
      }
      else {
        puVar11 = (undefined8 *)*puVar13;
      }
      cVar6 = *(char *)((longlong)puVar11 + 0x19);
      puVar14 = puVar13;
    }
    if ((puVar14 == puStack_530) || (iStack_518 < *(int *)(puVar14 + 4))) {
      piStack_4c8 = &iStack_518;
      puStack_558 = (undefined8 *)FUN_180660590(&puStack_530,0x1808792ea,&piStack_4c8,auStack_520);
      FUN_1806605d0(&puStack_530,&puStack_4d0,puVar14,puStack_558 + 4);
      puVar14 = puStack_4d0;
    }
    puVar11 = puVar14 + 5;
    if (puVar11 != puVar8) {
      if (0xf < (ulonglong)puVar14[8]) {
        __3_YAXPEAX_Z(*puVar11);
      }
      puVar14[8] = 0xf;
      puVar14[7] = 0;
      *(undefined1 *)puVar11 = 0;
      FUN_180581c90(puVar11,puVar8);
    }
    if (0xf < uStack_460) {
      __3_YAXPEAX_Z(auStack_478[0]);
    }
    plVar15 = plStack_4d8;
    if (plStack_4d8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plStack_4d8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plStack_4d8)(plStack_4d8);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        *piVar1 = *piVar1 + -1;
        iVar2 = *piVar1;
        UNLOCK();
        plStack_4e8 = plStack_4d8;
joined_r0x00018065f030:
        if (iVar2 == 0) {
          (**(code **)(*plStack_4e8 + 8))();
        }
      }
    }
  }
  else if (param_3 == 1) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&plStack_4f0,param_4);
    if (plStack_4f0 == (longlong *)0x0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar7 = FUN_18057a310();
        lStack_550 = CONCAT44(lStack_550._4_4_,param_4);
        puStack_558 = (undefined8 *)CONCAT44(puStack_558._4_4_,0x4f9);
        FUN_18057a4b0(uVar7,4,&UNK_1807e6cf0,&UNK_1807e6cc0);
      }
      plVar15 = plStack_4e8;
      if (plStack_4e8 != (longlong *)0x0) {
        LOCK();
        plVar10 = plStack_4e8 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plStack_4e8)(plStack_4e8);
          LOCK();
          piVar1 = (int *)((longlong)plVar15 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_4e8 + 8))();
          }
        }
      }
      goto code_r0x00018065f4ec;
    }
    iStack_514 = (**(code **)(*plStack_4f0 + 0xf0))(plStack_4f0);
    uVar9 = (**(code **)(plStack_4f0[0x43] + 0x48))(plStack_4f0 + 0x43,auStack_458);
    cVar6 = *(char *)((longlong)puStack_530[1] + 0x19);
    puVar11 = (undefined8 *)puStack_530[1];
    puVar14 = puStack_530;
    while (puVar8 = puVar11, cVar6 == '\0') {
      if (*(int *)(puVar8 + 4) < iStack_514) {
        puVar11 = (undefined8 *)puVar8[2];
        puVar8 = puVar14;
      }
      else {
        puVar11 = (undefined8 *)*puVar8;
      }
      cVar6 = *(char *)((longlong)puVar11 + 0x19);
      puVar14 = puVar8;
    }
    if ((puVar14 == puStack_530) || (iStack_514 < *(int *)(puVar14 + 4))) {
      piStack_4b8 = &iStack_514;
      puStack_558 = (undefined8 *)FUN_180660590(&puStack_530,0x1808792ea,&piStack_4b8,auStack_538);
      FUN_1806605d0(&puStack_530,&puStack_4c0,puVar14,puStack_558 + 4);
      puVar14 = puStack_4c0;
    }
    FUN_1805814e0(puVar14 + 5,uVar9);
    if (0xf < uStack_440) {
      __3_YAXPEAX_Z(auStack_458[0]);
    }
    plVar15 = plStack_4e8;
    if (plStack_4e8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plStack_4e8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plStack_4e8)(plStack_4e8);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        *piVar1 = *piVar1 + -1;
        iVar2 = *piVar1;
        UNLOCK();
        goto joined_r0x00018065f030;
      }
    }
  }
  acStack_438[0] = '\0';
  func_0x000180746610(acStack_438 + 1,0,0x3ff);
  _snprintf(acStack_438,0x3ff,&UNK_1807e6d1c);
  lVar18 = lVar19;
  if (acStack_438[0] != '\0') {
    lVar17 = -1;
    do {
      lVar16 = lVar17 + 1;
      lVar18 = lVar17 + 1;
      lVar17 = lVar17 + 1;
    } while (acStack_438[lVar16] != '\0');
  }
  FUN_180577de0(uVar7,acStack_438,lVar18);
  plStack_510 = (longlong *)0x0;
  uStack_508 = 0;
  plStack_510 = (longlong *)FUN_1805a1d40();
  iStack_51c = 0;
  plVar15 = *(longlong **)*param_2;
  if (plVar15 != (longlong *)*param_2) {
    do {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805d6520(0x180879580,&lStack_500,*(undefined4 *)((longlong)plVar15 + 0x24));
      lVar18 = lStack_500;
      if (lStack_500 == 0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar7 = FUN_18057a310();
          lStack_550 = CONCAT44(lStack_550._4_4_,*(undefined4 *)((longlong)plVar15 + 0x24));
          puStack_558 = (undefined8 *)CONCAT44(puStack_558._4_4_,0x50c);
          FUN_18057a4b0(uVar7,4,&UNK_1807cd220,&UNK_1807e6cc0);
        }
code_r0x00018065f2c5:
        plVar15 = plStack_4f8;
        if (plStack_4f8 != (longlong *)0x0) {
          LOCK();
          plVar10 = plStack_4f8 + 1;
          *(int *)plVar10 = (int)*plVar10 + -1;
          UNLOCK();
          if ((int)*plVar10 == 0) {
            (**(code **)*plStack_4f8)(plStack_4f8);
            LOCK();
            piVar1 = (int *)((longlong)plVar15 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_4f8 + 8))();
            }
          }
        }
        goto code_r0x00018065f4cc;
      }
      lStack_548 = (longlong)(plVar15 + 9);
      if (0xf < (ulonglong)plVar15[0xc]) {
        lStack_548 = *(longlong *)lStack_548;
      }
      lStack_550 = (longlong)(plVar15 + 5);
      if (0xf < (ulonglong)plVar15[8]) {
        lStack_550 = *(longlong *)lStack_550;
      }
      puStack_558 = (undefined8 *)CONCAT44(puStack_558._4_4_,(int)plVar15[2]);
      _snprintf(acStack_438,0x3ff,&UNK_1807e6d20,*(undefined4 *)((longlong)plVar15 + 0x24));
      lVar17 = lVar19;
      if (acStack_438[0] != '\0') {
        lVar16 = -1;
        do {
          lVar4 = lVar16 + 1;
          lVar17 = lVar16 + 1;
          lVar16 = lVar16 + 1;
        } while (acStack_438[lVar4] != '\0');
      }
      FUN_180581e20(uVar7,acStack_438,lVar17);
      iStack_51c = *(int *)(lVar18 + 0x1ac);
      if (iStack_51c == -1) {
        if (param_3 != 1) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar7 = FUN_18057a310();
            lStack_550 = CONCAT44(lStack_550._4_4_,*(undefined4 *)((longlong)plVar15 + 0x24));
            puStack_558 = (undefined8 *)CONCAT44(puStack_558._4_4_,0x518);
            FUN_18057a4b0(uVar7,4,&UNK_1807e6da8,&UNK_1807e6cc0);
          }
          goto code_r0x00018065f2c5;
        }
        uVar9 = FUN_18065f7e0(&plStack_510,&param_5);
        puVar12 = auStack_488;
      }
      else {
        uVar9 = FUN_18065f7e0(&plStack_510,&iStack_51c);
        puVar12 = auStack_498;
      }
      puStack_558 = (undefined8 *)CONCAT71(puStack_558._1_7_,uRam000000018087934f);
      FUN_1805b34b0(uVar9,puVar12,0,(longlong)plVar15 + 0x24);
      plVar10 = (longlong *)FUN_18065f5b0(&puStack_530,(longlong)plVar15 + 0x24);
      if (plVar10 != plVar15 + 9) {
        FUN_180577f30(plVar10,plVar15 + 9,0,0xffffffffffffffff);
      }
      plVar10 = plStack_4f8;
      if (plStack_4f8 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_4f8 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_4f8)(plStack_4f8);
          LOCK();
          piVar1 = (int *)((longlong)plVar10 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_4f8 + 8))();
          }
        }
      }
      plVar15 = (longlong *)*plVar15;
    } while (plVar15 != (longlong *)*param_2);
  }
  plVar15 = (longlong *)*plStack_510;
  if (plVar15 != plStack_510) {
    do {
      FUN_180581e20(uVar7,&UNK_1807cc60c,1);
      puStack_558 = (undefined8 *)FUN_18065f5b0(&puStack_530,plVar15 + 4);
      if (0xf < (ulonglong)puStack_558[3]) {
        puStack_558 = (undefined8 *)*puStack_558;
      }
      _snprintf(acStack_438,0x3ff,&UNK_1807e6dcc,(int)plVar15[4]);
      lVar18 = lVar19;
      if (acStack_438[0] != '\0') {
        lVar17 = -1;
        do {
          lVar16 = lVar17 + 1;
          lVar18 = lVar17 + 1;
          lVar17 = lVar17 + 1;
        } while (acStack_438[lVar16] != '\0');
      }
      FUN_180581e20(uVar7,acStack_438,lVar18);
      plVar10 = *(longlong **)plVar15[5];
      if (plVar10 != (longlong *)plVar15[5]) {
        do {
          if (plVar10 != *(longlong **)plVar15[5]) {
            FUN_180581e20(uVar7,&UNK_1807db3cc,1);
          }
          puStack_558 = (undefined8 *)FUN_18065f5b0(&puStack_530,(longlong)plVar10 + 0x1c);
          if (0xf < (ulonglong)puStack_558[3]) {
            puStack_558 = (undefined8 *)*puStack_558;
          }
          _snprintf(acStack_438,0x3ff,&UNK_1807e6dd4,*(undefined4 *)((longlong)plVar10 + 0x1c));
          lVar18 = lVar19;
          if (acStack_438[0] != '\0') {
            lVar17 = -1;
            do {
              lVar16 = lVar17 + 1;
              lVar18 = lVar17 + 1;
              lVar17 = lVar17 + 1;
            } while (acStack_438[lVar16] != '\0');
          }
          FUN_180581e20(uVar7,acStack_438,lVar18);
          if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
            plVar3 = (longlong *)plVar10[2];
            if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
              cVar6 = *(char *)(*plVar3 + 0x19);
              plVar10 = plVar3;
              plVar3 = (longlong *)*plVar3;
              while (cVar6 == '\0') {
                cVar6 = *(char *)(*plVar3 + 0x19);
                plVar10 = plVar3;
                plVar3 = (longlong *)*plVar3;
              }
            }
            else {
              cVar6 = *(char *)(plVar10[1] + 0x19);
              plVar5 = (longlong *)plVar10[1];
              plVar3 = plVar10;
              while ((plVar10 = plVar5, cVar6 == '\0' && (plVar3 == (longlong *)plVar10[2]))) {
                cVar6 = *(char *)(plVar10[1] + 0x19);
                plVar5 = (longlong *)plVar10[1];
                plVar3 = plVar10;
              }
            }
          }
        } while (plVar10 != (longlong *)plVar15[5]);
      }
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        plVar10 = (longlong *)plVar15[2];
        if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
          cVar6 = *(char *)(*plVar10 + 0x19);
          plVar15 = plVar10;
          plVar10 = (longlong *)*plVar10;
          while (cVar6 == '\0') {
            cVar6 = *(char *)(*plVar10 + 0x19);
            plVar15 = plVar10;
            plVar10 = (longlong *)*plVar10;
          }
        }
        else {
          cVar6 = *(char *)(plVar15[1] + 0x19);
          plVar3 = (longlong *)plVar15[1];
          plVar10 = plVar15;
          while ((plVar15 = plVar3, cVar6 == '\0' && (plVar10 == (longlong *)plVar15[2]))) {
            cVar6 = *(char *)(plVar15[1] + 0x19);
            plVar3 = (longlong *)plVar15[1];
            plVar10 = plVar15;
          }
        }
      }
    } while (plVar15 != plStack_510);
  }
code_r0x00018065f4cc:
  FUN_18065f970(&plStack_510,auStack_4b0,*plStack_510,plStack_510);
  __3_YAXPEAX_Z(plStack_510);
code_r0x00018065f4ec:
  FUN_18065f870(&puStack_530,auStack_4a8,*puStack_530,puStack_530);
  __3_YAXPEAX_Z(puStack_530);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_578);
  return;
}

