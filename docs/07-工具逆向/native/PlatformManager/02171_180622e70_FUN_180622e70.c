
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180622e70(undefined8 param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  int iVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  char cVar11;
  undefined8 uVar12;
  longlong lVar13;
  undefined *puVar15;
  longlong lVar16;
  undefined4 uVar17;
  undefined1 auStack_128 [32];
  longlong *plStack_108;
  undefined8 *puStack_f8;
  longlong lStack_f0;
  undefined8 uStack_e8;
  char cStack_e0;
  undefined8 uStack_df;
  undefined8 uStack_d7;
  undefined8 uStack_cf;
  undefined4 uStack_c7;
  undefined2 uStack_c3;
  undefined1 uStack_c1;
  char acStack_b8 [128];
  ulonglong uStack_38;
  longlong lVar14;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  lVar13 = 0;
  cVar11 = FUN_18057a5b0(2);
  if (cVar11 != '\0') {
    uVar12 = FUN_18057a310();
    plStack_108 = (longlong *)CONCAT44(plStack_108._4_4_,0x11d4);
    FUN_18057a4b0(uVar12,2,&UNK_1807e0758,&UNK_1807e0780);
  }
  uVar17 = FUN_180577de0(param_2,&UNK_1807d8b24,3);
  lStack_f0 = 0;
  puStack_f8 = (undefined8 *)FUN_1805befe0(uVar17,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dda30(0x180879580,&puStack_f8);
  if (lStack_f0 == 0) {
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
    plVar9 = plRam0000000180879370;
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar14 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar9 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      if (iVar4 < 5) {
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
        plStack_108 = (longlong *)CONCAT44(plStack_108._4_4_,0x11de);
        FUN_18057a4b0(0x180879360,4,&UNK_1807e0720,&UNK_1807e0780);
      }
    }
    puVar10 = puStack_f8;
    puVar6 = (undefined8 *)*puStack_f8;
    *puStack_f8 = puStack_f8;
    puStack_f8[1] = puStack_f8;
    while (puVar6 != puVar10) {
      puVar7 = (undefined8 *)*puVar6;
      if (0xf < (ulonglong)puVar6[0xc]) {
        __3_YAXPEAX_Z(puVar6[9]);
      }
      puVar6[0xc] = 0xf;
      puVar6[0xb] = 0;
      *(undefined1 *)(puVar6 + 9) = 0;
      if (0xf < (ulonglong)puVar6[8]) {
        __3_YAXPEAX_Z(puVar6[5]);
      }
      puVar6[8] = 0xf;
      puVar6[7] = 0;
      *(undefined1 *)(puVar6 + 5) = 0;
      __3_YAXPEAX_Z(puVar6);
      puVar6 = puVar7;
    }
    __3_YAXPEAX_Z(puVar10);
    cStack_e0 = '\0';
    uStack_df = 0;
    uStack_d7 = 0;
    uStack_cf = 0;
    uStack_c7 = 0;
    uStack_c3 = 0;
    uStack_c1 = 0;
    _snprintf(&cStack_e0,0x1f,&UNK_1807d7c04,0xe0000316);
    if (cStack_e0 != '\0') {
      lVar14 = -1;
      do {
        lVar13 = lVar14 + 1;
        pcVar3 = (char *)((longlong)&uStack_df + lVar14);
        lVar14 = lVar13;
      } while (*pcVar3 != '\0');
    }
    FUN_180577de0(param_2,&cStack_e0,lVar13);
  }
  else {
    acStack_b8[0] = '\0';
    func_0x000180746610(acStack_b8 + 1,0,0x7f);
    puVar10 = puStack_f8;
    for (puVar6 = (undefined8 *)*puStack_f8; puVar6 != puVar10; puVar6 = (undefined8 *)*puVar6) {
      plStack_108 = puVar6 + 5;
      if ((undefined8 *)*puVar10 == puVar6) {
        if (0xf < (ulonglong)puVar6[8]) {
          plStack_108 = (longlong *)*plStack_108;
        }
        puVar15 = &UNK_1807e0830;
      }
      else {
        if (0xf < (ulonglong)puVar6[8]) {
          plStack_108 = (longlong *)*plStack_108;
        }
        puVar15 = &UNK_1807e0828;
      }
      _snprintf(acStack_b8,0x7f,puVar15,*(undefined4 *)(puVar6 + 2));
      lVar14 = lVar13;
      if (acStack_b8[0] != '\0') {
        lVar16 = -1;
        do {
          lVar8 = lVar16 + 1;
          lVar14 = lVar16 + 1;
          lVar16 = lVar16 + 1;
        } while (acStack_b8[lVar8] != '\0');
      }
      FUN_180581e20(param_2,acStack_b8,lVar14);
    }
    puVar6 = (undefined8 *)*puVar10;
    *puVar10 = puVar10;
    puVar10[1] = puVar10;
    while (puVar6 != puVar10) {
      puVar7 = (undefined8 *)*puVar6;
      if (0xf < (ulonglong)puVar6[0xc]) {
        __3_YAXPEAX_Z(puVar6[9]);
      }
      puVar6[0xc] = 0xf;
      puVar6[0xb] = 0;
      *(undefined1 *)(puVar6 + 9) = 0;
      if (0xf < (ulonglong)puVar6[8]) {
        __3_YAXPEAX_Z(puVar6[5]);
      }
      puVar6[8] = 0xf;
      puVar6[7] = 0;
      *(undefined1 *)(puVar6 + 5) = 0;
      __3_YAXPEAX_Z(puVar6);
      puVar6 = puVar7;
    }
    __3_YAXPEAX_Z(puVar10);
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
  plVar9 = plRam0000000180879370;
  lVar13 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar13 == 0) {
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar9 + 1;
      lVar13 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar13 + 0x40);
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar9 + 1;
      lVar13 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        iVar5 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
    if (iVar4 < 3) {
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
      plStack_108 = (longlong *)CONCAT44(plStack_108._4_4_,0x11fe);
      FUN_18057a4b0(0x180879360,2,&UNK_1807e0800,&UNK_1807e0780);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

