
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180659280(undefined8 param_1,char *param_2,longlong *param_3,char *param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char *pcVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  char *pcVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  longlong lVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined1 auStack_3c8 [32];
  longlong *plStack_3a8;
  char *pcStack_3a0;
  undefined8 *puStack_398;
  int iStack_390;
  undefined4 auStack_388 [2];
  longlong *plStack_380;
  longlong lStack_378;
  undefined4 auStack_370 [2];
  undefined8 *puStack_368;
  longlong lStack_360;
  undefined8 *puStack_358;
  undefined8 *puStack_350;
  undefined8 uStack_348;
  longlong *plStack_340;
  longlong *plStack_338;
  char *pcStack_330;
  undefined8 uStack_328;
  undefined1 uStack_320;
  undefined7 uStack_31f;
  undefined8 uStack_310;
  ulonglong uStack_308;
  undefined8 auStack_300 [3];
  ulonglong uStack_2e8;
  undefined8 auStack_2e0 [3];
  ulonglong uStack_2c8;
  undefined8 auStack_2c0 [3];
  ulonglong uStack_2a8;
  undefined4 uStack_298;
  undefined4 uStack_294;
  undefined1 auStack_290 [4];
  undefined1 auStack_28c [128];
  undefined1 auStack_20c [256];
  undefined1 auStack_10c [68];
  undefined1 uStack_c8;
  undefined1 auStack_c7 [127];
  ulonglong uStack_48;
  
  uStack_328 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_3c8;
  puStack_368 = param_5;
  plStack_380 = param_3;
  pcStack_330 = param_4;
  if (((param_2 == (char *)0x0) || (param_3 == (longlong *)0x0)) || (param_4 < (char *)0x80)) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xa0);
      FUN_18057a4b0(uVar9,4,&UNK_1807cae80,&UNK_1807e6448);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xa3);
      pcStack_3a0 = param_2;
      FUN_18057a4b0(uVar9,2,&UNK_1807e6478,&UNK_1807e6448);
    }
    puStack_358 = (undefined8 *)0x0;
    puStack_350 = (undefined8 *)0x0;
    lVar14 = 0;
    uStack_348 = 0;
    uStack_308 = 0xf;
    uStack_310 = 0;
    uStack_320 = 0;
    if (*param_2 != '\0') {
      lVar14 = -1;
      do {
        lVar14 = lVar14 + 1;
      } while (param_2[lVar14] != '\0');
    }
    FUN_180577de0(&uStack_320,param_2,lVar14);
    FUN_18058cf50(&uStack_320,&UNK_1807cc60c,&puStack_358);
    if (0xf < uStack_308) {
      __3_YAXPEAX_Z(CONCAT71(uStack_31f,uStack_320));
    }
    puVar17 = puStack_350;
    puVar18 = puStack_358;
    if (1 < (ulonglong)((longlong)puStack_350 - (longlong)puStack_358 >> 5)) {
      puVar12 = puStack_358;
      if (0xf < (ulonglong)puStack_358[3]) {
        puVar12 = (undefined8 *)*puStack_358;
      }
      uVar7 = atoi(puVar12);
      puVar12 = puVar18 + 4;
      uVar9 = FUN_1805d32d0();
      FUN_1805d6520(uVar9,&plStack_340,uVar7);
      if (plStack_340 == (longlong *)0x0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          if (0xf < (ulonglong)puVar18[7]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          uVar9 = FUN_18057a310();
          pcStack_3a0 = (char *)CONCAT44(pcStack_3a0._4_4_,uVar7);
          plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xb0);
          puStack_398 = puVar12;
          FUN_18057a4b0(uVar9,4,&UNK_1807e62c8,&UNK_1807e6448);
        }
      }
      else if ((char)plStack_340[0x42] == '\0') {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          if (0xf < (ulonglong)puVar18[7]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          uVar9 = FUN_18057a310();
          pcStack_3a0 = (char *)CONCAT44(pcStack_3a0._4_4_,uVar7);
          plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xb7);
          puStack_398 = puVar12;
          FUN_18057a4b0(uVar9,4,&UNK_1807e64a0,&UNK_1807e6448);
        }
      }
      else {
        uStack_c8 = 0;
        func_0x000180746610(auStack_c7,0,0x7f);
        plStack_3a8 = (longlong *)&UNK_1807e64f0;
        _snprintf(&uStack_c8,0x7f,&UNK_1807e3128,uVar7);
        uStack_298 = 0;
        func_0x000180746610(&uStack_294,0,0x1c8);
        plVar13 = plStack_380 + 1;
        if (plVar13 == (longlong *)0x0) {
          iVar8 = (int)plStack_380;
          cVar6 = FUN_18057a5b0(iVar8 + 0xc);
          if (cVar6 != '\0') {
            uVar9 = FUN_18057a310();
            plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,200);
            FUN_18057a4b0(uVar9,iVar8 + 0xc,&UNK_1807e63b0,&UNK_1807e6448);
          }
        }
        else {
          lStack_360 = 0;
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          plStack_3a8 = &lStack_360;
          iVar8 = FUN_1805f6750(0x180879580,&uStack_c8,plVar13,param_4 + -8);
          if ((iVar8 == 0) || (iVar8 == -0x1fffffee)) {
            lStack_378 = 0;
            auStack_388[0] = 0;
            iVar8 = FUN_1806b79c0(plStack_340,&lStack_378,auStack_388);
            pcVar5 = pcStack_330;
            puVar11 = puStack_368;
            if (iVar8 == 0) {
              pcVar10 = (char *)(lStack_360 + 0x1e4 + lStack_378);
              *puStack_368 = pcVar10;
              if (pcStack_330 < pcVar10) {
                cVar6 = FUN_18057a5b0(4);
                if (cVar6 != '\0') {
                  uVar9 = FUN_18057a310();
                  puStack_398 = (undefined8 *)*puVar11;
                  pcStack_3a0 = pcVar5;
                  plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xe2);
                  FUN_18057a4b0(uVar9,4,&UNK_1807e6628,&UNK_1807e6448);
                }
              }
              else {
                *plStack_380 = lStack_360;
                *(longlong *)((longlong)plStack_380 + lStack_360 + 8) = lStack_378;
                lVar14 = (longlong)plStack_380 + lStack_360 + 0x10;
                iVar8 = FUN_1806b7b70(plStack_340,lVar14);
                if (iVar8 == 0) {
                  puVar15 = (undefined8 *)(lVar14 + lStack_378);
                  *puVar15 = 0x1cc;
                  lVar14 = 3;
                  puStack_368 = (undefined8 *)CONCAT44(puStack_368._4_4_,3);
                  uStack_294 = uVar7;
                  puVar11 = (undefined8 *)
                            (**(code **)(*plStack_340 + 0x78))(plStack_340,auStack_2c0,&puStack_368)
                  ;
                  if (0xf < (ulonglong)puVar11[3]) {
                    puVar11 = (undefined8 *)*puVar11;
                  }
                  uStack_298 = atoi(puVar11);
                  if (0xf < uStack_2a8) {
                    __3_YAXPEAX_Z(auStack_2c0[0]);
                  }
                  auStack_370[0] = 1;
                  (**(code **)(*plStack_340 + 0x110))(plStack_340,auStack_290,auStack_370);
                  uVar9 = func_0x000180577f10(puVar12);
                  _snprintf(auStack_20c,0xff,uVar9);
                  puVar12 = (undefined8 *)FUN_1806560b0(plStack_340,auStack_300);
                  if (0xf < (ulonglong)puVar12[3]) {
                    puVar12 = (undefined8 *)*puVar12;
                  }
                  _snprintf(auStack_10c,0x3f,puVar12);
                  if (0xf < uStack_2e8) {
                    __3_YAXPEAX_Z(auStack_300[0]);
                  }
                  plStack_380 = (longlong *)CONCAT44(plStack_380._4_4_,2);
                  puVar12 = (undefined8 *)
                            (**(code **)(*plStack_340 + 0x78))(plStack_340,auStack_2e0,&plStack_380)
                  ;
                  if (0xf < (ulonglong)puVar12[3]) {
                    puVar12 = (undefined8 *)*puVar12;
                  }
                  _snprintf(auStack_28c,0x7f,puVar12);
                  if (0xf < uStack_2c8) {
                    __3_YAXPEAX_Z(auStack_2e0[0]);
                  }
                  puVar12 = (undefined8 *)&uStack_298;
                  puVar11 = puVar15 + 1;
                  do {
                    puVar16 = puVar11;
                    puVar15 = puVar12;
                    uVar9 = puVar15[1];
                    *puVar16 = *puVar15;
                    puVar16[1] = uVar9;
                    uVar9 = puVar15[3];
                    puVar16[2] = puVar15[2];
                    puVar16[3] = uVar9;
                    uVar9 = puVar15[5];
                    puVar16[4] = puVar15[4];
                    puVar16[5] = uVar9;
                    uVar9 = puVar15[7];
                    puVar16[6] = puVar15[6];
                    puVar16[7] = uVar9;
                    uVar9 = puVar15[9];
                    puVar16[8] = puVar15[8];
                    puVar16[9] = uVar9;
                    uVar9 = puVar15[0xb];
                    puVar16[10] = puVar15[10];
                    puVar16[0xb] = uVar9;
                    uVar9 = puVar15[0xd];
                    puVar16[0xc] = puVar15[0xc];
                    puVar16[0xd] = uVar9;
                    uVar9 = puVar15[0xf];
                    puVar16[0xe] = puVar15[0xe];
                    puVar16[0xf] = uVar9;
                    lVar14 = lVar14 + -1;
                    puVar12 = puVar15 + 0x10;
                    puVar11 = puVar16 + 0x10;
                  } while (lVar14 != 0);
                  uVar9 = puVar15[0x11];
                  puVar16[0x10] = puVar15[0x10];
                  puVar16[0x11] = uVar9;
                  uVar9 = puVar15[0x13];
                  puVar16[0x12] = puVar15[0x12];
                  puVar16[0x13] = uVar9;
                  uVar7 = *(undefined4 *)((longlong)puVar15 + 0xa4);
                  uVar3 = *(undefined4 *)(puVar15 + 0x15);
                  uVar4 = *(undefined4 *)((longlong)puVar15 + 0xac);
                  *(undefined4 *)(puVar16 + 0x14) = *(undefined4 *)(puVar15 + 0x14);
                  *(undefined4 *)((longlong)puVar16 + 0xa4) = uVar7;
                  *(undefined4 *)(puVar16 + 0x15) = uVar3;
                  *(undefined4 *)((longlong)puVar16 + 0xac) = uVar4;
                  uVar9 = puVar15[0x17];
                  puVar16[0x16] = puVar15[0x16];
                  puVar16[0x17] = uVar9;
                  puVar16[0x18] = puVar15[0x18];
                  *(undefined4 *)(puVar16 + 0x19) = *(undefined4 *)(puVar15 + 0x19);
                }
                else {
                  cVar6 = FUN_18057a5b0(4);
                  if (cVar6 != '\0') {
                    uVar9 = FUN_18057a310();
                    plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xf5);
                    FUN_18057a4b0(uVar9,4,&UNK_1807e6658,&UNK_1807e6448);
                  }
                }
              }
            }
            else {
              cVar6 = FUN_18057a5b0(4);
              if (cVar6 != '\0') {
                uVar9 = FUN_18057a310();
                plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xda);
                FUN_18057a4b0(uVar9,4,&UNK_1807e64c8,&UNK_1807e6448);
              }
            }
          }
          else {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              if (0xf < (ulonglong)puVar18[7]) {
                puVar12 = (undefined8 *)*puVar12;
              }
              uVar9 = FUN_18057a310();
              pcStack_3a0 = (char *)CONCAT44(pcStack_3a0._4_4_,uVar7);
              plStack_3a8 = (longlong *)CONCAT44(plStack_3a8._4_4_,0xd0);
              puStack_398 = puVar12;
              iStack_390 = iVar8;
              FUN_18057a4b0(uVar9,4,&UNK_1807e6508,&UNK_1807e6448);
            }
          }
        }
      }
      plVar13 = plStack_338;
      if (plStack_338 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_338 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar17 = puStack_350;
        puVar18 = puStack_358;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_338)(plStack_338);
          LOCK();
          piVar2 = (int *)((longlong)plVar13 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar17 = puStack_350;
          puVar18 = puStack_358;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_338 + 8))();
            puVar17 = puStack_350;
            puVar18 = puStack_358;
          }
        }
      }
    }
    puVar12 = puVar18;
    if (puVar18 != (undefined8 *)0x0) {
      for (; puVar12 != puVar17; puVar12 = puVar12 + 4) {
        if (0xf < (ulonglong)puVar12[3]) {
          __3_YAXPEAX_Z(*puVar12);
        }
        puVar12[3] = 0xf;
        puVar12[2] = 0;
        *(undefined1 *)puVar12 = 0;
      }
      __3_YAXPEAX_Z(puVar18);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_3c8);
  return;
}

