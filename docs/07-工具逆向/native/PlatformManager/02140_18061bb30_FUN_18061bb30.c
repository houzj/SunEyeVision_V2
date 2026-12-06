
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061bb30(longlong param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined *puVar10;
  undefined2 *puVar11;
  longlong lVar12;
  undefined1 *puVar13;
  longlong lVar14;
  longlong *plVar15;
  undefined1 auStack_228 [32];
  longlong lStack_208;
  undefined1 *puStack_200;
  undefined8 *puStack_1f8;
  undefined8 *puStack_1f0;
  undefined *puStack_1e8;
  undefined1 *puStack_1e0;
  longlong lStack_1d8;
  longlong *plStack_1d0;
  undefined1 auStack_1c8 [8];
  longlong *plStack_1c0;
  undefined8 uStack_1b8;
  undefined1 auStack_1b0 [8];
  longlong *plStack_1a8;
  undefined1 auStack_1a0 [8];
  longlong *plStack_198;
  undefined1 uStack_190;
  undefined7 uStack_18f;
  undefined8 uStack_180;
  ulonglong uStack_178;
  undefined2 uStack_170;
  undefined6 uStack_16e;
  undefined8 uStack_160;
  ulonglong uStack_158;
  undefined8 uStack_148;
  undefined4 uStack_140;
  undefined8 uStack_13c;
  undefined8 uStack_134;
  undefined8 uStack_12c;
  undefined8 uStack_124;
  undefined8 uStack_11c;
  undefined8 uStack_114;
  undefined8 uStack_10c;
  undefined8 uStack_104;
  undefined1 auStack_fc [132];
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_1b8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_228;
  plStack_1d0 = param_5;
  lVar8 = *param_2;
  puVar13 = (undefined1 *)(param_2[1] - lVar8 >> 5);
  lVar12 = -1;
  lStack_1d8 = param_4;
  if (puVar13 < (undefined1 *)0x2) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      lStack_208 = CONCAT44(lStack_208._4_4_,0xc1b);
      puStack_200 = puVar13;
      FUN_18057a4b0(uVar7,4,&UNK_1807df690,&UNK_1807df510);
    }
    _snprintf(param_3,lStack_1d8 + -1,&UNK_1807d7c04,0xe0000109);
  }
  else {
    lVar14 = 0;
    uStack_148 = 0;
    uStack_140 = 0;
    uStack_13c = 0;
    uStack_134 = 0;
    uStack_12c = 0;
    uStack_124 = 0;
    uStack_11c = 0;
    uStack_114 = 0;
    uStack_10c = 0;
    uStack_104 = 0;
    func_0x000180746610(auStack_fc,0,0x80);
    plVar15 = (longlong *)(lVar8 + 0x20);
    if (0xf < *(ulonglong *)(lVar8 + 0x38)) {
      plVar15 = (longlong *)*plVar15;
    }
    _snprintf(&uStack_13c,0x3f,&UNK_1807cb88c,plVar15);
    if ((undefined1 *)0x2 < puVar13) {
      puVar9 = (undefined8 *)(*param_2 + 0x40);
      if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
        puVar9 = (undefined8 *)*puVar9;
      }
      uVar5 = atoi(puVar9);
      uStack_148 = CONCAT44(uStack_148._4_4_,uVar5);
    }
    if ((undefined1 *)0x4 < puVar13) {
      puVar9 = (undefined8 *)(*param_2 + 0x60);
      if (0xf < *(ulonglong *)(*param_2 + 0x78)) {
        puVar9 = (undefined8 *)*puVar9;
      }
      _snprintf(auStack_fc,0x7f,&UNK_1807cb88c,puVar9);
      puVar9 = (undefined8 *)(*param_2 + 0x80);
      if (0xf < *(ulonglong *)(*param_2 + 0x98)) {
        puVar9 = (undefined8 *)*puVar9;
      }
      uVar5 = atoi(puVar9);
      uStack_148 = CONCAT44(uVar5,(int)uStack_148);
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
    plVar15 = plRam0000000180879370;
    lVar8 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar8 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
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
      iVar6 = *(int *)(lVar8 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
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
      if (iVar6 < 3) {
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
        puStack_1f0 = (undefined8 *)CONCAT44(puStack_1f0._4_4_,(int)uStack_148);
        puStack_1f8 = &uStack_13c;
        puStack_200 = auStack_fc;
        lStack_208 = CONCAT44(lStack_208._4_4_,0xc2d);
        FUN_18057a4b0(0x180879360,2,&UNK_1807df658,&UNK_1807df510);
      }
    }
    if ((&stack0x00000000 != (undefined1 *)0xfc) &&
       (cVar4 = FUN_18061d2d0(param_1,auStack_fc), cVar4 != '\0')) {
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
      lVar8 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar15 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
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
        iVar6 = *(int *)(lVar8 + 0x40);
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar15 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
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
        if (iVar6 < 4) {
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
          puStack_200 = auStack_fc;
          lStack_208 = CONCAT44(lStack_208._4_4_,0xc33);
          FUN_18057a4b0(0x180879360,3,&UNK_1807df610,&UNK_1807df510);
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar9 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_1b0);
      FUN_1805b7200(*puVar9,1);
      if (plStack_1a8 != (longlong *)0x0) {
        LOCK();
        plVar15 = plStack_1a8 + 1;
        *(int *)plVar15 = (int)*plVar15 + -1;
        UNLOCK();
        if ((int)*plVar15 == 0) {
          (**(code **)*plStack_1a8)(plStack_1a8);
          LOCK();
          piVar2 = (int *)((longlong)plStack_1a8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_1a8 + 8))(plStack_1a8);
          }
        }
      }
    }
    if ((int)uStack_148 == 0) {
      lVar8 = FUN_18061d150(param_1);
      if (lVar8 != 0) {
        cVar4 = FUN_18057a5b0(3);
        if (cVar4 != '\0') {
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
          lStack_208 = CONCAT44(lStack_208._4_4_,0xc3d);
          FUN_18057a4b0(0x180879360,3,&UNK_1807df5c0,&UNK_1807df510);
        }
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
        puVar9 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_1c8);
        FUN_1805b7200(*puVar9,1);
        if (plStack_1c0 != (longlong *)0x0) {
          LOCK();
          plVar15 = plStack_1c0 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plStack_1c0)(plStack_1c0);
            LOCK();
            piVar2 = (int *)((longlong)plStack_1c0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_1c0 + 8))(plStack_1c0);
            }
          }
        }
      }
      iVar6 = FUN_18058b7a0(param_1 + 0x7fc1c);
      if (iVar6 == 0) {
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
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
          lStack_208 = CONCAT44(lStack_208._4_4_,0xc46);
          FUN_18057a4b0(0x180879360,2,&UNK_1807df728,&UNK_1807df510);
        }
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
        puVar9 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_1a0);
        FUN_1805b5660(*puVar9);
        if (plStack_198 != (longlong *)0x0) {
          LOCK();
          plVar15 = plStack_198 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plStack_198)(plStack_198);
            LOCK();
            piVar2 = (int *)((longlong)plStack_198 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_198 + 8))(plStack_198);
            }
          }
        }
      }
    }
    if ((int)uStack_148 != 2) {
      uStack_140 = 0;
      FUN_18061d600(param_1,&uStack_148);
      FUN_18061dad0(param_1);
    }
    uStack_158 = 7;
    uStack_160 = 0;
    uStack_170 = 0;
    FUN_18058c800(&uStack_170);
    uStack_178 = 0xf;
    uStack_180 = 0;
    uStack_190 = 0;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    if (cRam00000001808f6938 == '\0') {
      lVar14 = 0;
      puVar10 = &UNK_1807c90ad;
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
      plVar15 = plRam0000000180879370;
      lVar8 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar15 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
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
        iVar6 = *(int *)(lVar8 + 0x40);
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar15 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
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
        if (iVar6 < 3) {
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
          puStack_200 = (undefined1 *)0x1808f68b1;
          lStack_208 = CONCAT44(lStack_208._4_4_,0x1a67);
          FUN_18057a4b0(0x180879360,2,&UNK_1807d9bf0,&UNK_1807d9c10);
        }
      }
      if (cRam00000001808f68b1 != '\0') {
        lVar8 = -1;
        do {
          lVar14 = lVar8 + 1;
          pcVar3 = (char *)(lVar8 + 0x1808f68b2);
          lVar8 = lVar14;
        } while (*pcVar3 != '\0');
      }
      puVar10 = (undefined *)0x1808f68b1;
    }
    FUN_180577de0(&uStack_190,puVar10,lVar14);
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
    lVar8 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar8 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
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
      iVar6 = *(int *)(lVar8 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar15 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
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
      if (iVar6 < 3) {
        puVar13 = &uStack_190;
        if (0xf < uStack_178) {
          puVar13 = (undefined1 *)CONCAT71(uStack_18f,uStack_190);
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
        lStack_208 = CONCAT44(lStack_208._4_4_,0xc5b);
        puStack_200 = puVar13;
        FUN_18057a4b0(0x180879360,2,&UNK_1807df710,&UNK_1807df510);
      }
    }
    puVar11 = &uStack_170;
    if (7 < uStack_158) {
      puVar11 = (undefined2 *)CONCAT62(uStack_16e,uStack_170);
    }
    puVar9 = (undefined8 *)FUN_1806ab720(auStack_78,puVar11);
    puStack_1e0 = &uStack_190;
    if (0xf < uStack_178) {
      puStack_1e0 = (undefined1 *)CONCAT71(uStack_18f,uStack_190);
    }
    if (0xf < (ulonglong)puVar9[3]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar5 = GetCurrentProcessId();
    puStack_200 = (undefined1 *)(param_1 + 0x120);
    lStack_208 = param_1 + 0xa0;
    puStack_1e8 = &UNK_1807d56fc;
    puStack_1f8 = (undefined8 *)CONCAT44(puStack_1f8._4_4_,uVar5);
    puStack_1f0 = puVar9;
    _snprintf(param_3,lStack_1d8 + -1,&UNK_1807df6f8,&UNK_1807d7774);
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(auStack_78[0]);
    }
    lVar8 = FUN_18061d210(param_1);
    if (lVar8 != 0) {
      *(undefined4 *)(param_1 + 0x7fc38) = 0;
      FUN_18062da40();
    }
    if (0xf < uStack_178) {
      __3_YAXPEAX_Z(CONCAT71(uStack_18f,uStack_190));
    }
    uStack_178 = 0xf;
    uStack_180 = 0;
    uStack_190 = 0;
    if (7 < uStack_158) {
      __3_YAXPEAX_Z(CONCAT62(uStack_16e,uStack_170));
    }
  }
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(param_3 + lVar12) != '\0');
  *plStack_1d0 = lVar12;
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_228);
  return;
}

