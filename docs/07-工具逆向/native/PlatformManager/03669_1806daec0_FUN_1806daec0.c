
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806daec0(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined4 uVar1;
  uint uVar2;
  uint uVar3;
  longlong lVar4;
  undefined1 *puVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong *plVar8;
  ulonglong uVar9;
  longlong *plVar10;
  double dVar11;
  ulonglong uVar12;
  float fVar13;
  undefined1 auStack_5a8 [32];
  undefined8 uStack_588;
  double dStack_578;
  longlong lStack_570;
  undefined8 uStack_568;
  undefined1 uStack_560;
  undefined7 uStack_55f;
  ulonglong uStack_550;
  ulonglong uStack_548;
  undefined1 uStack_540;
  undefined7 uStack_53f;
  undefined8 uStack_530;
  ulonglong uStack_528;
  undefined1 uStack_520;
  undefined7 uStack_51f;
  undefined8 uStack_510;
  ulonglong uStack_508;
  undefined1 uStack_500;
  undefined7 uStack_4ff;
  undefined8 uStack_4f0;
  ulonglong uStack_4e8;
  undefined1 uStack_4e0;
  undefined7 uStack_4df;
  undefined8 uStack_4d0;
  ulonglong uStack_4c8;
  undefined1 uStack_4c0;
  undefined7 uStack_4bf;
  undefined8 uStack_4b0;
  ulonglong uStack_4a8;
  undefined1 uStack_4a0;
  undefined7 uStack_49f;
  undefined8 uStack_490;
  ulonglong uStack_488;
  undefined1 uStack_480;
  undefined7 uStack_47f;
  undefined8 uStack_470;
  ulonglong uStack_468;
  undefined1 uStack_460;
  undefined7 uStack_45f;
  undefined8 uStack_450;
  ulonglong uStack_448;
  undefined1 uStack_440;
  undefined7 uStack_43f;
  undefined8 uStack_430;
  ulonglong uStack_428;
  undefined1 uStack_420;
  undefined7 uStack_41f;
  undefined8 uStack_410;
  ulonglong uStack_408;
  undefined1 uStack_400;
  undefined7 uStack_3ff;
  undefined8 uStack_3f0;
  ulonglong uStack_3e8;
  undefined1 uStack_3e0;
  undefined7 uStack_3df;
  undefined8 uStack_3d0;
  ulonglong uStack_3c8;
  undefined1 uStack_3c0;
  undefined7 uStack_3bf;
  undefined8 uStack_3b0;
  ulonglong uStack_3a8;
  undefined1 uStack_3a0;
  undefined7 uStack_39f;
  undefined8 uStack_390;
  ulonglong uStack_388;
  undefined1 uStack_380;
  undefined7 uStack_37f;
  undefined8 uStack_370;
  ulonglong uStack_368;
  undefined1 uStack_360;
  undefined7 uStack_35f;
  undefined8 uStack_350;
  ulonglong uStack_348;
  undefined1 uStack_340;
  undefined7 uStack_33f;
  undefined8 uStack_330;
  ulonglong uStack_328;
  undefined1 uStack_320;
  undefined7 uStack_31f;
  undefined8 uStack_310;
  ulonglong uStack_308;
  undefined1 uStack_300;
  undefined7 uStack_2ff;
  undefined8 uStack_2f0;
  ulonglong uStack_2e8;
  undefined1 uStack_2e0;
  undefined7 uStack_2df;
  undefined8 uStack_2d0;
  ulonglong uStack_2c8;
  undefined1 uStack_2c0;
  undefined7 uStack_2bf;
  undefined8 uStack_2b0;
  ulonglong uStack_2a8;
  undefined1 uStack_2a0;
  undefined7 uStack_29f;
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined1 uStack_280;
  undefined7 uStack_27f;
  undefined8 uStack_270;
  ulonglong uStack_268;
  undefined1 uStack_260;
  undefined7 uStack_25f;
  undefined8 uStack_250;
  ulonglong uStack_248;
  undefined1 uStack_240;
  undefined7 uStack_23f;
  undefined8 uStack_230;
  ulonglong uStack_228;
  undefined8 auStack_220 [3];
  ulonglong uStack_208;
  undefined8 auStack_200 [3];
  ulonglong uStack_1e8;
  undefined8 auStack_1e0 [3];
  ulonglong uStack_1c8;
  undefined8 auStack_1c0 [3];
  ulonglong uStack_1a8;
  undefined8 auStack_1a0 [3];
  ulonglong uStack_188;
  undefined8 auStack_180 [3];
  ulonglong uStack_168;
  undefined8 auStack_160 [3];
  ulonglong uStack_148;
  undefined8 auStack_140 [3];
  ulonglong uStack_128;
  undefined8 auStack_120 [3];
  ulonglong uStack_108;
  undefined8 auStack_100 [3];
  ulonglong uStack_e8;
  undefined8 auStack_e0 [3];
  ulonglong uStack_c8;
  undefined8 auStack_c0 [3];
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_568 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_5a8;
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_2 + 0x3c) * 4)) {
  case 1:
    lVar6 = param_1[2];
    if ((*(uint *)(lVar6 + 0x10) >> 2 & 1) == 0) {
      if ((*(uint *)(lVar6 + 0x10) >> 3 & 1) == 0) {
        uVar7 = FUN_1805fb7b0(auStack_1c0,&UNK_1807673d0,param_2[1]);
        uStack_588 = FUN_180583260(&uStack_340,uVar7,&UNK_180765bd0);
        FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < uStack_328) {
          func_0x000180745cac(CONCAT71(uStack_33f,uStack_340));
        }
        uStack_328 = 0xf;
        uStack_330 = 0;
        uStack_340 = 0;
        if (0xf < uStack_1a8) {
          func_0x000180745cac(auStack_1c0[0]);
        }
        break;
      }
      if (*(longlong *)(lVar6 + 0x40) < -0x80000000) {
        uVar7 = FUN_1805fb7b0(auStack_c0,&UNK_1807673a8,param_2[1]);
        uStack_588 = FUN_180583260(&uStack_500,uVar7,&UNK_180765bd0);
        FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < uStack_4e8) {
          func_0x000180745cac(CONCAT71(uStack_4ff,uStack_500));
        }
        uStack_4e8 = 0xf;
        uStack_4f0 = 0;
        uStack_500 = 0;
        if (0xf < uStack_a8) {
          func_0x000180745cac(auStack_c0[0]);
        }
        break;
      }
      uVar1 = *(undefined4 *)(lVar6 + 0x40);
    }
    else {
      if (0x7fffffff < *(ulonglong *)(lVar6 + 0x38)) {
        uVar7 = FUN_1805fb7b0(auStack_220,&UNK_1807673a8,param_2[1]);
        uStack_588 = FUN_180583260(&uStack_3c0,uVar7,&UNK_180765bd0);
        FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < uStack_3a8) {
          func_0x000180745cac(CONCAT71(uStack_3bf,uStack_3c0));
        }
        uStack_3a8 = 0xf;
        uStack_3b0 = 0;
        uStack_3c0 = 0;
        if (0xf < uStack_208) {
          func_0x000180745cac(auStack_220[0]);
        }
        break;
      }
      uVar1 = *(undefined4 *)(lVar6 + 0x38);
    }
    uStack_588 = param_3;
    FUN_1806dad40(param_1,*(undefined4 *)(param_2 + 7),uVar1);
    break;
  case 2:
    lVar6 = param_1[2];
    if ((*(uint *)(lVar6 + 0x10) >> 2 & 1) == 0) {
      if ((*(uint *)(lVar6 + 0x10) >> 3 & 1) == 0) {
        uVar7 = FUN_1805fb7b0(auStack_180,&UNK_180767428,param_2[1]);
        uStack_588 = FUN_180583260(&uStack_300,uVar7,&UNK_180765bd0);
        FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < uStack_2e8) {
          func_0x000180745cac(CONCAT71(uStack_2ff,uStack_300));
        }
        uStack_2e8 = 0xf;
        uStack_2f0 = 0;
        uStack_300 = 0;
        if (0xf < uStack_168) {
          func_0x000180745cac(auStack_180[0]);
        }
      }
      else {
        uStack_588 = param_3;
        FUN_1806dae00(param_1,*(undefined4 *)(param_2 + 7),*(undefined8 *)(lVar6 + 0x40));
      }
    }
    else if (*(ulonglong *)(lVar6 + 0x38) < 0x8000000000000000) {
      uStack_588 = param_3;
      FUN_1806dae00(param_1,*(undefined4 *)(param_2 + 7));
    }
    else {
      uVar7 = FUN_1805fb7b0(auStack_100,&UNK_180767400,param_2[1]);
      uStack_588 = FUN_180583260(&uStack_4c0,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_4a8) {
        func_0x000180745cac(CONCAT71(uStack_4bf,uStack_4c0));
      }
      uStack_4a8 = 0xf;
      uStack_4b0 = 0;
      uStack_4c0 = 0;
      if (0xf < uStack_e8) {
        func_0x000180745cac(auStack_100[0]);
      }
    }
    break;
  case 3:
    lVar6 = param_1[2];
    if ((*(uint *)(lVar6 + 0x10) >> 2 & 1) == 0) {
      uVar7 = FUN_1805fb7b0(auStack_140,&UNK_180767480,param_2[1]);
      uStack_588 = FUN_180583260(&uStack_2c0,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_2a8) {
        func_0x000180745cac(CONCAT71(uStack_2bf,uStack_2c0));
      }
      uStack_2a8 = 0xf;
      uStack_2b0 = 0;
      uStack_2c0 = 0;
      if (0xf < uStack_128) {
        func_0x000180745cac(auStack_140[0]);
      }
    }
    else if (*(ulonglong *)(lVar6 + 0x38) < 0x100000000) {
      uStack_588 = param_3;
      FUN_1806dbf90(param_1,*(undefined4 *)(param_2 + 7),*(undefined4 *)(lVar6 + 0x38));
    }
    else {
      uVar7 = FUN_1805fb7b0(auStack_80,&UNK_180767458,*param_2);
      uStack_588 = FUN_180583260(&uStack_480,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_468) {
        func_0x000180745cac(CONCAT71(uStack_47f,uStack_480));
      }
      uStack_468 = 0xf;
      uStack_470 = 0;
      uStack_480 = 0;
      if (0xf < uStack_68) {
        func_0x000180745cac(auStack_80[0]);
      }
    }
    break;
  case 4:
    if ((*(uint *)(param_1[2] + 0x10) >> 2 & 1) == 0) {
      uVar7 = FUN_1805fb7b0(auStack_200,&UNK_1807674b8,param_2[1]);
      uStack_588 = FUN_180583260(&uStack_440,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_428) {
        func_0x000180745cac(CONCAT71(uStack_43f,uStack_440));
      }
      uStack_428 = 0xf;
      uStack_430 = 0;
      uStack_440 = 0;
      if (0xf < uStack_1e8) {
        func_0x000180745cac(auStack_200[0]);
      }
    }
    else {
      uStack_588 = param_3;
      FUN_1806dc040(param_1,*(undefined4 *)(param_2 + 7),*(undefined8 *)(param_1[2] + 0x38));
    }
    break;
  case 5:
    lVar6 = param_1[2];
    uVar2 = *(uint *)(lVar6 + 0x10);
    if ((uVar2 >> 4 & 1) == 0) {
      if ((uVar2 >> 2 & 1) == 0) {
        if ((uVar2 >> 3 & 1) == 0) {
          uVar7 = FUN_1805fb7b0(auStack_1a0,&UNK_180767518,param_2[1]);
          uStack_588 = FUN_180583260(&uStack_400,uVar7,&UNK_180765bd0);
          FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < uStack_3e8) {
            func_0x000180745cac(CONCAT71(uStack_3ff,uStack_400));
          }
          uStack_3e8 = 0xf;
          uStack_3f0 = 0;
          uStack_400 = 0;
          if (0xf < uStack_188) {
            func_0x000180745cac(auStack_1a0[0]);
          }
          break;
        }
        dStack_578 = (double)*(longlong *)(lVar6 + 0x40);
      }
      else {
        dStack_578 = (double)*(longlong *)(lVar6 + 0x38);
        if (*(longlong *)(lVar6 + 0x38) < 0) {
          dStack_578 = dStack_578 + _UNK_1807ee858;
        }
      }
    }
    else {
      dStack_578 = *(double *)(lVar6 + 0x48);
    }
    FUN_1806f65e0(param_3,*(undefined4 *)(param_2 + 7),dStack_578);
    break;
  case 6:
    lVar6 = param_1[2];
    uVar2 = *(uint *)(lVar6 + 0x10);
    if ((uVar2 >> 4 & 1) == 0) {
      if ((uVar2 >> 2 & 1) == 0) {
        if ((uVar2 >> 3 & 1) == 0) {
          uVar7 = FUN_1805fb7b0(auStack_1e0,&UNK_1807674f0,param_2[1]);
          uStack_588 = FUN_180583260(&uStack_280,uVar7,&UNK_180765bd0);
          FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < uStack_268) {
            func_0x000180745cac(CONCAT71(uStack_27f,uStack_280));
          }
          uStack_268 = 0xf;
          uStack_270 = 0;
          uStack_280 = 0;
          if (0xf < uStack_1c8) {
            func_0x000180745cac(auStack_1e0[0]);
          }
          break;
        }
        fVar13 = (float)*(longlong *)(lVar6 + 0x40);
      }
      else {
        fVar13 = (float)*(longlong *)(lVar6 + 0x38);
        if (*(longlong *)(lVar6 + 0x38) < 0) {
          fVar13 = fVar13 + _UNK_180762c00;
        }
      }
    }
    else {
      fVar13 = (float)*(double *)(lVar6 + 0x48);
    }
    dStack_578 = (double)CONCAT44(dStack_578._4_4_,fVar13);
    FUN_1806f6500(param_3,*(undefined4 *)(param_2 + 7),fVar13);
    break;
  case 7:
    if ((*(uint *)(param_1[2] + 0x10) >> 1 & 1) == 0) {
      uVar7 = FUN_1805fb7b0(auStack_160,&UNK_180767548,param_2[1]);
      uStack_588 = FUN_180583260(&uStack_240,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_228) {
        func_0x000180745cac(CONCAT71(uStack_23f,uStack_240));
      }
      uStack_228 = 0xf;
      uStack_230 = 0;
      uStack_240 = 0;
      if (0xf < uStack_148) {
        func_0x000180745cac(auStack_160[0]);
      }
    }
    else {
      plVar10 = *(longlong **)(param_1[2] + 0x30);
      uVar9 = plVar10[2];
      plVar8 = plVar10;
      if (0xf < (ulonglong)plVar10[3]) {
        plVar8 = (longlong *)*plVar10;
      }
      uVar12 = 4;
      if (uVar9 < 4) {
        uVar12 = uVar9;
      }
      uVar7 = 0;
      uVar3 = 0;
      uVar2 = uVar3;
      if (uVar12 != 0) {
        uVar2 = func_0x00018074660a(plVar8,&UNK_1807c90a8);
      }
      if (uVar2 == 0) {
        if (uVar9 < 4) {
          uVar2 = 0xffffffff;
        }
        else {
          uVar2 = (uint)(uVar9 != 4);
        }
      }
      if (uVar2 == 0) {
        uVar7 = 1;
      }
      else {
        if (0xf < (ulonglong)plVar10[3]) {
          plVar10 = (longlong *)*plVar10;
        }
        uVar12 = 5;
        if (uVar9 < 5) {
          uVar12 = uVar9;
        }
        if (uVar12 != 0) {
          uVar3 = func_0x00018074660a(plVar10,&UNK_1807c90a0);
        }
        if (uVar3 == 0) {
          if (uVar9 < 5) {
            uVar3 = 0xffffffff;
          }
          else {
            uVar3 = (uint)(uVar9 != 5);
          }
        }
        if (uVar3 != 0) {
          uVar7 = FUN_1805fb7b0(auStack_120,&UNK_180767578,param_2[1]);
          uStack_588 = FUN_180583260(&uStack_2a0,uVar7,&UNK_180765bd0);
          FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < uStack_288) {
            func_0x000180745cac(CONCAT71(uStack_29f,uStack_2a0));
          }
          uStack_288 = 0xf;
          uStack_290 = 0;
          uStack_2a0 = 0;
          if (0xf < uStack_108) {
            func_0x000180745cac(auStack_120[0]);
          }
          break;
        }
      }
      FUN_1806f68c0(param_3,*(undefined4 *)(param_2 + 7),uVar7);
    }
    break;
  case 8:
    if ((*(uint *)(param_1[2] + 0x10) >> 1 & 1) == 0) {
      uVar7 = FUN_1805fb7b0(auStack_e0,&UNK_1807675b0,param_2[1]);
      uStack_588 = FUN_180583260(&uStack_3a0,uVar7,&UNK_180765bd0);
      FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < uStack_388) {
        func_0x000180745cac(CONCAT71(uStack_39f,uStack_3a0));
      }
      uStack_388 = 0xf;
      uStack_390 = 0;
      uStack_3a0 = 0;
      if (0xf < uStack_c8) {
        func_0x000180745cac(auStack_e0[0]);
      }
    }
    else {
      plVar10 = (longlong *)param_2[0xe];
      dStack_578 = *(double *)(param_1[2] + 0x30);
      lVar6 = *(longlong *)(plVar10[2] + 0x10);
      lVar4 = FUN_1806e3830();
      dVar11 = dStack_578;
      if (lVar6 == lVar4) {
        lVar6 = FUN_1806d6170(plVar10,dStack_578);
      }
      else {
        uStack_548 = 0xf;
        uStack_550 = 0;
        uStack_560 = 0;
        FUN_180577f30(&uStack_560,plVar10[1],0,0xffffffffffffffff);
        uVar9 = uStack_550 - *(longlong *)(*plVar10 + 0x10);
        if (uStack_550 < uVar9) {
          FUN_180581f70(&uStack_560,uVar9 - uStack_550,0);
        }
        else {
          puVar5 = &uStack_560;
          if (0xf < uStack_548) {
            puVar5 = (undefined1 *)CONCAT71(uStack_55f,uStack_560);
          }
          uStack_550 = uVar9;
          puVar5[uVar9] = 0;
        }
        dVar11 = dStack_578;
        FUN_180581d00(&uStack_560,dStack_578,0,0xffffffffffffffff);
        FUN_1806d6070((undefined8 *)*param_1,&dStack_578,*(undefined8 *)*param_1,&uStack_560);
        lVar6 = 0;
        if ((dStack_578._0_4_ == 5) &&
           (lVar6 = lStack_570, *(longlong **)(lStack_570 + 0x18) != plVar10)) {
          uVar7 = FUN_1805fb7b0(&uStack_540,&UNK_180766598,plVar10[1]);
          uVar7 = FUN_180583260(&uStack_3e0,uVar7,&UNK_180766580);
          uVar7 = FUN_1806c0350(&uStack_320,uVar7,dVar11);
          uVar7 = FUN_180583260(&uStack_260,uVar7,&UNK_180767620);
          uVar7 = FUN_1806c0350(&uStack_360,uVar7,param_2[1]);
          uStack_588 = FUN_180583260(&uStack_2e0,uVar7,&UNK_1807675e8);
          FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < uStack_2c8) {
            func_0x000180745cac(CONCAT71(uStack_2df,uStack_2e0));
          }
          uStack_2c8 = 0xf;
          uStack_2d0 = 0;
          uStack_2e0 = 0;
          if (0xf < uStack_348) {
            func_0x000180745cac(CONCAT71(uStack_35f,uStack_360));
          }
          uStack_348 = 0xf;
          uStack_350 = 0;
          uStack_360 = 0;
          if (0xf < uStack_248) {
            func_0x000180745cac(CONCAT71(uStack_25f,uStack_260));
          }
          uStack_248 = 0xf;
          uStack_250 = 0;
          uStack_260 = 0;
          if (0xf < uStack_308) {
            func_0x000180745cac(CONCAT71(uStack_31f,uStack_320));
          }
          uStack_308 = 0xf;
          uStack_310 = 0;
          uStack_320 = 0;
          if (0xf < uStack_3c8) {
            func_0x000180745cac(CONCAT71(uStack_3df,uStack_3e0));
          }
          uStack_3c8 = 0xf;
          uStack_3d0 = 0;
          uStack_3e0 = 0;
          if (0xf < uStack_528) {
            func_0x000180745cac(CONCAT71(uStack_53f,uStack_540));
          }
          uStack_528 = 0xf;
          uStack_530 = 0;
          uStack_540 = 0;
          if (0xf < uStack_548) {
            func_0x000180745cac(CONCAT71(uStack_55f,uStack_560));
          }
          break;
        }
        if (0xf < uStack_548) {
          func_0x000180745cac(CONCAT71(uStack_55f,uStack_560));
        }
        uStack_548 = 0xf;
        uStack_550 = 0;
        uStack_560 = 0;
      }
      if (lVar6 == 0) {
        uVar7 = FUN_1805fb7b0(auStack_a0,&UNK_180766598,*(undefined8 *)(param_2[0xe] + 8));
        uVar7 = FUN_180583260(&uStack_460,uVar7,&UNK_180766580);
        uVar7 = FUN_1806c0350(&uStack_4a0,uVar7,dVar11);
        uVar7 = FUN_180583260(&uStack_4e0,uVar7,&UNK_180767620);
        uVar7 = FUN_1806c0350(&uStack_520,uVar7,param_2[1]);
        uStack_588 = FUN_180583260(&uStack_380,uVar7,&UNK_180765bd0);
        FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < uStack_368) {
          func_0x000180745cac(CONCAT71(uStack_37f,uStack_380));
        }
        uStack_368 = 0xf;
        uStack_370 = 0;
        uStack_380 = 0;
        if (0xf < uStack_508) {
          func_0x000180745cac(CONCAT71(uStack_51f,uStack_520));
        }
        uStack_508 = 0xf;
        uStack_510 = 0;
        uStack_520 = 0;
        if (0xf < uStack_4c8) {
          func_0x000180745cac(CONCAT71(uStack_4df,uStack_4e0));
        }
        uStack_4c8 = 0xf;
        uStack_4d0 = 0;
        uStack_4e0 = 0;
        if (0xf < uStack_488) {
          func_0x000180745cac(CONCAT71(uStack_49f,uStack_4a0));
        }
        uStack_488 = 0xf;
        uStack_490 = 0;
        uStack_4a0 = 0;
        if (0xf < uStack_448) {
          func_0x000180745cac(CONCAT71(uStack_45f,uStack_460));
        }
        uStack_448 = 0xf;
        uStack_450 = 0;
        uStack_460 = 0;
        if (0xf < uStack_88) {
          func_0x000180745cac(auStack_a0[0]);
        }
      }
      else {
        FUN_1806f68c0(param_3,*(undefined4 *)(param_2 + 7),(longlong)*(int *)(lVar6 + 0x10));
      }
    }
    break;
  case 9:
    if ((*(uint *)(param_1[2] + 0x10) >> 5 & 1) == 0) {
      uVar7 = FUN_1805fb7b0(auStack_60,&UNK_180767630,param_2[1]);
      uVar7 = FUN_180583260(&uStack_420,uVar7,&UNK_180765bd0);
      FUN_1806c9d30(param_1,uVar7);
      if (0xf < uStack_408) {
        func_0x000180745cac(CONCAT71(uStack_41f,uStack_420));
      }
      uStack_408 = 0xf;
      uStack_410 = 0;
      uStack_420 = 0;
      if (0xf < uStack_48) {
        func_0x000180745cac(auStack_60[0]);
      }
    }
    else {
      FUN_1806c8da0(param_3,*(undefined4 *)(param_2 + 7),*(undefined8 *)(param_1[2] + 0x50));
    }
    break;
  case 10:
    FUN_1806da830(param_1,param_2);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_5a8);
  return;
}

