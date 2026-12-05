
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800b56b0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined4 param_4,
                 undefined4 param_5)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  longlong *plVar4;
  double dVar5;
  char cVar6;
  int iVar7;
  BOOL BVar8;
  undefined8 uVar9;
  LPCWSTR pWVar10;
  LARGE_INTEGER LVar11;
  LARGE_INTEGER LVar12;
  undefined8 **ppuVar13;
  undefined8 *puVar14;
  INT_PTR IVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  char *pcVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  undefined8 *puVar21;
  int iVar22;
  longlong lVar23;
  HMODULE hModule;
  undefined4 uVar24;
  undefined4 uVar25;
  undefined1 auStack_3b8 [32];
  undefined8 **local_398;
  LARGE_INTEGER local_390;
  LARGE_INTEGER local_388;
  undefined8 *local_380;
  double local_378;
  undefined8 *local_368;
  undefined4 local_360 [2];
  undefined8 *local_358;
  HMODULE local_350;
  undefined8 *local_348;
  undefined8 *local_340;
  longlong *plStack_338;
  LARGE_INTEGER local_330;
  undefined8 **local_328;
  LARGE_INTEGER local_320;
  undefined8 **local_318;
  LARGE_INTEGER local_310;
  double local_308;
  double local_300;
  double local_2f8;
  double local_2f0;
  LARGE_INTEGER local_2e8;
  undefined8 *local_2e0;
  HMODULE local_2d8;
  LARGE_INTEGER local_2d0;
  LARGE_INTEGER local_2c8;
  LARGE_INTEGER local_2c0;
  LARGE_INTEGER local_2b8;
  LARGE_INTEGER local_2b0;
  undefined8 *local_2a8;
  longlong *plStack_2a0;
  undefined8 *local_298;
  longlong *plStack_290;
  longlong *local_280;
  undefined2 local_278 [8];
  undefined8 local_268;
  undefined8 local_260;
  undefined2 local_258 [8];
  undefined8 local_248;
  undefined8 local_240;
  undefined2 local_238 [8];
  undefined8 local_228;
  undefined8 local_220;
  undefined2 local_218 [8];
  undefined8 local_208;
  undefined8 local_200;
  undefined2 local_1f8 [8];
  undefined8 local_1e8;
  undefined8 local_1e0;
  undefined8 local_1d8;
  undefined8 *local_1d0;
  undefined8 *local_1c8;
  undefined1 local_1c0 [16];
  LARGE_INTEGER local_1b0 [3];
  ulonglong local_198;
  void *local_190 [2];
  longlong local_180;
  ulonglong local_178;
  undefined2 local_170;
  undefined6 uStack_16e;
  undefined8 local_160;
  ulonglong local_158;
  undefined1 local_150;
  undefined7 uStack_14f;
  undefined8 local_140;
  ulonglong local_138;
  undefined2 local_130;
  undefined6 uStack_12e;
  undefined8 local_120;
  ulonglong local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  undefined8 local_100;
  ulonglong local_f8;
  void *local_f0 [3];
  ulonglong local_d8;
  void *local_d0 [3];
  ulonglong local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  ulonglong local_70;
  
  local_1d8 = 0xfffffffffffffffe;
  local_70 = DAT_1802a6230 ^ (ulonglong)auStack_3b8;
  local_200 = 7;
  iVar22 = 0;
  local_208 = 0;
  local_218[0] = 0;
  local_368 = param_1;
  local_360[0] = param_4;
  local_348 = param_1;
  FUN_18003efa0(local_218,param_2,0,0xffffffffffffffff);
  FUN_1800dabb0(local_1b0,local_218,1);
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    LVar11.QuadPart = (LONGLONG)local_1b0;
    if (0xf < local_198) {
      LVar11 = local_1b0[0];
    }
    uVar9 = FUN_18001db50();
    local_390.s.LowPart = local_360[0];
    local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x1e);
    local_388 = LVar11;
    local_380 = param_3;
    FUN_180015b40(uVar9,2,"[%s@%d] Load module[%d, %s, %s] begin","CModuleLoader::Load");
    param_1 = local_368;
  }
  local_358 = (undefined8 *)0x0;
  local_340 = (undefined8 *)0x0;
  plStack_338 = (longlong *)0x0;
  local_318 = (undefined8 **)0x0;
  local_330.QuadPart = 0;
  local_2f0 = 0.0;
  local_308 = 0.0;
  hModule = (HMODULE)0x0;
  local_350 = (HMODULE)0x0;
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  FUN_1800c4050(&DAT_1802b3fe0,local_190,param_2);
  if (local_180 == 0) {
    iVar22 = -0x1ffffdfd;
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      LVar11.QuadPart = (LONGLONG)local_1b0;
      if (0xf < local_198) {
        LVar11 = local_1b0[0];
      }
      uVar9 = FUN_18001db50();
      local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x35);
      local_390 = LVar11;
      FUN_180015b40(uVar9,4,"[%s@%d] Can not find any library file that match module %s",
                    "CModuleLoader::Load");
    }
    if (7 < local_178) {
      operator_delete(local_190[0]);
    }
  }
  else {
    param_1 = param_1 + 7;
    local_1c8 = param_1;
    iVar7 = _Mtx_lock(param_1);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    local_300 = 0.0;
    BVar8 = QueryPerformanceFrequency(&local_2b0);
    if ((BVar8 == 0) || (BVar8 = QueryPerformanceCounter(&local_2d0), BVar8 == 0)) {
      uVar24 = SUB84(DAT_18023a738,0);
      uVar25 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
    }
    else {
      uVar24 = SUB84(DAT_18023a738,0);
      uVar25 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
      local_300 = ((double)local_2d0.QuadPart / (double)local_2b0.QuadPart) * DAT_18023a738;
    }
    LVar11.QuadPart = (LONGLONG)local_1b0;
    if (0xf < local_198) {
      LVar11 = local_1b0[0];
    }
    puVar16 = *(undefined8 **)local_368[5];
    while (puVar16 != (undefined8 *)local_368[5]) {
      pcVar18 = (char *)(puVar16 + 4);
      if (0xf < (ulonglong)puVar16[7]) {
        pcVar18 = *(char **)pcVar18;
      }
      lVar23 = LVar11.QuadPart - (longlong)pcVar18;
      do {
        cVar6 = *pcVar18;
        cVar3 = pcVar18[lVar23];
        if (cVar6 != cVar3) break;
        pcVar18 = pcVar18 + 1;
      } while (cVar3 != '\0');
      if (cVar6 == cVar3) {
        iVar22 = -0x1ffffff8;
        goto LAB_1800b5dcc;
      }
      if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
        puVar14 = (undefined8 *)puVar16[2];
        if (*(char *)((longlong)puVar14 + 0x19) == '\0') {
          cVar6 = *(char *)((longlong)*puVar14 + 0x19);
          puVar16 = puVar14;
          puVar14 = (undefined8 *)*puVar14;
          while (cVar6 == '\0') {
            cVar6 = *(char *)((longlong)*puVar14 + 0x19);
            puVar16 = puVar14;
            puVar14 = (undefined8 *)*puVar14;
          }
        }
        else {
          cVar6 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar21 = (undefined8 *)puVar16[1];
          puVar14 = puVar16;
          while ((puVar16 = puVar21, cVar6 == '\0' && (puVar14 == (undefined8 *)puVar16[2]))) {
            cVar6 = *(char *)((longlong)puVar16[1] + 0x19);
            puVar21 = (undefined8 *)puVar16[1];
            puVar14 = puVar16;
          }
        }
      }
    }
    LVar11.QuadPart = (LONGLONG)local_1b0;
    if (0xf < local_198) {
      LVar11 = local_1b0[0];
    }
    pWVar10 = (LPCWSTR)FUN_1800daac0(&local_130,LVar11.QuadPart,DAT_1802a66c4 == 1);
    if (7 < *(ulonglong *)(pWVar10 + 0xc)) {
      pWVar10 = *(LPCWSTR *)pWVar10;
    }
    hModule = GetModuleHandleW(pWVar10);
    if (7 < local_118) {
      operator_delete((void *)CONCAT62(uStack_12e,local_130));
    }
    local_118 = 7;
    local_120 = 0;
    local_130 = 0;
    local_350 = hModule;
    if (hModule == (HMODULE)0x0) {
      cVar6 = FUN_18001dbc0(1);
      if (cVar6 != '\0') {
        LVar11.QuadPart = (LONGLONG)local_1b0;
        if (0xf < local_198) {
          LVar11 = local_1b0[0];
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x43);
        local_390 = LVar11;
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Call Loadlibrary: %s","CModuleLoader::Load");
      }
      local_240 = 7;
      local_248 = 0;
      local_258[0] = 0;
      FUN_18003efa0(local_258,local_190,0,0xffffffffffffffff);
      puVar16 = (undefined8 *)FUN_1800dabb0(&local_110,local_258,1);
      if (0xf < (ulonglong)puVar16[3]) {
        puVar16 = (undefined8 *)*puVar16;
      }
      pWVar10 = (LPCWSTR)FUN_1800daac0(&local_170,puVar16,DAT_1802a66c4 == 1);
      if (7 < *(ulonglong *)(pWVar10 + 0xc)) {
        pWVar10 = *(LPCWSTR *)pWVar10;
      }
      hModule = LoadLibraryW(pWVar10);
      if (7 < local_158) {
        operator_delete((void *)CONCAT62(uStack_16e,local_170));
      }
      local_158 = 7;
      local_160 = 0;
      local_170 = 0;
      local_350 = hModule;
      if (0xf < local_f8) {
        operator_delete((void *)CONCAT71(uStack_10f,local_110));
      }
      local_f8 = 0xf;
      local_100 = 0;
      local_110 = 0;
      if (hModule == (HMODULE)0x0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          LVar11.QuadPart = FUN_1800f40d0(local_f0);
          local_220 = 7;
          local_228 = 0;
          local_238[0] = 0;
          FUN_18003efa0(local_238,local_190,0,0xffffffffffffffff);
          LVar12.QuadPart = FUN_1800dabb0(&local_150,local_238,1);
          if (0xf < (ulonglong)*(LARGE_INTEGER *)(LVar11.QuadPart + 0x18)) {
                    /* WARNING: Load size is inaccurate */
            LVar11.s = *LVar11.s;
          }
          if (0xf < (ulonglong)*(LARGE_INTEGER *)(LVar12.QuadPart + 0x18)) {
                    /* WARNING: Load size is inaccurate */
            LVar12.s = *LVar12.s;
          }
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = 0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x4a);
          local_390 = LVar12;
          local_388 = LVar11;
          FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Module path is: %s, sys error=%s",
                        "CModuleLoader::Load");
          if (0xf < local_138) {
            operator_delete((void *)CONCAT71(uStack_14f,local_150));
          }
          local_138 = 0xf;
          local_140 = 0;
          local_150 = 0;
          if (0xf < local_d8) {
            operator_delete(local_f0[0]);
          }
        }
        iVar22 = -0x1ffffff0;
      }
    }
