
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f2da0(undefined4 param_1,uint param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  bool bVar3;
  uint uVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined8 *puVar13;
  longlong in_RCX;
  uint uVar14;
  undefined8 *puVar15;
  longlong lVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar17;
  undefined1 auStack_3c8 [32];
  undefined1 *puStack_3a8;
  uint uStack_3a0;
  undefined8 *puStack_398;
  uint uStack_388;
  longlong *plStack_380;
  longlong lStack_378;
  undefined8 *puStack_370;
  longlong lStack_368;
  undefined8 *puStack_360;
  undefined8 uStack_358;
  undefined8 *puStack_350;
  undefined8 uStack_348;
  longlong *plStack_340;
  longlong *plStack_338;
  longlong *plStack_330;
  undefined8 uStack_328;
  undefined8 *puStack_320;
  undefined8 uStack_318;
  undefined8 uStack_310;
  longlong *plStack_308;
  undefined8 uStack_300;
  longlong *plStack_2f8;
  longlong *plStack_2f0;
  longlong *plStack_2e8;
  longlong *plStack_2e0;
  longlong *plStack_2d8;
  undefined8 uStack_2d0;
  undefined8 uStack_2c8;
  undefined1 auStack_2c0 [8];
  undefined1 auStack_2b8 [8];
  longlong *plStack_2b0;
  undefined8 uStack_2a8;
  undefined8 auStack_2a0 [3];
  ulonglong uStack_288;
  undefined8 auStack_280 [3];
  ulonglong uStack_268;
  char acStack_258 [512];
  ulonglong uStack_58;
  
  uStack_2a8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_3c8;
  uStack_388 = param_2;
  uStack_2d0 = param_4;
  uStack_2c8 = param_3;
  if ((param_2 - 0x18a88 < 4000) || (param_2 - 110000 < 10000)) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar10 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_2b8);
    lVar11 = (**(code **)(*(longlong *)*puVar10 + 0x60))();
    param_1 = extraout_XMM0_Da;
    if (plStack_2b0 != (longlong *)0x0) {
      LOCK();
      plVar9 = plStack_2b0 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        param_1 = (**(code **)*plStack_2b0)(plStack_2b0);
        LOCK();
        piVar1 = (int *)((longlong)plStack_2b0 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          param_1 = (**(code **)(*plStack_2b0 + 8))(plStack_2b0);
        }
      }
    }
  }
  else {
    lVar11 = in_RCX + 0x7d490;
  }
  uVar14 = uStack_388;
  if (lVar11 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x2329);
      uStack_3a0 = uVar14;
      FUN_18057a4b0(uVar8,4,&UNK_1807db6c0,&UNK_1807db6e8);
    }
    goto code_r0x0001805f37fe;
  }
  lVar16 = 0;
  lStack_378 = 0;
  plVar9 = (longlong *)FUN_18058c5d0(param_1,0,0);
  puStack_370 = (undefined8 *)0x0;
  lStack_368 = 0;
  plStack_380 = plVar9;
  puStack_370 = (undefined8 *)FUN_18058c5d0(extraout_XMM0_Da_00,0,0);
  uVar4 = uStack_388;
  uVar14 = uVar14 - 10000;
  if (uVar14 < 999) {
    FUN_1805dd580(in_RCX,&plStack_2f0,uStack_388);
    if ((plStack_2f0 != (longlong *)0x0) &&
       ((**(code **)(*plStack_2f0 + 0x150))(plStack_2f0,&puStack_370), lStack_368 != 0)) {
      FUN_1805fbb70(&plStack_380,plVar9,*puStack_370);
    }
    uVar17 = FUN_1805d8420(in_RCX,uVar4,&plStack_380);
    uStack_318 = 0;
    puStack_320 = (undefined8 *)FUN_18058c5d0(uVar17,0,0);
    FUN_18069b0f0(in_RCX + 0x7d490,&puStack_320);
    uVar17 = FUN_1805fbb70(&plStack_380,plStack_380,*puStack_320);
    uStack_328 = 0;
    plStack_330 = (longlong *)FUN_18058c5d0(uVar17,0,0);
    FUN_1805dd720(in_RCX,&plStack_330);
    plVar9 = (longlong *)*plStack_330;
    if (plVar9 != plStack_330) {
      do {
        if (plVar9[2] != 0) {
          cVar6 = FUN_18057a5b0(1);
          if (cVar6 != '\0') {
            plVar2 = (longlong *)plVar9[2];
            puVar10 = (undefined8 *)(**(code **)(*plVar2 + 0x100))(plVar2,auStack_2a0);
            if (0xf < (ulonglong)puVar10[3]) {
              puVar10 = (undefined8 *)*puVar10;
            }
            uVar14 = (**(code **)(*plVar2 + 0xf0))(plVar2);
            uVar8 = FUN_18057a310();
            puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x238e);
            uStack_3a0 = uVar14;
            puStack_398 = puVar10;
            FUN_18057a4b0(uVar8,1,&UNK_1807d7088,&UNK_1807db6e8);
            if (0xf < uStack_288) {
              __3_YAXPEAX_Z(auStack_2a0[0]);
            }
          }
          uStack_300 = 0;
          plStack_2f8 = (longlong *)0x0;
          lVar11 = plVar9[2];
          if (plVar9[3] != 0) {
            LOCK();
            piVar1 = (int *)(plVar9[3] + 8);
            *piVar1 = *piVar1 + 1;
            UNLOCK();
          }
          uVar17 = FUN_180583d90(&uStack_300,lVar11);
          plVar2 = plStack_380;
          lVar11 = FUN_1805fbcc0(uVar17,plStack_380,plStack_380[1],&uStack_300);
          plVar5 = plStack_2f8;
          if (lStack_378 == 0x7fffffffffffffe) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            break;
          }
          lStack_378 = lStack_378 + 1;
          plVar2[1] = lVar11;
          **(longlong **)(lVar11 + 8) = lVar11;
          if (plStack_2f8 != (longlong *)0x0) {
            LOCK();
            plVar2 = plStack_2f8 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plStack_2f8)(plStack_2f8);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_2f8 + 8))();
              }
            }
          }
        }
        plVar9 = (longlong *)*plVar9;
      } while (plVar9 != plStack_330);
    }
    FUN_18058c540(&plStack_330);
    __3_YAXPEAX_Z(plStack_330);
    FUN_18058c540(&puStack_320);
    __3_YAXPEAX_Z(puStack_320);
    plVar9 = plStack_2e8;
    if (plStack_2e8 != (longlong *)0x0) {
      LOCK();
      plVar2 = plStack_2e8 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plStack_2e8)(plStack_2e8);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_2e8 + 8))();
        }
      }
    }
