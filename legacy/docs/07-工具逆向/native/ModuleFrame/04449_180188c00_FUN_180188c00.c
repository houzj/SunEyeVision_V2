
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_180188c00(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined1 uVar3;
  char cVar4;
  uint uVar5;
  uint uVar6;
  longlong lVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *_Buf1;
  ulonglong uVar11;
  undefined8 *_Buf1_00;
  double dVar12;
  size_t sVar13;
  float fVar14;
  undefined1 auStack_5a8 [32];
  undefined8 local_588;
  double local_578;
  longlong local_570;
  undefined8 local_568;
  undefined1 local_560;
  undefined7 uStack_55f;
  ulonglong local_550;
  ulonglong local_548;
  undefined1 local_540;
  undefined7 uStack_53f;
  undefined8 local_530;
  ulonglong local_528;
  undefined1 local_520;
  undefined7 uStack_51f;
  undefined8 local_510;
  ulonglong local_508;
  undefined1 local_500;
  undefined7 uStack_4ff;
  undefined8 local_4f0;
  ulonglong local_4e8;
  undefined1 local_4e0;
  undefined7 uStack_4df;
  undefined8 local_4d0;
  ulonglong local_4c8;
  undefined1 local_4c0;
  undefined7 uStack_4bf;
  undefined8 local_4b0;
  ulonglong local_4a8;
  undefined1 local_4a0;
  undefined7 uStack_49f;
  undefined8 local_490;
  ulonglong local_488;
  undefined1 local_480;
  undefined7 uStack_47f;
  undefined8 local_470;
  ulonglong local_468;
  undefined1 local_460;
  undefined7 uStack_45f;
  undefined8 local_450;
  ulonglong local_448;
  undefined1 local_440;
  undefined7 uStack_43f;
  undefined8 local_430;
  ulonglong local_428;
  undefined1 local_420;
  undefined7 uStack_41f;
  undefined8 local_410;
  ulonglong local_408;
  undefined1 local_400;
  undefined7 uStack_3ff;
  undefined8 local_3f0;
  ulonglong local_3e8;
  undefined1 local_3e0;
  undefined7 uStack_3df;
  undefined8 local_3d0;
  ulonglong local_3c8;
  undefined1 local_3c0;
  undefined7 uStack_3bf;
  undefined8 local_3b0;
  ulonglong local_3a8;
  undefined1 local_3a0;
  undefined7 uStack_39f;
  undefined8 local_390;
  ulonglong local_388;
  undefined1 local_380;
  undefined7 uStack_37f;
  undefined8 local_370;
  ulonglong local_368;
  undefined1 local_360;
  undefined7 uStack_35f;
  undefined8 local_350;
  ulonglong local_348;
  undefined1 local_340;
  undefined7 uStack_33f;
  undefined8 local_330;
  ulonglong local_328;
  undefined1 local_320;
  undefined7 uStack_31f;
  undefined8 local_310;
  ulonglong local_308;
  undefined1 local_300;
  undefined7 uStack_2ff;
  undefined8 local_2f0;
  ulonglong local_2e8;
  undefined1 local_2e0;
  undefined7 uStack_2df;
  undefined8 local_2d0;
  ulonglong local_2c8;
  undefined1 local_2c0;
  undefined7 uStack_2bf;
  undefined8 local_2b0;
  ulonglong local_2a8;
  undefined1 local_2a0;
  undefined7 uStack_29f;
  undefined8 local_290;
  ulonglong local_288;
  undefined1 local_280;
  undefined7 uStack_27f;
  undefined8 local_270;
  ulonglong local_268;
  undefined1 local_260;
  undefined7 uStack_25f;
  undefined8 local_250;
  ulonglong local_248;
  undefined1 local_240;
  undefined7 uStack_23f;
  undefined8 local_230;
  ulonglong local_228;
  void *local_220 [3];
  ulonglong local_208;
  void *local_200 [3];
  ulonglong local_1e8;
  void *local_1e0 [3];
  ulonglong local_1c8;
  void *local_1c0 [3];
  ulonglong local_1a8;
  void *local_1a0 [3];
  ulonglong local_188;
  void *local_180 [3];
  ulonglong local_168;
  void *local_160 [3];
  ulonglong local_148;
  void *local_140 [3];
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_568 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_5a8;
  local_588 = param_3;
  switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_2 + 0x3c) * 4) + -1) {
  case 0:
    lVar9 = param_1[2];
    if ((*(uint *)(lVar9 + 0x10) >> 2 & 1) == 0) {
      if ((*(uint *)(lVar9 + 0x10) >> 3 & 1) == 0) {
        uVar10 = FUN_18016e4c0(local_1c0,"Value must be integer for int32 option \"",param_2[1]);
        local_588 = FUN_18001f730(&local_340,uVar10,&DAT_18020ce60);
        FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < local_328) {
          operator_delete((void *)CONCAT71(uStack_33f,local_340));
        }
        local_328 = 0xf;
        local_330 = 0;
        local_340 = 0;
        if (local_1a8 < 0x10) {
          return 0;
        }
        operator_delete(local_1c0[0]);
        return 0;
      }
      if (*(longlong *)(lVar9 + 0x40) < -0x80000000) {
        uVar10 = FUN_18016e4c0(local_c0,"Value out of range for int32 option \"",param_2[1]);
        local_588 = FUN_18001f730(&local_500,uVar10,&DAT_18020ce60);
        FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < local_4e8) {
          operator_delete((void *)CONCAT71(uStack_4ff,local_500));
        }
        local_4e8 = 0xf;
        local_4f0 = 0;
        local_500 = 0;
        if (local_a8 < 0x10) {
          return 0;
        }
        operator_delete(local_c0[0]);
        return 0;
      }
      uVar1 = *(undefined4 *)(lVar9 + 0x40);
    }
    else {
      if (0x7fffffff < *(ulonglong *)(lVar9 + 0x38)) {
        uVar10 = FUN_18016e4c0(local_220,"Value out of range for int32 option \"",param_2[1]);
        local_588 = FUN_18001f730(&local_3c0,uVar10,&DAT_18020ce60);
        FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < local_3a8) {
          operator_delete((void *)CONCAT71(uStack_3bf,local_3c0));
        }
        local_3a8 = 0xf;
        local_3b0 = 0;
        local_3c0 = 0;
        if (local_208 < 0x10) {
          return 0;
        }
        operator_delete(local_220[0]);
        return 0;
      }
      uVar1 = *(undefined4 *)(lVar9 + 0x38);
    }
    FUN_180188a80(param_1,*(undefined4 *)(param_2 + 7),uVar1);
    break;
  case 1:
    lVar9 = param_1[2];
    if ((*(uint *)(lVar9 + 0x10) >> 2 & 1) == 0) {
      if ((*(uint *)(lVar9 + 0x10) >> 3 & 1) != 0) {
        FUN_180188b40(param_1,*(undefined4 *)(param_2 + 7),*(undefined8 *)(lVar9 + 0x40));
        return 1;
      }
      uVar10 = FUN_18016e4c0(local_180,"Value must be integer for int64 option \"",param_2[1]);
      local_588 = FUN_18001f730(&local_300,uVar10,&DAT_18020ce60);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_2e8) {
        operator_delete((void *)CONCAT71(uStack_2ff,local_300));
      }
      local_2e8 = 0xf;
      local_2f0 = 0;
      local_300 = 0;
      if (local_168 < 0x10) {
        return 0;
      }
      operator_delete(local_180[0]);
      return 0;
    }
    if (*(ulonglong *)(lVar9 + 0x38) < 0x8000000000000000) {
      FUN_180188b40(param_1,*(undefined4 *)(param_2 + 7));
      return 1;
    }
    uVar10 = FUN_18016e4c0(local_100,"Value out of range for int64 option \"",param_2[1]);
    local_588 = FUN_18001f730(&local_4c0,uVar10,&DAT_18020ce60);
    FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
    if (0xf < local_4a8) {
      operator_delete((void *)CONCAT71(uStack_4bf,local_4c0));
    }
    local_4a8 = 0xf;
    local_4b0 = 0;
    local_4c0 = 0;
    if (local_e8 < 0x10) {
      return 0;
    }
    operator_delete(local_100[0]);
    return 0;
  case 2:
    lVar9 = param_1[2];
    if ((*(uint *)(lVar9 + 0x10) >> 2 & 1) == 0) {
      uVar10 = FUN_18016e4c0(local_140,"Value must be non-negative integer for uint32 option \"",
                             param_2[1]);
      local_588 = FUN_18001f730(&local_2c0,uVar10,&DAT_18020ce60);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_2a8) {
        operator_delete((void *)CONCAT71(uStack_2bf,local_2c0));
      }
      local_2a8 = 0xf;
      local_2b0 = 0;
      local_2c0 = 0;
      if (local_128 < 0x10) {
        return 0;
      }
      operator_delete(local_140[0]);
      return 0;
    }
    if (*(ulonglong *)(lVar9 + 0x38) < 0x100000000) {
      FUN_180189cd0(param_1,*(undefined4 *)(param_2 + 7),*(undefined4 *)(lVar9 + 0x38));
      return 1;
    }
    uVar10 = FUN_18016e4c0(local_80,"Value out of range for uint32 option \"",*param_2);
    local_588 = FUN_18001f730(&local_480,uVar10,&DAT_18020ce60);
    FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
    if (0xf < local_468) {
      operator_delete((void *)CONCAT71(uStack_47f,local_480));
    }
    local_468 = 0xf;
    local_470 = 0;
    local_480 = 0;
    if (local_68 < 0x10) {
      return 0;
    }
    operator_delete(local_80[0]);
    return 0;
  case 3:
    if ((*(uint *)(param_1[2] + 0x10) >> 2 & 1) != 0) {
      FUN_180189d80(param_1,*(undefined4 *)(param_2 + 7),*(undefined8 *)(param_1[2] + 0x38));
      return 1;
    }
    uVar10 = FUN_18016e4c0(local_200,"Value must be non-negative integer for uint64 option \"",
                           param_2[1]);
    local_588 = FUN_18001f730(&local_440,uVar10,&DAT_18020ce60);
    FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
    if (0xf < local_428) {
      operator_delete((void *)CONCAT71(uStack_43f,local_440));
    }
    local_428 = 0xf;
    local_430 = 0;
    local_440 = 0;
    if (local_1e8 < 0x10) {
      return 0;
    }
    operator_delete(local_200[0]);
    return 0;
  case 4:
    lVar9 = param_1[2];
    uVar5 = *(uint *)(lVar9 + 0x10);
    if ((uVar5 >> 4 & 1) == 0) {
      if ((uVar5 >> 2 & 1) == 0) {
        if ((uVar5 >> 3 & 1) == 0) {
          uVar10 = FUN_18016e4c0(local_1a0,"Value must be number for double option \"",param_2[1]);
          local_588 = FUN_18001f730(&local_400,uVar10,&DAT_18020ce60);
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < local_3e8) {
            operator_delete((void *)CONCAT71(uStack_3ff,local_400));
          }
          local_3e8 = 0xf;
          local_3f0 = 0;
          local_400 = 0;
          if (local_188 < 0x10) {
            return 0;
          }
          operator_delete(local_1a0[0]);
          return 0;
        }
        local_578 = (double)*(longlong *)(lVar9 + 0x40);
      }
      else {
        local_578 = (double)*(longlong *)(lVar9 + 0x38);
        if (*(longlong *)(lVar9 + 0x38) < 0) {
          local_578 = local_578 + DAT_18023a758;
        }
      }
    }
    else {
      local_578 = *(double *)(lVar9 + 0x48);
    }
    FUN_1801a4d30(param_3,*(undefined4 *)(param_2 + 7),local_578);
    break;
  case 5:
    lVar9 = param_1[2];
    uVar5 = *(uint *)(lVar9 + 0x10);
    if ((uVar5 >> 4 & 1) == 0) {
      if ((uVar5 >> 2 & 1) == 0) {
        if ((uVar5 >> 3 & 1) == 0) {
          uVar10 = FUN_18016e4c0(local_1e0,"Value must be number for float option \"",param_2[1]);
          local_588 = FUN_18001f730(&local_280,uVar10,&DAT_18020ce60);
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < local_268) {
            operator_delete((void *)CONCAT71(uStack_27f,local_280));
          }
          local_268 = 0xf;
          local_270 = 0;
          local_280 = 0;
          if (local_1c8 < 0x10) {
            return 0;
          }
          operator_delete(local_1e0[0]);
          return 0;
        }
        fVar14 = (float)*(longlong *)(lVar9 + 0x40);
      }
      else {
        fVar14 = (float)*(longlong *)(lVar9 + 0x38);
        if (*(longlong *)(lVar9 + 0x38) < 0) {
          fVar14 = fVar14 + DAT_18023a760;
        }
      }
    }
    else {
      fVar14 = (float)*(double *)(lVar9 + 0x48);
    }
    local_578 = (double)CONCAT44(local_578._4_4_,fVar14);
    FUN_1801a4c50(param_3,*(undefined4 *)(param_2 + 7),fVar14);
    break;
  case 6:
    if ((*(uint *)(param_1[2] + 0x10) >> 1 & 1) == 0) {
      uVar10 = FUN_18016e4c0(local_160,"Value must be identifier for boolean option \"",param_2[1]);
      local_588 = FUN_18001f730(&local_240,uVar10,&DAT_18020ce60);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_228) {
        operator_delete((void *)CONCAT71(uStack_23f,local_240));
      }
      local_228 = 0xf;
      local_230 = 0;
      local_240 = 0;
      if (local_148 < 0x10) {
        return 0;
      }
      operator_delete(local_160[0]);
      return 0;
    }
    _Buf1_00 = *(undefined8 **)(param_1[2] + 0x30);
    uVar11 = _Buf1_00[2];
    _Buf1 = _Buf1_00;
    if (0xf < (ulonglong)_Buf1_00[3]) {
      _Buf1 = (undefined8 *)*_Buf1_00;
    }
    sVar13 = 4;
    if (uVar11 < 4) {
      sVar13 = uVar11;
    }
    uVar10 = 0;
    uVar6 = 0;
    uVar5 = uVar6;
    if (sVar13 != 0) {
      uVar5 = memcmp(_Buf1,&DAT_18021cf30,sVar13);
    }
    if (uVar5 == 0) {
      if (uVar11 < 4) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uVar11 != 4);
      }
    }
    if (uVar5 == 0) {
      uVar10 = 1;
    }
    else {
      if (0xf < (ulonglong)_Buf1_00[3]) {
        _Buf1_00 = (undefined8 *)*_Buf1_00;
      }
      sVar13 = 5;
      if (uVar11 < 5) {
        sVar13 = uVar11;
      }
      if (sVar13 != 0) {
        uVar6 = memcmp(_Buf1_00,"false",sVar13);
      }
      if (uVar6 == 0) {
        if (uVar11 < 5) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar11 != 5);
        }
      }
      if (uVar6 != 0) {
        uVar10 = FUN_18016e4c0(local_120,"Value must be \"true\" or \"false\" for boolean option \""
                               ,param_2[1]);
        local_588 = FUN_18001f730(&local_2a0,uVar10,&DAT_18020ce60);
        FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
        if (0xf < local_288) {
          operator_delete((void *)CONCAT71(uStack_29f,local_2a0));
        }
        local_288 = 0xf;
        local_290 = 0;
        local_2a0 = 0;
        if (local_108 < 0x10) {
          return 0;
        }
        operator_delete(local_120[0]);
        return 0;
      }
    }
    FUN_1801a5010(param_3,*(undefined4 *)(param_2 + 7),uVar10);
    return 1;
  case 7:
    if ((*(uint *)(param_1[2] + 0x10) >> 1 & 1) == 0) {
      uVar10 = FUN_18016e4c0(local_e0,"Value must be identifier for enum-valued option \"",
                             param_2[1]);
      local_588 = FUN_18001f730(&local_3a0,uVar10,&DAT_18020ce60);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_388) {
        operator_delete((void *)CONCAT71(uStack_39f,local_3a0));
      }
      local_388 = 0xf;
      local_390 = 0;
      local_3a0 = 0;
      if (0xf < local_c8) {
        operator_delete(local_e0[0]);
        return 0;
      }
    }
    else {
      plVar2 = (longlong *)param_2[0xe];
      local_578 = *(double *)(param_1[2] + 0x30);
      lVar9 = *(longlong *)(plVar2[2] + 0x10);
      lVar7 = FUN_180191c90();
      dVar12 = local_578;
      if (lVar9 == lVar7) {
        lVar9 = FUN_180183eb0(plVar2,local_578);
      }
      else {
        local_548 = 0xf;
        local_550 = 0;
        local_560 = 0;
        FUN_180006470(&local_560,plVar2[1],0,0xffffffffffffffff);
        uVar11 = local_550 - *(longlong *)(*plVar2 + 0x10);
        if (local_550 < uVar11) {
          FUN_18003b480(&local_560,uVar11 - local_550,0);
        }
        else {
          puVar8 = &local_560;
          if (0xf < local_548) {
            puVar8 = (undefined1 *)CONCAT71(uStack_55f,local_560);
          }
          local_550 = uVar11;
          puVar8[uVar11] = 0;
        }
        dVar12 = local_578;
        FUN_18001f7a0(&local_560,local_578,0,0xffffffffffffffff);
        FUN_180183db0((undefined8 *)*param_1,&local_578,*(undefined8 *)*param_1,&local_560);
        lVar9 = 0;
        if ((local_578._0_4_ == 5) &&
           (lVar9 = local_570, *(longlong **)(local_570 + 0x18) != plVar2)) {
          uVar10 = FUN_18016e4c0(&local_540,"Enum type \"",plVar2[1]);
          uVar10 = FUN_18001f730(&local_3e0,uVar10,"\" has no value named \"");
          uVar10 = FUN_18016e480(&local_320,uVar10,dVar12);
          uVar10 = FUN_18001f730(&local_260,uVar10,"\" for option \"");
          uVar10 = FUN_18016e480(&local_360,uVar10,param_2[1]);
          local_588 = FUN_18001f730(&local_2e0,uVar10,
                                    "\". This appears to be a value from a sibling type.");
          FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
          if (0xf < local_2c8) {
            operator_delete((void *)CONCAT71(uStack_2df,local_2e0));
          }
          local_2c8 = 0xf;
          local_2d0 = 0;
          local_2e0 = 0;
          if (0xf < local_348) {
            operator_delete((void *)CONCAT71(uStack_35f,local_360));
          }
          local_348 = 0xf;
          local_350 = 0;
          local_360 = 0;
          if (0xf < local_248) {
            operator_delete((void *)CONCAT71(uStack_25f,local_260));
          }
          local_248 = 0xf;
          local_250 = 0;
          local_260 = 0;
          if (0xf < local_308) {
            operator_delete((void *)CONCAT71(uStack_31f,local_320));
          }
          local_308 = 0xf;
          local_310 = 0;
          local_320 = 0;
          if (0xf < local_3c8) {
            operator_delete((void *)CONCAT71(uStack_3df,local_3e0));
          }
          local_3c8 = 0xf;
          local_3d0 = 0;
          local_3e0 = 0;
          if (0xf < local_528) {
            operator_delete((void *)CONCAT71(uStack_53f,local_540));
          }
          local_528 = 0xf;
          local_530 = 0;
          local_540 = 0;
          if (local_548 < 0x10) {
            return 0;
          }
          operator_delete((void *)CONCAT71(uStack_55f,local_560));
          return 0;
        }
        if (0xf < local_548) {
          operator_delete((void *)CONCAT71(uStack_55f,local_560));
        }
        local_548 = 0xf;
        local_550 = 0;
        local_560 = 0;
      }
      if (lVar9 != 0) {
        FUN_1801a5010(param_3,*(undefined4 *)(param_2 + 7),(longlong)*(int *)(lVar9 + 0x10));
        return 1;
      }
      uVar10 = FUN_18016e4c0(local_a0,"Enum type \"",*(undefined8 *)(param_2[0xe] + 8));
      uVar10 = FUN_18001f730(&local_460,uVar10,"\" has no value named \"");
      uVar10 = FUN_18016e480(&local_4a0,uVar10,dVar12);
      uVar10 = FUN_18001f730(&local_4e0,uVar10,"\" for option \"");
      uVar10 = FUN_18016e480(&local_520,uVar10,param_2[1]);
      local_588 = FUN_18001f730(&local_380,uVar10,&DAT_18020ce60);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_368) {
        operator_delete((void *)CONCAT71(uStack_37f,local_380));
      }
      local_368 = 0xf;
      local_370 = 0;
      local_380 = 0;
      if (0xf < local_508) {
        operator_delete((void *)CONCAT71(uStack_51f,local_520));
      }
      local_508 = 0xf;
      local_510 = 0;
      local_520 = 0;
      if (0xf < local_4c8) {
        operator_delete((void *)CONCAT71(uStack_4df,local_4e0));
      }
      local_4c8 = 0xf;
      local_4d0 = 0;
      local_4e0 = 0;
      if (0xf < local_488) {
        operator_delete((void *)CONCAT71(uStack_49f,local_4a0));
      }
      local_488 = 0xf;
      local_490 = 0;
      local_4a0 = 0;
      if (0xf < local_448) {
        operator_delete((void *)CONCAT71(uStack_45f,local_460));
      }
      local_448 = 0xf;
      local_450 = 0;
      local_460 = 0;
      if (0xf < local_88) {
        operator_delete(local_a0[0]);
        return 0;
      }
    }
    return 0;
  case 8:
    if ((*(uint *)(param_1[2] + 0x10) >> 5 & 1) == 0) {
      uVar10 = FUN_18016e4c0(local_60,"Value must be quoted string for string option \"",param_2[1])
      ;
      uVar10 = FUN_18001f730(&local_420,uVar10,&DAT_18020ce60);
      uVar3 = FUN_180177a70(param_1,uVar10);
      if (0xf < local_408) {
        operator_delete((void *)CONCAT71(uStack_41f,local_420));
      }
      local_408 = 0xf;
      local_410 = 0;
      local_420 = 0;
      if (0xf < local_48) {
        operator_delete(local_60[0]);
        return uVar3;
      }
      return uVar3;
    }
    FUN_180176ae0(param_3,*(undefined4 *)(param_2 + 7),*(undefined8 *)(param_1[2] + 0x50));
    break;
  case 9:
    cVar4 = FUN_180188570(param_1,param_2);
    if (cVar4 == '\0') {
      return 0;
    }
  }
  return 1;
}

