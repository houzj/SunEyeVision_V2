
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801435c0(undefined1 param_1)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  ulonglong uVar4;
  longlong *plVar5;
  int iVar6;
  errno_t eVar7;
  undefined8 uVar8;
  ulonglong *_Src;
  undefined8 *puVar9;
  longlong lVar10;
  ushort *puVar11;
  wchar_t ****_Filename;
  ushort *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  uint uVar15;
  ulonglong uVar16;
  uint uVar17;
  undefined1 auStack_358 [32];
  longlong local_338;
  undefined8 *local_328;
  undefined8 local_320;
  uint local_318;
  longlong local_310;
  longlong *plStack_308;
  undefined2 *local_300;
  undefined2 *local_2f8;
  undefined8 *local_2f0;
  undefined8 *local_2e8;
  undefined8 *local_2e0;
  ushort *local_2d8;
  ushort *local_2d0;
  undefined8 *local_2c8;
  undefined8 *local_2c0;
  ushort *local_2b8;
  ushort *local_2b0;
  undefined8 *local_2a8;
  undefined2 local_2a0 [8];
  undefined8 local_290;
  undefined8 local_288;
  undefined1 local_280 [16];
  undefined8 local_270;
  undefined8 local_268;
  undefined8 local_260;
  undefined1 local_258 [8];
  void *local_250 [2];
  ulonglong local_240;
  ulonglong local_238;
  ushort local_230;
  undefined6 uStack_22e;
  ulonglong local_220;
  ulonglong local_218;
  ushort local_210;
  undefined6 uStack_20e;
  ulonglong local_200;
  ulonglong local_1f8;
  ushort local_1f0;
  undefined6 uStack_1ee;
  ulonglong local_1e0;
  ulonglong local_1d8;
  ushort local_1d0;
  undefined6 uStack_1ce;
  ulonglong local_1c0;
  ulonglong local_1b8;
  ulonglong local_1b0 [2];
  undefined8 local_1a0;
  ulonglong local_198;
  undefined2 local_190;
  undefined6 uStack_18e;
  undefined8 local_180;
  ulonglong local_178;
  undefined2 local_170;
  undefined6 uStack_16e;
  undefined8 local_160;
  ulonglong local_158;
  undefined2 local_150;
  undefined6 uStack_14e;
  longlong local_140;
  ulonglong local_138;
  wchar_t ***local_130 [3];
  ulonglong local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  undefined8 local_100;
  ulonglong local_f8;
  undefined2 local_f0;
  undefined6 uStack_ee;
  undefined8 local_e0;
  ulonglong local_d8;
  undefined2 local_d0;
  undefined6 uStack_ce;
  undefined8 local_c0;
  ulonglong local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_260 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_358;
  local_318 = 0;
  uVar8 = FUN_18008f660();
  local_138 = 7;
  local_140 = 0;
  local_150 = 0;
  FUN_18003efa0(&local_150,uVar8,0,0xffffffffffffffff);
  FUN_18008f4e0(&local_f0);
  uVar17 = 2;
  if (local_140 == 0) {
    _Src = (ulonglong *)FUN_18008f4e0(&local_d0);
    local_318 = 1;
    uVar15 = 1;
  }
  else {
    local_198 = 7;
    local_1a0 = 0;
    local_1b0[0]._0_2_ = 0;
    FUN_18003efa0(local_1b0,&local_150,0,0xffffffffffffffff);
    _Src = local_1b0;
    local_318 = 2;
    uVar15 = uVar17;
  }
  local_238 = 7;
  local_240 = 0;
  local_250[0] = (void *)((ulonglong)local_250[0] & 0xffffffffffff0000);
  if (_Src[3] < 8) {
    if (_Src[2] + 1 != 0) {
      memmove(local_250,_Src,(_Src[2] + 1) * 2);
    }
  }
  else {
    local_250[0] = (void *)*_Src;
    *_Src = 0;
  }
  local_240 = _Src[2];
  local_238 = _Src[3];
  _Src[3] = 7;
  _Src[2] = 0;
  *(undefined2 *)_Src = 0;
  if ((uVar15 & 2) != 0) {
    uVar15 = uVar15 & 0xfffffffd;
    local_318 = uVar15;
    if (7 < local_198) {
      operator_delete((void *)CONCAT62(local_1b0[0]._2_6_,(undefined2)local_1b0[0]));
    }
    local_198 = 7;
    local_1a0 = 0;
    local_1b0[0]._0_2_ = 0;
  }
  if ((uVar15 & 1) != 0) {
    if (7 < local_b8) {
      operator_delete((void *)CONCAT62(uStack_ce,local_d0));
    }
    local_b8 = 7;
    local_c0 = 0;
    local_d0 = 0;
  }
  local_328 = (undefined8 *)0x0;
  local_320 = 0;
  local_328 = (undefined8 *)FUN_180070560();
  local_1f8 = 7;
  local_200 = 0;
  local_210 = 0;
  FUN_18003f2e0(&local_210,L"frame_log_n",0xb);
  cVar3 = *(char *)((longlong)local_328[1] + 0x19);
  puVar9 = (undefined8 *)local_328[1];
  puVar13 = local_328;
  while (puVar14 = puVar9, cVar3 == '\0') {
    puVar11 = (ushort *)(puVar14 + 4);
    puVar12 = &local_210;
    if (7 < local_1f8) {
      puVar12 = (ushort *)CONCAT62(uStack_20e,local_210);
    }
    uVar4 = puVar14[6];
    if (7 < (ulonglong)puVar14[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    uVar16 = local_200;
    if (uVar4 < local_200) {
      uVar16 = uVar4;
    }
    for (; uVar15 = 0, uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar11 != *puVar12) {
        uVar15 = 1;
        if (*puVar11 < *puVar12) {
          uVar15 = 0xffffffff;
        }
        break;
      }
      puVar11 = puVar11 + 1;
      puVar12 = puVar12 + 1;
    }
    if (uVar15 == 0) {
      if (uVar4 < local_200) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(uVar4 != local_200);
      }
    }
    if ((int)uVar15 < 0) {
      puVar9 = (undefined8 *)puVar14[2];
      puVar14 = puVar13;
    }
    else {
      puVar9 = (undefined8 *)*puVar14;
    }
    cVar3 = *(char *)((longlong)puVar9 + 0x19);
    puVar13 = puVar14;
  }
  if (puVar13 == local_328) {
LAB_180143910:
    local_2b8 = &local_210;
    local_338 = FUN_1800ab6c0(&local_328);
    FUN_1800ab720(&local_328,&local_2a8,puVar13,local_338 + 0x20);
    puVar13 = local_2a8;
  }
  else {
    puVar11 = (ushort *)(puVar13 + 4);
    uVar4 = puVar13[6];
    if (7 < (ulonglong)puVar13[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    puVar12 = &local_210;
    if (7 < local_1f8) {
      puVar12 = (ushort *)CONCAT62(uStack_20e,local_210);
    }
    uVar16 = uVar4;
    if (local_200 < uVar4) {
      uVar16 = local_200;
    }
    for (; uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar12 != *puVar11) {
        uVar15 = 1;
        if (*puVar12 < *puVar11) {
          uVar15 = 0xffffffff;
        }
        goto LAB_1801438ed;
      }
      puVar12 = puVar12 + 1;
      puVar11 = puVar11 + 1;
    }
    uVar15 = 0;
LAB_1801438ed:
    if (uVar15 == 0) {
      if (local_200 < uVar4) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(local_200 != uVar4);
      }
    }
    if ((int)uVar15 < 0) goto LAB_180143910;
  }
  *(undefined4 *)(puVar13 + 8) = 6;
  if (7 < local_1f8) {
    operator_delete((void *)CONCAT62(uStack_20e,local_210));
  }
  local_1b8 = 7;
  local_1c0 = 0;
  local_1d0 = 0;
  FUN_18003f2e0(&local_1d0,L"frame_log_e",0xb);
  cVar3 = *(char *)((longlong)local_328[1] + 0x19);
  puVar9 = (undefined8 *)local_328[1];
  puVar13 = local_328;
  while (puVar14 = puVar9, cVar3 == '\0') {
    puVar11 = (ushort *)(puVar14 + 4);
    puVar12 = &local_1d0;
    if (7 < local_1b8) {
      puVar12 = (ushort *)CONCAT62(uStack_1ce,local_1d0);
    }
    uVar4 = puVar14[6];
    if (7 < (ulonglong)puVar14[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    uVar16 = local_1c0;
    if (uVar4 < local_1c0) {
      uVar16 = uVar4;
    }
    for (; uVar15 = 0, uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar11 != *puVar12) {
        uVar15 = 1;
        if (*puVar11 < *puVar12) {
          uVar15 = 0xffffffff;
        }
        break;
      }
      puVar11 = puVar11 + 1;
      puVar12 = puVar12 + 1;
    }
    if (uVar15 == 0) {
      if (uVar4 < local_1c0) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(uVar4 != local_1c0);
      }
    }
    if ((int)uVar15 < 0) {
      puVar9 = (undefined8 *)puVar14[2];
      puVar14 = puVar13;
    }
    else {
      puVar9 = (undefined8 *)*puVar14;
    }
    cVar3 = *(char *)((longlong)puVar9 + 0x19);
    puVar13 = puVar14;
  }
  if (puVar13 == local_328) {
LAB_180143ae1:
    local_2b0 = &local_1d0;
    local_338 = FUN_1800ab6c0(&local_328);
    FUN_1800ab720(&local_328,&local_2f0,puVar13,local_338 + 0x20);
    puVar13 = local_2f0;
  }
  else {
    puVar11 = (ushort *)(puVar13 + 4);
    uVar4 = puVar13[6];
    if (7 < (ulonglong)puVar13[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    puVar12 = &local_1d0;
    if (7 < local_1b8) {
      puVar12 = (ushort *)CONCAT62(uStack_1ce,local_1d0);
    }
    uVar16 = uVar4;
    if (local_1c0 < uVar4) {
      uVar16 = local_1c0;
    }
    for (; uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar12 != *puVar11) {
        uVar15 = 1;
        if (*puVar12 < *puVar11) {
          uVar15 = 0xffffffff;
        }
        goto LAB_180143abe;
      }
      puVar12 = puVar12 + 1;
      puVar11 = puVar11 + 1;
    }
    uVar15 = 0;
LAB_180143abe:
    if (uVar15 == 0) {
      if (local_1c0 < uVar4) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(local_1c0 != uVar4);
      }
    }
    if ((int)uVar15 < 0) goto LAB_180143ae1;
  }
  *(undefined4 *)(puVar13 + 8) = 4;
  if (7 < local_1b8) {
    operator_delete((void *)CONCAT62(uStack_1ce,local_1d0));
  }
  local_1d8 = 7;
  local_1e0 = 0;
  local_1f0 = 0;
  FUN_18003f2e0(&local_1f0,L"frame_log_w",0xb);
  cVar3 = *(char *)((longlong)local_328[1] + 0x19);
  puVar9 = (undefined8 *)local_328[1];
  puVar13 = local_328;
  while (puVar14 = puVar9, cVar3 == '\0') {
    puVar11 = (ushort *)(puVar14 + 4);
    puVar12 = &local_1f0;
    if (7 < local_1d8) {
      puVar12 = (ushort *)CONCAT62(uStack_1ee,local_1f0);
    }
    uVar4 = puVar14[6];
    if (7 < (ulonglong)puVar14[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    uVar16 = local_1e0;
    if (uVar4 < local_1e0) {
      uVar16 = uVar4;
    }
    for (; uVar15 = 0, uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar11 != *puVar12) {
        uVar15 = 1;
        if (*puVar11 < *puVar12) {
          uVar15 = 0xffffffff;
        }
        break;
      }
      puVar11 = puVar11 + 1;
      puVar12 = puVar12 + 1;
    }
    if (uVar15 == 0) {
      if (uVar4 < local_1e0) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(uVar4 != local_1e0);
      }
    }
    if ((int)uVar15 < 0) {
      puVar9 = (undefined8 *)puVar14[2];
      puVar14 = puVar13;
    }
    else {
      puVar9 = (undefined8 *)*puVar14;
    }
    cVar3 = *(char *)((longlong)puVar9 + 0x19);
    puVar13 = puVar14;
  }
  if (puVar13 != local_328) {
    puVar11 = (ushort *)(puVar13 + 4);
    uVar4 = puVar13[6];
    if (7 < (ulonglong)puVar13[7]) {
      puVar11 = *(ushort **)puVar11;
    }
    puVar12 = &local_1f0;
    if (7 < local_1d8) {
      puVar12 = (ushort *)CONCAT62(uStack_1ee,local_1f0);
    }
    uVar16 = uVar4;
    if (local_1e0 < uVar4) {
      uVar16 = local_1e0;
    }
    for (; uVar16 != 0; uVar16 = uVar16 - 1) {
      if (*puVar12 != *puVar11) {
        uVar15 = 1;
        if (*puVar12 < *puVar11) {
          uVar15 = 0xffffffff;
        }
        goto LAB_180143c8d;
      }
      puVar12 = puVar12 + 1;
      puVar11 = puVar11 + 1;
    }
    uVar15 = 0;
LAB_180143c8d:
    if (uVar15 == 0) {
      if (local_1e0 < uVar4) {
        uVar15 = 0xffffffff;
      }
      else {
        uVar15 = (uint)(local_1e0 != uVar4);
      }
    }
    if (-1 < (int)uVar15) goto LAB_180143ce6;
  }
  local_2d0 = &local_1f0;
  local_338 = FUN_1800ab6c0(&local_328);
  FUN_1800ab720(&local_328,&local_2e0,puVar13,local_338 + 0x20);
  puVar13 = local_2e0;
