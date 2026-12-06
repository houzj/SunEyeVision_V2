
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805da950(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  uint uVar5;
  char cVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  int *piVar11;
  undefined8 ****ppppuVar12;
  undefined4 uVar13;
  undefined1 auStack_248 [32];
  undefined4 *puStack_228;
  int *piStack_220;
  int *piStack_218;
  undefined8 *puStack_210;
  undefined1 *puStack_208;
  undefined1 *puStack_200;
  undefined8 *puStack_1f8;
  undefined4 uStack_1e8;
  uint uStack_1e4;
  undefined4 uStack_1e0;
  int iStack_1dc;
  undefined8 *puStack_1d8;
  int *piStack_1d0;
  undefined8 *puStack_1c8;
  undefined8 *puStack_1c0;
  undefined1 auStack_1b8 [8];
  longlong *plStack_1b0;
  undefined8 uStack_1a8;
  undefined8 auStack_1a0 [2];
  undefined8 uStack_190;
  ulonglong uStack_188;
  undefined8 auStack_180 [2];
  undefined8 uStack_170;
  ulonglong uStack_168;
  undefined1 uStack_160;
  undefined7 uStack_15f;
  undefined8 uStack_150;
  ulonglong uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined8 ***apppuStack_100 [2];
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined8 ***apppuStack_e0 [2];
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 auStack_b8 [9];
  undefined8 uStack_af;
  undefined8 uStack_a7;
  undefined8 uStack_9f;
  undefined8 uStack_97;
  undefined8 uStack_8f;
  undefined8 uStack_87;
  undefined4 uStack_7f;
  undefined2 uStack_7b;
  undefined1 uStack_79;
  undefined1 auStack_78 [9];
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined8 uStack_47;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_1a8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb25);
    FUN_18057a4b0(uVar9,2,&UNK_1807d6af8,&UNK_1807d6b28);
  }
  puStack_1d8 = (undefined8 *)0x0;
  piStack_1d0 = (int *)0x0;
  puStack_1c8 = (undefined8 *)0x0;
  puStack_1c0 = (undefined8 *)0x0;
  auStack_78[0] = 0;
  auStack_78._1_8_ = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_47 = 0;
  uStack_3f = 0;
  uStack_3b = 0;
  uStack_39 = 0;
  auStack_b8[0] = 0;
  auStack_b8._1_8_ = 0;
  uStack_af = 0;
  uStack_a7 = 0;
  uStack_9f = 0;
  uStack_97 = 0;
  uStack_8f = 0;
  uStack_87 = 0;
  uStack_7f = 0;
  uStack_7b = 0;
  uStack_79 = 0;
  uStack_1e8 = 0;
  uStack_1e4 = 0;
  uStack_1e0 = 0;
  iStack_1dc = 0;
  uStack_148 = 0xf;
  uStack_150 = 0;
  uStack_160 = 0;
  uStack_168 = 0xf;
  uStack_170 = 0;
  auStack_180[0]._0_1_ = 0;
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  uStack_128 = 0xf;
  uStack_130 = 0;
  uStack_140 = 0;
  uStack_188 = 0xf;
  uStack_190 = 0;
  auStack_1a0[0]._0_1_ = 0;
  uVar13 = FUN_180577de0(auStack_1a0,&UNK_1807c90ad,0);
  puStack_1f8 = auStack_1a0;
  puStack_200 = &uStack_140;
  puStack_208 = &uStack_120;
  puStack_210 = auStack_180;
  piStack_218 = (int *)&uStack_160;
  piStack_220 = &iStack_1dc;
  puStack_228 = &uStack_1e0;
  iVar7 = FUN_1806628c0(uVar13,param_2,&uStack_1e8,&uStack_1e4);
  iVar8 = iStack_1dc;
  if (iVar7 != 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb38);
      FUN_18057a4b0(uVar9,4,&UNK_1807d6ad0,&UNK_1807d6b28);
    }
    goto code_r0x0001805db0fe;
  }
  _snprintf(auStack_78,0x3f,&UNK_1807c90b0,iStack_1dc);
  uVar13 = uStack_1e0;
  piVar11 = (int *)&uStack_160;
  if (0xf < uStack_148) {
    piVar11 = (int *)CONCAT71(uStack_15f,uStack_160);
  }
  puStack_1d8 = auStack_180;
  if (0xf < uStack_168) {
    puStack_1d8 = (undefined8 *)CONCAT71(auStack_180[0]._1_7_,(undefined1)auStack_180[0]);
  }
  piStack_1d0 = piVar11;
  _snprintf(auStack_b8,0x3f,&UNK_1807c90b0,uStack_1e0);
  uVar5 = uStack_1e4;
  puStack_1c8 = (undefined8 *)auStack_b8;
  puStack_1c0 = auStack_1a0;
  if (0xf < uStack_188) {
    puStack_1c0 = (undefined8 *)CONCAT71(auStack_1a0[0]._1_7_,(undefined1)auStack_1a0[0]);
  }
  if (iVar8 == 0) {
    if ((uRam00000001809767c4 & 1) == 0) {
      uRam00000001809767c4 = uRam00000001809767c4 | 1;
      FUN_1806a07f0();
      FUN_180745c88(&UNK_18075f4b0);
    }
    iVar8 = FUN_1806a1b20(0x1809767d0);
    if (iVar8 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_210 = (undefined8 *)CONCAT44(puStack_210._4_4_,iVar8);
        piStack_218 = (int *)auStack_b8;
        puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb55);
        piStack_220 = piVar11;
        FUN_18057a4b0(uVar9,4,&UNK_1807d6c30,&UNK_1807d6b28);
      }
      goto code_r0x0001805dadae;
    }
    plVar4 = (longlong *)(param_1 + 0x7d490);
    cVar6 = (**(code **)(*plVar4 + 0x10))(plVar4,uVar13);
    if (cVar6 != '\0') {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar13 = *(undefined4 *)(param_1 + 0x7d4d0);
        uVar9 = FUN_18057a310();
        piStack_218 = (int *)CONCAT44(piStack_218._4_4_,uVar13);
        puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb5d);
        piStack_220 = piVar11;
        FUN_18057a4b0(uVar9,4,&UNK_1807d6be8,&UNK_1807d6b28);
      }
      iVar8 = -0x1ffffcff;
      goto code_r0x0001805dadb6;
    }
    puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,uVar13);
    iVar8 = FUN_1805d55f0(param_1,&puStack_1d8,uStack_1e8,uVar5);
    if (iVar8 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb66);
        FUN_18057a4b0(uVar9,4,&UNK_1807d6bc8,&UNK_1807d6b28);
      }
      goto code_r0x0001805dadae;
    }
    puVar10 = (undefined8 *)FUN_1806985d0(plVar4,auStack_1b8,uVar5);
    (**(code **)(*(longlong *)*puVar10 + 0x50))((longlong *)*puVar10,apppuStack_e0);
    if (plStack_1b0 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_1b0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_1b0)(plStack_1b0);
        LOCK();
        piVar11 = (int *)((longlong)plStack_1b0 + 0xc);
        *piVar11 = *piVar11 + -1;
        UNLOCK();
        if (*piVar11 == 0) {
          (**(code **)(*plStack_1b0 + 8))(plStack_1b0);
        }
      }
    }
    ppppuVar12 = apppuStack_e0;
    if (0xf < uStack_c8) {
      ppppuVar12 = (undefined8 ****)apppuStack_e0[0];
    }
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    FUN_1806203a0(0x1808f6af0,ppppuVar12,uStack_d0,1);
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
    plVar1 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar1 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar1 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar1)(plVar1);
          LOCK();
          piVar11 = (int *)((longlong)plVar1 + 0xc);
          *piVar11 = *piVar11 + -1;
          UNLOCK();
          if (*piVar11 == 0) {
            (**(code **)(*plVar1 + 8))(plVar1);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar3 + 0x40);
      if (plVar1 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar1 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar1)(plVar1);
          LOCK();
          piVar11 = (int *)((longlong)plVar1 + 0xc);
          *piVar11 = *piVar11 + -1;
          UNLOCK();
          if (*piVar11 == 0) {
            (**(code **)(*plVar1 + 8))(plVar1);
          }
        }
      }
      if (iVar7 < 3) {
        lVar3 = param_1 + 0x7d498;
        if (lVar3 != 0) {
          EnterCriticalSection(lVar3);
        }
        uVar9 = *(undefined8 *)(param_1 + 0x7d4c8);
        if (lVar3 != 0) {
          LeaveCriticalSection(lVar3);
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
        uVar13 = FUN_18069afd0(plVar4);
        puStack_200 = (undefined1 *)CONCAT44(puStack_200._4_4_,uVar13);
        puStack_208 = (undefined1 *)CONCAT44(puStack_208._4_4_,(int)uVar9);
        puStack_210 = puStack_1c8;
        piStack_218 = piStack_1d0;
        piStack_220 = (int *)CONCAT44(piStack_220._4_4_,uStack_1e4);
        puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb6f);
        FUN_18057a4b0(0x180879360,2,&UNK_1807d6b60,&UNK_1807d6b28);
      }
    }
    if (uStack_c8 < 0x10) goto code_r0x0001805db0c1;
