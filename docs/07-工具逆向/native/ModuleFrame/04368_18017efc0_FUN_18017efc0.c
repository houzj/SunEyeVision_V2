
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180180205) */
/* WARNING: Removing unreachable block (ram,0x00018018020a) */
/* WARNING: Removing unreachable block (ram,0x000180180210) */
/* WARNING: Removing unreachable block (ram,0x000180180219) */
/* WARNING: Removing unreachable block (ram,0x00018018023e) */
/* WARNING: Removing unreachable block (ram,0x000180180248) */
/* WARNING: Removing unreachable block (ram,0x00018018024e) */
/* WARNING: Removing unreachable block (ram,0x00018018025b) */
/* WARNING: Removing unreachable block (ram,0x000180180223) */
/* WARNING: Removing unreachable block (ram,0x000180180230) */
/* WARNING: Removing unreachable block (ram,0x00018018023c) */
/* WARNING: Removing unreachable block (ram,0x00018018025e) */

void FUN_18017efc0(undefined8 *param_1,int param_2,longlong param_3,undefined1 **param_4,
                  char param_5)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  char *pcVar12;
  int iVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  uint uVar16;
  undefined8 *puVar17;
  undefined1 **ppuVar18;
  undefined1 **ppuVar19;
  ulonglong uVar20;
  undefined8 *puVar21;
  undefined1 auStack_3a8 [32];
  undefined1 **local_388;
  undefined8 *local_380;
  undefined8 *local_378;
  undefined8 *local_370;
  undefined1 **local_368;
  undefined1 **local_360;
  undefined1 **local_358;
  undefined8 **local_350;
  int local_348;
  longlong local_340;
  undefined8 *local_338;
  undefined8 local_330;
  undefined1 **local_328;
  undefined8 *local_320;
  undefined8 local_318;
  undefined8 local_310;
  undefined1 local_308;
  undefined7 uStack_307;
  undefined8 local_2f8;
  ulonglong local_2f0;
  undefined1 *local_2e8;
  undefined4 local_2e0;
  undefined1 local_2dc [12];
  ulonglong local_2d0;
  undefined1 *local_2b8;
  undefined4 local_2b0;
  undefined1 local_2ac [36];
  undefined8 local_288;
  undefined4 local_280;
  undefined1 *local_258;
  undefined4 local_250;
  undefined8 local_228;
  undefined4 local_220;
  undefined1 *local_1f8;
  undefined4 local_1f0;
  undefined8 local_1c8;
  undefined4 local_1c0;
  undefined1 *local_198;
  undefined4 local_190;
  undefined8 local_168;
  undefined4 local_160;
  undefined1 *local_138;
  undefined4 local_130;
  char local_108 [8];
  undefined1 local_100 [16];
  undefined1 local_f0;
  undefined7 uStack_ef;
  undefined8 local_e0;
  ulonglong local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  longlong local_c0;
  ulonglong local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  undefined8 uStack_a0;
  undefined2 local_98;
  char local_96;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined8 *local_68;
  undefined4 local_60;
  ulonglong local_38;
  
  local_310 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_3a8;
  if (*(char *)(param_1[4] + 0x4b) != '\0') {
    return;
  }
  local_2f0 = 0xf;
  local_2f8 = 0;
  local_308 = 0;
  local_340 = param_3;
  local_328 = param_4;
  local_320 = param_1;
  FUN_18003b590(&local_308,(longlong)(param_2 * 2),0x20);
  local_d8 = 0xf;
  local_e0 = 0;
  local_f0 = 0;
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  local_b0 = (undefined8 *)0x0;
  local_a8 = (undefined8 *)0x0;
  uStack_a0 = 0;
  local_98 = *(undefined2 *)local_328;
  local_96 = *(char *)((longlong)local_328 + 2);
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  local_348 = param_2 + 1;
  FUN_180006470(&local_90,&local_308,0);
  if (*(char *)local_328 != '\0') {
    cVar3 = FUN_180184c10(param_1,local_100);
    local_108[0] = '\x01';
    if (cVar3 != '\0') goto LAB_18017f0f3;
  }
  local_108[0] = '\0';
