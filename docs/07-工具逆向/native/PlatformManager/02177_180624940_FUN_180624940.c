
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180624940(undefined8 param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  char cVar8;
  undefined4 uVar9;
  int iVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined *puVar13;
  longlong lVar14;
  longlong lVar15;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_1a8 [32];
  longlong *plStack_188;
  longlong *plStack_180;
  longlong lStack_178;
  undefined8 *puStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  char acStack_138 [256];
  ulonglong uStack_38;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_150 = param_3;
  cVar8 = FUN_18057a5b0(2);
  if (cVar8 != '\0') {
    uVar11 = FUN_18057a310();
    plStack_188 = (longlong *)CONCAT44(plStack_188._4_4_,0x12b1);
    FUN_18057a4b0(uVar11,2,&UNK_1807e0a18,&UNK_1807e0a48);
  }
  acStack_138[0] = '\0';
  func_0x000180746610(acStack_138 + 1,0,0xff);
  lVar15 = *param_2;
  if ((param_2[1] - lVar15 & 0xffffffffffffffe0U) == 0x40) {
    puVar12 = (undefined8 *)(lVar15 + 0x20);
    if (0xf < *(ulonglong *)(lVar15 + 0x38)) {
      puVar12 = (undefined8 *)*puVar12;
    }
    uVar9 = atoi(puVar12);
    uStack_158 = 0;
    puStack_160 = (undefined8 *)FUN_1805a1a20(extraout_XMM0_Da,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar10 = FUN_1805de320(0x180879580,uVar9,&puStack_160);
    if (iVar10 != 0) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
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
        plStack_180 = (longlong *)CONCAT44(plStack_180._4_4_,uVar9);
        plStack_188 = (longlong *)CONCAT44(plStack_188._4_4_,0x12c0);
        FUN_18057a4b0(0x180879360,4,&UNK_1807e0b28,&UNK_1807e0a48);
      }
      puVar7 = puStack_160;
      puVar12 = (undefined8 *)*puStack_160;
      *puStack_160 = puStack_160;
      puStack_160[1] = puStack_160;
      while (puVar12 != puVar7) {
        puVar4 = (undefined8 *)*puVar12;
        FUN_18059dba0(puVar12 + 2);
        __3_YAXPEAX_Z(puVar12);
        puVar12 = puVar4;
      }
      __3_YAXPEAX_Z(puVar7);
      goto code_r0x000180624f79;
    }
    FUN_180577de0(param_3,&UNK_1807d8b24,3);
    puVar7 = puStack_160;
    for (puVar12 = (undefined8 *)*puStack_160; puVar12 != puVar7; puVar12 = (undefined8 *)*puVar12)
    {
      plStack_180 = puVar12 + 9;
      if ((undefined8 *)*puVar7 == puVar12) {
        if (0xf < (ulonglong)puVar12[0xc]) {
          plStack_180 = (longlong *)*plStack_180;
        }
        plStack_188 = puVar12 + 5;
        if (0xf < (ulonglong)puVar12[8]) {
          plStack_188 = (longlong *)*plStack_188;
        }
        puVar13 = &UNK_1807e0b18;
      }
      else {
        if (0xf < (ulonglong)puVar12[0xc]) {
          plStack_180 = (longlong *)*plStack_180;
        }
        plStack_188 = puVar12 + 5;
        if (0xf < (ulonglong)puVar12[8]) {
          plStack_188 = (longlong *)*plStack_188;
        }
        puVar13 = &UNK_1807e0b08;
      }
      _snprintf(acStack_138,0xff,puVar13,*(undefined4 *)((longlong)puVar12 + 0x24));
      lVar15 = 0;
      if (acStack_138[0] != '\0') {
        lVar14 = -1;
        do {
          lVar5 = lVar14 + 1;
          lVar15 = lVar14 + 1;
          lVar14 = lVar14 + 1;
        } while (acStack_138[lVar5] != '\0');
      }
      FUN_180581e20(param_3,acStack_138,lVar15);
    }
    puVar12 = (undefined8 *)*puVar7;
    *puVar7 = puVar7;
    puVar7[1] = puVar7;
    while (puVar12 != puVar7) {
      puVar4 = (undefined8 *)*puVar12;
      FUN_18059dba0(puVar12 + 2);
      __3_YAXPEAX_Z(puVar12);
      puVar12 = puVar4;
    }
    __3_YAXPEAX_Z(puVar7);
  }
  else {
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
    plVar6 = plRam0000000180879370;
    lVar15 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar15 == 0) {
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar15 + 0x40);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      if (iVar10 < 5) {
        lVar15 = param_2[1];
        lVar14 = *param_2;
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
        plStack_180 = (longlong *)CONCAT44(plStack_180._4_4_,2);
        plStack_188 = (longlong *)CONCAT44(plStack_188._4_4_,0x12b7);
        lStack_178 = lVar15 - lVar14 >> 5;
        FUN_18057a4b0(0x180879360,4,&UNK_1807deda0,&UNK_1807e0a48);
      }
    }
    lVar15 = 0;
    _snprintf(acStack_138,0xff,&UNK_1807d7c04,0xe0000109);
    if (acStack_138[0] != '\0') {
      lVar14 = -1;
      do {
        lVar15 = lVar14 + 1;
        lVar5 = lVar14 + 1;
        lVar14 = lVar15;
      } while (acStack_138[lVar5] != '\0');
    }
    FUN_180577de0(param_3,acStack_138,lVar15);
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
  plVar6 = plRam0000000180879370;
  lVar15 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar15 == 0) {
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar10 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar10 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
  }
  else {
    iVar10 = *(int *)(lVar15 + 0x40);
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    if (iVar10 < 3) {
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
      plStack_188 = (longlong *)CONCAT44(plStack_188._4_4_,0x12e9);
      FUN_18057a4b0(0x180879360,2,&UNK_1807e0be0,&UNK_1807e0a48);
    }
  }
code_r0x000180624f79:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1a8);
  return;
}