code_r0x0001805f366d:
    acStack_258[0] = '\0';
    func_0x000180746610(acStack_258 + 1,0,0x1ff);
    _snprintf(acStack_258,0x1ff,&UNK_1807db430,1);
    if (acStack_258[0] != '\0') {
      lVar11 = -1;
      do {
        lVar16 = lVar11 + 1;
        lVar12 = lVar11 + 1;
        lVar11 = lVar16;
      } while (acStack_258[lVar12] != '\0');
    }
    FUN_180577de0(param_4,acStack_258,lVar16);
    bVar3 = false;
    uStack_348 = 0;
    puVar10 = (undefined8 *)FUN_1805a1950(&puStack_350,0,0);
    plVar9 = (longlong *)*plStack_380;
    puStack_350 = puVar10;
    if (plVar9 != plStack_380) {
      do {
        puVar15 = (undefined8 *)*puVar10;
        *puVar10 = puVar10;
        puVar10[1] = puVar10;
        uStack_348 = 0;
        while (puVar15 != puVar10) {
          puVar13 = (undefined8 *)*puVar15;
          if (0xf < (ulonglong)puVar15[5]) {
            __3_YAXPEAX_Z(puVar15[2]);
          }
          puVar15[5] = 0xf;
          puVar15[4] = 0;
          *(undefined1 *)(puVar15 + 2) = 0;
          __3_YAXPEAX_Z(puVar15);
          puVar15 = puVar13;
        }
        FUN_180655d20(plVar9[2],uStack_388,uStack_2c8,&puStack_350);
        uVar8 = uStack_2d0;
        puVar10 = puStack_350;
        for (puVar15 = (undefined8 *)*puStack_350; puVar15 != puVar10;
            puVar15 = (undefined8 *)*puVar15) {
          if (bVar3) {
            FUN_180581e20(uVar8,&UNK_1807cc60c,1);
          }
          bVar3 = true;
          FUN_180581d00(uVar8,puVar15 + 2,0,0xffffffffffffffff);
        }
        plVar9 = (longlong *)*plVar9;
      } while (plVar9 != plStack_380);
    }
    FUN_18059fa80(&puStack_350);
    __3_YAXPEAX_Z(puStack_350);
  }
  else if (((((uStack_388 - 27999 < 0xbb9) || (uStack_388 == 25999)) || ((int)uStack_388 < 24000))
           || (0x84ce < (int)uStack_388)) && (0xf9e < uStack_388 - 0x19a28)) {
    puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0xffffffff);
    FUN_1805fb090(in_RCX,uStack_388,&puStack_370,0);
    FUN_1805d6520(in_RCX,&plStack_340,uVar4);
    if (plStack_340 != (longlong *)0x0) {
      iVar7 = (**(code **)(*plStack_340 + 0xf0))();
      plVar9 = plStack_338;
      if (plStack_338 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_338 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_338)(plStack_338);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            lVar12 = *plStack_338;
            plStack_2d8 = plStack_338;
code_r0x0001805f3449:
            (**(code **)(lVar12 + 8))(plStack_2d8);
          }
        }
      }
