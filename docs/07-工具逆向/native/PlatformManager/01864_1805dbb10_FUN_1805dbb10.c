
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805dbb10(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 **ppuVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  undefined1 auStack_128 [32];
  longlong lStack_108;
  int iStack_100;
  longlong lStack_f8;
  int aiStack_e8 [2];
  longlong *plStack_e0;
  undefined8 uStack_d8;
  longlong *plStack_d0;
  longlong lStack_c8;
  undefined8 uStack_c0;
  longlong *plStack_b8;
  longlong lStack_b0;
  int *piStack_a8;
  undefined8 *puStack_a0;
  longlong lStack_98;
  undefined *puStack_90;
  undefined1 *puStack_88;
  longlong lStack_80;
  undefined8 *puStack_78;
  undefined8 *apuStack_70 [2];
  longlong *plStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  longlong lStack_48;
  undefined1 uStack_40;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  plStack_e0 = param_2;
  lStack_c8 = param_1;
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    lStack_108 = CONCAT44(lStack_108._4_4_,0xc09);
    FUN_18057a4b0(uVar8,1,&UNK_1807d6e90,&UNK_1807d6ec0);
  }
  aiStack_e8[0] = 0;
  uStack_d8 = 0;
  plStack_d0 = (longlong *)0x0;
  lVar10 = param_1 + 0x7d3c0;
  lStack_b0 = lVar10;
  lStack_48 = lVar10;
  if (lVar10 != 0) {
    EnterCriticalSection(lVar10);
  }
  plVar15 = *(longlong **)*param_2;
  if (plVar15 != (longlong *)*param_2) {
    do {
      lVar10 = 0;
      aiStack_e8[0] = (int)plVar15[2];
      if ((aiStack_e8[0] < 10000) || (0x2af6 < aiStack_e8[0])) {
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
        plVar15 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar14 = plVar15 + 1;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            if ((int)*plVar14 == 0) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar2 = (int *)((longlong)plVar15 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar10 + 0x40);
          if (plVar15 != (longlong *)0x0) {
            LOCK();
            plVar14 = plVar15 + 1;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            if ((int)*plVar14 == 0) {
              (**(code **)*plVar15)(plVar15);
              LOCK();
              piVar2 = (int *)((longlong)plVar15 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar15 + 8))(plVar15);
              }
            }
          }
          if (iVar7 < 5) {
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
            iStack_100 = aiStack_e8[0];
            lStack_108 = CONCAT44(lStack_108._4_4_,0xc18);
            FUN_18057a4b0(0x180879360,4,&UNK_1807d6fc8,&UNK_1807d6ec0);
          }
        }