code_r0x0001805db0bb:
    __3_YAXPEAX_Z(apppuStack_e0[0]);
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      piVar11 = (int *)&uStack_160;
      if (0xf < uStack_148) {
        piVar11 = (int *)CONCAT71(uStack_15f,uStack_160);
      }
      uVar9 = FUN_18057a310();
      puStack_210 = (undefined8 *)CONCAT44(puStack_210._4_4_,iVar8);
      piStack_218 = (int *)CONCAT44(piStack_218._4_4_,uVar5);
      puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb4d);
      piStack_220 = piVar11;
      FUN_18057a4b0(uVar9,4,&UNK_1807d6a98,&UNK_1807d6b28);
    }
code_r0x0001805dadae:
    if (iVar8 != 0) {
code_r0x0001805dadb6:
      piStack_218 = (int *)auStack_1a0;
      if (0xf < uStack_188) {
        piStack_218 = (int *)CONCAT71(auStack_1a0[0]._1_7_,(undefined1)auStack_1a0[0]);
      }
      piStack_220 = (int *)auStack_180;
      if (0xf < uStack_168) {
        piStack_220 = (int *)CONCAT71(auStack_180[0]._1_7_,(undefined1)auStack_180[0]);
      }
      puStack_228 = (undefined4 *)&uStack_160;
      if (0xf < uStack_148) {
        puStack_228 = (undefined4 *)CONCAT71(uStack_15f,uStack_160);
      }
      puStack_210 = (undefined8 *)auStack_78;
      FUN_180652f50(apppuStack_100,uStack_1e8,uVar5,auStack_b8);
      ppppuVar12 = apppuStack_100;
      if (0xf < uStack_e8) {
        ppppuVar12 = (undefined8 ****)apppuStack_100[0];
      }
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      FUN_1806203a0(0x1808f6af0,ppppuVar12,uStack_f0,1);
      apppuStack_e0[0] = apppuStack_100[0];
      if (0xf < uStack_e8) goto code_r0x0001805db0bb;
    }
  }