code_r0x0001805f344c:
      if (((iVar7 == 0) || (iVar7 == 10999)) || (iVar7 == 100000)) {
        uVar17 = FUN_180699da0(lVar11,&plStack_380);
        uStack_358 = 0;
        puStack_360 = (undefined8 *)FUN_18058c5d0(uVar17,0,0);
        FUN_1805dd720(in_RCX,&puStack_360);
        puVar15 = puStack_360;
        for (puVar10 = (undefined8 *)*puStack_360; puVar10 != puVar15;
            puVar10 = (undefined8 *)*puVar10) {
          if (puVar10[2] != 0) {
            cVar6 = FUN_18057a5b0(1);
            if (cVar6 != '\0') {
              plVar9 = (longlong *)puVar10[2];
              puVar13 = (undefined8 *)(**(code **)(*plVar9 + 0x100))(plVar9,auStack_280);
              if (0xf < (ulonglong)puVar13[3]) {
                puVar13 = (undefined8 *)*puVar13;
              }
              uVar14 = (**(code **)(*plVar9 + 0xf0))(plVar9);
              uVar8 = FUN_18057a310();
              puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x2365);
              uStack_3a0 = uVar14;
              puStack_398 = puVar13;
              FUN_18057a4b0(uVar8,1,&UNK_1807d7088,&UNK_1807db6e8);
              if (0xf < uStack_268) {
                __3_YAXPEAX_Z(auStack_280[0]);
              }
            }
            plVar9 = plStack_380;
            plStack_308 = (longlong *)puVar10[3];
            uStack_310 = puVar10[2];
            if (plStack_308 != (longlong *)0x0) {
              LOCK();
              *(int *)(plStack_308 + 1) = (int)plStack_308[1] + 1;
              UNLOCK();
              puVar15 = puStack_360;
            }
            lVar11 = FUN_1805fbcc0(uStack_310,plStack_380,plStack_380[1],&uStack_310);
            plVar2 = plStack_308;
            if (lStack_378 == 0x7fffffffffffffe) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              break;
            }
            lStack_378 = lStack_378 + 1;
            plVar9[1] = lVar11;
            **(longlong **)(lVar11 + 8) = lVar11;
            if (plStack_308 != (longlong *)0x0) {
              LOCK();
              plVar9 = plStack_308 + 1;
              *(int *)plVar9 = (int)*plVar9 + -1;
              UNLOCK();
              puVar15 = puStack_360;
              if ((int)*plVar9 == 0) {
                (**(code **)*plStack_308)(plStack_308);
                LOCK();
                piVar1 = (int *)((longlong)plVar2 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                puVar15 = puStack_360;
                if (*piVar1 == 0) {
                  (**(code **)(*plStack_308 + 8))();
                  puVar15 = puStack_360;
                }
              }
            }
          }
        }
        puVar10 = (undefined8 *)*puVar15;
        *puVar15 = puVar15;
        puVar15[1] = puVar15;
        if (puVar10 != puVar15) {
          do {
            puVar13 = (undefined8 *)*puVar10;
            plVar9 = (longlong *)puVar10[3];
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar9 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              puVar15 = puStack_360;
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar1 = (int *)((longlong)plVar9 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                puVar15 = puStack_360;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                  puVar15 = puStack_360;
                }
              }
            }
            __3_YAXPEAX_Z(puVar10);
            puVar10 = puVar13;
          } while (puVar13 != puVar15);
        }
        __3_YAXPEAX_Z(puVar15);
      }
      else {
        FUN_1805d8420(in_RCX,iVar7,&plStack_380);
      }
      if (lStack_368 != 0) {
        FUN_1805fbb70(&plStack_380,plStack_380,*puStack_370);
      }
      goto code_r0x0001805f366d;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_3a0 = uVar4;
      puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x234f);
      FUN_18057a4b0(uVar8,4,&UNK_1807cd220,&UNK_1807db6e8);
    }
    plVar9 = plStack_338;
    if (plStack_338 != (longlong *)0x0) {
      LOCK();
      plVar2 = plStack_338 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plStack_338)(plStack_338);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_338 + 8))();
        }
      }
    }
  }
  else {
    if (uStack_388 - 24000 < 1999) {
      uVar8 = 1;
      uVar14 = uStack_388 - 14000;
    }
    else if (uStack_388 - 26000 < 1999) {
      uVar8 = 1;
      uVar14 = uStack_388 - 16000;
    }
    else {
      if (0xbb6 < uStack_388 - 31000) {
        if (0xf9e < uStack_388 - 0x19a28) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar8 = FUN_18057a310();
            uStack_3a0 = uVar4;
            puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x83c);
            FUN_18057a4b0(uVar8,4,&UNK_1807cb000,&UNK_1807cafe8);
          }
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar8 = FUN_18057a310();
            uStack_3a0 = uVar4;
            puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x233a);
            FUN_18057a4b0(uVar8,4,&UNK_1807db688,&UNK_1807db6e8);
          }
          goto code_r0x0001805f37d0;
        }
        uVar14 = uStack_388 - 4000;
      }
      uVar8 = 0x14;
    }
    puStack_3a8 = auStack_2c0;
    FUN_1805f8300(in_RCX,&plStack_2e0,uVar8,uVar14);
    if (plStack_2e0 != (longlong *)0x0) {
      (**(code **)(*plStack_2e0 + 0x150))(plStack_2e0,&puStack_370);
      iVar7 = (**(code **)(*plStack_2e0 + 0xf0))();
      if (plStack_2d8 != (longlong *)0x0) {
        LOCK();
        plVar9 = plStack_2d8 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        if ((int)*plVar9 == 0) {
          (**(code **)*plStack_2d8)(plStack_2d8);
          LOCK();
          piVar1 = (int *)((longlong)plStack_2d8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            lVar12 = *plStack_2d8;
            goto code_r0x0001805f3449;
          }
        }
      }
      goto code_r0x0001805f344c;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_3a8 = (undefined1 *)CONCAT44(puStack_3a8._4_4_,0x2342);
      uStack_3a0 = uVar14;
      FUN_18057a4b0(uVar8,4,&UNK_1807db7c0,&UNK_1807db6e8);
    }
    if (plStack_2d8 != (longlong *)0x0) {
      LOCK();
      plVar9 = plStack_2d8 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*plStack_2d8)(plStack_2d8);
        LOCK();
        piVar1 = (int *)((longlong)plStack_2d8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_2d8 + 8))(plStack_2d8);
        }
      }
    }
  }
code_r0x0001805f37d0:
  FUN_18058c540(&puStack_370);
  __3_YAXPEAX_Z(puStack_370);
  FUN_18058c540(&plStack_380);
  __3_YAXPEAX_Z(plStack_380);
code_r0x0001805f37fe:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_3c8);
  return;
}