LAB_180143ce6:
  *(undefined4 *)(puVar13 + 8) = 3;
  if (7 < local_1d8) {
    operator_delete((void *)CONCAT62(uStack_1ee,local_1f0));
  }
  local_218 = 7;
  local_220 = 0;
  local_230 = 0;
  FUN_18003f2e0(&local_230,L"frame_log_i",0xb);
  puVar9 = local_328;
  if (*(char *)((longlong)local_328[1] + 0x19) == '\0') {
    puVar14 = local_328;
    puVar13 = (undefined8 *)local_328[1];
    do {
      puVar9 = puVar13;
      puVar11 = (ushort *)(puVar9 + 4);
      puVar12 = &local_230;
      if (7 < local_218) {
        puVar12 = (ushort *)CONCAT62(uStack_22e,local_230);
      }
      uVar4 = puVar9[6];
      if (7 < (ulonglong)puVar9[7]) {
        puVar11 = *(ushort **)puVar11;
      }
      uVar16 = local_220;
      if (uVar4 < local_220) {
        uVar16 = uVar4;
      }
      for (; uVar15 = 0, uVar16 != 0; uVar16 = uVar16 - 1) {
        if (*puVar11 != *puVar12) {
          uVar15 = 1;
          if (*puVar11 < *puVar12) {
            uVar15 = 0xffffffff;
          }
          break;
        }
        puVar11 = puVar11 + 1;
        puVar12 = puVar12 + 1;
      }
      if (uVar15 == 0) {
        if (uVar4 < local_220) {
          uVar15 = 0xffffffff;
        }
        else {
          uVar15 = (uint)(uVar4 != local_220);
        }
      }
      if ((int)uVar15 < 0) {
        puVar13 = (undefined8 *)puVar9[2];
        puVar9 = puVar14;
      }
      else {
        puVar13 = (undefined8 *)*puVar9;
      }
      puVar14 = puVar9;
    } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
  }
  if ((puVar9 == local_328) || (iVar6 = FUN_1800ab630(&local_230,puVar9 + 4), iVar6 < 0)) {
    local_2d8 = &local_230;
    local_338 = FUN_1800ab6c0(&local_328);
    FUN_1800ab720(&local_328,&local_2c8,puVar9,local_338 + 0x20);
    puVar9 = local_2c8;
  }
  *(undefined4 *)(puVar9 + 8) = 2;
  if (7 < local_218) {
    operator_delete((void *)CONCAT62(uStack_22e,local_230));
  }
  local_158 = 7;
  local_160 = 0;
  local_170 = 0;
  FUN_18003f2e0(&local_170,L"frame_log_d",0xb);
  puVar9 = (undefined8 *)FUN_1800ab0c0(&local_328,&local_170);
  if ((puVar9 == local_328) || (iVar6 = FUN_1800ab630(&local_170,puVar9 + 4), iVar6 < 0)) {
    local_300 = &local_170;
    local_338 = FUN_1800ab6c0(&local_328);
    FUN_1800ab720(&local_328,&local_2c0,puVar9,local_338 + 0x20);
    puVar9 = local_2c0;
  }
  *(undefined4 *)(puVar9 + 8) = 1;
  if (7 < local_158) {
    operator_delete((void *)CONCAT62(uStack_16e,local_170));
  }
  local_178 = 7;
  local_180 = 0;
  local_190 = 0;
  FUN_18003f2e0(&local_190,L"frame_log_t",0xb);
  puVar9 = (undefined8 *)FUN_1800ab0c0(&local_328,&local_190);
  if ((puVar9 == local_328) || (iVar6 = FUN_1800ab630(&local_190,puVar9 + 4), iVar6 < 0)) {
    local_2f8 = &local_190;
    local_338 = FUN_1800ab6c0(&local_328);
    FUN_1800ab720(&local_328,&local_2e8,puVar9,local_338 + 0x20);
    puVar9 = local_2e8;
  }
  *(undefined4 *)(puVar9 + 8) = 0;
  if (7 < local_178) {
    operator_delete((void *)CONCAT62(uStack_18e,local_190));
  }
  puVar9 = (undefined8 *)*local_328;
  if (puVar9 != local_328) {
    do {
      uVar8 = FUN_18003ece0(local_70,&local_f0,&DAT_18021dc58);
      FUN_1800ab5d0(local_130,uVar8,puVar9 + 4);
      if (7 < local_58) {
        operator_delete(local_70[0]);
      }
      _Filename = local_130;
      if (7 < local_118) {
        _Filename = (wchar_t ****)local_130[0];
      }
      eVar7 = _waccess_s((wchar_t *)_Filename,0);
      if (eVar7 == 0) {
        uVar17 = *(uint *)(puVar9 + 8);
        if (7 < local_118) {
          operator_delete(local_130[0]);
        }
        break;
      }
      if (7 < local_118) {
        operator_delete(local_130[0]);
      }
      if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
        puVar13 = (undefined8 *)puVar9[2];
        if (*(char *)((longlong)puVar13 + 0x19) == '\0') {
          cVar3 = *(char *)((longlong)*puVar13 + 0x19);
          puVar9 = puVar13;
          puVar13 = (undefined8 *)*puVar13;
          while (cVar3 == '\0') {
            cVar3 = *(char *)((longlong)*puVar13 + 0x19);
            puVar9 = puVar13;
            puVar13 = (undefined8 *)*puVar13;
          }
        }
        else {
          cVar3 = *(char *)((longlong)puVar9[1] + 0x19);
          puVar14 = (undefined8 *)puVar9[1];
          puVar13 = puVar9;
          while ((puVar9 = puVar14, cVar3 == '\0' && (puVar13 == (undefined8 *)puVar9[2]))) {
            cVar3 = *(char *)((longlong)puVar9[1] + 0x19);
            puVar14 = (undefined8 *)puVar9[1];
            puVar13 = puVar9;
          }
        }
      }
    } while (puVar9 != local_328);
  }
  local_288 = 7;
  local_290 = 0;
  local_2a0[0] = 0;
  FUN_18003efa0(local_2a0,local_250,0,0xffffffffffffffff);
  uVar8 = FUN_1800dabb0(&local_b0,local_2a0,1);
  uVar8 = FUN_18001f730(&local_90,uVar8,&DAT_1802387a4);
  FUN_18001f730(&local_110,uVar8,"ModuleFrame.log");
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  local_268 = 0xf;
  local_270 = 0;
  local_280[0] = 0;
  FUN_180006470(local_280,&local_110,0,0xffffffffffffffff);
  puVar9 = (undefined8 *)FUN_1800daaf0(local_50,local_280,DAT_1802a66c4 == 1);
  if (7 < (ulonglong)puVar9[3]) {
    puVar9 = (undefined8 *)*puVar9;
  }
  uVar8 = FUN_18001db50();
  FUN_18015ab70(uVar8,puVar9,param_1);
  if (7 < local_38) {
    operator_delete(local_50[0]);
  }
  lVar10 = FUN_18001db50();
  local_310 = 0;
  plStack_308 = (longlong *)0x0;
  uVar8 = *(undefined8 *)(lVar10 + 8);
  if (*(longlong *)(lVar10 + 0x10) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(lVar10 + 0x10) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_310,uVar8);
  plVar5 = plStack_308;
  if (local_310 != 0) {
    LOCK();
    *(uint *)(local_310 + 0x40) = uVar17;
    UNLOCK();
  }
  if (plStack_308 != (longlong *)0x0) {
    LOCK();
    plVar2 = plStack_308 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plStack_308)(plStack_308);
      LOCK();
      piVar1 = (int *)((longlong)plVar5 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_308 + 8))();
      }
    }
  }
  if (0xf < local_f8) {
    operator_delete((void *)CONCAT71(uStack_10f,local_110));
  }
  local_f8 = 0xf;
  local_100 = 0;
  local_110 = 0;
  FUN_1800aafc0(&local_328,local_258,*local_328,local_328);
  operator_delete(local_328);
  if (7 < local_238) {
    operator_delete(local_250[0]);
  }
  local_238 = 7;
  local_240 = 0;
  local_250[0] = (void *)((ulonglong)local_250[0] & 0xffffffffffff0000);
  if (7 < local_d8) {
    operator_delete((void *)CONCAT62(uStack_ee,local_f0));
  }
  local_d8 = 7;
  local_e0 = 0;
  local_f0 = 0;
  if (7 < local_138) {
    operator_delete((void *)CONCAT62(uStack_14e,local_150));
  }
  return;
}

