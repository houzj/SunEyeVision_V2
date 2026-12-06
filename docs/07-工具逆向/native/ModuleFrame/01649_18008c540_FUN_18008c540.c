
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

uint FUN_18008c540(uint *param_1,uint param_2,uint *param_3,int param_4,int param_5)

{
  byte bVar1;
  byte bVar2;
  float fVar3;
  undefined4 uVar4;
  int iVar5;
  uint uVar6;
  int iVar7;
  uint uVar8;
  uint uVar10;
  uint *_Src;
  void *pvVar11;
  uint uVar12;
  void *pvVar13;
  void *pvVar14;
  uint uVar15;
  float fVar16;
  float fVar17;
  float fVar18;
  float fVar19;
  float fVar20;
  float fVar21;
  float fVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  undefined1 auStack_408 [32];
  float local_3e8;
  float local_3e0;
  undefined4 local_3d8;
  float *local_3d0;
  float *local_3c8;
  ulonglong local_3b8;
  uint local_3b0;
  uint local_3ac;
  float local_3a8;
  float local_3a4;
  float local_3a0;
  int local_39c;
  float local_398;
  void *local_390;
  undefined8 uStack_388;
  undefined8 local_380;
  void *local_378;
  undefined8 uStack_370;
  undefined8 local_368;
  void *local_360;
  undefined8 uStack_358;
  undefined8 local_350;
  undefined8 local_348;
  float local_340;
  undefined8 uStack_33c;
  float fStack_334;
  uint uStack_330;
  float fStack_32c;
  float fStack_328;
  uint uStack_324;
  undefined4 uStack_320;
  undefined4 uStack_31c;
  undefined4 local_318;
  float local_310;
  undefined8 local_30c;
  undefined8 local_304;
  undefined8 local_2fc;
  undefined8 local_2f4;
  undefined4 local_2ec;
  float local_2e8;
  undefined8 uStack_2e4;
  undefined8 uStack_2dc;
  undefined8 uStack_2d4;
  uint uStack_2cc;
  float local_2c8;
  float local_2c4;
  float fStack_2c0;
  float local_2bc;
  float fStack_2b8;
  uint local_2b4;
  undefined8 local_2b0;
  undefined8 local_2a8;
  undefined4 local_2a0;
  uint local_298;
  undefined8 uStack_294;
  uint uStack_28c;
  undefined4 uStack_288;
  undefined4 uStack_284;
  undefined4 uStack_280;
  undefined4 uStack_27c;
  uint uStack_278;
  uint local_270;
  undefined8 uStack_26c;
  uint uStack_264;
  undefined4 uStack_260;
  undefined4 uStack_25c;
  undefined4 uStack_258;
  undefined4 uStack_254;
  undefined4 local_250;
  undefined8 local_24c;
  undefined8 local_244;
  undefined4 local_23c;
  ulonglong local_238;
  undefined8 local_230;
  undefined4 local_228;
  undefined4 local_220;
  undefined8 local_21c;
  undefined8 local_214;
  ulonglong local_20c;
  undefined8 local_204;
  undefined4 local_1fc;
  uint local_1f8;
  undefined1 local_1f4 [268];
  ulonglong local_e8;
  uint uVar9;
  
  local_348 = 0xfffffffffffffffe;
  local_e8 = DAT_1802a6230 ^ (ulonglong)auStack_408;
  if (param_3 == (uint *)0x0) {
    uVar6 = 0xe0000001;
  }
  else {
    uVar6 = 0;
    local_378 = (void *)0x0;
    uStack_370 = 0;
    local_368 = 0;
    local_390 = (void *)0x0;
    uStack_388 = 0;
    local_380 = 0;
    local_360 = (void *)0x0;
    uStack_358 = 0;
    local_350 = 0;
    local_3b8 = 0;
    fVar17 = DAT_18023a6a8;
    local_39c = param_4;
    uVar12 = uVar6;
    uVar8 = uVar6;
    uVar15 = uVar6;
    while (uVar10 = uVar8, uVar12 + 1 <= param_2) {
      bVar1 = (byte)*param_1;
      uVar8 = (uint)bVar1;
      uVar10 = (uint)bVar1;
      uVar9 = (uint)bVar1;
      local_3b0 = (uint)bVar1;
      if (param_2 < uVar12 + 2) break;
      bVar2 = *(byte *)((longlong)param_1 + 1);
      _Src = (uint *)((longlong)param_1 + 2);
      if (0xfe < bVar1 - 1) {
switchD_18008c669_caseD_7:
        uVar6 = 0xe0000514;
        pvVar11 = local_390;
        pvVar13 = local_378;
        pvVar14 = local_360;
        goto LAB_18008cd04;
      }
      switch(bVar1) {
      case 1:
        fStack_328 = 0.0;
        uStack_324 = 0;
        uStack_320 = 0;
        uStack_31c = 0;
        local_340 = 0.5;
        fStack_334 = 1.0;
        uStack_33c = 0x3f8000003f000000;
        uStack_330 = 0;
        fStack_32c = 0.0;
        FUN_18008d0f0(&local_378,&local_340);
        uVar12 = uVar12 + 2;
        break;
      case 2:
        local_220 = 0;
        local_21c = 0;
        local_214 = 0;
        local_20c = 0;
        local_204 = 0;
        local_1fc = 0;
        uVar10 = uVar9;
        if (param_2 < uVar12 + 0x16) goto LAB_18008cc88;
        local_20c = (ulonglong)(uint)bVar2;
        memcpy_s(&local_220,0x14,_Src,0x14);
        _Src = (uint *)((longlong)param_1 + 0x16);
        FUN_18008d0f0(&local_378,&local_220);
        uVar12 = uVar12 + 0x16;
        break;
      case 3:
        local_250 = 0;
        local_24c = 0;
        local_244 = 0;
        local_23c = 0;
        local_238 = 0;
        local_230 = 0;
        local_228 = 0;
        uVar10 = uVar9;
        if (param_2 < uVar12 + 0x1a) goto LAB_18008cc88;
        local_238 = (ulonglong)(uint)bVar2;
        memcpy_s(&local_250,0x18,_Src,0x18);
        _Src = (uint *)((longlong)param_1 + 0x1a);
        FUN_18008d1b0(&local_390,&local_250);
        uVar12 = uVar12 + 0x1a;
        break;
      case 4:
        local_1f8 = 0;
        memset(local_1f4,0,0x100);
        uVar12 = uVar12 + 6;
        uVar10 = uVar9;
        if (uVar12 < param_2) {
          local_1f8 = *_Src;
          _Src = (uint *)((longlong)param_1 + 6);
          if (local_1f8 < 0x21) {
            uVar10 = local_1f8 * 8;
            uVar12 = uVar12 + uVar10;
            if (uVar12 <= param_2) {
              memcpy_s(local_1f4,0x100,_Src,(ulonglong)uVar10);
              _Src = (uint *)((longlong)_Src + (ulonglong)uVar10);
              FUN_18008d290(&local_360,&local_1f8);
              uVar8 = local_3b0;
              break;
            }
          }
          goto LAB_18008cc4f;
        }
        goto LAB_18008cc88;
      case 5:
        local_270 = 0;
        uStack_26c = 0;
        uStack_264 = 0;
        uStack_260 = 0;
        uStack_25c = 0;
        uStack_258 = 0;
        uStack_254 = 0;
        uVar10 = uVar9;
        if (param_2 < uVar12 + 0x22) goto LAB_18008cc88;
        memcpy_s(&local_270,0x20,_Src,0x20);
        _Src = (uint *)((longlong)param_1 + 0x22);
        param_3[0x14] = local_270;
        param_3[0x15] = (uint)uStack_26c;
        param_3[0x16] = uStack_26c._4_4_;
        param_3[0x17] = uStack_264;
        *(ulonglong *)(param_3 + 0x18) = CONCAT44(uStack_25c,uStack_260);
        *(ulonglong *)(param_3 + 0x1a) = CONCAT44(uStack_254,uStack_258);
        uVar12 = uVar12 + 0x22;
        break;
      case 6:
        local_2e8 = 0.0;
        uStack_2e4 = 0;
        uStack_2dc = 0;
        uStack_2d4 = 0;
        uStack_2cc = 0;
        local_340 = 0.0;
        uStack_33c = 0;
        fStack_334 = 0.0;
        uStack_330 = 0;
        fStack_32c = 0.0;
        fStack_328 = 0.0;
        uStack_324 = 0;
        uStack_320 = 0;
        uStack_31c = 0;
        local_318 = 0;
        if (param_2 < uVar12 + 0x22) goto LAB_18008cc88;
        memcpy_s(&local_2e8,0x20,_Src,0x20);
        _Src = (uint *)((longlong)param_1 + 0x22);
        local_340 = local_2e8;
        uStack_33c = CONCAT44(uStack_2e4._4_4_ - (float)uStack_2d4 * fVar17,(uint)uStack_2e4);
        fStack_334 = (float)uStack_2d4 * fVar17 + uStack_2e4._4_4_;
        uStack_330 = (uint)uStack_2dc;
        fStack_32c = uStack_2dc._4_4_;
        param_3[0x1c] = (uint)local_2e8;
        param_3[0x1d] = (uint)uStack_2e4;
        param_3[0x1e] = (uint)uStack_2e4._4_4_;
        param_3[0x1f] = (uint)uStack_2dc;
        param_3[0x20] = (uint)uStack_2dc._4_4_;
        param_3[0x21] = (uint)(float)uStack_2d4;
        param_3[0x22] = uStack_2d4._4_4_;
        param_3[0x23] = uStack_2cc;
        FUN_18008d1b0(&local_390,&local_340);
        uVar12 = uVar12 + 0x22;
        break;
      default:
        goto switchD_18008c669_caseD_7;
      case 10:
        local_3b0 = 6;
        local_310 = 0.0;
        local_30c = 0;
        local_304 = 0;
        local_2fc = 0;
        local_2f4 = 0;
        local_2ec = 0;
        uVar10 = 6;
        if (param_2 < uVar12 + 0x2a) goto LAB_18008cc88;
        memcpy_s(&local_310,0x28,_Src,0x28);
        uVar4 = local_2ec;
        _Src = (uint *)((longlong)param_1 + 0x2a);
        if ((local_39c == 0) || (iVar5 = local_39c, iVar7 = param_5, param_5 == 0)) {
          iVar5 = 800;
          iVar7 = 600;
        }
        fVar22 = (float)iVar5;
        fVar16 = local_30c._4_4_ * fVar22;
        fVar23 = (float)iVar7;
        fVar18 = (float)local_304 * fVar23;
        fVar19 = local_310 * fVar22;
        fVar20 = (float)local_30c * fVar23;
        local_3e8 = local_304._4_4_ * fVar22;
        fVar25 = (float)local_2fc * fVar22;
        fVar24 = local_2fc._4_4_ * fVar23;
        local_3a4 = 0.0;
        local_3a8 = 0.0;
        local_3a0 = 0.0;
        local_3ac = 0;
        local_3c8 = &local_3a8;
        local_3d0 = &local_3a4;
        local_3d8 = local_2ec;
        local_3e0 = (float)local_2f4._4_4_;
        local_398 = local_3e8;
        FUN_18008bec0(fVar19,fVar20,fVar16,fVar18);
        fVar3 = local_3a4;
        fVar21 = local_3a8;
        local_3c8 = (float *)&local_3ac;
        local_3d0 = &local_3a0;
        local_3d8 = uVar4;
        local_3e0 = local_3a8;
        local_3e8 = local_3a4;
        FUN_18008c290(fVar19,fVar20,fVar16,fVar18);
        fVar17 = DAT_18023a6a8;
        local_310 = fVar19 / fVar22;
        local_30c = CONCAT44(fVar16 / fVar22,fVar20 / fVar23);
        fVar16 = local_398 / fVar22;
        local_304 = CONCAT44(fVar16,fVar18 / fVar23);
        fStack_32c = fVar25 / fVar22;
        fStack_328 = fVar24 / fVar23;
        local_2fc = CONCAT44(fStack_328,fStack_32c);
        local_340 = fVar3 / fVar22;
        fVar21 = fVar21 / fVar23;
        uStack_33c = CONCAT44(fVar16,fVar21);
        fStack_334 = local_3a0;
        uStack_330 = local_3ac;
        uStack_324 = (uint)local_2f4;
        local_2b0 = 0;
        local_2a8 = 0;
        local_2a0 = 0;
        _local_2c4 = CONCAT44(fVar16 - fStack_32c * DAT_18023a6a8,fVar21);
        _local_2bc = CONCAT44(local_3a0,fStack_32c * DAT_18023a6a8 + fVar16);
        local_2b4 = local_3ac;
        param_3[0x1c] = (uint)local_340;
        param_3[0x1d] = (uint)fVar21;
        param_3[0x1e] = (uint)fVar16;
        param_3[0x1f] = (uint)local_3a0;
        param_3[0x20] = local_3ac;
        param_3[0x21] = (uint)fStack_32c;
        param_3[0x22] = (uint)fStack_328;
        param_3[0x23] = (uint)local_2f4;
        local_2c8 = local_340;
        FUN_18008d1b0(&local_390,&local_2c8);
        uVar12 = uVar12 + 0x2a;
        uVar8 = local_3b0;
        break;
      case 0xb:
        local_298 = 0;
        uStack_294 = 0;
        uStack_28c = 0;
        uStack_288 = 0;
        uStack_284 = 0;
        uStack_280 = 0;
        uStack_27c = 0;
        uStack_278 = 0;
        if (param_2 < uVar12 + 0x26) goto LAB_18008cc88;
        memcpy_s(&local_298,0x24,_Src,0x24);
        _Src = (uint *)((longlong)param_1 + 0x26);
        param_3[0x24] = local_298;
        param_3[0x25] = (uint)uStack_294;
        param_3[0x26] = uStack_294._4_4_;
        param_3[0x27] = uStack_28c;
        *(ulonglong *)(param_3 + 0x28) = CONCAT44(uStack_284,uStack_288);
        *(ulonglong *)(param_3 + 0x2a) = CONCAT44(uStack_27c,uStack_280);
        param_3[0x2c] = uStack_278;
        uVar12 = uVar12 + 0x26;
        break;
      case 0xff:
        uVar6 = FUN_18008c490(param_3,bVar2,local_3b8);
        pvVar11 = local_390;
        pvVar13 = local_378;
        pvVar14 = local_360;
        goto LAB_18008cd04;
      }
      uVar15 = uVar15 + 1;
LAB_18008cc4f:
      uVar10 = uVar8;
      if ((param_2 <= uVar12) || (local_3b8 = local_3b8 + 1, param_1 = _Src, 0x3f < local_3b8))
      break;
    }
LAB_18008cc88:
    pvVar13 = local_378;
    if (uVar15 == 0) {
      uVar6 = 0xe0000018;
      pvVar11 = local_390;
      pvVar14 = local_360;
    }
    else {
      if (1 < uVar15) {
        uVar10 = 0x80;
      }
      *(undefined8 *)(param_3 + 4) = *(undefined8 *)(param_3 + 2);
      FUN_18008dd30(param_3 + 2,local_378,uStack_370);
      pvVar11 = local_390;
      *(undefined8 *)(param_3 + 10) = *(undefined8 *)(param_3 + 8);
      FUN_18008de20(param_3 + 8,local_390,uStack_388);
      pvVar14 = local_360;
      *(undefined8 *)(param_3 + 0x10) = *(undefined8 *)(param_3 + 0xe);
      FUN_18008df70(param_3 + 0xe,local_360,uStack_358);
      *param_3 = uVar10;
    }
LAB_18008cd04:
    if (pvVar14 != (void *)0x0) {
      operator_delete(pvVar14);
    }
    if (pvVar11 != (void *)0x0) {
      operator_delete(pvVar11);
    }
    if (pvVar13 != (void *)0x0) {
      operator_delete(pvVar13);
    }
  }
  return uVar6;
}

