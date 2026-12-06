
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18017aa20(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong *plVar2;
  bool bVar3;
  void *pvVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  uint uVar8;
  int iVar9;
  ulonglong uVar11;
  ulonglong uVar12;
  void *pvVar13;
  longlong lVar14;
  longlong lVar15;
  int iVar16;
  undefined1 auStack_368 [32];
  longlong **local_348;
  void **local_340;
  void **local_338;
  longlong *local_330;
  undefined8 *local_328;
  undefined8 *local_320;
  longlong *local_318;
  void **local_310;
  uint local_308;
  longlong local_300;
  int local_2f8;
  undefined8 *local_2f0;
  longlong local_2e8;
  void *local_2e0;
  longlong local_2d8;
  void *local_2d0;
  void *local_2c8;
  undefined8 local_2c0;
  void *local_2b8;
  undefined8 uStack_2b0;
  undefined8 local_2a8;
  undefined8 local_2a0;
  undefined8 local_298;
  undefined4 local_290;
  undefined8 local_288;
  void *local_278;
  undefined8 uStack_270;
  undefined8 local_268;
  ulonglong local_260;
  void *local_248;
  undefined4 local_240;
  undefined1 local_23c [36];
  longlong *local_218;
  undefined4 local_210;
  undefined1 local_20c [36];
  longlong local_1e8;
  undefined4 local_1e0;
  undefined1 local_1dc [36];
  void *local_1b8;
  undefined4 local_1b0;
  undefined1 local_1ac [12];
  ulonglong local_1a0;
  longlong local_188;
  undefined4 local_180;
  void *local_158;
  undefined4 local_150;
  void *local_128;
  undefined4 local_120;
  undefined8 local_f8;
  undefined4 local_f0;
  longlong local_c8;
  undefined4 local_c0;
  void *local_98;
  undefined4 local_90;
  void *local_68;
  undefined4 local_60;
  ulonglong local_38;
  ulonglong uVar10;
  
  local_288 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_368;
  uVar10 = 0;
  local_2f8 = 0;
  if (param_3 == 0) {
    uVar6 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar6 = *(undefined8 *)(param_3 + 8);
  }
  local_300 = param_2;
  local_2f0 = param_4;
  local_2e8 = param_1;
  local_2d8 = param_3;
  lVar5 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar6);
  if (*(longlong *)(lVar5 + 0x10) != 0) {
    FUN_18003b480(lVar5,1,0x2e);
  }
  FUN_18001f7a0(lVar5,*(undefined8 *)(local_300 + 0x18),0,0xffffffffffffffff);
  FUN_18018c2d0(local_2e8,*(undefined8 *)(local_300 + 0x18),lVar5,local_300);
  uVar6 = FUN_180177f80(*(undefined8 *)(local_2e8 + 8),*(undefined8 *)(local_300 + 0x18));
  *param_4 = uVar6;
  param_4[1] = lVar5;
  param_4[2] = *(undefined8 *)(local_2e8 + 0x58);
  param_4[3] = local_2d8;
  *(undefined2 *)(param_4 + 5) = 0;
  *(undefined4 *)(param_4 + 7) = *(undefined4 *)(local_300 + 0xa0);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0xa0) * 0x30);
  puVar7 = local_2f0;
  param_4[8] = uVar6;
  uVar11 = uVar10;
  if (0 < *(int *)(local_300 + 0xa0)) {
    do {
      FUN_18017c230(local_2e8,*(undefined8 *)(*(longlong *)(local_300 + 0xa8) + 8 + uVar11),puVar7,
                    (longlong)(int)uVar10 * 0x30 + puVar7[8]);
      uVar8 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar8;
      param_4 = local_2f0;
      uVar11 = uVar11 + 8;
    } while ((int)uVar8 < *(int *)(local_300 + 0xa0));
  }
  uVar11 = 0;
  *(undefined4 *)((longlong)param_4 + 0x2c) = *(undefined4 *)(local_300 + 0x28);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0x28) * 0x90);
  puVar7 = local_2f0;
  param_4[6] = uVar6;
  uVar10 = uVar11;
  if (0 < *(int *)(local_300 + 0x28)) {
    do {
      local_348 = (longlong **)((ulonglong)local_348 & 0xffffffffffffff00);
      FUN_180178770(local_2e8,*(undefined8 *)(uVar10 + 8 + *(longlong *)(local_300 + 0x30)),puVar7,
                    (longlong)(int)uVar11 * 0x90 + puVar7[6]);
      uVar8 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar8;
      param_4 = local_2f0;
      uVar10 = uVar10 + 8;
    } while ((int)uVar8 < *(int *)(local_300 + 0x28));
  }
  lVar5 = 0;
  *(undefined4 *)(param_4 + 9) = *(undefined4 *)(local_300 + 0x58);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0x58) * 0xa8);
  puVar7 = local_2f0;
  param_4[10] = uVar6;
  iVar9 = 0;
  if (0 < *(int *)(local_300 + 0x58)) {
    do {
      FUN_18017aa20(local_2e8,*(undefined8 *)(*(longlong *)(local_300 + 0x60) + 8 + lVar5),puVar7,
                    (longlong)iVar9 * 0xa8 + puVar7[10]);
      iVar9 = iVar9 + 1;
      lVar5 = lVar5 + 8;
      param_4 = local_2f0;
    } while (iVar9 < *(int *)(local_300 + 0x58));
  }
  uVar11 = 0;
  *(undefined4 *)(param_4 + 0xb) = *(undefined4 *)(local_300 + 0x70);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0x70) * 0x38);
  puVar7 = local_2f0;
  param_4[0xc] = uVar6;
  uVar10 = uVar11;
  if (0 < *(int *)(local_300 + 0x70)) {
    do {
      FUN_180178140(local_2e8,*(undefined8 *)(*(longlong *)(local_300 + 0x78) + 8 + uVar10),puVar7,
                    (longlong)(int)uVar11 * 0x38 + puVar7[0xc]);
      uVar8 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar8;
      param_4 = local_2f0;
      uVar10 = uVar10 + 8;
    } while ((int)uVar8 < *(int *)(local_300 + 0x70));
  }
  lVar5 = local_300;
  uVar12 = 0;
  *(undefined4 *)(param_4 + 0xd) = *(undefined4 *)(local_300 + 0x88);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0x88) * 8);
  param_4[0xe] = uVar6;
  local_308 = 0;
  uVar10 = uVar12;
  uVar11 = uVar12;
  if (0 < *(int *)(lVar5 + 0x88)) {
    do {
      local_2e0 = *(void **)(*(longlong *)(lVar5 + 0x90) + 8 + uVar10);
      local_2d0 = (void *)local_2f0[0xe];
      iVar9 = *(int *)((longlong)local_2e0 + 0x18);
      *(int *)(uVar10 + (longlong)local_2d0) = iVar9;
      *(undefined4 *)(uVar10 + 4 + (longlong)local_2d0) =
           *(undefined4 *)((longlong)local_2e0 + 0x1c);
      uVar8 = (uint)uVar11;
      if (iVar9 < 1) {
        uVar6 = local_2f0[1];
        local_260 = 0xf;
        local_268 = 0;
        local_278 = (void *)((ulonglong)local_278 & 0xffffffffffffff00);
        FUN_180006300(&local_278,"Extension numbers must be positive integers.",0x2c);
        local_348 = &local_278;
        FUN_180176450(local_2e8,uVar6,local_2e0,1);
        lVar5 = local_300;
        uVar8 = local_308;
        if (0xf < local_260) {
          operator_delete(local_278);
          lVar5 = local_300;
          uVar8 = local_308;
        }
      }
      if (*(int *)(uVar10 + 4 + (longlong)local_2d0) <= *(int *)(uVar10 + (longlong)local_2d0)) {
        uVar6 = local_2f0[1];
        local_260 = 0xf;
        local_268 = 0;
        local_278 = (void *)((ulonglong)local_278 & 0xffffffffffffff00);
        FUN_180006300(&local_278,"Extension range end number must be greater than start number.",
                      0x3d);
        local_348 = &local_278;
        FUN_180176450(local_2e8,uVar6,local_2e0,1);
        lVar5 = local_300;
        uVar8 = local_308;
        if (0xf < local_260) {
          operator_delete(local_278);
          lVar5 = local_300;
          uVar8 = local_308;
        }
      }
      local_308 = uVar8 + 1;
      param_4 = local_2f0;
      uVar10 = uVar10 + 8;
      uVar11 = (ulonglong)local_308;
    } while ((int)local_308 < *(int *)(lVar5 + 0x88));
  }
  *(undefined4 *)(param_4 + 0xf) = *(undefined4 *)(lVar5 + 0x40);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(lVar5 + 0x40) * 0x90);
  puVar7 = local_2f0;
  param_4[0x10] = uVar6;
  uVar10 = uVar12;
  if (0 < *(int *)(local_300 + 0x40)) {
    do {
      local_348 = (longlong **)CONCAT71(local_348._1_7_,1);
      FUN_180178770(local_2e8,*(undefined8 *)(*(longlong *)(local_300 + 0x48) + 8 + uVar10),puVar7,
                    (longlong)(int)uVar12 * 0x90 + puVar7[0x10]);
      uVar8 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar8;
      param_4 = local_2f0;
      uVar10 = uVar10 + 8;
    } while ((int)uVar8 < *(int *)(local_300 + 0x40));
  }
  lVar15 = 0;
  *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)(local_300 + 0xc0);
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),*(int *)(local_300 + 0xc0) * 8);
  param_4[0x12] = uVar6;
  local_308 = 0;
  lVar5 = lVar15;
  puVar7 = local_2f0;
  if (0 < *(int *)(local_300 + 0xc0)) {
    do {
      local_2d0 = *(void **)(*(longlong *)(local_300 + 200) + 8 + lVar5);
      lVar1 = puVar7[0x12];
      iVar9 = *(int *)((longlong)local_2d0 + 0x18);
      *(int *)(lVar5 + lVar1) = iVar9;
      *(undefined4 *)(lVar5 + 4 + lVar1) = *(undefined4 *)((longlong)local_2d0 + 0x1c);
      if (iVar9 < 1) {
        uVar6 = puVar7[1];
        local_260 = 0xf;
        local_268 = 0;
        local_278 = (void *)((ulonglong)local_278 & 0xffffffffffffff00);
        FUN_180006300(&local_278,"Reserved numbers must be positive integers.",0x2b);
        local_348 = &local_278;
        FUN_180176450(local_2e8,uVar6,local_2d0,1);
        puVar7 = local_2f0;
        if (0xf < local_260) {
          operator_delete(local_278);
          puVar7 = local_2f0;
        }
      }
      local_308 = local_308 + 1;
      param_4 = local_2f0;
      lVar5 = lVar5 + 8;
    } while ((int)local_308 < *(int *)(local_300 + 0xc0));
  }
  iVar9 = *(int *)(local_300 + 0xd8);
  pvVar13 = (void *)(longlong)iVar9;
  *(int *)(param_4 + 0x13) = iVar9;
  uVar6 = FUN_180177d50(*(undefined8 *)(local_2e8 + 8),iVar9 * 8);
  puVar7 = local_2f0;
  param_4[0x14] = uVar6;
  local_2d0 = pvVar13;
  if (0 < iVar9) {
    do {
      uVar6 = FUN_180177f80(*(undefined8 *)(local_2e8 + 8),
                            *(undefined8 *)(*(longlong *)(local_300 + 0xe0) + 8 + lVar15 * 8));
      *(undefined8 *)(puVar7[0x14] + lVar15 * 8) = uVar6;
      lVar15 = lVar15 + 1;
    } while (lVar15 < (longlong)pvVar13);
  }
  puVar7 = local_2f0;
  lVar5 = local_300;
  uVar10 = 0;
  if ((*(uint *)(local_300 + 0x10) >> 7 & 1) == 0) {
    local_2f0[4] = 0;
  }
  else {
    lVar15 = *(longlong *)(local_300 + 0xb0);
    if (lVar15 == 0) {
      lVar15 = *(longlong *)(DAT_1802b16d0 + 0xb0);
    }
    local_348 = (longlong **)local_2f0;
    FUN_18016f100(local_2e8,local_2f0[1],local_2f0[1],lVar15);
  }
  local_278 = (void *)CONCAT44(local_278._4_4_,1);
  uStack_270 = puVar7;
  local_340 = &local_278;
  local_348 = (longlong **)lVar5;
  FUN_180177400(local_2e8,puVar7[1],local_2d8,*puVar7);
  iVar9 = *(int *)(lVar5 + 0xc0);
  if (0 < iVar9) {
    local_2d8 = 0;
    local_2f8 = 1;
    do {
      pvVar13 = *(void **)(*(longlong *)(lVar5 + 200) + 8 + local_2d8);
      local_308 = local_2f8;
      local_2e0 = pvVar13;
      if (local_2f8 < iVar9) {
        local_2d0 = (void *)(local_2d8 + 8);
        do {
          lVar15 = *(longlong *)(*(longlong *)(lVar5 + 200) + 8 + (longlong)local_2d0);
          lVar5 = local_300;
          if ((*(int *)(lVar15 + 0x18) < *(int *)((longlong)pvVar13 + 0x1c)) &&
             (*(int *)((longlong)pvVar13 + 0x18) < *(int *)(lVar15 + 0x1c))) {
            local_1b8 = (void *)FUN_1801af530(*(int *)((longlong)pvVar13 + 0x1c) + -1,local_1ac);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_1b8 + lVar5) != '\0');
            local_1b0 = (undefined4)lVar5;
            local_218 = (longlong *)
                        FUN_1801af530(*(undefined4 *)((longlong)local_2e0 + 0x18),local_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_218 + lVar5) != '\0');
            local_210 = (undefined4)lVar5;
            local_1e8 = FUN_1801af530(*(int *)(lVar15 + 0x1c) + -1,local_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(local_1e8 + lVar5) != '\0');
            local_1e0 = (undefined4)lVar5;
            local_248 = (void *)FUN_1801af530(*(undefined4 *)(lVar15 + 0x18),local_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_248 + lVar5) != '\0');
            local_240 = (undefined4)lVar5;
            local_68 = (void *)0x0;
            local_60 = 0xffffffff;
            local_158 = (void *)0x0;
            local_150 = 0xffffffff;
            local_c8 = 0;
            local_c0 = 0xffffffff;
            local_f8 = 0;
            local_f0 = 0xffffffff;
            local_188 = 0;
            local_180 = 0xffffffff;
            local_128 = (void *)0x0;
            local_120 = 0xffffffff;
            local_310 = &local_68;
            local_318 = (longlong *)&local_158;
            local_320 = &local_c8;
            local_328 = &local_f8;
            local_330 = &local_188;
            local_338 = &local_128;
            local_340 = &local_1b8;
            local_348 = &local_218;
            local_348 = (longlong **)
                        FUN_1801d9b20(&local_278,
                                      "Reserved range $0 to $1 overlaps with already-defined range $2 to $3."
                                      ,&local_248,&local_1e8);
            lVar5 = local_300;
            FUN_180176450(local_2e8,puVar7[1],
                          *(undefined8 *)(*(longlong *)(local_300 + 200) + 8 + local_2d8),1);
            pvVar13 = local_2e0;
            if (0xf < local_260) {
              operator_delete(local_278);
              pvVar13 = local_2e0;
            }
          }
          local_308 = local_308 + 1;
          local_2d0 = (void *)((longlong)local_2d0 + 8);
        } while ((int)local_308 < *(int *)(lVar5 + 0xc0));
      }
      iVar16 = local_2f8 + 1;
      local_2d8 = local_2d8 + 8;
      iVar9 = *(int *)(lVar5 + 0xc0);
      bVar3 = local_2f8 < iVar9;
      local_2f8 = iVar16;
    } while (bVar3);
  }
  local_2c8 = (void *)0x0;
  local_2c0 = 0;
  local_2d0 = (void *)FUN_180091a10(&local_2c8,0,0);
  local_2b8 = (void *)0x0;
  local_2a8 = 0;
  local_290 = DAT_18023a6b8;
  uStack_2b0 = 0;
  local_348 = &local_2d0;
  local_2c8 = local_2d0;
  FUN_1800d0b40(&local_2b8,&local_278,0,0x10);
  local_2a0 = 7;
  local_298 = 8;
  local_2f8 = 0;
  if (0 < *(int *)(lVar5 + 0xd8)) {
    local_2d0 = (void *)0x0;
    do {
      pvVar13 = local_2c8;
      plVar2 = *(longlong **)(*(longlong *)(lVar5 + 0xe0) + 8 + (longlong)local_2d0);
      FUN_1801920f0(&local_2c8,&local_2e0,plVar2);
      if (local_2e0 == pvVar13) {
        FUN_180172190(&local_2c8,&local_278,plVar2,DAT_1802b1584);
        lVar5 = local_300;
      }
      else {
        local_98 = plVar2;
        if (0xf < (ulonglong)plVar2[3]) {
          local_98 = (void *)*plVar2;
        }
        local_90 = (undefined4)plVar2[2];
        local_128 = (void *)0x0;
        local_120 = 0xffffffff;
        local_188 = 0;
        local_180 = 0xffffffff;
        local_f8 = 0;
        local_f0 = 0xffffffff;
        local_c8 = 0;
        local_c0 = 0xffffffff;
        local_158 = (void *)0x0;
        local_150 = 0xffffffff;
        local_68 = (void *)0x0;
        local_60 = 0xffffffff;
        local_248 = (void *)0x0;
        local_240 = 0xffffffff;
        local_1e8 = 0;
        local_1e0 = 0xffffffff;
        local_218 = (longlong *)0x0;
        local_210 = 0xffffffff;
        local_310 = &local_128;
        local_318 = &local_188;
        local_320 = &local_f8;
        local_328 = &local_c8;
        local_330 = (longlong *)&local_158;
        local_338 = &local_68;
        local_340 = &local_248;
        local_348 = (longlong **)&local_1e8;
        local_348 = (longlong **)
                    FUN_1801d9b20(&local_1b8,"Field name \"$0\" is reserved multiple times.",
                                  &local_98,&local_218);
        lVar5 = local_300;
        FUN_180176450(local_2e8,plVar2,local_300,0);
        if (0xf < local_1a0) {
          operator_delete(local_1b8);
        }
      }
      local_2f8 = local_2f8 + 1;
      local_2d0 = (void *)((longlong)local_2d0 + 8);
    } while (local_2f8 < *(int *)(lVar5 + 0xd8));
  }
  local_308 = 0;
  if (0 < *(int *)((longlong)local_2f0 + 0x2c)) {
    local_2d0 = (void *)0x0;
    local_2d8 = 0;
    do {
      pvVar13 = (void *)local_2f0[6];
      local_2f8 = 0;
      lVar5 = local_2d8;
      uVar11 = uVar10;
      local_2e0 = pvVar13;
      if (0 < *(int *)(local_2f0 + 0xd)) {
        do {
          lVar15 = local_2f0[0xe];
          iVar9 = *(int *)(lVar5 + 0x38 + (longlong)pvVar13);
          if ((*(int *)(uVar11 + lVar15) <= iVar9) && (iVar9 < *(int *)(uVar11 + 4 + lVar15))) {
            local_248 = (void *)FUN_1801af530(iVar9,local_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_248 + lVar5) != '\0');
            local_240 = (undefined4)lVar5;
            plVar2 = *(longlong **)(local_2d8 + (longlong)local_2e0);
            local_68 = plVar2;
            if (0xf < (ulonglong)plVar2[3]) {
              local_68 = (void *)*plVar2;
            }
            local_60 = (undefined4)plVar2[2];
            local_1e8 = FUN_1801af530(*(int *)(uVar11 + 4 + lVar15) + -1,local_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(local_1e8 + lVar5) != '\0');
            local_1e0 = (undefined4)lVar5;
            local_218 = (longlong *)FUN_1801af530(*(undefined4 *)(uVar11 + lVar15),local_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_218 + lVar5) != '\0');
            local_210 = (undefined4)lVar5;
            local_98 = (void *)0x0;
            local_90 = 0xffffffff;
            local_128 = (void *)0x0;
            local_120 = 0xffffffff;
            local_188 = 0;
            local_180 = 0xffffffff;
            local_f8 = 0;
            local_f0 = 0xffffffff;
            local_c8 = 0;
            local_c0 = 0xffffffff;
            local_158 = (void *)0x0;
            local_150 = 0xffffffff;
            local_310 = &local_98;
            local_318 = (longlong *)&local_128;
            local_320 = &local_188;
            local_328 = &local_f8;
            local_330 = &local_c8;
            local_338 = &local_158;
            local_340 = &local_248;
            local_348 = &local_68;
            local_348 = (longlong **)
                        FUN_1801d9b20(&local_1b8,
                                      "Extension range $0 to $1 includes field \"$2\" ($3).",
                                      &local_218,&local_1e8);
            FUN_180176450(local_2e8,*(undefined8 *)(local_2d8 + 8 + (longlong)local_2e0),
                          *(undefined8 *)(*(longlong *)(local_300 + 0x90) + 8 + uVar11),1);
            lVar5 = local_2d8;
            pvVar13 = local_2e0;
            if (0xf < local_1a0) {
              operator_delete(local_1b8);
              lVar5 = local_2d8;
              pvVar13 = local_2e0;
            }
          }
          local_2f8 = local_2f8 + 1;
          uVar11 = uVar11 + 8;
        } while (local_2f8 < *(int *)(local_2f0 + 0xd));
      }
      uVar11 = uVar10;
      uVar12 = uVar10;
      if (0 < *(int *)(local_2f0 + 0x11)) {
        do {
          iVar9 = *(int *)(lVar5 + 0x38 + (longlong)pvVar13);
          if ((*(int *)(uVar11 + local_2f0[0x12]) <= iVar9) &&
             (iVar9 < *(int *)(uVar11 + 4 + local_2f0[0x12]))) {
            local_248 = (void *)FUN_1801af530(iVar9,local_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_248 + lVar5) != '\0');
            local_240 = (undefined4)lVar5;
            plVar2 = *(longlong **)(local_2d8 + (longlong)local_2e0);
            local_218 = plVar2;
            if (0xf < (ulonglong)plVar2[3]) {
              local_218 = (longlong *)*plVar2;
            }
            local_210 = (undefined4)plVar2[2];
            local_98 = (void *)0x0;
            local_90 = 0xffffffff;
            local_128 = (void *)0x0;
            local_120 = 0xffffffff;
            local_188 = 0;
            local_180 = 0xffffffff;
            local_f8 = 0;
            local_f0 = 0xffffffff;
            local_c8 = 0;
            local_c0 = 0xffffffff;
            local_158 = (void *)0x0;
            local_150 = 0xffffffff;
            local_68 = (void *)0x0;
            local_60 = 0xffffffff;
            local_1e8 = 0;
            local_1e0 = 0xffffffff;
            local_310 = &local_98;
            local_318 = (longlong *)&local_128;
            local_320 = &local_188;
            local_328 = &local_f8;
            local_330 = &local_c8;
            local_338 = &local_158;
            local_340 = &local_68;
            local_348 = (longlong **)&local_1e8;
            local_348 = (longlong **)
                        FUN_1801d9b20(&local_1b8,"Field \"$0\" uses reserved number $1.",&local_218,
                                      &local_248);
            FUN_180176450(local_2e8,*(undefined8 *)(local_2d8 + 8 + (longlong)local_2e0),
                          *(undefined8 *)(*(longlong *)(local_300 + 200) + 8 + uVar11),1);
            lVar5 = local_2d8;
            pvVar13 = local_2e0;
            if (0xf < local_1a0) {
              operator_delete(local_1b8);
              lVar5 = local_2d8;
              pvVar13 = local_2e0;
            }
          }
          uVar8 = (int)uVar12 + 1;
          uVar11 = uVar11 + 8;
          uVar12 = (ulonglong)uVar8;
        } while ((int)uVar8 < *(int *)(local_2f0 + 0x11));
      }
      pvVar4 = local_2c8;
      FUN_1801920f0(&local_2c8,&local_278,*(undefined8 *)(lVar5 + (longlong)pvVar13));
      lVar5 = local_2d8;
      pvVar13 = local_2e0;
      if (local_278 != pvVar4) {
        plVar2 = *(longlong **)(local_2d8 + (longlong)local_2e0);
        local_218 = plVar2;
        if (0xf < (ulonglong)plVar2[3]) {
          local_218 = (longlong *)*plVar2;
        }
        local_210 = (undefined4)plVar2[2];
        local_98 = (void *)0x0;
        local_90 = 0xffffffff;
        local_128 = (void *)0x0;
        local_120 = 0xffffffff;
        local_188 = 0;
        local_180 = 0xffffffff;
        local_f8 = 0;
        local_f0 = 0xffffffff;
        local_c8 = 0;
        local_c0 = 0xffffffff;
        local_158 = (void *)0x0;
        local_150 = 0xffffffff;
        local_68 = (void *)0x0;
        local_60 = 0xffffffff;
        local_248 = (void *)0x0;
        local_240 = 0xffffffff;
        local_1e8 = 0;
        local_1e0 = 0xffffffff;
        local_310 = &local_98;
        local_318 = (longlong *)&local_128;
        local_320 = &local_188;
        local_328 = &local_f8;
        local_330 = &local_c8;
        local_338 = &local_158;
        local_340 = &local_68;
        local_348 = &local_248;
        local_348 = (longlong **)
                    FUN_1801d9b20(&local_1b8,"Field name \"$0\" is reserved.",&local_218,&local_1e8)
        ;
        FUN_180176450(local_2e8,*(undefined8 *)(lVar5 + 8 + (longlong)pvVar13),
                      *(undefined8 *)(*(longlong *)(local_300 + 0x30) + 8 + (longlong)local_2d0),0);
        if (0xf < local_1a0) {
          operator_delete(local_1b8);
        }
      }
      local_308 = local_308 + 1;
      local_2d8 = local_2d8 + 0x90;
      local_2d0 = (void *)((longlong)local_2d0 + 8);
    } while ((int)local_308 < *(int *)((longlong)local_2f0 + 0x2c));
  }
  if (0 < *(int *)(local_2f0 + 0xd)) {
    local_308 = 1;
    local_2d8 = 0;
    puVar7 = local_2f0;
    do {
      pvVar13 = (void *)puVar7[0xe];
      local_2f8 = 0;
      lVar5 = local_2d8;
      uVar11 = uVar10;
      local_2e0 = pvVar13;
      if (0 < *(int *)(puVar7 + 0x11)) {
        do {
          lVar15 = puVar7[0x12];
          if ((*(int *)(uVar11 + lVar15) < *(int *)(lVar5 + 4 + (longlong)pvVar13)) &&
             (iVar9 = *(int *)(uVar11 + 4 + lVar15), puVar7 = local_2f0,
             *(int *)(lVar5 + (longlong)pvVar13) < iVar9)) {
            local_248 = (void *)FUN_1801af530(iVar9 + -1,local_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_248 + lVar5) != '\0');
            local_240 = (undefined4)lVar5;
            local_1e8 = FUN_1801af530(*(undefined4 *)(uVar11 + lVar15),local_1dc);
            lVar5 = local_2d8;
            lVar15 = -1;
            do {
              lVar15 = lVar15 + 1;
            } while (*(char *)(local_1e8 + lVar15) != '\0');
            local_1e0 = (undefined4)lVar15;
            local_218 = (longlong *)
                        FUN_1801af530(*(int *)(local_2d8 + 4 + (longlong)local_2e0) + -1,local_20c);
            lVar15 = -1;
            do {
              lVar15 = lVar15 + 1;
            } while (*(char *)((longlong)local_218 + lVar15) != '\0');
            local_210 = (undefined4)lVar15;
            local_278 = (void *)FUN_1801af530(*(undefined4 *)(lVar5 + (longlong)local_2e0),
                                              (longlong)&uStack_270 + 4);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_278 + lVar5) != '\0');
            uStack_270 = (undefined8 *)CONCAT44(uStack_270._4_4_,(int)lVar5);
            local_98 = (void *)0x0;
            local_90 = 0xffffffff;
            local_128 = (void *)0x0;
            local_120 = 0xffffffff;
            local_188 = 0;
            local_180 = 0xffffffff;
            local_f8 = 0;
            local_f0 = 0xffffffff;
            local_c8 = 0;
            local_c0 = 0xffffffff;
            local_158 = (void *)0x0;
            local_150 = 0xffffffff;
            local_310 = &local_98;
            local_318 = (longlong *)&local_128;
            local_320 = &local_188;
            local_328 = &local_f8;
            local_330 = &local_c8;
            local_338 = &local_158;
            local_340 = &local_248;
            local_348 = (longlong **)&local_1e8;
            local_348 = (longlong **)
                        FUN_1801d9b20(&local_1b8,
                                      "Extension range $0 to $1 overlaps with reserved range $2 to $3."
                                      ,&local_278,&local_218);
            FUN_180176450(local_2e8,local_2f0[1],
                          *(undefined8 *)(*(longlong *)(local_300 + 0x90) + 8 + uVar11),1);
            puVar7 = local_2f0;
            lVar5 = local_2d8;
            pvVar13 = local_2e0;
            if (0xf < local_1a0) {
              operator_delete(local_1b8);
              puVar7 = local_2f0;
              lVar5 = local_2d8;
              pvVar13 = local_2e0;
            }
          }
          local_2f8 = local_2f8 + 1;
          uVar11 = uVar11 + 8;
        } while (local_2f8 < *(int *)(puVar7 + 0x11));
      }
      lVar15 = lVar5;
      local_2f8 = local_308;
      if ((int)local_308 < *(int *)(puVar7 + 0xd)) {
        do {
          lVar14 = lVar15 + 8;
          lVar1 = puVar7[0xe];
          iVar9 = *(int *)(lVar5 + 4 + (longlong)pvVar13);
          if ((*(int *)(lVar14 + lVar1) < iVar9) &&
             (*(int *)(lVar5 + (longlong)pvVar13) < *(int *)(lVar15 + 0xc + lVar1))) {
            local_248 = (void *)FUN_1801af530(iVar9 + -1,local_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_248 + lVar5) != '\0');
            local_240 = (undefined4)lVar5;
            local_1e8 = FUN_1801af530(*(undefined4 *)(local_2d8 + (longlong)local_2e0),local_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(local_1e8 + lVar5) != '\0');
            local_1e0 = (undefined4)lVar5;
            local_218 = (longlong *)FUN_1801af530(*(int *)(lVar15 + 0xc + lVar1) + -1,local_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_218 + lVar5) != '\0');
            local_210 = (undefined4)lVar5;
            local_278 = (void *)FUN_1801af530(*(undefined4 *)(lVar14 + lVar1),
                                              (longlong)&uStack_270 + 4);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)local_278 + lVar5) != '\0');
            uStack_270 = (undefined8 *)CONCAT44(uStack_270._4_4_,(int)lVar5);
            local_98 = (void *)0x0;
            local_90 = 0xffffffff;
            local_128 = (void *)0x0;
            local_120 = 0xffffffff;
            local_188 = 0;
            local_180 = 0xffffffff;
            local_f8 = 0;
            local_f0 = 0xffffffff;
            local_c8 = 0;
            local_c0 = 0xffffffff;
            local_158 = (void *)0x0;
            local_150 = 0xffffffff;
            local_310 = &local_98;
            local_318 = (longlong *)&local_128;
            local_320 = &local_188;
            local_328 = &local_f8;
            local_330 = &local_c8;
            local_338 = &local_158;
            local_340 = &local_248;
            local_348 = (longlong **)&local_1e8;
            local_348 = (longlong **)
                        FUN_1801d9b20(&local_1b8,
                                      "Extension range $0 to $1 overlaps with already-defined range $2 to $3."
                                      ,&local_278,&local_218);
            FUN_180176450(local_2e8,local_2f0[1],
                          *(undefined8 *)(*(longlong *)(local_300 + 0x90) + 8 + lVar14),1);
            lVar5 = local_2d8;
            pvVar13 = local_2e0;
            if (0xf < local_1a0) {
              operator_delete(local_1b8);
              lVar5 = local_2d8;
              pvVar13 = local_2e0;
            }
          }
          local_2f8 = local_2f8 + 1;
          puVar7 = local_2f0;
          lVar15 = lVar14;
        } while (local_2f8 < *(int *)(local_2f0 + 0xd));
      }
      iVar9 = local_308 + 1;
      local_2d8 = lVar5 + 8;
      bVar3 = (int)local_308 < *(int *)(puVar7 + 0xd);
      local_308 = iVar9;
    } while (bVar3);
  }
  if (local_2b8 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_2b8);
    operator_delete(local_2b8);
    local_2b8 = (void *)0x0;
    uStack_2b0 = 0;
    local_2a8 = 0;
  }
  FUN_1800d0140(&local_2c8);
  operator_delete(local_2c8);
  return;
}

