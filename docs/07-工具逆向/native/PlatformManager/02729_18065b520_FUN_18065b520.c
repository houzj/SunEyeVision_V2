
/* WARNING: Removing unreachable block (ram,0x00018065b82b) */
/* WARNING: Removing unreachable block (ram,0x00018065b830) */
/* WARNING: Removing unreachable block (ram,0x00018065b839) */
/* WARNING: Removing unreachable block (ram,0x00018065b85e) */
/* WARNING: Removing unreachable block (ram,0x00018065b868) */
/* WARNING: Removing unreachable block (ram,0x00018065b86e) */
/* WARNING: Removing unreachable block (ram,0x00018065b87b) */
/* WARNING: Removing unreachable block (ram,0x00018065b843) */
/* WARNING: Removing unreachable block (ram,0x00018065b850) */
/* WARNING: Removing unreachable block (ram,0x00018065b85c) */
/* WARNING: Removing unreachable block (ram,0x00018065b87e) */
/* WARNING: Removing unreachable block (ram,0x00018065b895) */
/* WARNING: Removing unreachable block (ram,0x00018065b89a) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065b520(undefined8 param_1,char *param_2,int param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined8 uVar13;
  longlong *plVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  longlong *plVar18;
  longlong lVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar20;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_4b8 [32];
  undefined8 *puStack_498;
  undefined8 *puStack_490;
  char acStack_488 [4];
  undefined4 uStack_484;
  longlong *plStack_480;
  longlong lStack_478;
  longlong *plStack_470;
  longlong lStack_468;
  longlong *plStack_460;
  longlong lStack_458;
  longlong *plStack_450;
  longlong lStack_448;
  longlong *plStack_440;
  longlong lStack_438;
  longlong *plStack_430;
  longlong *plStack_428;
  undefined1 auStack_420 [8];
  undefined1 auStack_418 [8];
  undefined4 uStack_410;
  undefined4 uStack_40c;
  undefined4 auStack_408 [2];
  undefined8 uStack_400;
  undefined8 uStack_3f8;
  undefined4 auStack_3f0 [2];
  undefined1 auStack_3e8 [8];
  undefined8 *puStack_3e0;
  undefined8 *puStack_3d8;
  undefined8 uStack_3d0;
  undefined8 uStack_3c8;
  longlong lStack_3c0;
  undefined8 *puStack_3b8;
  undefined8 *puStack_3b0;
  undefined8 uStack_3a8;
  undefined1 auStack_3a0 [8];
  undefined *puStack_398;
  code *pcStack_390;
  undefined1 uStack_388;
  undefined8 uStack_378;
  undefined1 auStack_370 [16];
  undefined1 auStack_360 [16];
  undefined1 uStack_350;
  undefined7 uStack_34f;
  undefined8 uStack_340;
  ulonglong uStack_338;
  undefined1 uStack_330;
  undefined7 uStack_32f;
  undefined8 uStack_320;
  ulonglong uStack_318;
  undefined1 uStack_310;
  undefined7 uStack_30f;
  undefined8 uStack_300;
  ulonglong uStack_2f8;
  undefined *puStack_2e8;
  undefined8 uStack_2e0;
  ulonglong uStack_2d8;
  undefined8 uStack_2d0;
  undefined8 uStack_2c8;
  int *piStack_2c0;
  undefined8 uStack_2b8;
  undefined8 uStack_2b0;
  undefined8 uStack_2a8;
  undefined8 uStack_2a0;
  undefined8 uStack_298;
  undefined8 uStack_290;
  undefined8 uStack_288;
  undefined8 uStack_280;
  undefined8 uStack_278;
  longlong lStack_270;
  undefined8 uStack_268;
  undefined8 uStack_260;
  undefined1 auStack_258 [16];
  undefined8 uStack_248;
  undefined8 uStack_240;
  undefined1 uStack_238;
  undefined7 uStack_237;
  undefined8 uStack_228;
  ulonglong uStack_220;
  undefined8 auStack_218 [3];
  ulonglong uStack_200;
  undefined8 auStack_1f8 [3];
  ulonglong uStack_1e0;
  undefined8 auStack_1d8 [3];
  ulonglong uStack_1c0;
  undefined8 auStack_1b8 [3];
  ulonglong uStack_1a0;
  undefined8 auStack_198 [3];
  ulonglong uStack_180;
  undefined1 uStack_178;
  undefined8 uStack_177;
  undefined8 uStack_16f;
  undefined8 uStack_167;
  undefined8 uStack_15f;
  undefined8 uStack_157;
  undefined8 uStack_14f;
  undefined8 uStack_147;
  undefined4 uStack_13f;
  undefined2 uStack_13b;
  undefined1 uStack_139;
  undefined1 uStack_138;
  undefined1 auStack_137 [255];
  ulonglong uStack_38;
  
  uStack_378 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_4b8;
  uStack_3c8 = param_4;
  if ((param_2 == (char *)0x0) || (param_3 < 1)) goto code_r0x00018065cb1a;
  puStack_3b8 = (undefined8 *)0x0;
  puStack_3b0 = (undefined8 *)0x0;
  lVar19 = 0;
  uStack_3a8 = 0;
  uStack_220 = 0xf;
  uStack_228 = 0;
  uStack_238 = 0;
  if (*param_2 != '\0') {
    lVar19 = -1;
    do {
      lVar19 = lVar19 + 1;
    } while (param_2[lVar19] != '\0');
  }
  FUN_180577de0(&uStack_238,param_2,lVar19);
  FUN_18058cf50(&uStack_238,&UNK_1807cc60c,&puStack_3b8);
  if (0xf < uStack_220) {
    __3_YAXPEAX_Z(CONCAT71(uStack_237,uStack_238));
  }
  puVar5 = puStack_3b0;
  puVar10 = puStack_3b8;
  if ((ulonglong)((longlong)puStack_3b0 - (longlong)puStack_3b8 >> 5) < 2) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x2d0);
      FUN_18057a4b0(uVar9,4,&UNK_1807e6a28,&UNK_1807e69f8);
    }
    puVar15 = puVar10;
    if (puVar10 != (undefined8 *)0x0) {
      for (; puVar15 != puVar5; puVar15 = puVar15 + 4) {
        if (0xf < (ulonglong)puVar15[3]) {
          __3_YAXPEAX_Z(*puVar15);
        }
        puVar15[3] = 0xf;
        puVar15[2] = 0;
        *(undefined1 *)puVar15 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
    }
    goto code_r0x00018065cb1a;
  }
  puVar15 = puStack_3b8 + 4;
  if (0xf < (ulonglong)puStack_3b8[7]) {
    puVar15 = (undefined8 *)*puVar15;
  }
  atoi(puVar15);
  puStack_3e0 = (undefined8 *)0x0;
  puStack_3d8 = (undefined8 *)0x0;
  uStack_3d0 = 0;
  FUN_18058cf50(puVar10,&UNK_1807db468,&puStack_3e0);
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    puVar15 = puVar10;
    if (0xf < (ulonglong)puVar10[3]) {
      puVar15 = (undefined8 *)*puVar10;
    }
    uVar9 = FUN_18057a310();
    puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x2d7);
    puStack_490 = puVar15;
    FUN_18057a4b0(uVar9,2,&UNK_1807e6950,&UNK_1807e69f8);
  }
  plStack_480 = (longlong *)0x0;
  lStack_478 = 0;
  plStack_480 = (longlong *)FUN_180596d80(&plStack_480);
  puVar4 = puStack_3d8;
  puVar3 = puStack_3e0;
  uVar20 = extraout_XMM0_Da;
  puVar15 = puStack_3e0;
  for (lVar19 = (longlong)puStack_3d8 - (longlong)puStack_3e0 >> 5; lVar19 != 0;
      lVar19 = lVar19 + -1) {
    puVar16 = puVar15;
    if (0xf < (ulonglong)puVar15[3]) {
      puVar16 = (undefined8 *)*puVar15;
    }
    uStack_40c = atoi(puVar16);
    puStack_498 = (undefined8 *)CONCAT71(puStack_498._1_7_,uRam000000018087934f);
    uVar20 = FUN_1805b34b0(&plStack_480,auStack_370,0,&uStack_40c);
    puVar15 = puVar15 + 4;
  }
  if (lStack_478 == 0) {
    lStack_478 = 0;
    cVar6 = *(char *)(plStack_480[1] + 0x19);
    plVar14 = (longlong *)plStack_480[1];
    while (cVar6 == '\0') {
      FUN_180596c60(&plStack_480,plVar14[2]);
      plVar18 = (longlong *)*plVar14;
      __3_YAXPEAX_Z(plVar14);
      plVar14 = plVar18;
      cVar6 = *(char *)((longlong)plVar18 + 0x19);
    }
    plStack_480[1] = (longlong)plStack_480;
    *plStack_480 = (longlong)plStack_480;
    plStack_480[2] = (longlong)plStack_480;
    lStack_478 = 0;
    __3_YAXPEAX_Z(plStack_480);
    puVar15 = puVar3;
    if (puVar3 != (undefined8 *)0x0) {
      for (; puVar15 != puVar4; puVar15 = puVar15 + 4) {
        if (0xf < (ulonglong)puVar15[3]) {
          __3_YAXPEAX_Z(*puVar15);
        }
        puVar15[3] = 0xf;
        puVar15[2] = 0;
        *(undefined1 *)puVar15 = 0;
      }
      __3_YAXPEAX_Z(puVar3);
    }
    puVar15 = puVar10;
    if (puVar10 != (undefined8 *)0x0) {
      for (; puVar15 != puVar5; puVar15 = puVar15 + 4) {
        if (0xf < (ulonglong)puVar15[3]) {
          __3_YAXPEAX_Z(*puVar15);
        }
        puVar15[3] = 0xf;
        puVar15[2] = 0;
        *(undefined1 *)puVar15 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
    }
    goto code_r0x00018065cb1a;
  }
  plStack_440 = (longlong *)0x0;
  lStack_438 = 0;
  plStack_440 = (longlong *)FUN_1805a18b0(uVar20,0,0);
  plStack_460 = (longlong *)0x0;
  lStack_458 = 0;
  plStack_460 = (longlong *)FUN_1805a18b0(extraout_XMM0_Da_00,0,0);
  plStack_470 = (longlong *)0x0;
  lStack_468 = 0;
  plStack_470 = (longlong *)FUN_1805a1950(&plStack_470,0,0);
  plStack_450 = (longlong *)0x0;
  lStack_448 = 0;
  plStack_450 = (longlong *)FUN_1805a18b0(extraout_XMM0_Da_01,0,0);
  puStack_2e8 = &UNK_1807c61e0;
  uStack_2e0 = 0;
  uStack_2d0 = 0;
  uStack_2c8 = 0;
  piStack_2c0 = (int *)0x0;
  uStack_2b8 = 0;
  uStack_2b0 = 0;
  uStack_2a8 = 0;
  uStack_2a0 = 0;
  uStack_298 = 0;
  uStack_290 = 0;
  uStack_288 = 0;
  uStack_280 = 0;
  uStack_278 = 0;
  if (lRam000000018085ce38 != 2) {
    puStack_398 = &UNK_180761e68;
    pcStack_390 = FUN_1806ef5c0;
    uStack_388 = 0;
    FUN_1806c0250(0x18085ce38,&puStack_398);
    func_0x0001806e5570(&puStack_398);
  }
  uStack_2d8 = 0;
  lStack_270 = lRam000000018085ce30;
  uStack_400 = 0;
  uStack_3f8 = 0;
  uStack_400 = FUN_1805bf030();
  plVar14 = (longlong *)*plStack_480;
  if (plVar14 != plStack_480) {
    do {
      uVar20 = *(undefined4 *)((longlong)plVar14 + 0x1c);
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805d6520(0x180879580,&plStack_430,uVar20);
      plVar18 = plStack_430;
      if (plStack_430 == (longlong *)0x0) {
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
        lVar19 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar19 == 0) {
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar18 = plVar14 + 1;
            *(int *)plVar18 = (int)*plVar18 + -1;
            UNLOCK();
            if ((int)*plVar18 == 0) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar14 + 8))(plVar14);
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar19 + 0x40);
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar18 = plVar14 + 1;
            *(int *)plVar18 = (int)*plVar18 + -1;
            UNLOCK();
            if ((int)*plVar18 == 0) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar14 + 8))(plVar14);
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
            puStack_490 = (undefined8 *)CONCAT44(puStack_490._4_4_,uVar20);
            puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x2f7);
            FUN_18057a4b0(0x180879360,4,&UNK_1807cd220,&UNK_1807e69f8);
          }
        }
        plVar14 = plStack_428;
        if (plStack_428 != (longlong *)0x0) {
          LOCK();
          plVar18 = plStack_428 + 1;
          lVar19 = *plVar18;
          *(int *)plVar18 = (int)*plVar18 + -1;
          UNLOCK();
          if ((int)lVar19 == 1) {
            (**(code **)*plStack_428)(plStack_428);
            LOCK();
            piVar1 = (int *)((longlong)plVar14 + 0xc);
            iVar8 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
code_r0x00018065c324:
            if (iVar8 == 1) {
              (**(code **)(*plStack_428 + 8))();
            }
          }
        }
        goto code_r0x00018065c95f;
      }
      if (piStack_2c0 == (int *)0x0) {
code_r0x00018065bb41:
        func_0x0001806f5760(&uStack_2d0,uStack_2c8._4_4_ + 1);
code_r0x00018065bb58:
        *piStack_2c0 = *piStack_2c0 + 1;
        lVar19 = func_0x000180579350(piStack_2c0,uStack_2d0);
        *(longlong *)(piStack_2c0 + (longlong)(int)uStack_2c8 * 2 + 2) = lVar19;
        uStack_2c8 = CONCAT44(uStack_2c8._4_4_,(int)uStack_2c8 + 1);
      }
      else {
        if (*piStack_2c0 <= (int)uStack_2c8) {
          if (*piStack_2c0 == uStack_2c8._4_4_) goto code_r0x00018065bb41;
          goto code_r0x00018065bb58;
        }
        lVar19 = *(longlong *)(piStack_2c0 + (longlong)(int)uStack_2c8 * 2 + 2);
        uStack_2c8 = CONCAT44(uStack_2c8._4_4_,(int)uStack_2c8 + 1);
      }
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 1;
      *(undefined4 *)(lVar19 + 0x18) = uVar20;
      auStack_3f0[0] = 3;
      puVar10 = (undefined8 *)(**(code **)(*plVar18 + 0x78))(plVar18,auStack_1d8,auStack_3f0);
      if (0xf < (ulonglong)puVar10[3]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      uVar7 = atoi(puVar10);
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 2;
      *(undefined4 *)(lVar19 + 0x1c) = uVar7;
      if (0xf < uStack_1c0) {
        __3_YAXPEAX_Z(auStack_1d8[0]);
      }
      lVar11 = (**(code **)(*plVar18 + 0x100))(plVar18,auStack_1f8);
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 8;
      lVar12 = *(longlong *)(lVar19 + 0x28);
      if (lVar12 == lRam000000018085ce30) {
        FUN_180571410(lVar19 + 0x28,lVar11);
      }
      else if (lVar12 != lVar11) {
        FUN_180577f30(lVar12,lVar11,0,0xffffffffffffffff);
      }
      if (0xf < uStack_1e0) {
        __3_YAXPEAX_Z(auStack_1f8[0]);
      }
      uStack_410 = 2;
      lVar11 = (**(code **)(*plVar18 + 0x78))(plVar18,auStack_1b8,&uStack_410);
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 4;
      lVar12 = *(longlong *)(lVar19 + 0x20);
      if (lVar12 == lRam000000018085ce30) {
        FUN_180571410(lVar19 + 0x20,lVar11);
      }
      else if (lVar12 != lVar11) {
        FUN_180577f30(lVar12,lVar11,0,0xffffffffffffffff);
      }
      if (0xf < uStack_1a0) {
        __3_YAXPEAX_Z(auStack_1b8[0]);
      }
      lVar11 = FUN_1806560b0(plVar18,auStack_218);
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 0x10;
      lVar12 = *(longlong *)(lVar19 + 0x30);
      if (lVar12 == lRam000000018085ce30) {
        FUN_180571410(lVar19 + 0x30,lVar11);
      }
      else if (lVar12 != lVar11) {
        FUN_180577f30(lVar12,lVar11,0,0xffffffffffffffff);
      }
      if (0xf < uStack_200) {
        __3_YAXPEAX_Z(auStack_218[0]);
      }
      uStack_484 = 1;
      auStack_408[0] = 1;
      (**(code **)(*plVar18 + 0x110))(plVar18,&uStack_484,auStack_408);
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 0x20;
      *(undefined4 *)(lVar19 + 0x40) = uStack_484;
      acStack_488[0] = '\0';
      lVar12 = (**(code **)(*plVar18 + 0x30))(plVar18,acStack_488);
      lStack_3c0 = lVar12;
      if (lVar12 == 0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x30b);
          FUN_18057a4b0(uVar9,4,&UNK_1807e63b0,&UNK_1807e69f8);
        }
        plVar14 = plStack_428;
        if (plStack_428 != (longlong *)0x0) {
          LOCK();
          plVar18 = plStack_428 + 1;
          lVar19 = *plVar18;
          *(int *)plVar18 = (int)*plVar18 + -1;
          UNLOCK();
          if ((int)lVar19 == 1) {
            (**(code **)*plStack_428)(plStack_428);
            LOCK();
            piVar1 = (int *)((longlong)plVar14 + 0xc);
            iVar8 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            goto code_r0x00018065c324;
          }
        }
        goto code_r0x00018065c95f;
      }
      puVar10 = *(undefined8 **)(lVar19 + 0x38);
      if (puVar10 != (undefined8 *)0x0) {
        (**(code **)*puVar10)(puVar10,1);
      }
      *(longlong *)(lVar19 + 0x38) = lVar12;
      *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 0x40;
      if (acStack_488[0] != '\0') {
        puStack_498 = (undefined8 *)CONCAT71(puStack_498._1_7_,uRam0000000180879350);
        FUN_180660330(&uStack_400,auStack_360);
      }
      plVar17 = (longlong *)*plStack_440;
      *plStack_440 = (longlong)plStack_440;
      plStack_440[1] = (longlong)plStack_440;
      lStack_438 = 0;
      if (plVar17 != plStack_440) {
        do {
          plVar17 = (longlong *)*plVar17;
          __3_YAXPEAX_Z();
        } while (plVar17 != plStack_440);
      }
      plVar17 = (longlong *)*plStack_460;
      *plStack_460 = (longlong)plStack_460;
      plStack_460[1] = (longlong)plStack_460;
      lStack_458 = 0;
      if (plVar17 != plStack_460) {
        do {
          plVar17 = (longlong *)*plVar17;
          __3_YAXPEAX_Z();
        } while (plVar17 != plStack_460);
      }
      (**(code **)(*plVar18 + 0xd8))(plVar18,&plStack_440);
      (**(code **)(*plVar18 + 0xe0))(plVar18,&plStack_460);
      if ((lStack_438 != 0) || (lStack_458 != 0)) {
        lVar19 = FUN_180578690(&uStack_2b8);
        *(uint *)(lVar19 + 0x10) = *(uint *)(lVar19 + 0x10) | 1;
        *(undefined4 *)(lVar19 + 0x38) = uVar20;
        plVar17 = (longlong *)*plStack_440;
        if (plVar17 != plStack_440) {
          do {
            lVar12 = plVar17[2];
            if (*(int *)(lVar19 + 0x18) == *(int *)(lVar19 + 0x1c)) {
              FUN_180578ca0(lVar19 + 0x18,*(int *)(lVar19 + 0x1c) + 1);
            }
            *(int *)(*(longlong *)(lVar19 + 0x20) + 8 + (longlong)*(int *)(lVar19 + 0x18) * 4) =
                 (int)lVar12;
            *(int *)(lVar19 + 0x18) = *(int *)(lVar19 + 0x18) + 1;
            plVar17 = (longlong *)*plVar17;
          } while (plVar17 != plStack_440);
        }
        plVar17 = (longlong *)*plStack_460;
        if (plVar17 != plStack_460) {
          do {
            lVar12 = plVar17[2];
            if (*(int *)(lVar19 + 0x28) == *(int *)(lVar19 + 0x2c)) {
              FUN_180578ca0(lVar19 + 0x28,*(int *)(lVar19 + 0x2c) + 1);
            }
            *(int *)(*(longlong *)(lVar19 + 0x30) + 8 + (longlong)*(int *)(lVar19 + 0x28) * 4) =
                 (int)lVar12;
            *(int *)(lVar19 + 0x28) = *(int *)(lVar19 + 0x28) + 1;
            plVar17 = (longlong *)*plVar17;
          } while (plVar17 != plStack_460);
        }
      }
      plVar17 = (longlong *)*plStack_470;
      *plStack_470 = (longlong)plStack_470;
      plStack_470[1] = (longlong)plStack_470;
      lStack_468 = 0;
      if (plVar17 != plStack_470) {
        do {
          plVar2 = (longlong *)*plVar17;
          if (0xf < (ulonglong)plVar17[5]) {
            __3_YAXPEAX_Z(plVar17[2]);
          }
          plVar17[5] = 0xf;
          plVar17[4] = 0;
          *(undefined1 *)(plVar17 + 2) = 0;
          __3_YAXPEAX_Z(plVar17);
          plVar17 = plVar2;
        } while (plVar2 != plStack_470);
      }
      (**(code **)(*plVar18 + 0xa8))(plVar18,&plStack_470);
      if (lStack_468 != 0) {
        lVar19 = FUN_180578700(&uStack_2a0);
        plVar17 = (longlong *)*plStack_470;
        if (plVar17 != plStack_470) {
          do {
            uVar9 = FUN_1805784a0(lVar19 + 0x18);
            FUN_180577f30(uVar9,plVar17 + 2,0,0xffffffffffffffff);
            plVar17 = (longlong *)*plVar17;
          } while (plVar17 != plStack_470);
        }
      }
      plVar17 = (longlong *)*plStack_450;
      *plStack_450 = (longlong)plStack_450;
      plStack_450[1] = (longlong)plStack_450;
      lStack_448 = 0;
      if (plVar17 != plStack_450) {
        do {
          plVar17 = (longlong *)*plVar17;
          __3_YAXPEAX_Z();
        } while (plVar17 != plStack_450);
      }
      (**(code **)(*plVar18 + 0x128))(plVar18,&plStack_450);
      if (lStack_448 != 0) {
        lVar19 = FUN_180578770(&uStack_288);
        plVar18 = (longlong *)*plStack_450;
        if (plVar18 != plStack_450) {
          piVar1 = (int *)(lVar19 + 0x18);
          do {
            lVar12 = plVar18[2];
            if (*piVar1 == *(int *)(lVar19 + 0x1c)) {
              FUN_180578ca0(piVar1,*(int *)(lVar19 + 0x1c) + 1);
            }
            *(int *)(*(longlong *)(lVar19 + 0x20) + 8 + (longlong)*piVar1 * 4) = (int)lVar12;
            *piVar1 = *piVar1 + 1;
            plVar18 = (longlong *)*plVar18;
          } while (plVar18 != plStack_450);
        }
      }
      plVar18 = plStack_428;
      if (plStack_428 != (longlong *)0x0) {
        LOCK();
        plVar17 = plStack_428 + 1;
        lVar19 = *plVar17;
        *(int *)plVar17 = (int)*plVar17 + -1;
        UNLOCK();
        if ((int)lVar19 == 1) {
          (**(code **)*plStack_428)(plStack_428);
          LOCK();
          piVar1 = (int *)((longlong)plVar18 + 0xc);
          iVar8 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar8 == 1) {
            (**(code **)(*plStack_428 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
        plVar18 = (longlong *)plVar14[2];
        if (*(char *)((longlong)plVar18 + 0x19) == '\0') {
          cVar6 = *(char *)(*plVar18 + 0x19);
          plVar14 = plVar18;
          plVar18 = (longlong *)*plVar18;
          while (cVar6 == '\0') {
            cVar6 = *(char *)(*plVar18 + 0x19);
            plVar14 = plVar18;
            plVar18 = (longlong *)*plVar18;
          }
        }
        else {
          cVar6 = *(char *)(plVar14[1] + 0x19);
          plVar17 = (longlong *)plVar14[1];
          plVar18 = plVar14;
          while ((plVar14 = plVar17, cVar6 == '\0' && (plVar18 == (longlong *)plVar14[2]))) {
            cVar6 = *(char *)(plVar14[1] + 0x19);
            plVar17 = (longlong *)plVar14[1];
            plVar18 = plVar14;
          }
        }
      }
    } while (plVar14 != plStack_480);
  }
  uStack_318 = 0xf;
  uStack_320 = 0;
  uStack_330 = 0;
  FUN_180577de0(&uStack_330,&UNK_1807c90ad,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar8 = FUN_1805f2200(0x180879580,&plStack_480);
  if (iVar8 == 0) {
    uStack_338 = 0xf;
    uStack_340 = 0;
    uStack_350 = 0;
    FUN_180577de0(&uStack_350,&UNK_1807c90ad,0);
    iVar8 = FUN_18058b450(&uStack_330,&uStack_350);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805f2430(0x180879580);
    if (iVar8 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x35c);
        FUN_18057a4b0(uVar9,4,&UNK_1807e62a8,&UNK_1807e69f8);
      }
      if (0xf < uStack_338) {
        __3_YAXPEAX_Z(CONCAT71(uStack_34f,uStack_350));
      }
      uStack_338 = 0xf;
      uStack_340 = 0;
      uStack_350 = 0;
      goto code_r0x00018065c3f0;
    }
    uStack_2d8 = uStack_2d8 | 0x10;
    FUN_1806585e0(&lStack_270,lRam000000018085ce30,&uStack_350);
    uStack_2f8 = 0xf;
    uStack_300 = 0;
    uStack_310 = 0;
    FUN_180577de0(&uStack_310,&UNK_1807c90ad,0);
    cVar6 = FUN_1806f6200(&puStack_2e8,&uStack_310);
    if (cVar6 == '\0') {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x368);
        FUN_18057a4b0(uVar9,4,&UNK_1807e63c8,&UNK_1807e69f8);
      }
      if (0xf < uStack_2f8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_30f,uStack_310));
      }
      uStack_2f8 = 0xf;
      uStack_300 = 0;
      uStack_310 = 0;
      if (0xf < uStack_338) {
        __3_YAXPEAX_Z(CONCAT71(uStack_34f,uStack_350));
      }
      uStack_338 = 0xf;
      uStack_340 = 0;
      uStack_350 = 0;
      if (0xf < uStack_318) {
        __3_YAXPEAX_Z(CONCAT71(uStack_32f,uStack_330));
      }
      uStack_318 = 0xf;
      uStack_320 = 0;
      uStack_330 = 0;
    }
    else {
      uVar9 = FUN_1806a9330();
      FUN_1806a9690(uVar9,0x430);
      uStack_240 = 0xf;
      uStack_248 = 0;
      auStack_258[0] = 0;
      uStack_268 = 0;
      uStack_260 = 0;
      FUN_180577de0(auStack_258,&UNK_1807c90ad,0);
      uStack_178 = 0;
      uStack_177 = 0;
      uStack_16f = 0;
      uStack_167 = 0;
      uStack_15f = 0;
      uStack_157 = 0;
      uStack_14f = 0;
      uStack_147 = 0;
      uStack_13f = 0;
      uStack_13b = 0;
      uStack_139 = 0;
      GetCurrentProcessId();
      puVar10 = (undefined8 *)FUN_18058f9c0(auStack_198);
      uVar20 = GetCurrentProcessId();
      if (0xf < (ulonglong)puVar10[3]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      puStack_490 = (undefined8 *)CONCAT44(puStack_490._4_4_,uVar20);
      puStack_498 = (undefined8 *)&UNK_1807e6998;
      _snprintf(&uStack_178,0x3f,&UNK_1807cbcd8,puVar10);
      if (0xf < uStack_180) {
        __3_YAXPEAX_Z(auStack_198[0]);
      }
      func_0x000180581540(auStack_258,&uStack_178);
      uVar9 = func_0x000180577f20(&uStack_310);
      uVar13 = func_0x000180577f10(&uStack_310);
      puStack_498 = &uStack_260;
      iVar8 = FUN_18058b5b0(uVar13,uVar9,&uStack_178,&uStack_268);
      if (iVar8 == 0) {
        uVar9 = FUN_1806a9330();
        FUN_1806a9520(uVar9);
        uStack_138 = 0;
        func_0x000180746610(auStack_137,0,0xff);
        puStack_498 = (undefined8 *)&uStack_178;
        _snprintf(&uStack_138,0xff,&UNK_1807e3668,2);
        func_0x000180581540(uStack_3c8,&uStack_138);
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x37d);
          FUN_18057a4b0(uVar9,4,&UNK_1807e69b0,&UNK_1807e69f8);
        }
      }
      FUN_18065cb50(&uStack_268);
      FUN_180577d70(&uStack_310);
      FUN_180577d70(&uStack_350);
      FUN_180577d70(&uStack_330);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_490 = (undefined8 *)CONCAT44(puStack_490._4_4_,iVar8);
      puStack_498 = (undefined8 *)CONCAT44(puStack_498._4_4_,0x353);
      FUN_18057a4b0(uVar9,4,&UNK_1807e6968,&UNK_1807e69f8);
    }
code_r0x00018065c3f0:
    if (0xf < uStack_318) {
      __3_YAXPEAX_Z(CONCAT71(uStack_32f,uStack_330));
    }
  }
code_r0x00018065c95f:
  uVar9 = func_0x000180658680(&puStack_2e8);
  func_0x0001806602e0(uVar9,auStack_418);
  uVar13 = func_0x000180660300(uVar9,auStack_3a0);
  cVar6 = func_0x000180596560(auStack_418,uVar13);
  while (cVar6 != '\0') {
    uVar13 = func_0x00018065f7c0(auStack_418);
    func_0x000180658660(uVar13);
    func_0x00018065f7d0(auStack_418);
    uVar13 = func_0x000180660300(uVar9,auStack_3a0);
    cVar6 = func_0x000180596560(auStack_418,uVar13);
  }
  cVar6 = func_0x000180571800(&puStack_2e8);
  if (cVar6 != '\0') {
    func_0x000180658690(&puStack_2e8);
  }
  func_0x000180596530(&uStack_400,auStack_420);
  func_0x000180596540(&uStack_400,auStack_3e8);
  cVar6 = func_0x000180596560(auStack_420,auStack_3e8);
  while (cVar6 != '\0') {
    plVar14 = (longlong *)func_0x00018059f820(auStack_420);
    puVar10 = (undefined8 *)*plVar14;
    if (puVar10 != (undefined8 *)0x0) {
      (**(code **)*puVar10)(puVar10,1);
    }
    func_0x000180596580(auStack_420);
    cVar6 = func_0x000180596560(auStack_420,auStack_3e8);
  }
  FUN_180596ba0(&uStack_400);
  FUN_1805955b0(&uStack_400);
  FUN_180576d10(&puStack_2e8);
  FUN_18059eef0(&plStack_450);
  FUN_18059f1b0(&plStack_470);
  FUN_18059eef0(&plStack_460);
  FUN_18059eef0(&plStack_440);
  FUN_1805955b0(&plStack_480);
  func_0x00018059f040(&puStack_3e0);
  func_0x00018059f040(&puStack_3b8);
code_r0x00018065cb1a:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_4b8);
  return;
}

