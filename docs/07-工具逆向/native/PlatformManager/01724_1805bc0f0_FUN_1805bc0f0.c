
/* WARNING: Removing unreachable block (ram,0x0001805bcbbc) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbc5) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbce) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbf2) */
/* WARNING: Removing unreachable block (ram,0x0001805bcc00) */
/* WARNING: Removing unreachable block (ram,0x0001805bcc06) */
/* WARNING: Removing unreachable block (ram,0x0001805bcc13) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbd8) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbe4) */
/* WARNING: Removing unreachable block (ram,0x0001805bcbf0) */
/* WARNING: Removing unreachable block (ram,0x0001805bcc16) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bc0f0(undefined4 param_1,undefined8 param_2)

{
  int *piVar1;
  longlong *plVar2;
  char *pcVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  char cVar7;
  int iVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  undefined8 uVar12;
  longlong in_RCX;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined1 *puVar15;
  uint uVar16;
  undefined8 *puVar17;
  longlong lVar18;
  longlong lVar19;
  undefined8 *puVar20;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar21;
  undefined4 uVar22;
  undefined1 auStack_1b8 [32];
  longlong lStack_198;
  undefined8 uStack_190;
  undefined4 uStack_188;
  undefined8 *puStack_180;
  longlong lStack_178;
  undefined1 uStack_170;
  int iStack_16c;
  undefined8 *puStack_168;
  undefined8 uStack_160;
  undefined8 *puStack_158;
  undefined8 *puStack_150;
  undefined8 *puStack_148;
  int *piStack_140;
  longlong lStack_138;
  undefined8 uStack_130;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined4 uStack_b8;
  int iStack_b4;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  char cStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_130 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  lVar18 = 0;
  uStack_188 = 0;
  cStack_68 = '\0';
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_4b = 0;
  uStack_49 = 0;
  cVar6 = '\0';
  if ((*(char *)(in_RCX + 0x170) == '\x01') || (*(char *)(in_RCX + 0x248) == '\x01')) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    cVar6 = FUN_1805f5520(0x180879580);
    param_1 = extraout_XMM0_Da;
    if (cVar6 == '\0') {
      uVar22 = 1;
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
      plVar2 = plRam0000000180879370;
      lVar18 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar18 == 0) {
        if (plVar2 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar2 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar2)(plVar2);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar2 + 8))(plVar2);
            }
          }
        }
      }
      else {
        iVar8 = *(int *)(lVar18 + 0x40);
        if (plVar2 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar2 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar2)(plVar2);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar2 + 8))(plVar2);
            }
          }
        }
        if (iVar8 < 5) {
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
          lStack_198 = CONCAT44(lStack_198._4_4_,0x7a3);
          FUN_18057a4b0(0x180879360,4,&UNK_1807d0fe0,&UNK_1807d0e98);
        }
      }
      goto code_r0x0001805bcc9d;
    }
  }
  cVar7 = FUN_180595170(param_1,param_2);
  uVar21 = extraout_XMM0_Da_00;
  if (cVar7 != '\0') {
    uStack_188 = 1;
    cVar7 = FUN_18057a5b0(2);
    uVar21 = extraout_XMM0_Da_01;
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
      uStack_190 = func_0x000180577f10(param_2);
      lStack_198 = CONCAT44(lStack_198._4_4_,0x7ac);
      uVar21 = FUN_18057a4b0(0x180879360,2,&UNK_1807d1010,&UNK_1807d0e98);
    }
  }
  if (*(char *)(in_RCX + 0x170) == '\x01') {
    if (*(char *)(in_RCX + 0x248) == '\0') {
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      uStack_78 = 0xf;
      uStack_80 = 0;
      uStack_90 = 0;
      uStack_b8 = 0;
      iStack_b4 = 1;
      FUN_180577de0(&uStack_b0,&UNK_1807c90ad,0);
      uVar22 = FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
      FUN_1805c9ec0(uVar22,&uStack_b8);
      cVar6 = FUN_18057a5b0(2);
      if (cVar6 != '\0') {
        uVar12 = FUN_18057a310();
        uStack_190 = CONCAT44(uStack_190._4_4_,iStack_b4);
        lStack_198 = CONCAT44(lStack_198._4_4_,0x7b4);
        FUN_18057a4b0(uVar12,2,&UNK_1807d0f30,&UNK_1807d0e98);
      }
      if (iStack_b4 == 2) {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805ee7a0(0x180879580,1);
        if ((uRam00000001808f6ae8 & 1) == 0) {
          uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
          FUN_180602280();
          FUN_180745c88(&UNK_18075ed20);
        }
        FUN_1805fe560(0x1808f6d18);
      }
      else if (iStack_b4 == 1) {
        if ((uRam00000001808f6ae8 & 1) == 0) {
          uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
          FUN_180602280();
          FUN_180745c88(&UNK_18075ed20);
        }
        FUN_1805fe4b0(0x1808f6d18);
        cVar6 = FUN_18057a5b0(2);
        if (cVar6 != '\0') {
          uVar12 = FUN_18057a310();
          lStack_198 = CONCAT44(lStack_198._4_4_,0x7c5);
          FUN_18057a4b0(uVar12,2,&UNK_1807d0f90,&UNK_1807d0e98);
        }
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        uStack_e0 = 0;
        FUN_180577de0(&uStack_e0,&UNK_1807d1098,0x1e);
        uStack_e8 = 0xf;
        uStack_f0 = 0;
        uStack_100 = 0;
        FUN_180577de0(&uStack_100,&UNK_1807c90ad,0);
        uVar12 = uStack_d0;
        puVar15 = &uStack_e0;
        if (0xf < uStack_c8) {
          puVar15 = (undefined1 *)CONCAT71(uStack_df,uStack_e0);
        }
        if ((uRam00000001808f6ae8 & 1) == 0) {
          uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
          FUN_180602280();
          FUN_180745c88(&UNK_18075ed20);
        }
        FUN_1805fe870(0x1808f6d18,puVar15,uVar12,&uStack_100);
        if (0xf < uStack_e8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_ff,uStack_100));
        }
        uStack_e8 = 0xf;
        uStack_f0 = 0;
        uStack_100 = 0;
        if (0xf < uStack_c8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_df,uStack_e0));
        }
      }
      else {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805ee7a0(0x180879580,1);
      }
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
      }
      uStack_78 = 0xf;
      uStack_80 = 0;
      uStack_90 = 0;
      uVar22 = 1;
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      goto code_r0x0001805bcc9d;
    }
  }
  else {
    uVar22 = uStack_188;
    if (*(char *)(in_RCX + 0x248) == '\0') goto code_r0x0001805bcc9d;
  }
  uStack_188 = 1;
  uStack_160 = 0;
  puStack_168 = (undefined8 *)FUN_18058c5d0(uVar21,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&puStack_168);
  puStack_180 = (undefined8 *)0x0;
  lStack_178 = 0;
  puStack_180 = (undefined8 *)FUN_1805bf030();
  lVar19 = in_RCX + 0x250;
  lStack_138 = lVar19;
  if (lVar19 != 0) {
    EnterCriticalSection(lVar19);
  }
  if (&puStack_180 != (undefined8 **)(in_RCX + 0x278)) {
    FUN_180596ba0(&puStack_180);
    uStack_170 = 0;
    FUN_1805bf150(&puStack_180,(undefined8 **)(in_RCX + 0x278),0);
  }
  if (lVar19 != 0) {
    LeaveCriticalSection(lVar19);
  }
  puVar20 = puStack_168;
  if (lStack_178 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar12 = FUN_18057a310();
      lStack_198 = CONCAT44(lStack_198._4_4_,0x80c);
      FUN_18057a4b0(uVar12,4,&UNK_1807d1078,&UNK_1807d0e98);
    }
  }
  else {
    uStack_108 = 0xf;
    uStack_110 = 0;
    uStack_120 = 0;
    _snprintf(&cStack_68,0x1f,&UNK_1807c90b0,0x7f3);
    if (cStack_68 != '\0') {
      lVar19 = -1;
      do {
        lVar18 = lVar19 + 1;
        pcVar3 = (char *)((longlong)&uStack_67 + lVar19);
        lVar19 = lVar18;
      } while (*pcVar3 != '\0');
    }
    FUN_180581e20(&uStack_120,&cStack_68,lVar18);
    for (puVar17 = (undefined8 *)*puVar20; puVar17 != puVar20; puVar17 = (undefined8 *)*puVar17) {
      uVar16 = 0;
      iStack_16c = (**(code **)(*(longlong *)puVar17[2] + 0xf0))();
      iVar8 = (**(code **)(*(longlong *)(puVar17[2] + 0x218) + 0x28))();
      if (iVar8 == 0) {
        puVar13 = (undefined8 *)puStack_180[1];
        puVar9 = puVar13;
        puVar14 = puStack_180;
        if (*(char *)((longlong)puVar13 + 0x19) == '\0') {
          do {
            if (*(int *)((longlong)puVar9 + 0x1c) < iStack_16c) {
              puVar10 = (undefined8 *)puVar9[2];
            }
            else {
              puVar10 = (undefined8 *)*puVar9;
              puVar14 = puVar9;
            }
            puVar9 = puVar10;
          } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
          if ((puVar14 == puStack_180) || (iStack_16c < *(int *)((longlong)puVar14 + 0x1c)))
          goto code_r0x0001805bc846;
          puStack_150 = puVar14;
          ppuVar11 = &puStack_150;
        }
        else {
code_r0x0001805bc846:
          puStack_158 = puStack_180;
          ppuVar11 = &puStack_158;
        }
        if (*ppuVar11 != puStack_180) {
          cVar7 = *(char *)((longlong)puVar13 + 0x19);
          puVar9 = puStack_180;
          while (puVar10 = puVar13, cVar7 == '\0') {
            if (*(int *)((longlong)puVar10 + 0x1c) < iStack_16c) {
              puVar13 = (undefined8 *)puVar10[2];
              puVar10 = puVar9;
            }
            else {
              puVar13 = (undefined8 *)*puVar10;
            }
            cVar7 = *(char *)((longlong)puVar13 + 0x19);
            puVar9 = puVar10;
          }
          if ((puVar9 == puStack_180) || (iStack_16c < *(int *)((longlong)puVar9 + 0x1c))) {
            piStack_140 = &iStack_16c;
            lStack_198 = FUN_1805bf200(&puStack_180,puVar14,&piStack_140);
            FUN_1805bf230(&puStack_180,&puStack_148,puVar9,lStack_198 + 0x1c);
            puVar9 = puStack_148;
          }
          uVar16 = (uint)(*(char *)(puVar9 + 4) != '\0');
          if ((uVar16 != 0) && (*(char *)(in_RCX + 0x288) == '\0')) {
            cVar7 = FUN_18057a5b0(2);
            if (cVar7 != '\0') {
              uVar22 = (**(code **)(*(longlong *)puVar17[2] + 0xf0))();
              uVar12 = FUN_18057a310();
              uStack_190 = CONCAT44(uStack_190._4_4_,uVar22);
              lStack_198 = CONCAT44(lStack_198._4_4_,0x7f6);
              FUN_18057a4b0(uVar12,2,&UNK_1807d10b8,&UNK_1807d0e98);
            }
            (**(code **)(*(longlong *)(puVar17[2] + 0x218) + 8))
                      ((longlong *)(puVar17[2] + 0x218),cVar6);
          }
        }
      }
      uVar22 = (**(code **)(*(longlong *)puVar17[2] + 0xf0))();
      lStack_198 = CONCAT44(lStack_198._4_4_,uVar16);
      _snprintf(&cStack_68,0x1f,&UNK_1807ca560,uVar22);
      if (cStack_68 == '\0') {
        lVar19 = 0;
      }
      else {
        lVar18 = -1;
        do {
          lVar19 = lVar18 + 1;
          pcVar3 = (char *)((longlong)&uStack_67 + lVar18);
          lVar18 = lVar19;
        } while (*pcVar3 != '\0');
      }
      FUN_180581e20(&uStack_120,&cStack_68,lVar19);
    }
    lVar18 = 0;
    if (*(char *)(in_RCX + 0x288) != '\0') {
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      FUN_1805fe560(0x1808f6d18);
      lStack_198 = CONCAT44(lStack_198._4_4_,(uint)*(byte *)(in_RCX + 0x288));
      _snprintf(&cStack_68,0x1f,&UNK_1807ca560,10999);
      if (cStack_68 != '\0') {
        lVar19 = -1;
        do {
          lVar18 = lVar19 + 1;
          pcVar3 = (char *)((longlong)&uStack_67 + lVar19);
          lVar19 = lVar18;
        } while (*pcVar3 != '\0');
      }
      FUN_180581e20(&uStack_120,&cStack_68,lVar18);
      cVar6 = FUN_18057a5b0(2);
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
        uStack_190 = CONCAT44(uStack_190._4_4_,(uint)*(byte *)(in_RCX + 0x288));
        lStack_198 = CONCAT44(lStack_198._4_4_,0x804);
        FUN_18057a4b0(0x180879360,2,&UNK_1807d1048,&UNK_1807d0e98);
      }
    }
    uVar12 = uStack_110;
    puVar15 = &uStack_120;
    if (0xf < uStack_108) {
      puVar15 = (undefined1 *)CONCAT71(uStack_11f,uStack_120);
    }
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    FUN_1806203a0(0x1808f6af0,puVar15,uVar12,1);
    if (0xf < uStack_108) {
      __3_YAXPEAX_Z(CONCAT71(uStack_11f,uStack_120));
    }
  }
  cVar6 = *(char *)((longlong)puStack_180[1] + 0x19);
  plVar2 = (longlong *)puStack_180[1];
  while (cVar6 == '\0') {
    FUN_180596c60(&puStack_180,plVar2[2]);
    plVar4 = (longlong *)*plVar2;
    __3_YAXPEAX_Z(plVar2);
    plVar2 = plVar4;
    cVar6 = *(char *)((longlong)plVar4 + 0x19);
  }
  puStack_180[1] = puStack_180;
  *puStack_180 = puStack_180;
  puStack_180[2] = puStack_180;
  lStack_178 = 0;
  __3_YAXPEAX_Z(puStack_180);
  puVar17 = (undefined8 *)*puVar20;
  *puVar20 = puVar20;
  puVar20[1] = puVar20;
  if (puVar17 != puVar20) {
    do {
      puVar13 = (undefined8 *)*puVar17;
      plVar2 = (longlong *)puVar17[3];
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar2 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        puVar20 = puStack_168;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar20 = puStack_168;
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
            puVar20 = puStack_168;
          }
        }
      }
      __3_YAXPEAX_Z(puVar17);
      puVar17 = puVar13;
    } while (puVar13 != puVar20);
  }
  __3_YAXPEAX_Z(puVar20);
  uVar22 = uStack_188;
code_r0x0001805bcc9d:
  lVar18 = in_RCX + 0x250;
  if (lVar18 != 0) {
    EnterCriticalSection(lVar18);
  }
  plVar2 = (longlong *)(in_RCX + 0x278);
  cVar6 = *(char *)((longlong)*(longlong **)(*plVar2 + 8) + 0x19);
  plVar4 = *(longlong **)(*plVar2 + 8);
  while (cVar6 == '\0') {
    FUN_180596c60(plVar2,plVar4[2]);
    plVar5 = (longlong *)*plVar4;
    __3_YAXPEAX_Z(plVar4);
    plVar4 = plVar5;
    cVar6 = *(char *)((longlong)plVar5 + 0x19);
  }
  *(longlong *)(*plVar2 + 8) = *plVar2;
  *(longlong *)*plVar2 = *plVar2;
  *(longlong *)(*plVar2 + 0x10) = *plVar2;
  *(undefined8 *)(in_RCX + 0x280) = 0;
  if (lVar18 != 0) {
    LeaveCriticalSection(lVar18);
  }
  *(undefined1 *)(in_RCX + 0x288) = 0;
  if (*(char *)(in_RCX + 0x289) != '\0') {
    lStack_198 = CONCAT44(lStack_198._4_4_,uVar22);
    _snprintf(&cStack_68,0x1f,&UNK_1807cc7a0,0x7ee);
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    lVar18 = -1;
    do {
      lVar19 = lVar18 + 1;
      pcVar3 = (char *)((longlong)&uStack_67 + lVar18);
      lVar18 = lVar19;
    } while (*pcVar3 != '\0');
    FUN_1806203a0(0x1808f6af0,&cStack_68,lVar19,1);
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
    plVar2 = plRam0000000180879370;
    lVar18 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar18 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar2 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar18 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar2 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      if (iVar8 < 3) {
        uVar12 = FUN_18057a310();
        uStack_190 = CONCAT44(uStack_190._4_4_,uVar22);
        lStack_198 = CONCAT44(lStack_198._4_4_,0x81c);
        FUN_18057a4b0(uVar12,2,&UNK_1807d10e0,&UNK_1807d0e98);
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1b8);
  return;
}