LAB_18017f0f3:
  FUN_1801771c0(local_108,param_3);
  if (param_5 != '\0') {
    plVar1 = (longlong *)*param_1;
    local_1f8 = (undefined1 *)plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      local_1f8 = (undefined1 *)*plVar1;
    }
    local_1f0 = (undefined4)plVar1[2];
    local_198 = &local_308;
    if (0xf < local_2f0) {
      local_198 = (undefined1 *)CONCAT71(uStack_307,local_308);
    }
    local_190 = (undefined4)local_2f8;
    local_2b8 = (undefined1 *)0x0;
    local_2b0 = 0xffffffff;
    local_2e8 = (undefined1 *)0x0;
    local_2e0 = 0xffffffff;
    local_138 = (undefined1 *)0x0;
    local_130 = 0xffffffff;
    local_228 = 0;
    local_220 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_1c8 = 0;
    local_1c0 = 0xffffffff;
    local_288 = 0;
    local_280 = 0xffffffff;
    local_258 = (undefined1 *)0x0;
    local_250 = 0xffffffff;
    local_350 = (undefined8 **)&local_2b8;
    local_358 = &local_2e8;
    local_360 = &local_138;
    local_368 = (undefined1 **)&local_228;
    local_370 = &local_168;
    local_378 = &local_1c8;
    local_380 = &local_288;
    local_388 = &local_258;
    FUN_1801d9bd0(param_3,"$0message $1",&local_198);
  }
  FUN_18001f5e0(param_3,&DAT_18020cad8,3);
  FUN_180184320(param_2 + 1,param_1[4],param_3);
  local_338 = (undefined8 *)0x0;
  local_330 = 0;
  local_338 = (undefined8 *)FUN_18018c490(&local_338);
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      if (*(int *)(uVar14 + 0x3c + param_1[6]) == 10) {
        local_318 = *(undefined8 *)(uVar14 + 0x68 + param_1[6]);
        local_388 = (undefined1 **)CONCAT71(local_388._1_7_,DAT_1802b1584);
        FUN_1801742c0(&local_338,&local_2e8,0);
      }
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 0x90;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)((longlong)param_1 + 0x2c));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)(param_1 + 0xf)) {
    do {
      if (*(int *)(uVar14 + 0x3c + param_1[0x10]) == 10) {
        local_318 = *(undefined8 *)(uVar14 + 0x68 + param_1[0x10]);
        local_388 = (undefined1 **)CONCAT71(local_388._1_7_,DAT_1802b1584);
        FUN_1801742c0(&local_338,&local_2e8,0);
      }
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 0x90;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)(param_1 + 0xf));
  }
  lVar9 = local_340;
  iVar13 = 0;
  puVar21 = local_338;
  if (0 < *(int *)(param_1 + 9)) {
    do {
      uVar20 = (longlong)iVar13 * 0xa8 + param_1[10];
      puVar6 = (undefined8 *)puVar21[1];
      cVar3 = *(char *)((longlong)puVar6 + 0x19);
      puVar8 = puVar6;
      puVar5 = puVar21;
      puVar17 = puVar21;
      while (puVar4 = puVar8, cVar3 == '\0') {
        if ((ulonglong)puVar4[4] < uVar20) {
          puVar8 = (undefined8 *)puVar4[2];
          puVar4 = puVar5;
        }
        else {
          if ((*(char *)((longlong)puVar17 + 0x19) != '\0') && (uVar20 < (ulonglong)puVar4[4])) {
            puVar17 = puVar4;
          }
          puVar8 = (undefined8 *)*puVar4;
        }
        cVar3 = *(char *)((longlong)puVar8 + 0x19);
        puVar5 = puVar4;
      }
      lVar11 = 0;
      if (*(char *)((longlong)puVar17 + 0x19) == '\0') {
        puVar6 = (undefined8 *)*puVar17;
      }
      cVar3 = *(char *)((longlong)puVar6 + 0x19);
      while (cVar3 == '\0') {
        if (uVar20 < (ulonglong)puVar6[4]) {
          puVar8 = (undefined8 *)*puVar6;
          puVar17 = puVar6;
        }
        else {
          puVar8 = (undefined8 *)puVar6[2];
        }
        puVar6 = puVar8;
        cVar3 = *(char *)((longlong)puVar8 + 0x19);
      }
      if (puVar5 == puVar17) {
LAB_18017f428:
        local_388 = (undefined1 **)CONCAT71(local_388._1_7_,1);
        FUN_18017efc0(uVar20,local_348,lVar9);
        puVar21 = local_338;
      }
      else {
        do {
          lVar11 = lVar11 + 1;
          if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
            puVar6 = (undefined8 *)puVar5[2];
            if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
              cVar3 = *(char *)((longlong)*puVar6 + 0x19);
              puVar5 = puVar6;
              puVar6 = (undefined8 *)*puVar6;
              while (cVar3 == '\0') {
                cVar3 = *(char *)((longlong)*puVar6 + 0x19);
                puVar5 = puVar6;
                puVar6 = (undefined8 *)*puVar6;
              }
            }
            else {
              cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
              puVar8 = (undefined8 *)puVar5[1];
              puVar6 = puVar5;
              while ((puVar5 = puVar8, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
                cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
                puVar8 = (undefined8 *)puVar5[1];
                puVar6 = puVar5;
              }
            }
          }
        } while (puVar5 != puVar17);
        if (lVar11 == 0) goto LAB_18017f428;
      }
      iVar13 = iVar13 + 1;
    } while (iVar13 < *(int *)(param_1 + 9));
  }
  iVar13 = 0;
  if (0 < *(int *)(param_1 + 0xb)) {
    do {
      FUN_1801803a0((longlong)iVar13 * 0x38 + param_1[0xc],local_348,lVar9);
      iVar13 = iVar13 + 1;
    } while (iVar13 < *(int *)(param_1 + 0xb));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      lVar9 = param_1[6];
      lVar11 = *(longlong *)(uVar20 + 0x58 + lVar9);
      iVar13 = (int)uVar14;
      if (lVar11 == 0) {
        local_388 = local_328;
        FUN_180180d30((longlong)iVar13 * 0x90 + lVar9,local_348,0);
      }
      else if (**(longlong **)(lVar11 + 0x20) == (longlong)iVar13 * 0x90 + lVar9) {
        FUN_180181630(lVar11,local_348,local_340);
      }
      uVar14 = (ulonglong)(iVar13 + 1U);
      uVar20 = uVar20 + 0x90;
    } while ((int)(iVar13 + 1U) < *(int *)((longlong)param_1 + 0x2c));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)(param_1 + 0xd)) {
    do {
      local_2e8 = (undefined1 *)FUN_1801af530(*(int *)(uVar14 + 4 + param_1[0xe]) + -1,local_2dc);
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (local_2e8[lVar9] != '\0');
      local_2e0 = (undefined4)lVar9;
      local_2b8 = (undefined1 *)FUN_1801af530(*(undefined4 *)(uVar14 + param_1[0xe]),local_2ac);
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (local_2b8[lVar9] != '\0');
      local_2b0 = (undefined4)lVar9;
      local_138 = &local_308;
      if (0xf < local_2f0) {
        local_138 = (undefined1 *)CONCAT71(uStack_307,local_308);
      }
      local_130 = (undefined4)local_2f8;
      local_198 = (undefined1 *)0x0;
      local_190 = 0xffffffff;
      local_1f8 = (undefined1 *)0x0;
      local_1f0 = 0xffffffff;
      local_258 = (undefined1 *)0x0;
      local_250 = 0xffffffff;
      local_288 = 0;
      local_280 = 0xffffffff;
      local_1c8 = 0;
      local_1c0 = 0xffffffff;
      local_168 = 0;
      local_160 = 0xffffffff;
      local_228 = 0;
      local_220 = 0xffffffff;
      local_350 = (undefined8 **)&local_198;
      local_358 = &local_1f8;
      local_360 = &local_258;
      local_368 = (undefined1 **)&local_288;
      local_370 = &local_1c8;
      local_378 = &local_168;
      local_380 = &local_228;
      local_388 = &local_2e8;
      FUN_1801d9bd0(local_340,"$0  extensions $1 to $2;\n",&local_138);
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 8;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)(param_1 + 0xd));
  }
  uVar15 = 0;
  uVar20 = uVar15;
  uVar14 = uVar15;
  if (0 < *(int *)(local_320 + 0xf)) {
    do {
      iVar13 = (int)uVar15;
      if (*(ulonglong *)(uVar14 + 0x50 + local_320[0x10]) != uVar20) {
        if (0 < iVar13) {
          local_2e8 = &local_308;
          if (0xf < local_2f0) {
            local_2e8 = (undefined1 *)CONCAT71(uStack_307,local_308);
          }
          local_2e0 = (undefined4)local_2f8;
          local_198 = (undefined1 *)0x0;
          local_190 = 0xffffffff;
          local_1f8 = (undefined1 *)0x0;
          local_1f0 = 0xffffffff;
          local_258 = (undefined1 *)0x0;
          local_250 = 0xffffffff;
          local_288 = 0;
          local_280 = 0xffffffff;
          local_1c8 = 0;
          local_1c0 = 0xffffffff;
          local_168 = 0;
          local_160 = 0xffffffff;
          local_228 = 0;
          local_220 = 0xffffffff;
          local_138 = (undefined1 *)0x0;
          local_130 = 0xffffffff;
          local_2b8 = (undefined1 *)0x0;
          local_2b0 = 0xffffffff;
          local_350 = (undefined8 **)&local_198;
          local_358 = &local_1f8;
          local_360 = &local_258;
          local_368 = (undefined1 **)&local_288;
          local_370 = &local_1c8;
          local_378 = &local_168;
          local_380 = &local_228;
          local_388 = &local_138;
          FUN_1801d9bd0(local_340,"$0  }\n",&local_2e8);
        }
        uVar20 = *(ulonglong *)(uVar14 + 0x50 + local_320[0x10]);
        plVar1 = *(longlong **)(uVar20 + 8);
        local_2b8 = (undefined1 *)plVar1;
        if (0xf < (ulonglong)plVar1[3]) {
          local_2b8 = (undefined1 *)*plVar1;
        }
        local_2b0 = (undefined4)plVar1[2];
        local_2e8 = &local_308;
        if (0xf < local_2f0) {
          local_2e8 = (undefined1 *)CONCAT71(uStack_307,local_308);
        }
        local_2e0 = (undefined4)local_2f8;
        local_198 = (undefined1 *)0x0;
        local_190 = 0xffffffff;
        local_1f8 = (undefined1 *)0x0;
        local_1f0 = 0xffffffff;
        local_258 = (undefined1 *)0x0;
        local_250 = 0xffffffff;
        local_288 = 0;
        local_280 = 0xffffffff;
        local_1c8 = 0;
        local_1c0 = 0xffffffff;
        local_168 = 0;
        local_160 = 0xffffffff;
        local_228 = 0;
        local_220 = 0xffffffff;
        local_138 = (undefined1 *)0x0;
        local_130 = 0xffffffff;
        local_350 = (undefined8 **)&local_198;
        local_358 = &local_1f8;
        local_360 = &local_258;
        local_368 = (undefined1 **)&local_288;
        local_370 = &local_1c8;
        local_378 = &local_168;
        local_380 = &local_228;
        local_388 = &local_138;
        FUN_1801d9bd0(local_340,"$0  extend .$1 {\n",&local_2e8,&local_2b8);
      }
      local_388 = local_328;
      FUN_180180d30((longlong)iVar13 * 0x90 + local_320[0x10],local_348 + 1,0,local_340);
      uVar15 = (ulonglong)(iVar13 + 1U);
      uVar14 = uVar14 + 0x90;
    } while ((int)(iVar13 + 1U) < *(int *)(local_320 + 0xf));
  }
  puVar21 = local_320;
  lVar9 = local_340;
  if (0 < *(int *)(local_320 + 0xf)) {
    local_2e8 = &local_308;
    if (0xf < local_2f0) {
      local_2e8 = (undefined1 *)CONCAT71(uStack_307,local_308);
    }
    local_2e0 = (undefined4)local_2f8;
    local_198 = (undefined1 *)0x0;
    local_190 = 0xffffffff;
    local_1f8 = (undefined1 *)0x0;
    local_1f0 = 0xffffffff;
    local_258 = (undefined1 *)0x0;
    local_250 = 0xffffffff;
    local_288 = 0;
    local_280 = 0xffffffff;
    local_1c8 = 0;
    local_1c0 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_228 = 0;
    local_220 = 0xffffffff;
    local_138 = (undefined1 *)0x0;
    local_130 = 0xffffffff;
    local_2b8 = (undefined1 *)0x0;
    local_2b0 = 0xffffffff;
    local_350 = (undefined8 **)&local_198;
    local_358 = &local_1f8;
    local_360 = &local_258;
    local_368 = (undefined1 **)&local_288;
    local_370 = &local_1c8;
    local_378 = &local_168;
    local_380 = &local_228;
    local_388 = &local_138;
    FUN_1801d9bd0(local_340,"$0  }\n",&local_2e8,&local_2b8);
  }
  if (0 < *(int *)(puVar21 + 0x11)) {
    local_2e8 = &local_308;
    if (0xf < local_2f0) {
      local_2e8 = (undefined1 *)CONCAT71(uStack_307,local_308);
    }
    local_2e0 = (undefined4)local_2f8;
    lVar11 = 0;
    local_198 = (undefined1 *)0x0;
    local_190 = 0xffffffff;
    local_1f8 = (undefined1 *)0x0;
    local_1f0 = 0xffffffff;
    local_258 = (undefined1 *)0x0;
    local_250 = 0xffffffff;
    local_288 = 0;
    local_280 = 0xffffffff;
    local_1c8 = 0;
    local_1c0 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_228 = 0;
    local_220 = 0xffffffff;
    local_138 = (undefined1 *)0x0;
    local_130 = 0xffffffff;
    local_2b8 = (undefined1 *)0x0;
    local_2b0 = 0xffffffff;
    local_350 = (undefined8 **)&local_198;
    local_358 = &local_1f8;
    local_360 = &local_258;
    local_368 = (undefined1 **)&local_288;
    local_370 = &local_1c8;
    local_378 = &local_168;
    local_380 = &local_228;
    local_388 = &local_138;
    FUN_1801d9bd0(lVar9,"$0  reserved ",&local_2e8,&local_2b8);
    local_348 = 0;
    if (0 < *(int *)(puVar21 + 0x11)) {
      do {
        lVar9 = puVar21[0x12];
        iVar13 = *(int *)(lVar9 + 4 + lVar11);
        if (iVar13 == *(int *)(lVar9 + lVar11) + 1) {
          local_2b8 = (undefined1 *)FUN_1801af530(*(int *)(lVar9 + lVar11),local_2ac);
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (local_2b8[lVar9] != '\0');
          local_2b0 = (undefined4)lVar9;
          local_2e8 = (undefined1 *)0x0;
          local_2e0 = 0xffffffff;
          ppuVar19 = &local_2e8;
          ppuVar18 = &local_2b8;
          pcVar12 = "$0, ";
        }
        else {
          local_2b8 = (undefined1 *)FUN_1801af530(iVar13 + -1,local_2ac);
          lVar10 = -1;
          do {
            lVar10 = lVar10 + 1;
          } while (local_2b8[lVar10] != '\0');
          local_2b0 = (undefined4)lVar10;
          local_2e8 = (undefined1 *)FUN_1801af530(*(undefined4 *)(lVar9 + lVar11),local_2dc);
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (local_2e8[lVar9] != '\0');
          local_2e0 = (undefined4)lVar9;
          ppuVar19 = &local_2b8;
          ppuVar18 = &local_2e8;
          pcVar12 = "$0 to $1, ";
        }
        lVar9 = local_340;
        local_1c0 = 0xffffffff;
        local_1c8 = 0;
        local_280 = 0xffffffff;
        local_288 = 0;
        local_250 = 0xffffffff;
        local_258 = (undefined1 *)0x0;
        local_1f0 = 0xffffffff;
        local_1f8 = (undefined1 *)0x0;
        local_190 = 0xffffffff;
        local_198 = (undefined1 *)0x0;
        local_168 = 0;
        local_228 = 0;
        local_138 = (undefined1 *)0x0;
        local_350 = (undefined8 **)&local_198;
        local_358 = &local_1f8;
        local_360 = &local_258;
        local_368 = (undefined1 **)&local_288;
        local_370 = &local_1c8;
        local_378 = &local_168;
        local_380 = &local_228;
        local_388 = &local_138;
        local_160 = 0xffffffff;
        local_220 = 0xffffffff;
        local_130 = 0xffffffff;
        FUN_1801d9bd0(local_340,pcVar12,ppuVar18,ppuVar19);
        local_348 = local_348 + 1;
        lVar11 = lVar11 + 8;
      } while (local_348 < *(int *)(puVar21 + 0x11));
    }
    local_388 = (undefined1 **)0x2;
    FUN_180078e30(lVar9,*(longlong *)(lVar9 + 0x10) + -2,2,&DAT_18020cb44);
  }
  if (0 < *(int *)(puVar21 + 0x13)) {
    local_2e8 = &local_308;
    if (0xf < local_2f0) {
      local_2e8 = (undefined1 *)CONCAT71(uStack_307,local_308);
    }
    local_2e0 = (undefined4)local_2f8;
    iVar13 = 0;
    local_198 = (undefined1 *)0x0;
    local_190 = 0xffffffff;
    local_1f8 = (undefined1 *)0x0;
    local_1f0 = 0xffffffff;
    local_258 = (undefined1 *)0x0;
    local_250 = 0xffffffff;
    local_288 = 0;
    local_280 = 0xffffffff;
    local_1c8 = 0;
    local_1c0 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_228 = 0;
    local_220 = 0xffffffff;
    local_138 = (undefined1 *)0x0;
    local_130 = 0xffffffff;
    local_2b8 = (undefined1 *)0x0;
    local_2b0 = 0xffffffff;
    local_350 = (undefined8 **)&local_198;
    local_358 = &local_1f8;
    local_360 = &local_258;
    local_368 = (undefined1 **)&local_288;
    local_370 = &local_1c8;
    local_378 = &local_168;
    local_380 = &local_228;
    local_388 = &local_138;
    FUN_1801d9bd0(lVar9,"$0  reserved ",&local_2e8,&local_2b8);
    if (0 < *(int *)(puVar21 + 0x13)) {
      lVar11 = 0;
      do {
        puVar6 = (undefined8 *)FUN_1801af090(&local_2e8,*(undefined8 *)(lVar11 + puVar21[0x14]));
        local_68 = puVar6;
        if (0xf < (ulonglong)puVar6[3]) {
          local_68 = (undefined8 *)*puVar6;
        }
        local_60 = (undefined4)puVar6[2];
        local_198 = (undefined1 *)0x0;
        local_190 = 0xffffffff;
        local_1f8 = (undefined1 *)0x0;
        local_1f0 = 0xffffffff;
        local_258 = (undefined1 *)0x0;
        local_250 = 0xffffffff;
        local_288 = 0;
        local_280 = 0xffffffff;
        local_1c8 = 0;
        local_1c0 = 0xffffffff;
        local_168 = 0;
        local_160 = 0xffffffff;
        local_228 = 0;
        local_220 = 0xffffffff;
        local_138 = (undefined1 *)0x0;
        local_130 = 0xffffffff;
        local_2b8 = (undefined1 *)0x0;
        local_2b0 = 0xffffffff;
        local_350 = (undefined8 **)&local_198;
        local_358 = &local_1f8;
        local_360 = &local_258;
        local_368 = (undefined1 **)&local_288;
        local_370 = &local_1c8;
        local_378 = &local_168;
        local_380 = &local_228;
        local_388 = &local_138;
        FUN_1801d9bd0(local_340,"\"$0\", ",&local_68,&local_2b8);
        if (0xf < local_2d0) {
          operator_delete(local_2e8);
        }
        iVar13 = iVar13 + 1;
        lVar11 = lVar11 + 8;
        lVar9 = local_340;
      } while (iVar13 < *(int *)(puVar21 + 0x13));
    }
    local_388 = (undefined1 **)0x2;
    FUN_180078e30(lVar9,*(longlong *)(lVar9 + 0x10) + -2,2,&DAT_18020cb44);
  }
  local_2b8 = &local_308;
  if (0xf < local_2f0) {
    local_2b8 = (undefined1 *)CONCAT71(uStack_307,local_308);
  }
  local_2b0 = (undefined4)local_2f8;
  local_68 = (undefined8 *)0x0;
  local_60 = 0xffffffff;
  local_198 = (undefined1 *)0x0;
  local_190 = 0xffffffff;
  local_1f8 = (undefined1 *)0x0;
  local_1f0 = 0xffffffff;
  local_258 = (undefined1 *)0x0;
  local_250 = 0xffffffff;
  local_288 = 0;
  local_280 = 0xffffffff;
  local_1c8 = 0;
  local_1c0 = 0xffffffff;
  local_168 = 0;
  local_160 = 0xffffffff;
  local_228 = 0;
  local_220 = 0xffffffff;
  local_138 = (undefined1 *)0x0;
  local_130 = 0xffffffff;
  local_350 = &local_68;
  local_358 = &local_198;
  local_360 = &local_1f8;
  local_368 = &local_258;
  local_370 = &local_288;
  local_378 = &local_1c8;
  local_380 = &local_168;
  local_388 = (undefined1 **)&local_228;
  FUN_1801d9bd0(lVar9,&DAT_18020cb50,&local_2b8,&local_138);
  if ((local_108[0] != '\0') && (local_c0 != 0)) {
    uVar7 = FUN_180184070(local_108,&local_2e8,&local_d0);
    FUN_18001f7a0(lVar9,uVar7,0,0xffffffffffffffff);
    if (0xf < local_2d0) {
      operator_delete(local_2e8);
    }
  }
  cVar3 = *(char *)((longlong)local_338[1] + 0x19);
  plVar1 = (longlong *)local_338[1];
  while (cVar3 == '\0') {
    FUN_18018d520(&local_338,plVar1[2]);
    plVar2 = (longlong *)*plVar1;
    operator_delete(plVar1);
    plVar1 = plVar2;
    cVar3 = *(char *)((longlong)plVar2 + 0x19);
  }
  local_338[1] = local_338;
  *local_338 = local_338;
  local_338[2] = local_338;
  local_330 = 0;
  operator_delete(local_338);
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  puVar6 = local_a8;
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  puVar21 = local_b0;
  if (local_b0 != (undefined8 *)0x0) {
    for (; puVar21 != puVar6; puVar21 = puVar21 + 4) {
      if (0xf < (ulonglong)puVar21[3]) {
        operator_delete((void *)*puVar21);
      }
      puVar21[3] = 0xf;
      puVar21[2] = 0;
      *(undefined1 *)puVar21 = 0;
    }
    operator_delete(local_b0);
    local_b0 = (undefined8 *)0x0;
    local_a8 = (undefined8 *)0x0;
    uStack_a0 = 0;
  }
  if (0xf < local_b8) {
    operator_delete((void *)CONCAT71(uStack_cf,local_d0));
  }
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  if (0xf < local_d8) {
    operator_delete((void *)CONCAT71(uStack_ef,local_f0));
  }
  local_d8 = 0xf;
  local_e0 = 0;
  local_f0 = 0;
  if (0xf < local_2f0) {
    operator_delete((void *)CONCAT71(uStack_307,local_308));
  }
  return;
}