LAB_1800b5dcc:
    puVar16 = (undefined8 *)0x0;
    local_2f8 = 0.0;
    BVar8 = QueryPerformanceFrequency(&local_2c8);
    if ((BVar8 != 0) && (BVar8 = QueryPerformanceCounter(&local_2c0), BVar8 != 0)) {
      local_2f8 = ((double)local_2c0.QuadPart / (double)local_2c8.QuadPart) *
                  (double)CONCAT44(uVar25,uVar24);
    }
    iVar7 = _Mtx_unlock(param_1);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    if (iVar22 == 0) {
      ppuVar13 = (undefined8 **)GetProcAddress(hModule,"CreateModule");
      local_328 = ppuVar13;
      local_318 = ppuVar13;
      if (ppuVar13 == (undefined8 **)0x0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          local_1e0 = 7;
          local_1e8 = 0;
          local_1f8[0] = 0;
          FUN_18003efa0(local_1f8,param_2,0,0xffffffffffffffff);
          LVar11.QuadPart = FUN_1800dabb0(local_b0,local_1f8,1);
          if (0xf < (ulonglong)*(LARGE_INTEGER *)(LVar11.QuadPart + 0x18)) {
                    /* WARNING: Load size is inaccurate */
            LVar11.s = *LVar11.s;
          }
          uVar9 = FUN_18001db50();
          local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x5c);
          local_390 = LVar11;
          FUN_180015b40(uVar9,4,"[%s@%d] Resolve \'CreateModule\' function failed from module %s",
                        "CModuleLoader::Load");
          local_d0[0] = local_b0[0];
          local_b8 = local_98;
joined_r0x0001800b600c:
          if (0xf < local_b8) {
            operator_delete(local_d0[0]);
          }
        }
      }
      else {
        LVar11 = (LARGE_INTEGER)GetProcAddress(hModule,"DestroyModule");
        local_330 = LVar11;
        local_320 = LVar11;
        if ((LARGE_INTEGER *)LVar11.QuadPart != (LARGE_INTEGER *)0x0) {
          puVar14 = operator_new(0x18);
          puVar16 = (undefined8 *)0x0;
          local_358 = puVar16;
          if (puVar14 != (undefined8 *)0x0) {
            *(undefined4 *)puVar14 = 0xffffffff;
            *(undefined8 *)((longlong)puVar14 + 4) = 0;
            puVar14[2] = 0;
            local_358 = puVar14;
          }
          *(undefined4 *)local_358 = local_360[0];
          *(undefined4 *)((longlong)local_358 + 4) = 0;
          *(undefined4 *)(local_358 + 1) = param_5;
          puVar14 = operator_new(0x40);
          if (puVar14 != (undefined8 *)0x0) {
            puVar14[7] = 7;
            puVar14[6] = 0;
            *(undefined2 *)(puVar14 + 4) = 0;
            *puVar14 = 0;
            puVar14[1] = 0;
            puVar14[2] = 0;
            puVar14[3] = 0;
            puVar16 = puVar14;
          }
          local_2a8 = (undefined8 *)0x0;
          plStack_2a0 = (longlong *)0x0;
          FUN_1800b7db0(&local_2a8,puVar16);
          puVar16 = local_2a8;
          plStack_338 = plStack_2a0;
          local_310.QuadPart = (LONGLONG)local_2a8;
          local_340 = local_2a8;
          *local_2a8 = hModule;
          local_2a8[2] = ppuVar13;
          ((LARGE_INTEGER *)(local_2a8 + 3))->QuadPart = (LONGLONG)LVar11;
          if (local_2a8 + 4 != param_2) {
            FUN_18003efa0(local_2a8 + 4,param_2,0,0xffffffffffffffff);
          }
          BVar8 = QueryPerformanceFrequency(&local_2b8);
          dVar5 = 0.0;
          if ((BVar8 != 0) && (BVar8 = QueryPerformanceCounter(&local_2e8), dVar5 = 0.0, BVar8 != 0)
             ) {
            dVar5 = ((double)local_2e8.QuadPart / (double)local_2b8.QuadPart) *
                    (double)CONCAT44(uVar25,uVar24);
          }
          local_2f0 = dVar5;
          IVar15 = (*(code *)ppuVar13)(local_358);
          puVar16[1] = IVar15;
          if (puVar16[1] != 0) {
            BVar8 = QueryPerformanceFrequency(&local_320);
            dVar5 = 0.0;
            if ((BVar8 != 0) &&
               (BVar8 = QueryPerformanceCounter(&local_310), dVar5 = 0.0, BVar8 != 0)) {
              dVar5 = ((double)local_310.QuadPart / (double)local_320.QuadPart) *
                      (double)CONCAT44(uVar25,uVar24);
            }
            *(undefined8 **)(puVar16[1] + 8) = local_358;
            local_308 = dVar5;
            goto LAB_1800b63c7;
          }
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar9 = FUN_18001db50();
            local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x8e);
            FUN_180015b40(uVar9,4,"[%s@%d] User implemented create module function return null",
                          "CModuleLoader::Load");
          }
          iVar22 = -0x1ffffce8;
          if (*(int *)((longlong)local_358 + 4) != 0) {
            iVar22 = *(int *)((longlong)local_358 + 4);
          }
          goto LAB_1800b5f22;
        }
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          local_260 = 7;
          local_268 = 0;
          local_278[0] = 0;
          FUN_18003efa0(local_278,param_2,0,0xffffffffffffffff);
          LVar11.QuadPart = FUN_1800dabb0(local_d0,local_278,1);
          if (0xf < (ulonglong)*(LARGE_INTEGER *)(LVar11.QuadPart + 0x18)) {
                    /* WARNING: Load size is inaccurate */
            LVar11.s = *LVar11.s;
          }
          uVar9 = FUN_18001db50();
          local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0x65);
          local_390 = LVar11;
          FUN_180015b40(uVar9,4,"[%s@%d] Resolve \'DestroyModule\' function failed from module %s",
                        "CModuleLoader::Load");
          goto joined_r0x0001800b600c;
        }
      }
      iVar22 = -0x1fffffef;
