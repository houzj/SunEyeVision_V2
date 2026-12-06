
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805eec10(undefined8 param_1,int param_2,int *param_3,undefined8 param_4,longlong *param_5,
                  undefined8 *param_6,undefined8 param_7,undefined8 param_8,undefined8 param_9,
                  undefined8 param_10,longlong *param_11,longlong *param_12)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  code *pcVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined4 uVar8;
  longlong lVar9;
  int *piVar10;
  undefined1 *puVar11;
  longlong lVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  ulonglong *puVar15;
  longlong *plVar16;
  undefined8 *puVar17;
  longlong *plVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  longlong *plVar21;
  undefined8 uVar22;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined1 auStack_4d8 [32];
  ulonglong uStack_4b8;
  int iStack_4b0;
  int aiStack_4a8 [2];
  undefined8 *puStack_4a0;
  longlong lStack_498;
  int aiStack_490 [2];
  undefined1 uStack_488;
  undefined1 auStack_487 [7];
  undefined8 uStack_480;
  undefined8 uStack_478;
  undefined8 *puStack_470;
  longlong lStack_468;
  undefined8 *puStack_460;
  longlong lStack_458;
  longlong *plStack_450;
  undefined8 uStack_448;
  undefined8 *puStack_440;
  longlong *plStack_438;
  longlong *plStack_430;
  longlong *plStack_428;
  undefined8 uStack_420;
  longlong *plStack_418;
  longlong *plStack_410;
  undefined8 uStack_408;
  undefined8 uStack_400;
  longlong *plStack_3f8;
  undefined4 uStack_3f0;
  int iStack_3ec;
  undefined4 auStack_3e8 [2];
  longlong *plStack_3e0;
  undefined4 auStack_3d8 [2];
  longlong *plStack_3d0;
  longlong *plStack_3c8;
  longlong *plStack_3c0;
  longlong *plStack_3b8;
  undefined8 uStack_3b0;
  int *piStack_3a8;
  undefined8 uStack_3a0;
  undefined8 uStack_398;
  undefined8 uStack_390;
  undefined8 *puStack_388;
  undefined8 uStack_380;
  undefined1 auStack_378 [8];
  undefined1 auStack_370 [8];
  undefined1 auStack_368 [8];
  undefined1 auStack_360 [8];
  undefined1 auStack_358 [8];
  undefined1 auStack_350 [8];
  undefined1 auStack_348 [8];
  undefined1 auStack_340 [8];
  undefined8 uStack_338;
  undefined1 auStack_330 [8];
  undefined1 auStack_328 [8];
  longlong *plStack_320;
  undefined1 auStack_318 [8];
  undefined1 auStack_310 [8];
  undefined1 auStack_308 [48];
  undefined1 auStack_2d8 [16];
  undefined1 auStack_2c8 [64];
  undefined8 uStack_288;
  undefined8 uStack_280;
  undefined1 uStack_278;
  undefined7 uStack_277;
  undefined8 uStack_268;
  ulonglong uStack_260;
  undefined1 uStack_258;
  undefined7 uStack_257;
  undefined8 uStack_248;
  ulonglong uStack_240;
  undefined1 uStack_238;
  undefined7 uStack_237;
  undefined8 uStack_228;
  ulonglong uStack_220;
  undefined8 auStack_218 [3];
  ulonglong uStack_200;
  undefined1 auStack_1f8 [24];
  undefined1 uStack_1e0;
  undefined8 uStack_1d0;
  undefined8 uStack_1c8;
  undefined1 uStack_1c0;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined1 uStack_1a0;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined1 uStack_180;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined1 uStack_160;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 auStack_138 [3];
  ulonglong uStack_120;
  undefined8 auStack_118 [3];
  ulonglong uStack_100;
  undefined8 auStack_f8 [3];
  ulonglong uStack_e0;
  undefined8 auStack_d8 [3];
  ulonglong uStack_c0;
  undefined8 auStack_b8 [3];
  ulonglong uStack_a0;
  undefined8 auStack_98 [3];
  ulonglong uStack_80;
  undefined1 auStack_78 [32];
  ulonglong uStack_58;
  
  uStack_338 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_4d8;
  plStack_3f8 = param_5;
  puStack_440 = param_6;
  uStack_380 = param_7;
  uStack_398 = param_8;
  uStack_3b0 = param_10;
  plStack_3d0 = param_11;
  plStack_3e0 = param_12;
  aiStack_490[0] = param_2;
  uStack_3a0 = param_1;
  uStack_390 = param_4;
  uVar22 = FUN_1805dd580(param_1,&plStack_418,param_2);
  plVar13 = plStack_418;
  if (plStack_418 == (longlong *)0x0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar22 = FUN_18057a310();
      iStack_4b0 = aiStack_490[0];
      uStack_4b8 = CONCAT44(uStack_4b8._4_4_,0x1e7a);
      FUN_18057a4b0(uVar22,4,&UNK_1807dae48,&UNK_1807dae78);
    }
  }
  else {
    if (plStack_410 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_410 + 1) = (int)plStack_410[1] + 1;
      UNLOCK();
    }
    plStack_3b8 = plStack_410;
    plStack_3c0 = plStack_418;
    lVar2 = *param_12;
    lVar9 = FUN_1805fbcc0(uVar22,lVar2,*(undefined8 *)(lVar2 + 8),&plStack_3c0);
    plVar16 = plStack_3b8;
    if (param_12[1] == 0x7fffffffffffffe) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar4 = (code *)swi(3);
      (*pcVar4)();
      return;
    }
    param_12[1] = param_12[1] + 1;
    *(longlong *)(lVar2 + 8) = lVar9;
    **(longlong **)(lVar9 + 8) = lVar9;
    if (plStack_3b8 != (longlong *)0x0) {
      LOCK();
      plVar21 = plStack_3b8 + 1;
      *(int *)plVar21 = (int)*plVar21 + -1;
      UNLOCK();
      plVar13 = plStack_418;
      if ((int)*plVar21 == 0) {
        (**(code **)*plStack_3b8)(plStack_3b8);
        LOCK();
        piVar1 = (int *)((longlong)plVar16 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar13 = plStack_418;
        if (*piVar1 == 0) {
          (**(code **)(*plStack_3b8 + 8))();
          plVar13 = plStack_418;
        }
      }
    }
    *param_3 = aiStack_490[0];
    plVar16 = plVar13 + 0x43;
    piVar10 = (int *)(**(code **)(*plVar16 + 0x48))(plVar16,auStack_d8);
    piVar1 = param_3 + 6;
    if (piVar1 != piVar10) {
      if (0xf < *(ulonglong *)(param_3 + 0xc)) {
        __3_YAXPEAX_Z(*(undefined8 *)piVar1);
      }
      param_3[0xc] = 0xf;
      param_3[0xd] = 0;
      param_3[10] = 0;
      param_3[0xb] = 0;
      *(undefined1 *)piVar1 = 0;
      FUN_180581c90(piVar1,piVar10);
    }
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(auStack_d8[0]);
    }
    iVar7 = (**(code **)(*plVar16 + 0x28))(plVar16);
    param_3[1] = iVar7;
    iVar7 = (**(code **)(*plVar16 + 0x38))(plVar16);
    param_3[2] = iVar7;
    piVar10 = (int *)FUN_1806a4f90(plVar13,auStack_118);
    piVar1 = param_3 + 0xe;
    if (piVar1 != piVar10) {
      if (0xf < *(ulonglong *)(param_3 + 0x14)) {
        __3_YAXPEAX_Z(*(undefined8 *)piVar1);
      }
      param_3[0x14] = 0xf;
      param_3[0x15] = 0;
      param_3[0x12] = 0;
      param_3[0x13] = 0;
      *(undefined1 *)piVar1 = 0;
      FUN_180581c90(piVar1,piVar10);
    }
    if (0xf < uStack_100) {
      __3_YAXPEAX_Z(auStack_118[0]);
    }
    param_3[3] = *(int *)((longlong)plVar13 + 0x2a4);
    param_3[4] = (int)plVar13[0x55];
    FUN_18059fa80(param_9);
    uVar22 = (**(code **)(*plVar13 + 0x178))(plVar13,param_9);
    uStack_420 = 0;
    plStack_428 = (longlong *)FUN_1805a18b0(uVar22,0,0);
    plVar16 = plVar13 + 0x47;
    plStack_320 = plVar16;
    if (plVar16 != (longlong *)0x0) {
      EnterCriticalSection(plVar16);
    }
    if (&plStack_428 != (longlong **)(plVar13 + 0x45)) {
      plVar21 = (longlong *)plVar13[0x45];
      FUN_1805a2030(&plStack_428,*plVar21,plVar21);
    }
    if (plVar16 != (longlong *)0x0) {
      LeaveCriticalSection(plVar16);
    }
    uStack_488 = 0;
    uVar22 = FUN_1805a2180(&plStack_428,0);
    puStack_470 = (undefined8 *)0x0;
    lStack_468 = 0;
    puStack_470 = (undefined8 *)FUN_1805a18b0(uVar22,0,0);
    puStack_460 = (undefined8 *)0x0;
    lStack_458 = 0;
    puStack_460 = (undefined8 *)FUN_1805a18b0(extraout_XMM0_Qa,0,0);
    puStack_4a0 = (undefined8 *)0x0;
    lStack_498 = 0;
    puStack_4a0 = (undefined8 *)FUN_1805a1950(&puStack_4a0,0,0);
    plStack_450 = (longlong *)0x0;
    uStack_448 = 0;
    plStack_450 = (longlong *)FUN_18058c5d0(extraout_XMM0_Qa_00,0,0);
    (**(code **)(*plVar13 + 0x150))(plVar13,&plStack_450);
    plVar18 = plStack_450;
    uStack_260 = 0xf;
    uStack_268 = 0;
    uStack_278 = 0;
    uStack_240 = 0xf;
    uStack_248 = 0;
    uStack_258 = 0;
    uStack_220 = 0xf;
    uStack_228 = 0;
    uStack_238 = 0;
    uStack_288 = _UNK_1807ee880;
    uStack_280 = _UNK_1807ee888;
    plVar21 = plStack_3e0;
    for (plVar16 = (longlong *)*plStack_450; plStack_3e0 = plVar21, plVar16 != plVar18;
        plVar16 = (longlong *)*plVar16) {
      uVar8 = (**(code **)(*plVar13 + 0x58))(plVar13);
      uStack_280 = CONCAT44(1,uVar8);
      uVar8 = (**(code **)(*(longlong *)plVar16[2] + 0x58))();
      uStack_288 = CONCAT44(uStack_288._4_4_,uVar8);
      uVar8 = (**(code **)(*(longlong *)plVar16[2] + 0x68))();
      uStack_288 = CONCAT44(uVar8,(undefined4)uStack_288);
      auStack_3d8[0] = 2;
      puVar11 = (undefined1 *)
                (**(code **)(*(longlong *)plVar16[2] + 0x78))
                          ((longlong *)plVar16[2],auStack_f8,auStack_3d8);
      if (&uStack_278 != puVar11) {
        if (0xf < uStack_260) {
          __3_YAXPEAX_Z(CONCAT71(uStack_277,uStack_278));
        }
        uStack_260 = 0xf;
        uStack_268 = 0;
        uStack_278 = 0;
        FUN_180581c90(&uStack_278,puVar11);
      }
      if (0xf < uStack_e0) {
        __3_YAXPEAX_Z(auStack_f8[0]);
      }
      puVar11 = (undefined1 *)
                (**(code **)(*(longlong *)plVar16[2] + 0x100))((longlong *)plVar16[2],auStack_98);
      if (&uStack_258 != puVar11) {
        if (0xf < uStack_240) {
          __3_YAXPEAX_Z(CONCAT71(uStack_257,uStack_258));
        }
        uStack_240 = 0xf;
        uStack_248 = 0;
        uStack_258 = 0;
        FUN_180581c90(&uStack_258,puVar11);
      }
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(auStack_98[0]);
      }
      puVar11 = (undefined1 *)FUN_1806560b0(plVar16[2],auStack_b8);
      uVar22 = extraout_XMM0_Qa_01;
      if (&uStack_238 != puVar11) {
        if (0xf < uStack_220) {
          __3_YAXPEAX_Z(CONCAT71(uStack_237,uStack_238));
        }
        uStack_220 = 0xf;
        uStack_228 = 0;
        uStack_238 = 0;
        uVar22 = FUN_180581c90(&uStack_238,puVar11);
      }
      if (0xf < uStack_a0) {
        uVar22 = __3_YAXPEAX_Z(auStack_b8[0]);
      }
      plVar21 = plStack_3d0;
      lVar2 = *plStack_3d0;
      lVar12 = FUN_1805a3940(uVar22,lVar2,*(undefined8 *)(lVar2 + 8),&uStack_288);
      lVar9 = plVar21[1];
      if (lVar9 == 0x1fffffffffffffe) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar4 = (code *)swi(3);
        (*pcVar4)();
        return;
      }
      plVar21[1] = lVar9 + 1;
      *(longlong *)(lVar2 + 8) = lVar12;
      **(longlong **)(lVar12 + 8) = lVar12;
      (**(code **)(*(longlong *)plVar16[2] + 0xd8))((longlong *)plVar16[2],&puStack_470);
      (**(code **)(*(longlong *)plVar16[2] + 0xe0))((longlong *)plVar16[2],&puStack_460);
      if ((lStack_468 != 0) || (lStack_458 != 0)) {
        iStack_3ec = (**(code **)(*(longlong *)plVar16[2] + 0x58))();
        plVar21 = plStack_3f8;
        puVar17 = (undefined8 *)*plStack_3f8;
        cVar6 = *(char *)((longlong)puVar17[1] + 0x19);
        puVar14 = puVar17;
        puVar20 = (undefined8 *)puVar17[1];
        while (cVar6 == '\0') {
          if (*(int *)(puVar20 + 4) < iStack_3ec) {
            puVar19 = (undefined8 *)puVar20[2];
            puVar20 = puVar14;
          }
          else {
            puVar19 = (undefined8 *)*puVar20;
          }
          puVar14 = puVar20;
          puVar20 = puVar19;
          cVar6 = *(char *)((longlong)puVar19 + 0x19);
        }
        if ((puVar14 == puVar17) || (iStack_3ec < *(int *)(puVar14 + 4))) {
          piStack_3a8 = &iStack_3ec;
          uStack_4b8 = FUN_1805a30b0(plStack_3f8,puVar20,&piStack_3a8);
          FUN_1805a3150(plVar21,&puStack_388,puVar14,uStack_4b8 + 0x20);
          puVar14 = puStack_388;
        }
        if ((undefined8 **)(puVar14 + 5) != &puStack_470) {
          FUN_1805a2030(puVar14 + 5,*puStack_470,puStack_470);
        }
        if ((undefined8 **)(puVar14 + 7) != &puStack_460) {
          FUN_1805a2030(puVar14 + 7,*puStack_460,puStack_460);
        }
      }
      (**(code **)(*(longlong *)plVar16[2] + 0xa8))((longlong *)plVar16[2],&puStack_4a0);
      if (lStack_498 != 0) {
        FUN_1805a2a90(puStack_440,*puStack_440,*puStack_4a0);
      }
      plVar21 = plStack_3e0;
    }
    FUN_1805fbb70(plVar21,*plVar21,*plStack_450,plStack_450);
    aiStack_4a8[0] = -1;
    uStack_1c8 = 0xf;
    uStack_1d0 = 0;
    uStack_1e0 = 0;
    uStack_1a8 = 0xf;
    uStack_1b0 = 0;
    uStack_1c0 = 0;
    uStack_188 = 0xf;
    uStack_190 = 0;
    uStack_1a0 = 0;
    uStack_168 = 0xf;
    uStack_170 = 0;
    uStack_180 = 0;
    uStack_148 = 0xf;
    uStack_150 = 0;
    uStack_160 = 0;
    uVar22 = FUN_180597140(auStack_1f8);
    uStack_408 = 0;
    uStack_400 = 0;
    uStack_408 = FUN_1805a18b0(uVar22,0,0);
    uStack_478 = 0;
    uStack_480 = FUN_1805a1900(extraout_XMM0_Qa_02,0,0);
    plVar13 = (longlong *)*plStack_428;
    plStack_3c8 = plVar13;
    if (plVar13 != plStack_428) {
      do {
        plStack_3c8 = plVar13;
        FUN_18059f090(&uStack_480);
        aiStack_4a8[0] = (int)plVar13[2];
        FUN_1805d6520(uStack_3a0,&plStack_438);
        plVar16 = plStack_438;
        if (plStack_438 == (longlong *)0x0) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar22 = FUN_18057a310();
            iStack_4b0 = aiStack_4a8[0];
            uStack_4b8 = CONCAT44(uStack_4b8._4_4_,0x1ec4);
            FUN_18057a4b0(uVar22,4,&UNK_1807cd220,&UNK_1807dae78);
          }
          plVar13 = plStack_430;
          if (plStack_430 != (longlong *)0x0) {
            LOCK();
            plVar16 = plStack_430 + 1;
            *(int *)plVar16 = (int)*plVar16 + -1;
            UNLOCK();
            if ((int)*plVar16 == 0) {
              (**(code **)*plStack_430)(plStack_430);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_430 + 8))();
              }
            }
          }
          goto code_r0x0001805efb68;
        }
        iVar7 = (**(code **)(*plStack_438 + 0x68))(plStack_438);
        if (iVar7 == 0x14) {
          FUN_18058c540(&plStack_450);
          (**(code **)(*plVar16 + 0x150))(plVar16,&plStack_450);
          FUN_1805fbb70(plVar21,*plVar21,*plStack_450);
          puVar17 = puStack_440;
          plVar5 = plStack_450;
          for (plVar18 = (longlong *)*plStack_450; plVar18 != plVar5; plVar18 = (longlong *)*plVar18
              ) {
            uVar8 = (**(code **)(*plVar16 + 0x58))(plVar16);
            uStack_280 = CONCAT44(uStack_280._4_4_,uVar8);
            uVar8 = (**(code **)(*plVar16 + 0x68))(plVar16);
            uStack_280 = CONCAT44(uVar8,(undefined4)uStack_280);
            uVar8 = (**(code **)(*(longlong *)plVar18[2] + 0x58))();
            uStack_288 = CONCAT44(uStack_288._4_4_,uVar8);
            uVar8 = (**(code **)(*(longlong *)plVar18[2] + 0x68))();
            uStack_288 = CONCAT44(uVar8,(undefined4)uStack_288);
            uStack_3f0 = 2;
            puVar11 = (undefined1 *)
                      (**(code **)(*(longlong *)plVar18[2] + 0x78))
                                ((longlong *)plVar18[2],auStack_138,&uStack_3f0);
            if (&uStack_278 != puVar11) {
              if (0xf < uStack_260) {
                __3_YAXPEAX_Z(CONCAT71(uStack_277,uStack_278));
              }
              uStack_260 = 0xf;
              uStack_268 = 0;
              uStack_278 = 0;
              FUN_180581c90(&uStack_278,puVar11);
            }
            if (0xf < uStack_120) {
              __3_YAXPEAX_Z(auStack_138[0]);
            }
            puVar11 = (undefined1 *)
                      (**(code **)(*(longlong *)plVar18[2] + 0x100))
                                ((longlong *)plVar18[2],auStack_218);
            if (&uStack_258 != puVar11) {
              if (0xf < uStack_240) {
                __3_YAXPEAX_Z(CONCAT71(uStack_257,uStack_258));
              }
              uStack_240 = 0xf;
              uStack_248 = 0;
              uStack_258 = 0;
              FUN_180581c90(&uStack_258,puVar11);
            }
            if (0xf < uStack_200) {
              func_0x000180578350(auStack_487,auStack_218[0],uStack_200 + 1);
            }
            uStack_200 = 0xf;
            func_0x000180578060(auStack_218,0);
            uVar22 = func_0x00018058c510(plVar18 + 2);
            uVar22 = FUN_1806560b0(uVar22,auStack_78);
            FUN_1805814e0(&uStack_238,uVar22);
            FUN_180577d70(auStack_78);
            FUN_18059f6b0(plStack_3d0,&uStack_288);
            plVar13 = (longlong *)func_0x00018058c510(plVar18 + 2);
            (**(code **)(*plVar13 + 0xd8))(plVar13,&puStack_470);
            plVar13 = (longlong *)func_0x00018058c510(plVar18 + 2);
            (**(code **)(*plVar13 + 0xe0))(plVar13,&puStack_460);
            cVar6 = func_0x00018059ef70(&puStack_470);
            if ((cVar6 == '\0') || (cVar6 = func_0x00018059ef70(&puStack_460), cVar6 == '\0')) {
              plVar13 = (longlong *)func_0x00018058c510(plVar18 + 2);
              auStack_3e8[0] = (**(code **)(*plVar13 + 0x58))(plVar13);
              uVar22 = FUN_18059f490(plStack_3f8,auStack_3e8);
              FUN_18059dd20(uVar22,&puStack_470);
            }
            plVar13 = (longlong *)func_0x00018058c510(plVar18 + 2);
            (**(code **)(*plVar13 + 0xa8))(plVar13,&puStack_4a0);
            cVar6 = func_0x00018059ef70(&puStack_4a0);
            if (cVar6 == '\0') {
              puVar14 = (undefined8 *)func_0x000180596540(puVar17,auStack_340);
              uVar22 = *puVar14;
              puVar15 = (ulonglong *)func_0x000180596540(&puStack_4a0,auStack_370);
              puVar14 = (undefined8 *)func_0x000180596530(&puStack_4a0,auStack_368);
              uStack_4b8 = *puVar15;
              FUN_1805a1f00(puVar17,auStack_358,uVar22,*puVar14);
            }
            plVar21 = plStack_3e0;
            plVar13 = plStack_3c8;
          }
        }
        FUN_18059f720(plVar21,&plStack_438);
        FUN_180597140(auStack_1f8);
        plVar16 = (longlong *)func_0x00018058c510(&plStack_438);
        (**(code **)(*plVar16 + 0x80))(plVar16,auStack_1f8);
        FUN_18059f3f0(uStack_390,auStack_1f8);
        (**(code **)(*plVar16 + 0xd8))(plVar16,&puStack_470);
        (**(code **)(*plVar16 + 0xe0))(plVar16,&puStack_460);
        cVar6 = func_0x00018059ef70(&puStack_470);
        if ((cVar6 == '\0') || (cVar6 = func_0x00018059ef70(&puStack_460), cVar6 == '\0')) {
          uVar22 = FUN_18059f490(plStack_3f8,aiStack_4a8);
          FUN_18059dd20(uVar22,&puStack_470);
        }
        (**(code **)(*plVar16 + 0xa8))(plVar16,&puStack_4a0);
        cVar6 = func_0x00018059ef70(&puStack_4a0);
        if (cVar6 == '\0') {
          puVar17 = (undefined8 *)func_0x000180596540(puStack_440,auStack_348);
          uVar22 = *puVar17;
          puVar15 = (ulonglong *)func_0x000180596540(&puStack_4a0,auStack_378);
          puVar17 = (undefined8 *)func_0x000180596530(&puStack_4a0,auStack_328);
          uStack_4b8 = *puVar15;
          FUN_1805a1f00(puStack_440,auStack_318,uVar22,*puVar17);
          plVar21 = plStack_3e0;
        }
        if (aiStack_4a8[0] - 21000U < 999) {
          FUN_18059eff0(&uStack_408);
          (**(code **)(*plVar16 + 0x128))(plVar16,&uStack_408);
          cVar6 = func_0x00018059ef70(&uStack_408);
          if ((cVar6 == '\0') &&
             (puVar17 = (undefined8 *)FUN_18059f550(uStack_380,aiStack_4a8), puVar17 != &uStack_408)
             ) {
            FUN_18059ef50(puVar17,&uStack_408);
          }
        }
        if ((aiStack_4a8[0] < 20000) || (0x5206 < aiStack_4a8[0])) {
code_r0x0001805ef9c3:
          FUN_180657e90(plVar16,&uStack_480);
          cVar6 = func_0x00018059ef70(&uStack_480);
          if ((cVar6 == '\0') &&
             (puVar17 = (undefined8 *)FUN_18059f600(uStack_3b0,aiStack_4a8), puVar17 != &uStack_480)
             ) {
            FUN_18059f070(puVar17,&uStack_480);
          }
        }
        else {
          FUN_1805c4360(auStack_308);
          uVar22 = func_0x00018058c510(&plStack_438);
          uStack_4b8 = uStack_4b8 & 0xffffffff00000000;
          plVar18 = (longlong *)func_0x00018074661c(uVar22,0,0x18085b4c0,0x18085b458);
          if (plVar18 != (longlong *)0x0) {
            (**(code **)(*plVar18 + 0x168))(plVar18,1000,auStack_308,0);
            uVar22 = FUN_1805fb900(auStack_2c8,aiStack_4a8,auStack_308);
            FUN_1805fb970(uStack_398,auStack_2d8,uVar22);
            func_0x0001805da940(auStack_2c8);
            FUN_1805a4e40(auStack_308);
            goto code_r0x0001805ef9c3;
          }
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar22 = FUN_18057a310();
            iStack_4b0 = aiStack_4a8[0];
            uStack_4b8 = CONCAT44(uStack_4b8._4_4_,0x1f16);
            FUN_18057a4b0(uVar22,4,&UNK_1807daf70,&UNK_1807dae78);
          }
          FUN_1805a4e40(auStack_308);
        }
        FUN_1805819f0(&plStack_438);
        plVar13 = (longlong *)*plVar13;
        plStack_3c8 = plVar13;
      } while (plVar13 != plStack_428);
    }
    FUN_18059fa80(&puStack_4a0);
    uVar22 = func_0x00018058c510(&plStack_418);
    FUN_180655ee0(uVar22,&plStack_428,&puStack_4a0);
    cVar6 = func_0x00018059ef70(&puStack_4a0);
    if (cVar6 == '\0') {
      puVar17 = (undefined8 *)func_0x000180596540(puStack_440,auStack_310);
      uVar3 = *puVar17;
      puVar15 = (ulonglong *)func_0x000180596540(&puStack_4a0,auStack_360);
      puVar17 = (undefined8 *)func_0x000180596530(&puStack_4a0,auStack_330);
      uStack_4b8 = *puVar15;
      FUN_1805a1f00(puStack_440,auStack_350,uVar3,*puVar17);
    }
    FUN_18059f090(&uStack_480);
    FUN_180657e90(uVar22,&uStack_480);
    cVar6 = func_0x00018059ef70(&uStack_480);
    if ((cVar6 == '\0') &&
       (puVar17 = (undefined8 *)FUN_18059f600(uStack_3b0,aiStack_490), puVar17 != &uStack_480)) {
      FUN_18059f070(puVar17,&uStack_480);
    }
code_r0x0001805efb68:
    FUN_18059f050(&uStack_480);
    FUN_18059eef0(&uStack_408);
    FUN_18059dba0(auStack_1f8);
    FUN_18059dd70(&uStack_288);
    FUN_18058c520(&plStack_450);
    FUN_18059f1b0(&puStack_4a0);
    FUN_18059dc80(&puStack_470);
    FUN_18059eef0(&plStack_428);
  }
  FUN_1805819f0(&plStack_418);
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_4d8);
  return;
}