code_r0x0001805dc258:
        if (lStack_b0 != 0) {
          LeaveCriticalSection(lStack_b0);
        }
        plVar15 = plStack_d0;
        if (plStack_d0 != (longlong *)0x0) {
          LOCK();
          plVar14 = plStack_d0 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          if ((int)*plVar14 == 0) {
            (**(code **)*plStack_d0)(plStack_d0);
            LOCK();
            piVar2 = (int *)((longlong)plVar15 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_d0 + 8))();
            }
          }
        }
        puVar4 = (undefined8 *)*param_2;
        for (puVar13 = (undefined8 *)*puVar4; puVar13 != puVar4; puVar13 = (undefined8 *)*puVar13) {
          FUN_1805dc690(param_1,*(undefined4 *)(puVar13 + 2),0);
        }
        goto code_r0x0001805dc2f4;
      }
      plVar14 = (longlong *)(param_1 + 0x7d3e8);
      puVar4 = (undefined8 *)*plVar14;
      cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar13 = puVar4;
      puVar12 = (undefined8 *)puVar4[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar12 + 4) < aiStack_e8[0]) {
          puVar11 = (undefined8 *)puVar12[2];
          puVar12 = puVar13;
        }
        else {
          puVar11 = (undefined8 *)*puVar12;
        }
        puVar13 = puVar12;
        puVar12 = puVar11;
        cVar6 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar13 == puVar4) || (aiStack_e8[0] < *(int *)(puVar13 + 4))) {
        puStack_78 = puVar4;
        ppuVar9 = &puStack_78;
      }
      else {
        puStack_a0 = puVar13;
        ppuVar9 = &puStack_a0;
      }
      if (*ppuVar9 != puVar4) {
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
        plVar14 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          param_2 = plStack_e0;
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar15 = plVar14 + 1;
            *(int *)plVar15 = (int)*plVar15 + -1;
            UNLOCK();
            if ((int)*plVar15 == 0) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar2 = (int *)((longlong)plVar14 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              param_2 = plStack_e0;
              if (*piVar2 == 0) {
                (**(code **)(*plVar14 + 8))(plVar14);
                param_2 = plStack_e0;
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar10 + 0x40);
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar14 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar2 = (int *)((longlong)plVar14 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar14 + 8))(plVar14);
              }
            }
          }
          param_2 = plStack_e0;
          if (iVar7 < 5) {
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
            iStack_100 = (int)plVar15[2];
            lStack_108 = CONCAT44(lStack_108._4_4_,0xc1f);
            FUN_18057a4b0(0x180879360,4,&UNK_1807d6f98,&UNK_1807d6ec0);
            param_2 = plStack_e0;
          }
        }
        goto code_r0x0001805dc258;
      }
      lStack_58 = FUN_180746068(0x2f8,0x180878bb9);
      if (lStack_58 != 0) {
        lVar10 = FUN_1806a3030(lStack_58);
      }
      if (lVar10 == 0) {
        cVar6 = FUN_18057a5b0(4);
        param_2 = plStack_e0;
        param_1 = lStack_c8;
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
          lStack_108 = CONCAT44(lStack_108._4_4_,0xc26);
          FUN_18057a4b0(0x180879360,4,&UNK_1807d6f78,&UNK_1807d6ec0);
          param_2 = plStack_e0;
          param_1 = lStack_c8;
        }
        goto code_r0x0001805dc258;
      }
      uStack_c0 = 0;
      plStack_b8 = (longlong *)0x0;
      FUN_1805fbef0(&uStack_c0,lVar10);
      plVar5 = plStack_b8;
      uVar8 = uStack_c0;
      plVar3 = plStack_d0;
      plStack_b8 = plStack_d0;
      plStack_d0 = plVar5;
      uStack_c0 = uStack_d8;
      uStack_d8 = uVar8;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_b8 + 8))();
          }
        }
      }
      puVar4 = (undefined8 *)*plVar14;
      cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar13 = puVar4;
      puVar12 = (undefined8 *)puVar4[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar12 + 4) < aiStack_e8[0]) {
          puVar11 = (undefined8 *)puVar12[2];
          puVar12 = puVar13;
        }
        else {
          puVar11 = (undefined8 *)*puVar12;
        }
        puVar13 = puVar12;
        puVar12 = puVar11;
        cVar6 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar13 == puVar4) || (aiStack_e8[0] < *(int *)(puVar13 + 4))) {
        piStack_a8 = aiStack_e8;
        lStack_108 = FUN_1805a2dc0(plVar14,aiStack_e8[0],&piStack_a8);
        FUN_1805a2e00(plVar14,apuStack_70,puVar13,lStack_108 + 0x20);
        puVar13 = apuStack_70[0];
      }
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
        UNLOCK();
      }
      plVar14 = (longlong *)puVar13[6];
      puVar13[6] = plVar5;
      puVar13[5] = uVar8;
      plStack_60 = plVar14;
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar14 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar2 = (int *)((longlong)plVar14 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_60 + 8))();
          }
        }
      }
      plVar14 = plVar15 + 5;
      lStack_f8 = CONCAT44(lStack_f8._4_4_,(int)plVar15[4]);
      iStack_100 = *(int *)((longlong)plVar15 + 0x1c);
      lStack_108 = CONCAT44(lStack_108._4_4_,(int)plVar15[3]);
      iVar7 = FUN_1806a32e0(lVar10,aiStack_e8[0],plVar14,*(undefined4 *)((longlong)plVar15 + 0x14));
      if (iVar7 != 0) {
        cVar6 = FUN_18057a5b0(4);
        param_2 = plStack_e0;
        param_1 = lStack_c8;
        if (cVar6 != '\0') {
          uVar8 = FUN_18057a310();
          iStack_100 = (int)plVar15[2];
          lStack_108 = CONCAT44(lStack_108._4_4_,0xc32);
          FUN_18057a4b0(uVar8,4,&UNK_1807d6f40,&UNK_1807d6ec0);
          param_2 = plStack_e0;
          param_1 = lStack_c8;
        }
        goto code_r0x0001805dc258;
      }
      puStack_88 = (undefined1 *)0x0;
      lStack_80 = 0;
      puStack_90 = &UNK_1807d6e00;
      lStack_98 = (longlong)(plVar15 + 5);
      if (0xf < (ulonglong)plVar15[8]) {
        lStack_98 = *(longlong *)lStack_98;
      }
      uStack_40 = 0;
      uStack_3f = 0;
      uStack_3b = 0;
      uStack_39 = 0;
      _snprintf(&uStack_40,7,&UNK_1807c90b0,1);
      puStack_88 = &uStack_40;
      lStack_80 = (longlong)(plVar15 + 9);
      if (0xf < (ulonglong)plVar15[0xc]) {
        lStack_80 = *(longlong *)lStack_80;
      }
      FUN_180652e70(lVar10,&lStack_98,aiStack_e8[0]);
      cVar6 = FUN_18057a5b0(1);
      if (cVar6 != '\0') {
        if (0xf < (ulonglong)plVar15[8]) {
          plVar14 = (longlong *)*plVar14;
        }
        uVar8 = FUN_18057a310();
        iStack_100 = aiStack_e8[0];
        lStack_108 = CONCAT44(lStack_108._4_4_,0xc40);
        lStack_f8 = (longlong)plVar14;
        FUN_18057a4b0(uVar8,1,&UNK_1807d7088,&UNK_1807d6ec0);
      }
      plVar15 = (longlong *)*plVar15;
      lVar10 = lStack_b0;
      param_2 = plStack_e0;
      param_1 = lStack_c8;
    } while (plVar15 != (longlong *)*plStack_e0);
  }
  if (lVar10 != 0) {
    LeaveCriticalSection(lVar10);
  }
  plVar15 = plStack_d0;
  if (plStack_d0 != (longlong *)0x0) {
    LOCK();
    plVar14 = plStack_d0 + 1;
    *(int *)plVar14 = (int)*plVar14 + -1;
    UNLOCK();
    if ((int)*plVar14 == 0) {
      (**(code **)*plStack_d0)(plStack_d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar15 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_d0 + 8))();
      }
    }
  }
code_r0x0001805dc2f4:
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
  plVar15 = plRam0000000180879370;
  lVar10 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar10 == 0) {
    if (plVar15 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar15 + 1;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)*plVar14 == 0) {
        (**(code **)*plVar15)(plVar15);
        LOCK();
        piVar2 = (int *)((longlong)plVar15 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar15 + 8))(plVar15);
        }
      }
    }
  }
  else {
    iVar7 = *(int *)(lVar10 + 0x40);
    if (plVar15 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar15 + 1;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)*plVar14 == 0) {
        (**(code **)*plVar15)(plVar15);
        LOCK();
        piVar2 = (int *)((longlong)plVar15 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar15 + 8))(plVar15);
        }
      }
    }
    if (iVar7 < 3) {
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
      lStack_108 = CONCAT44(lStack_108._4_4_,0xc51);
      FUN_18057a4b0(0x180879360,2,&UNK_1807d7058,&UNK_1807d6ec0);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

