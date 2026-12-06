
/* WARNING: Removing unreachable block (ram,0x0001805d49f0) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d3f00(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 **ppuVar4;
  undefined8 **ppuVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  undefined8 uVar10;
  undefined8 ****ppppuVar11;
  longlong lVar12;
  char *pcVar13;
  undefined8 *puVar14;
  undefined1 *puVar15;
  char *pcVar16;
  undefined8 *puVar17;
  undefined *puVar18;
  undefined8 ***pppuVar19;
  undefined1 auStack_278 [32];
  undefined4 uStack_258;
  undefined1 *puStack_250;
  undefined8 *puStack_248;
  undefined1 *puStack_238;
  undefined1 auStack_230 [16];
  undefined8 uStack_220;
  undefined8 uStack_218;
  undefined1 auStack_210 [16];
  undefined8 uStack_200;
  undefined8 uStack_1f8;
  undefined1 auStack_1f0 [16];
  undefined8 uStack_1e0;
  undefined8 uStack_1d8;
  undefined1 auStack_1d0 [16];
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined1 auStack_1b0 [16];
  undefined8 uStack_1a0;
  undefined8 uStack_198;
  undefined1 auStack_190 [16];
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined1 auStack_170 [16];
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined1 auStack_150 [16];
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 ***apppuStack_128 [2];
  undefined8 **ppuStack_118;
  undefined8 **ppuStack_110;
  undefined1 uStack_108;
  undefined7 uStack_107;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined1 uStack_e8;
  undefined7 uStack_e7;
  undefined8 **ppuStack_d8;
  ulonglong uStack_d0;
  undefined8 ***apppuStack_c8 [3];
  ulonglong uStack_b0;
  undefined8 auStack_a8 [3];
  ulonglong uStack_90;
  undefined8 auStack_88 [3];
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_130 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_278;
  if (*(longlong *)(param_1 + 0x7d480) == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18057a310();
      uStack_258 = 0x1aa;
      FUN_18057a4b0(uVar10,4,&UNK_1807d55d0,&UNK_1807d55f0);
    }
    *(undefined4 *)(param_1 + 0x7d3b4) = 0x40;
    *(undefined1 *)(param_1 + 0x7d431) = 1;
    FUN_180577de0(param_1 + 0x7d438,&UNK_1807d5708,0x1e);
    FUN_180581e20(param_1 + 0x7d438,&UNK_1807d56fc,4);
    FUN_180577de0(param_1 + 0x7d458,&UNK_1807cad50,4);
    FUN_180582c10(param_1 + 0x7d520,&UNK_1807d52f8,0xf);
    goto code_r0x0001805d4d25;
  }
  uStack_d0 = 0xf;
  ppuStack_d8 = (undefined8 ***)0x0;
  uStack_e8 = 0;
  FUN_180577de0(&uStack_e8,&UNK_1807c90ad,0);
  uStack_f0 = 0xf;
  uStack_f8 = 0;
  uStack_108 = 0;
  FUN_180577de0(&uStack_108,&UNK_1807d55b8,0x17);
  puStack_238 = auStack_1d0;
  uStack_1b8 = 0xf;
  uStack_1c0 = 0;
  auStack_1d0[0] = 0;
  FUN_180577f30(auStack_1d0,&uStack_e8,0,0xffffffffffffffff);
  uStack_138 = 0xf;
  uStack_140 = 0;
  auStack_150[0] = 0;
  FUN_180577f30(auStack_150,&uStack_108,0,0xffffffffffffffff);
  FUN_1806a6c10(*(undefined8 *)(param_1 + 0x7d480),apppuStack_128,auStack_150,auStack_1d0);
  ppuVar5 = ppuStack_d8;
  ppuVar4 = ppuStack_118;
  puVar15 = &uStack_e8;
  if (0xf < uStack_d0) {
    puVar15 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
  }
  ppppuVar11 = apppuStack_128;
  if ((undefined8 ***)0xf < ppuStack_110) {
    ppppuVar11 = (undefined8 ****)apppuStack_128[0];
  }
  pppuVar19 = (undefined8 ***)ppuStack_d8;
  if (ppuStack_118 < ppuStack_d8) {
    pppuVar19 = (undefined8 ***)ppuStack_118;
  }
  uVar9 = 0;
  uVar8 = uVar9;
  if (pppuVar19 != (undefined8 ***)0x0) {
    uVar8 = func_0x00018074660a(ppppuVar11,puVar15);
  }
  if (uVar8 == 0) {
    if (ppuVar5 <= ppuVar4) {
      uVar8 = (uint)(ppuVar4 != ppuVar5);
      goto code_r0x0001805d4127;
    }
code_r0x0001805d42a7:
    ppppuVar11 = apppuStack_128;
    if ((undefined8 ***)0xf < ppuStack_110) {
      ppppuVar11 = (undefined8 ****)apppuStack_128[0];
    }
    iVar7 = atoi(ppppuVar11);
    if (iVar7 < 1) {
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
        puStack_250 = (undefined1 *)CONCAT44(puStack_250._4_4_,iVar7);
        uStack_258 = 0x1be;
        puVar18 = &UNK_1807d5668;
code_r0x0001805d4280:
        FUN_18057a4b0(0x180879360,4,puVar18,&UNK_1807d55f0);
      }
      goto code_r0x0001805d4298;
    }
    if (iVar7 < 1000) {
      *(int *)(param_1 + 0x7d3b4) = iVar7;
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_250 = (undefined1 *)CONCAT44(puStack_250._4_4_,iVar7);
        uStack_258 = 0x1c4;
        FUN_18057a4b0(uVar10,4,&UNK_1807d5630,&UNK_1807d55f0);
      }
      *(undefined4 *)(param_1 + 0x7d3b4) = 999;
    }
  }
  else {
code_r0x0001805d4127:
    if (uVar8 != 0) goto code_r0x0001805d42a7;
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
    plVar3 = plRam0000000180879370;
    lVar12 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar12 != 0) {
      iVar7 = *(int *)(lVar12 + 0x40);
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
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (4 < iVar7) goto code_r0x0001805d4298;
      puVar15 = &uStack_108;
      if (0xf < uStack_f0) {
        puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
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
      uStack_258 = 0x1b5;
      puVar18 = &UNK_1807d56b0;
      puStack_250 = puVar15;
      goto code_r0x0001805d4280;
    }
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
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
code_r0x0001805d4298:
    *(undefined4 *)(param_1 + 0x7d3b4) = 0x40;
  }
  FUN_180577de0(&uStack_108,&UNK_1807d5618,0x14);
  puStack_238 = auStack_230;
  uStack_218 = 0xf;
  uStack_220 = 0;
  auStack_230[0] = 0;
  FUN_180577f30(auStack_230,&uStack_e8,0,0xffffffffffffffff);
  uStack_178 = 0xf;
  uStack_180 = 0;
  auStack_190[0] = 0;
  FUN_180577f30(auStack_190,&uStack_108,0,0xffffffffffffffff);
  ppppuVar11 = (undefined8 ****)
               FUN_1806a6c10(*(undefined8 *)(param_1 + 0x7d480),auStack_68,auStack_190,auStack_230);
  if (apppuStack_128 != ppppuVar11) {
    if ((undefined8 ***)0xf < ppuStack_110) {
      __3_YAXPEAX_Z(apppuStack_128[0]);
    }
    ppuStack_110 = (undefined8 **)0xf;
    ppuStack_118 = (undefined8 **)0x0;
    apppuStack_128[0] = (undefined8 ***)((ulonglong)apppuStack_128[0] & 0xffffffffffffff00);
    if (ppppuVar11[3] < (undefined8 ***)0x10) {
      if (ppppuVar11[2] != (undefined8 ***)0xffffffffffffffff) {
        memmove(apppuStack_128,ppppuVar11);
      }
    }
    else {
      apppuStack_128[0] = *ppppuVar11;
      *ppppuVar11 = (undefined8 ***)0x0;
    }
    ppuStack_118 = ppppuVar11[2];
    ppuStack_110 = ppppuVar11[3];
    ppppuVar11[3] = (undefined8 ***)0xf;
    ppppuVar11[2] = (undefined8 ***)0x0;
    *(undefined1 *)ppppuVar11 = 0;
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(auStack_68[0]);
  }
  ppuVar5 = ppuStack_d8;
  ppuVar4 = ppuStack_118;
  puVar15 = &uStack_e8;
  if (0xf < uStack_d0) {
    puVar15 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
  }
  ppppuVar11 = apppuStack_128;
  if ((undefined8 ***)0xf < ppuStack_110) {
    ppppuVar11 = (undefined8 ****)apppuStack_128[0];
  }
  pppuVar19 = (undefined8 ***)ppuStack_d8;
  if (ppuStack_118 < ppuStack_d8) {
    pppuVar19 = (undefined8 ***)ppuStack_118;
  }
  uVar8 = uVar9;
  if (pppuVar19 != (undefined8 ***)0x0) {
    uVar8 = func_0x00018074660a(ppppuVar11,puVar15);
  }
  if (uVar8 == 0) {
    if (ppuVar5 <= ppuVar4) {
      uVar8 = (uint)(ppuVar4 != ppuVar5);
      goto code_r0x0001805d4506;
    }
code_r0x0001805d4680:
    ppppuVar11 = apppuStack_128;
    if ((undefined8 ***)0xf < ppuStack_110) {
      ppppuVar11 = (undefined8 ****)apppuStack_128[0];
    }
    iVar7 = atoi(ppppuVar11);
    *(bool *)(param_1 + 0x7d431) = 0 < iVar7;
  }
  else {
code_r0x0001805d4506:
    if (uVar8 != 0) goto code_r0x0001805d4680;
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
    plVar3 = plRam0000000180879370;
    lVar12 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar12 == 0) {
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
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar12 + 0x40);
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
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar7 < 5) {
        puVar15 = &uStack_108;
        if (0xf < uStack_f0) {
          puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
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
        uStack_258 = 0x1ef;
        puStack_250 = puVar15;
        FUN_18057a4b0(0x180879360,4,&UNK_1807d56b0,&UNK_1807d55f0);
      }
    }
    *(undefined1 *)(param_1 + 0x7d431) = 1;
  }
  FUN_180577de0(&uStack_108,&UNK_1807d5728,9);
  puStack_238 = auStack_210;
  uStack_1f8 = 0xf;
  uStack_200 = 0;
  auStack_210[0] = 0;
  FUN_180577f30(auStack_210,&uStack_e8,0,0xffffffffffffffff);
  uStack_158 = 0xf;
  uStack_160 = 0;
  auStack_170[0] = 0;
  FUN_180577f30(auStack_170,&uStack_108,0,0xffffffffffffffff);
  ppppuVar11 = (undefined8 ****)
               FUN_1806a6c10(*(undefined8 *)(param_1 + 0x7d480),auStack_a8,auStack_170,auStack_210);
  if (apppuStack_128 != ppppuVar11) {
    if ((undefined8 ***)0xf < ppuStack_110) {
      __3_YAXPEAX_Z(apppuStack_128[0]);
    }
    ppuStack_110 = (undefined8 **)0xf;
    ppuStack_118 = (undefined8 **)0x0;
    apppuStack_128[0] = (undefined8 ***)((ulonglong)apppuStack_128[0] & 0xffffffffffffff00);
    if (ppppuVar11[3] < (undefined8 ***)0x10) {
      if (ppppuVar11[2] != (undefined8 ***)0xffffffffffffffff) {
        memmove(apppuStack_128,ppppuVar11);
      }
    }
    else {
      apppuStack_128[0] = *ppppuVar11;
      *ppppuVar11 = (undefined8 ***)0x0;
    }
    ppuStack_118 = ppppuVar11[2];
    ppuStack_110 = ppppuVar11[3];
    ppppuVar11[3] = (undefined8 ***)0xf;
    ppppuVar11[2] = (undefined8 ***)0x0;
    *(undefined1 *)ppppuVar11 = 0;
  }
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(auStack_a8[0]);
  }
  ppuVar5 = ppuStack_d8;
  ppuVar4 = ppuStack_118;
  puVar15 = &uStack_e8;
  if (0xf < uStack_d0) {
    puVar15 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
  }
  ppppuVar11 = apppuStack_128;
  if ((undefined8 ***)0xf < ppuStack_110) {
    ppppuVar11 = (undefined8 ****)apppuStack_128[0];
  }
  pppuVar19 = (undefined8 ***)ppuStack_d8;
  if (ppuStack_118 < ppuStack_d8) {
    pppuVar19 = (undefined8 ***)ppuStack_118;
  }
  uVar8 = uVar9;
  if (pppuVar19 != (undefined8 ***)0x0) {
    uVar8 = func_0x00018074660a(ppppuVar11,puVar15);
  }
  if (uVar8 == 0) {
    if (ppuVar5 <= ppuVar4) {
      uVar8 = (uint)(ppuVar4 != ppuVar5);
      goto code_r0x0001805d4816;
    }
code_r0x0001805d49a5:
    if ((undefined8 ****)(param_1 + 0x7d438) != apppuStack_128) {
      FUN_180577f30((undefined8 ****)(param_1 + 0x7d438),apppuStack_128,0,0xffffffffffffffff);
    }
  }
  else {
code_r0x0001805d4816:
    if (uVar8 != 0) goto code_r0x0001805d49a5;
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
    plVar3 = plRam0000000180879370;
    lVar12 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar12 == 0) {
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
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar12 + 0x40);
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
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar7 < 5) {
        puVar15 = &uStack_108;
        if (0xf < uStack_f0) {
          puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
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
        uStack_258 = 0x1fd;
        puStack_250 = puVar15;
        FUN_18057a4b0(0x180879360,4,&UNK_1807d56b0,&UNK_1807d55f0);
      }
    }
    FUN_180577de0(param_1 + 0x7d438,&UNK_1807d5708,0x1e);
  }
  puVar17 = (undefined8 *)(param_1 + 0x7d438);
  FUN_180581e20(puVar17,&UNK_1807d56fc,4);
  if (*(longlong *)(param_1 + 0x7d448) != 0) {
    puVar14 = puVar17;
    if (0xf < *(ulonglong *)(param_1 + 0x7d450)) {
      puVar14 = (undefined8 *)*puVar17;
    }
    pcVar16 = (char *)((longlong)puVar14 + *(longlong *)(param_1 + 0x7d448) + -1);
    while (lVar12 = memchr(&UNK_1807c9448,(int)*pcVar16,2), lVar12 == 0) {
      pcVar13 = (char *)func_0x000180577f10(puVar17);
      if (pcVar16 == pcVar13) goto code_r0x0001805d4b01;
      pcVar16 = pcVar16 + -1;
    }
    puVar14 = puVar17;
    if (0xf < *(ulonglong *)(param_1 + 0x7d450)) {
      puVar14 = (undefined8 *)*puVar17;
    }
    if ((longlong)pcVar16 - (longlong)puVar14 != -1) {
      FUN_1805815f0(puVar17,apppuStack_c8,((longlong)pcVar16 - (longlong)puVar14) + 1,
                    0xffffffffffffffff);
      ppppuVar11 = apppuStack_c8;
      if (0xf < uStack_b0) {
        ppppuVar11 = (undefined8 ****)apppuStack_c8[0];
      }
      puVar14 = (undefined8 *)FUN_1806ab460(auStack_88,ppppuVar11);
      puVar17 = (undefined8 *)(param_1 + 0x7d520);
      if (puVar17 != puVar14) {
        if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
          __3_YAXPEAX_Z(*puVar17);
        }
        *(undefined8 *)(param_1 + 0x7d538) = 7;
        *(undefined8 *)(param_1 + 0x7d530) = 0;
        *(undefined2 *)puVar17 = 0;
        FUN_180582320(puVar17,puVar14);
      }
      if (7 < uStack_70) {
        __3_YAXPEAX_Z(auStack_88[0]);
      }
      if (0xf < uStack_b0) {
        __3_YAXPEAX_Z(apppuStack_c8[0]);
      }
    }
  }
code_r0x0001805d4b01:
  FUN_180577de0(&uStack_108,&UNK_1807d56f0,8);
  puStack_238 = auStack_1f0;
  uStack_1d8 = 0xf;
  uStack_1e0 = 0;
  auStack_1f0[0] = 0;
  FUN_180577f30(auStack_1f0,&uStack_e8,0,0xffffffffffffffff);
  uStack_198 = 0xf;
  uStack_1a0 = 0;
  auStack_1b0[0] = 0;
  FUN_180577f30(auStack_1b0,&uStack_108,0,0xffffffffffffffff);
  ppppuVar11 = (undefined8 ****)
               FUN_1806a6c10(*(undefined8 *)(param_1 + 0x7d480),auStack_48,auStack_1b0,auStack_1f0);
  if (apppuStack_128 != ppppuVar11) {
    if ((undefined8 ***)0xf < ppuStack_110) {
      __3_YAXPEAX_Z(apppuStack_128[0]);
    }
    ppuStack_110 = (undefined8 ***)0xf;
    ppuStack_118 = (undefined8 ***)0x0;
    apppuStack_128[0] = (undefined8 ***)((ulonglong)apppuStack_128[0] & 0xffffffffffffff00);
    FUN_180581c90(apppuStack_128,ppppuVar11);
  }
  if (0xf < uStack_30) {
    __3_YAXPEAX_Z(auStack_48[0]);
  }
  ppuVar5 = ppuStack_d8;
  ppuVar4 = ppuStack_118;
  puVar15 = &uStack_e8;
  if (0xf < uStack_d0) {
    puVar15 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
  }
  ppppuVar11 = apppuStack_128;
  if ((undefined8 ***)0xf < ppuStack_110) {
    ppppuVar11 = (undefined8 ****)apppuStack_128[0];
  }
  pppuVar19 = (undefined8 ***)ppuStack_d8;
  if (ppuStack_118 < ppuStack_d8) {
    pppuVar19 = (undefined8 ***)ppuStack_118;
  }
  if (pppuVar19 != (undefined8 ***)0x0) {
    uVar9 = func_0x00018074660a(ppppuVar11,puVar15);
  }
  if (uVar9 == 0) {
    if (ppuVar5 <= ppuVar4) {
      uVar9 = (uint)(ppuVar4 != ppuVar5);
      goto code_r0x0001805d4c33;
    }
code_r0x0001805d4c9f:
    if ((undefined8 ****)(param_1 + 0x7d458) != apppuStack_128) {
      FUN_180577f30((undefined8 ****)(param_1 + 0x7d458),apppuStack_128,0,0xffffffffffffffff);
    }
  }
  else {
code_r0x0001805d4c33:
    if (uVar9 != 0) goto code_r0x0001805d4c9f;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      puVar15 = &uStack_108;
      if (0xf < uStack_f0) {
        puVar15 = (undefined1 *)CONCAT71(uStack_107,uStack_108);
      }
      uVar10 = FUN_18057a310();
      uStack_258 = 0x214;
      puStack_250 = puVar15;
      FUN_18057a4b0(uVar10,4,&UNK_1807d56b0,&UNK_1807d55f0);
    }
    FUN_180577de0(param_1 + 0x7d458,&UNK_1807cad50,4);
  }
  if ((undefined8 ***)0xf < ppuStack_110) {
    __3_YAXPEAX_Z(apppuStack_128[0]);
  }
  ppuStack_110 = (undefined8 ***)0xf;
  ppuStack_118 = (undefined8 ***)0x0;
  apppuStack_128[0] = (undefined8 ***)((ulonglong)apppuStack_128[0] & 0xffffffffffffff00);
  if (0xf < uStack_f0) {
    __3_YAXPEAX_Z(CONCAT71(uStack_107,uStack_108));
  }
  uStack_f0 = 0xf;
  uStack_f8 = 0;
  uStack_108 = 0;
  if (0xf < uStack_d0) {
    __3_YAXPEAX_Z(CONCAT71(uStack_e7,uStack_e8));
  }
code_r0x0001805d4d25:
  puVar17 = (undefined8 *)(param_1 + 0x7d458);
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    if (0xf < *(ulonglong *)(param_1 + 0x7d470)) {
      puVar17 = (undefined8 *)*puVar17;
    }
    uVar10 = FUN_18057a310();
    puStack_250 = (undefined1 *)CONCAT44(puStack_250._4_4_,*(undefined4 *)(param_1 + 0x7d3b4));
    uStack_258 = 0x22b;
    puStack_248 = puVar17;
    FUN_18057a4b0(uVar10,2,&UNK_1807d57e0,&UNK_1807d55f0);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_278);
  return;
}