code_r0x0001805db0c1:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    piStack_220 = (int *)CONCAT44(piStack_220._4_4_,iVar8);
    puStack_228 = (undefined4 *)CONCAT44(puStack_228._4_4_,0xb79);
    FUN_18057a4b0(uVar9,2,&UNK_1807d6d28,&UNK_1807d6b28);
  }
code_r0x0001805db0fe:
  if (0xf < uStack_188) {
    __3_YAXPEAX_Z(CONCAT71(auStack_1a0[0]._1_7_,(undefined1)auStack_1a0[0]));
  }
  uStack_188 = 0xf;
  uStack_190 = 0;
  auStack_1a0[0]._0_1_ = 0;
  if (0xf < uStack_128) {
    __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
  }
  uStack_128 = 0xf;
  uStack_130 = 0;
  uStack_140 = 0;
  if (0xf < uStack_108) {
    __3_YAXPEAX_Z(CONCAT71(uStack_11f,uStack_120));
  }
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  if (0xf < uStack_168) {
    __3_YAXPEAX_Z(CONCAT71(auStack_180[0]._1_7_,(undefined1)auStack_180[0]));
  }
  uStack_168 = 0xf;
  uStack_170 = 0;
  auStack_180[0]._0_1_ = 0;
  if (0xf < uStack_148) {
    __3_YAXPEAX_Z(CONCAT71(uStack_15f,uStack_160));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_248);
  return;
}