LAB_1800b5f22:
      puVar16 = local_368;
      if (7 < local_178) {
        operator_delete(local_190[0]);
        puVar16 = local_368;
      }
    }
    else {
      if (((iVar22 != -0x1ffffff0) && (iVar22 != -0x1ffffdfd)) && (iVar22 != -0x1ffffff8)) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_390.s.LowPart = iVar22;
          local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0xb1);
          FUN_180015b40(uVar9,4,"[%s@%d] Load Module Error,nErrCode=[%d]","CModuleLoader::Load");
        }
        goto LAB_1800b5f22;
      }
      puVar14 = operator_new(0x18);
      local_358 = puVar16;
      if (puVar14 != (undefined8 *)0x0) {
        *(undefined4 *)puVar14 = 0xffffffff;
        *(undefined8 *)((longlong)puVar14 + 4) = 0;
        puVar14[2] = 0;
        local_358 = puVar14;
      }
      *(undefined4 *)local_358 = local_360[0];
      *(undefined4 *)((longlong)local_358 + 4) = 0xe0000010;
      *(undefined4 *)(local_358 + 1) = param_5;
      puVar14 = operator_new(0x40);
      if (puVar14 != (undefined8 *)0x0) {
        puVar14[7] = 7;
        puVar14[6] = 0;
        *(undefined2 *)(puVar14 + 4) = 0;
        *puVar14 = 0;
        puVar14[1] = 0;
        puVar14[2] = 0;
        puVar14[3] = 0;
        puVar16 = puVar14;
      }
      local_298 = (undefined8 *)0x0;
      plStack_290 = (longlong *)0x0;
      FUN_1800b7db0(&local_298,puVar16);
      plStack_338 = plStack_290;
      local_340 = local_298;
      *local_298 = 0;
      local_298[2] = 0;
      local_298[3] = 0;
      if (local_298 + 4 != param_2) {
        FUN_18003efa0(local_298 + 4,param_2,0,0xffffffffffffffff);
      }
LAB_1800b63c7:
      puVar16 = local_368;
      local_350 = (HMODULE)(local_368 + 7);
      iVar7 = _Mtx_lock();
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
      puVar14 = (undefined8 *)puVar16[1];
      cVar6 = *(char *)((longlong)puVar14[1] + 0x19);
      puVar21 = puVar14;
      puVar20 = (undefined8 *)puVar14[1];
      while (cVar6 == '\0') {
        if ((undefined8 *)puVar20[4] < local_358) {
          puVar17 = (undefined8 *)puVar20[2];
          puVar20 = puVar21;
        }
        else {
          puVar17 = (undefined8 *)*puVar20;
        }
        puVar21 = puVar20;
        puVar20 = puVar17;
        cVar6 = *(char *)((longlong)puVar17 + 0x19);
      }
      if ((puVar21 == puVar14) || (local_358 < (undefined8 *)puVar21[4])) {
        local_328 = &local_358;
        local_398 = (undefined8 **)FUN_1800b4c40(puVar16 + 1,local_358,&local_328);
        FUN_180091f80(puVar16 + 1,&local_348,puVar21,local_398 + 4);
        puVar21 = local_348;
      }
      if (plStack_338 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_338 + 1) = (int)plStack_338[1] + 1;
        UNLOCK();
      }
      plVar4 = (longlong *)puVar21[6];
      puVar21[6] = plStack_338;
      puVar21[5] = local_340;
      local_280 = plVar4;
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        lVar23 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar23 == 1) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar7 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar7 == 1) {
            (**(code **)(*local_280 + 8))();
          }
        }
      }
      puVar14 = (undefined8 *)FUN_1800b7a50(puVar16 + 3,local_360);
      *puVar14 = local_358;
      if (DAT_1802b229e != '\0') {
        if ((DAT_1802b4158 & 1) == 0) {
          DAT_1802b4158 = DAT_1802b4158 | 1;
          FUN_1800e88e0();
          atexit(thunk_FUN_18008ef40);
        }
        local_390 = local_330;
        local_398 = local_318;
        FUN_1800fddd0(&DAT_1802b41d8,local_360[0],local_1b0,local_340[1]);
      }
      iVar7 = _Mtx_unlock(local_350);
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
      if (7 < local_178) {
        operator_delete(local_190[0]);
      }
    }
    if (hModule != (HMODULE)0x0) {
      puVar14 = puVar16 + 8;
      local_1d0 = puVar14;
      iVar7 = _Mtx_lock(puVar14);
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
      puVar21 = (undefined8 *)puVar16[9];
      cVar6 = *(char *)((longlong)puVar21[1] + 0x19);
      puVar20 = puVar21;
      puVar17 = (undefined8 *)puVar21[1];
      while (cVar6 == '\0') {
        if ((HMODULE)puVar17[4] < hModule) {
          puVar19 = (undefined8 *)puVar17[2];
          puVar17 = puVar20;
        }
        else {
          puVar19 = (undefined8 *)*puVar17;
        }
        puVar20 = puVar17;
        puVar17 = puVar19;
        cVar6 = *(char *)((longlong)puVar19 + 0x19);
      }
      if ((puVar20 == puVar21) || (hModule < (HMODULE)puVar20[4])) {
        local_2e0 = puVar21;
        ppuVar13 = &local_2e0;
      }
      else {
        local_368 = puVar20;
        ppuVar13 = &local_368;
      }
      if (*ppuVar13 == puVar21) {
        local_398 = (undefined8 **)CONCAT71(local_398._1_7_,DAT_1802b2210);
        local_2d8 = hModule;
        FUN_1800b7c60(puVar16 + 9,local_1c0,puVar20,&local_2d8);
      }
      iVar7 = _Mtx_unlock(puVar14);
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
    }
    if (((iVar22 == 0) || (iVar22 == -0x1ffffff0)) || (iVar22 == -0x1ffffff8)) {
      cVar6 = FUN_18001dbc0(2);
      if (cVar6 != '\0') {
        LVar11.QuadPart = (LONGLONG)local_1b0;
        if (0xf < local_198) {
          LVar11 = local_1b0[0];
        }
        dVar5 = local_308 - local_2f0;
        puVar16 = (undefined8 *)(local_2f8 - local_300);
        uVar9 = FUN_18001db50();
        local_390.s.LowPart = local_360[0];
        local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0xe3);
        local_388 = LVar11;
        local_380 = puVar16;
        local_378 = dVar5;
        FUN_180015b40(uVar9,2,
                      "[%s@%d] Add module[%d, %s] elapsed time, load library: %.3fms, create module: %.3fms"
                      ,"CModuleLoader::Load");
      }
      goto LAB_1800b6705;
    }
  }
  if (local_358 != (undefined8 *)0x0) {
    operator_delete(local_358);
  }
LAB_1800b6705:
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    puVar16 = (undefined8 *)FUN_18008f870(local_90,iVar22);
    if (0xf < (ulonglong)puVar16[3]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    LVar11.QuadPart = (LONGLONG)local_1b0;
    if (0xf < local_198) {
      LVar11 = local_1b0[0];
    }
    uVar9 = FUN_18001db50();
    local_390.s.LowPart = local_360[0];
    local_398 = (undefined8 **)CONCAT44(local_398._4_4_,0xe6);
    local_388 = LVar11;
    local_380 = puVar16;
    FUN_180015b40(uVar9,2,"[%s@%d] Load module[%d, %s] finish, error code=%s","CModuleLoader::Load")
    ;
    if (0xf < local_78) {
      operator_delete(local_90[0]);
    }
  }
  plVar4 = plStack_338;
  if (plStack_338 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_338 + 1;
    lVar23 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar23 == 1) {
      (**(code **)*plStack_338)(plStack_338);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar7 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar7 == 1) {
        (**(code **)(*plStack_338 + 8))();
      }
    }
  }
  if (0xf < local_198) {
    operator_delete((void *)local_1b0[0]);
  }
  return iVar22;
}

