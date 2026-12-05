
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_18008a430(undefined8 param_1,longlong *param_2,undefined8 *param_3,int *param_4)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined4 uVar7;
  undefined4 uVar8;
  undefined2 uVar9;
  longlong lVar10;
  char cVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  char *pcVar14;
  undefined2 *puVar15;
  longlong lVar16;
  void *pvVar17;
  __uint64 _Var18;
  undefined1 *puVar19;
  undefined8 *puVar20;
  undefined4 *puVar21;
  longlong *plVar22;
  longlong *plVar23;
  longlong *plVar24;
  undefined8 *puVar25;
  longlong lVar26;
  undefined8 *puVar27;
  undefined4 uVar28;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_838 [32];
  longlong local_818;
  int local_810;
  uint local_80c;
  undefined1 local_808;
  longlong *local_800;
  longlong *local_7f8;
  undefined8 local_7f0;
  int *local_7e8;
  longlong *local_7e0;
  undefined8 local_7d8;
  longlong *plStack_7d0;
  longlong *local_7c8;
  undefined8 local_7c0;
  int *local_7b8;
  longlong local_7b0;
  undefined8 *local_7a8;
  longlong *local_7a0;
  undefined **local_798;
  longlong local_790;
  longlong local_788;
  uint local_780;
  void *local_778;
  undefined8 uStack_770;
  longlong *local_760;
  longlong *local_758;
  longlong local_750;
  longlong local_748;
  uint local_720;
  void *local_718;
  undefined8 uStack_710;
  undefined1 *local_6f0;
  undefined1 local_6e8 [80];
  int local_698;
  int local_694;
  undefined **local_690;
  undefined1 *local_688;
  undefined1 local_680 [84];
  int local_62c;
  undefined8 local_628;
  undefined8 local_620;
  undefined8 local_618;
  undefined **local_610;
  undefined1 *local_608;
  undefined1 local_600 [84];
  int local_5ac;
  undefined8 local_5a8;
  undefined8 local_5a0;
  undefined8 local_598;
  undefined **local_590;
  undefined1 *local_588;
  undefined1 local_580 [84];
  int local_52c;
  undefined8 local_528;
  undefined8 local_520;
  undefined8 local_518;
  undefined **local_510;
  undefined1 *local_508;
  undefined1 local_500 [84];
  int local_4ac;
  undefined8 local_4a8;
  undefined8 local_4a0;
  undefined8 local_498;
  undefined8 local_488;
  void *local_480 [3];
  ulonglong local_468;
  undefined **local_458 [2];
  undefined1 *local_448;
  undefined1 local_440 [248];
  undefined1 *local_348;
  undefined1 local_340 [24];
  int local_328;
  char local_318 [208];
  char local_248;
  undefined1 local_247 [511];
  ulonglong local_48;
  
  local_488 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_838;
  local_7b8 = param_4;
  local_7a8 = param_3;
  FUN_18008dc90(&local_7e8);
  plVar23 = (longlong *)0x0;
  *local_7e8 = 0;
  FUN_1801043c0(&local_798);
  plVar12 = (longlong *)(*(code *)local_510[2])(&local_510);
  plVar22 = plVar23;
  if (plVar12 != (longlong *)0x0) {
    plVar12[1] = (longlong)&local_798;
    plVar12[2] = 0;
    *(undefined4 *)(plVar12 + 3) = 0;
    plVar12[4] = 0;
    plVar12[5] = 0;
    *(undefined4 *)(plVar12 + 6) = 0;
    plVar12[7] = 0;
    plVar12[8] = 0;
    plVar12[9] = 0;
    plVar12[10] = 0;
    plVar12[0xb] = 0;
    plVar12[0xc] = 0;
    *plVar12 = (longlong)tinyxml2::XMLDeclaration::vftable;
    plVar22 = plVar12;
  }
  plVar22[0xc] = (longlong)&local_510;
  FUN_180106160(&local_6f0,plVar22);
  uVar28 = FUN_180101fb0(plVar22 + 3,"xml version=\"1.0\" encoding=\"utf-8\"");
  if (plVar22[1] == local_790) {
    FUN_180103050(uVar28,plVar22);
    if (local_758 == (longlong *)0x0) {
      plVar22[9] = 0;
      local_760 = plVar22;
    }
    else {
      local_758[10] = (longlong)plVar22;
      plVar22[9] = (longlong)local_758;
    }
    plVar22[10] = 0;
    plVar22[2] = (longlong)&local_798;
    local_758 = plVar22;
  }
  local_800 = (longlong *)(*(code *)local_690[2])(&local_690);
  if (local_800 == (longlong *)0x0) {
    local_800 = (longlong *)0x0;
  }
  else {
    local_800[1] = (longlong)&local_798;
    local_800[2] = 0;
    *(undefined4 *)(local_800 + 3) = 0;
    local_800[4] = 0;
    local_800[5] = 0;
    *(undefined4 *)(local_800 + 6) = 0;
    local_800[7] = 0;
    local_800[8] = 0;
    local_800[9] = 0;
    local_800[10] = 0;
    local_800[0xb] = 0;
    local_800[0xc] = 0;
    *local_800 = (longlong)tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_800 + 0xd) = 0;
    local_800[0xe] = 0;
  }
  plVar22 = local_800;
  local_800[0xc] = (longlong)&local_690;
  FUN_180106160(&local_6f0,local_800);
  uVar28 = FUN_180101fb0(plVar22 + 3,"ModuleList");
  if (plVar22[1] == local_790) {
    uVar28 = FUN_180103050(uVar28,plVar22);
    if (local_758 == (longlong *)0x0) {
      plVar22[9] = 0;
      local_760 = plVar22;
    }
    else {
      local_758[10] = (longlong)plVar22;
      plVar22[9] = (longlong)local_758;
    }
    plVar22[10] = 0;
    plVar22[2] = (longlong)&local_798;
    local_758 = plVar22;
  }
  local_80c = 0;
  param_2 = (longlong *)*param_2;
  plVar12 = (longlong *)*param_2;
  local_7c8 = plVar12;
  local_7a0 = param_2;
  if (plVar12 != param_2) {
    do {
      local_7f0 = 0;
      local_7c8 = plVar12;
      local_7f8 = (longlong *)FUN_18001f150(uVar28,0,0);
      FUN_18008ba90(extraout_XMM0_Da,*(undefined4 *)(plVar12[2] + 0x50),&local_7f8);
      local_248 = '\0';
      memset(local_247,0,0x1ff);
      plVar23 = (longlong *)*local_7f8;
      plVar24 = local_7f8;
      if (plVar23 != local_7f8) {
        do {
          if (*(int *)(plVar23[2] + 0x30) == 3) {
            FUN_18001ec50(plVar23[2],local_480);
            sprintf_s(&local_248,0x200,"%sAlgorithm.xml");
            if (0xf < local_468) {
              operator_delete(local_480[0]);
            }
            puVar25 = (undefined8 *)0x0;
            local_7c0 = 0;
            local_80c = VM_M_GetModuleHandleById(*(undefined4 *)(plVar23[2] + 0x2c));
            if ((local_80c == 0) &&
               (local_80c = VM_M_GetCurrentConfigByFile(local_7c0,&local_248,local_7e8,0),
               local_80c == 0)) {
              puVar13 = (undefined8 *)(*(code *)local_690[2])(&local_690);
              puVar27 = puVar25;
              if (puVar13 != (undefined8 *)0x0) {
                puVar13[1] = &local_798;
                puVar13[2] = 0;
                *(undefined4 *)(puVar13 + 3) = 0;
                puVar13[4] = 0;
                puVar13[5] = 0;
                *(undefined4 *)(puVar13 + 6) = 0;
                puVar13[7] = 0;
                puVar13[8] = 0;
                puVar13[9] = 0;
                puVar13[10] = 0;
                puVar13[0xb] = 0;
                puVar13[0xc] = 0;
                *puVar13 = tinyxml2::XMLElement::vftable;
                *(undefined4 *)(puVar13 + 0xd) = 0;
                puVar13[0xe] = 0;
                puVar27 = puVar13;
              }
              puVar27[0xc] = &local_690;
              FUN_180106160(&local_6f0,puVar27);
              if ((*(uint *)(puVar27 + 3) & 0x200) != 0) {
                operator_delete__((void *)puVar27[4]);
              }
              *(undefined4 *)(puVar27 + 3) = 0;
              puVar27[4] = 0;
              puVar27[5] = 0;
              pcVar14 = operator_new(7);
              puVar27[4] = pcVar14;
              *(undefined4 *)pcVar14 = s_Module_180225474._0_4_;
              *(undefined2 *)(pcVar14 + 4) = s_Module_180225474._4_2_;
              cVar11 = s_Module_180225474[6];
              pcVar14[6] = s_Module_180225474[6];
              puVar27[5] = puVar27[4] + 6;
              *(undefined4 *)(puVar27 + 3) = 0x200;
              if (puVar27[1] == plVar22[1]) {
                FUN_180103050(cVar11,puVar27);
                if (plVar22[8] == 0) {
                  plVar22[8] = (longlong)puVar27;
                  plVar22[7] = (longlong)puVar27;
                  puVar27[9] = 0;
                }
                else {
                  *(undefined8 **)(plVar22[8] + 0x50) = puVar27;
                  puVar27[9] = plVar22[8];
                  plVar22[8] = (longlong)puVar27;
                }
                puVar27[10] = 0;
                puVar27[2] = plVar22;
              }
              puVar13 = (undefined8 *)(*(code *)local_690[2])(&local_690);
              if (puVar13 != (undefined8 *)0x0) {
                puVar13[1] = &local_798;
                puVar13[2] = 0;
                *(undefined4 *)(puVar13 + 3) = 0;
                puVar13[4] = 0;
                puVar13[5] = 0;
                *(undefined4 *)(puVar13 + 6) = 0;
                puVar13[7] = 0;
                puVar13[8] = 0;
                puVar13[9] = 0;
                puVar13[10] = 0;
                puVar13[0xb] = 0;
                puVar13[0xc] = 0;
                *puVar13 = tinyxml2::XMLElement::vftable;
                *(undefined4 *)(puVar13 + 0xd) = 0;
                puVar13[0xe] = 0;
                puVar25 = puVar13;
              }
              puVar25[0xc] = &local_690;
              FUN_180106160(&local_6f0,puVar25);
              if ((*(uint *)(puVar25 + 3) & 0x200) != 0) {
                operator_delete__((void *)puVar25[4]);
              }
              *(undefined4 *)(puVar25 + 3) = 0;
              puVar25[4] = 0;
              puVar25[5] = 0;
              puVar15 = operator_new(3);
              puVar25[4] = puVar15;
              *puVar15 = DAT_18022547c;
              *(undefined1 *)(puVar15 + 1) = DAT_18022547e;
              puVar25[5] = puVar25[4] + 2;
              *(undefined4 *)(puVar25 + 3) = 0x200;
              FUN_180101f50(local_318,200,&DAT_18021dae4,*(undefined4 *)(plVar23[2] + 0x2c));
              if (((longlong *)puVar25[7] == (longlong *)0x0) ||
                 (lVar16 = (**(code **)(*(longlong *)puVar25[7] + 0x18))(), lVar16 == 0)) {
                lVar16 = puVar25[1];
                puVar13 = (undefined8 *)(**(code **)(*(longlong *)(lVar16 + 0x208) + 0x10))();
                if (puVar13 == (undefined8 *)0x0) {
                  puVar13 = (undefined8 *)0x0;
                }
                else {
                  puVar13[1] = lVar16;
                  puVar13[2] = 0;
                  *(undefined4 *)(puVar13 + 3) = 0;
                  puVar13[4] = 0;
                  puVar13[5] = 0;
                  *(undefined4 *)(puVar13 + 6) = 0;
                  puVar13[7] = 0;
                  puVar13[8] = 0;
                  puVar13[9] = 0;
                  puVar13[10] = 0;
                  puVar13[0xb] = 0;
                  puVar13[0xc] = 0;
                  *puVar13 = tinyxml2::XMLText::vftable;
                  *(undefined1 *)(puVar13 + 0xd) = 0;
                }
                puVar13[0xc] = lVar16 + 0x208;
                FUN_180106160(lVar16 + 0xa8,puVar13);
                if ((*(uint *)(puVar13 + 3) & 0x200) != 0) {
                  operator_delete__((void *)puVar13[4]);
                }
                *(undefined4 *)(puVar13 + 3) = 0;
                puVar13[4] = 0;
                puVar13[5] = 0;
                local_818 = -1;
                do {
                  lVar16 = local_818;
                  local_818 = lVar16 + 1;
                } while (local_318[lVar16 + 1] != '\0');
                pvVar17 = operator_new(lVar16 + 2U);
                puVar13[4] = pvVar17;
                memcpy(pvVar17,local_318,lVar16 + 2U);
                puVar13[5] = local_818 + puVar13[4];
                *(undefined4 *)(puVar13 + 3) = 0x200;
                if (puVar13[1] == puVar25[1]) {
                  FUN_180103050(local_818 + puVar13[4],puVar13);
                  if (puVar25[7] == 0) {
                    puVar25[8] = puVar13;
                    puVar25[7] = puVar13;
                    puVar13[9] = 0;
                    puVar13[10] = 0;
                  }
                  else {
                    *(undefined8 **)(puVar25[7] + 0x48) = puVar13;
                    puVar13[10] = puVar25[7];
                    puVar25[7] = puVar13;
                    puVar13[9] = 0;
                  }
                  puVar13[2] = puVar25;
                }
              }
              else {
                lVar16 = puVar25[7];
                if ((*(uint *)(lVar16 + 0x18) & 0x200) != 0) {
                  operator_delete__(*(void **)(lVar16 + 0x20));
                }
                *(undefined4 *)(lVar16 + 0x18) = 0;
                *(undefined8 *)(lVar16 + 0x20) = 0;
                *(undefined8 *)(lVar16 + 0x28) = 0;
                lVar10 = -1;
                do {
                  lVar26 = lVar10;
                  lVar10 = lVar26 + 1;
                } while (local_318[lVar26 + 1] != '\0');
                pvVar17 = operator_new(lVar26 + 2);
                *(void **)(lVar16 + 0x20) = pvVar17;
                memcpy(pvVar17,local_318,lVar26 + 2);
                *(longlong *)(lVar16 + 0x28) = *(longlong *)(lVar16 + 0x20) + lVar26 + 1;
                *(undefined4 *)(lVar16 + 0x18) = 0x200;
              }
              if (puVar25[1] == puVar27[1]) {
                FUN_180103050();
                if (puVar27[8] == 0) {
                  puVar27[8] = puVar25;
                  puVar27[7] = puVar25;
                  puVar25[9] = 0;
                  puVar25[10] = 0;
                }
                else {
                  *(undefined8 **)(puVar27[8] + 0x50) = puVar25;
                  puVar25[9] = puVar27[8];
                  puVar27[8] = puVar25;
                  puVar25[10] = 0;
                }
                puVar25[2] = puVar27;
              }
              puVar13 = (undefined8 *)(*(code *)local_690[2])(&local_690);
              puVar25 = (undefined8 *)0x0;
              if (puVar13 != (undefined8 *)0x0) {
                puVar13[1] = &local_798;
                puVar13[2] = 0;
                *(undefined4 *)(puVar13 + 3) = 0;
                puVar13[4] = 0;
                puVar13[5] = 0;
                *(undefined4 *)(puVar13 + 6) = 0;
                puVar13[7] = 0;
                puVar13[8] = 0;
                puVar13[9] = 0;
                puVar13[10] = 0;
                puVar13[0xb] = 0;
                puVar13[0xc] = 0;
                *puVar13 = tinyxml2::XMLElement::vftable;
                *(undefined4 *)(puVar13 + 0xd) = 0;
                puVar13[0xe] = 0;
                puVar25 = puVar13;
              }
              puVar25[0xc] = &local_690;
              FUN_180106160(&local_6f0);
              if ((*(uint *)(puVar25 + 3) & 0x200) != 0) {
                operator_delete__((void *)puVar25[4]);
              }
              *(undefined4 *)(puVar25 + 3) = 0;
              puVar25[4] = 0;
              puVar25[5] = 0;
              pcVar14 = operator_new(0x13);
              puVar25[4] = pcVar14;
              uVar8 = s_AlgorithmParamList_1802258f8._12_4_;
              uVar7 = s_AlgorithmParamList_1802258f8._8_4_;
              uVar28 = s_AlgorithmParamList_1802258f8._4_4_;
              *(undefined4 *)pcVar14 = s_AlgorithmParamList_1802258f8._0_4_;
              *(undefined4 *)(pcVar14 + 4) = uVar28;
              *(undefined4 *)(pcVar14 + 8) = uVar7;
              *(undefined4 *)(pcVar14 + 0xc) = uVar8;
              *(undefined2 *)(pcVar14 + 0x10) = s_AlgorithmParamList_1802258f8._16_2_;
              pcVar14[0x12] = s_AlgorithmParamList_1802258f8[0x12];
              puVar25[5] = puVar25[4] + 0x12;
              *(undefined4 *)(puVar25 + 3) = 0x200;
              if (puVar25[1] == puVar27[1]) {
                FUN_180103050();
                if (puVar27[8] == 0) {
                  puVar27[8] = puVar25;
                  puVar27[7] = puVar25;
                  puVar25[9] = 0;
                }
                else {
                  *(undefined8 **)(puVar27[8] + 0x50) = puVar25;
                  puVar25[9] = puVar27[8];
                  puVar27[8] = puVar25;
                }
                puVar25[10] = 0;
                puVar25[2] = puVar27;
              }
              local_810 = 0;
              plVar22 = local_800;
              if (0 < *local_7e8) {
                do {
                  puVar27 = (undefined8 *)0x0;
                  puVar13 = (undefined8 *)(*(code *)local_690[2])(&local_690);
                  if (puVar13 != (undefined8 *)0x0) {
                    puVar13[1] = &local_798;
                    puVar13[2] = 0;
                    *(undefined4 *)(puVar13 + 3) = 0;
                    puVar13[4] = 0;
                    puVar13[5] = 0;
                    *(undefined4 *)(puVar13 + 6) = 0;
                    puVar13[7] = 0;
                    puVar13[8] = 0;
                    puVar13[9] = 0;
                    puVar13[10] = 0;
                    puVar13[0xb] = 0;
                    puVar13[0xc] = 0;
                    *puVar13 = tinyxml2::XMLElement::vftable;
                    *(undefined4 *)(puVar13 + 0xd) = 0;
                    puVar13[0xe] = 0;
                    puVar27 = puVar13;
                  }
                  puVar27[0xc] = &local_690;
                  puVar19 = local_6f0;
                  iVar2 = local_698;
                  if (local_698 < local_694 + 1) {
                    iVar2 = (local_694 + 1) * 2;
                    auVar4._8_8_ = 0;
                    auVar4._0_8_ = (longlong)iVar2;
                    _Var18 = SUB168(ZEXT816(8) * auVar4,0);
                    if (SUB168(ZEXT816(8) * auVar4,8) != 0) {
                      _Var18 = 0xffffffffffffffff;
                    }
                    puVar19 = operator_new(_Var18);
                    memcpy(puVar19,local_6f0,(longlong)local_694 << 3);
                    if (local_6f0 != local_6e8) {
                      operator_delete__(local_6f0);
                    }
                  }
                  local_698 = iVar2;
                  local_6f0 = puVar19;
                  puVar13 = (undefined8 *)0x0;
                  *(undefined8 **)(local_6f0 + (longlong)local_694 * 8) = puVar27;
                  local_694 = local_694 + 1;
                  if ((*(uint *)(puVar27 + 3) & 0x200) != 0) {
                    operator_delete__((void *)puVar27[4]);
                  }
                  *(undefined4 *)(puVar27 + 3) = 0;
                  puVar27[4] = 0;
                  puVar27[5] = 0;
                  pcVar14 = operator_new(10);
                  puVar27[4] = pcVar14;
                  *(undefined8 *)pcVar14 = s_ParamItem_180225910._0_8_;
                  uVar9 = s_ParamItem_180225910._8_2_;
                  *(undefined2 *)(pcVar14 + 8) = s_ParamItem_180225910._8_2_;
                  puVar27[5] = puVar27[4] + 9;
                  *(undefined4 *)(puVar27 + 3) = 0x200;
                  if (puVar27[1] == puVar25[1]) {
                    FUN_180103050(uVar9,puVar27);
                    if (puVar25[8] == 0) {
                      puVar25[8] = puVar27;
                      puVar25[7] = puVar27;
                      puVar27[9] = 0;
                    }
                    else {
                      *(undefined8 **)(puVar25[8] + 0x50) = puVar27;
                      puVar27[9] = puVar25[8];
                      puVar25[8] = puVar27;
                    }
                    puVar27[10] = 0;
                    puVar27[2] = puVar25;
                  }
                  puVar20 = (undefined8 *)(*(code *)local_690[2])(&local_690);
                  if (puVar20 != (undefined8 *)0x0) {
                    puVar20[1] = &local_798;
                    puVar20[2] = 0;
                    *(undefined4 *)(puVar20 + 3) = 0;
                    puVar20[4] = 0;
                    puVar20[5] = 0;
                    *(undefined4 *)(puVar20 + 6) = 0;
                    puVar20[7] = 0;
                    puVar20[8] = 0;
                    puVar20[9] = 0;
                    puVar20[10] = 0;
                    puVar20[0xb] = 0;
                    puVar20[0xc] = 0;
                    *puVar20 = tinyxml2::XMLElement::vftable;
                    *(undefined4 *)(puVar20 + 0xd) = 0;
                    puVar20[0xe] = 0;
                    puVar13 = puVar20;
                  }
                  puVar13[0xc] = &local_690;
                  if (local_698 < local_694 + 1) {
                    iVar2 = (local_694 + 1) * 2;
                    local_818 = CONCAT44(local_818._4_4_,iVar2);
                    auVar5._8_8_ = 0;
                    auVar5._0_8_ = (longlong)iVar2;
                    _Var18 = SUB168(ZEXT816(8) * auVar5,0);
                    if (SUB168(ZEXT816(8) * auVar5,8) != 0) {
                      _Var18 = 0xffffffffffffffff;
                    }
                    puVar19 = operator_new(_Var18);
                    memcpy(puVar19,local_6f0,(longlong)local_694 << 3);
                    if (local_6f0 != local_6e8) {
                      operator_delete__(local_6f0);
                    }
                    local_698 = (int)local_818;
                    local_6f0 = puVar19;
                  }
                  *(undefined8 **)(local_6f0 + (longlong)local_694 * 8) = puVar13;
                  local_694 = local_694 + 1;
                  if ((*(uint *)(puVar13 + 3) & 0x200) != 0) {
                    operator_delete__((void *)puVar13[4]);
                  }
                  puVar20 = (undefined8 *)0x0;
                  *(undefined4 *)(puVar13 + 3) = 0;
                  puVar13[4] = 0;
                  puVar13[5] = 0;
                  puVar21 = operator_new(5);
                  puVar13[4] = puVar21;
                  *puVar21 = DAT_180225480;
                  *(undefined1 *)(puVar21 + 1) = DAT_180225484;
                  puVar13[5] = puVar13[4] + 4;
                  *(undefined4 *)(puVar13 + 3) = 0x200;
                  local_7b0 = (longlong)local_810 * 0x584;
                  uVar28 = FUN_180103a80(puVar13,local_7e8 + (longlong)local_810 * 0x161 + 1);
                  if (puVar13[1] == puVar27[1]) {
                    FUN_180103050(uVar28,puVar13);
                    if (puVar27[8] == 0) {
                      puVar27[8] = puVar13;
                      puVar27[7] = puVar13;
                      puVar13[9] = 0;
                    }
                    else {
                      *(undefined8 **)(puVar27[8] + 0x50) = puVar13;
                      puVar13[9] = puVar27[8];
                      puVar27[8] = puVar13;
                    }
                    puVar13[10] = 0;
                    puVar13[2] = puVar27;
                  }
                  puVar13 = (undefined8 *)(*(code *)local_690[2])(&local_690);
                  if (puVar13 != (undefined8 *)0x0) {
                    puVar13[1] = &local_798;
                    puVar13[2] = 0;
                    *(undefined4 *)(puVar13 + 3) = 0;
                    puVar13[4] = 0;
                    puVar13[5] = 0;
                    *(undefined4 *)(puVar13 + 6) = 0;
                    puVar13[7] = 0;
                    puVar13[8] = 0;
                    puVar13[9] = 0;
                    puVar13[10] = 0;
                    puVar13[0xb] = 0;
                    puVar13[0xc] = 0;
                    *puVar13 = tinyxml2::XMLElement::vftable;
                    *(undefined4 *)(puVar13 + 0xd) = 0;
                    puVar13[0xe] = 0;
                    puVar20 = puVar13;
                  }
                  puVar20[0xc] = &local_690;
                  if (local_698 < local_694 + 1) {
                    iVar2 = (local_694 + 1) * 2;
                    local_818 = CONCAT44(local_818._4_4_,iVar2);
                    auVar6._8_8_ = 0;
                    auVar6._0_8_ = (longlong)iVar2;
                    _Var18 = SUB168(ZEXT816(8) * auVar6,0);
                    if (SUB168(ZEXT816(8) * auVar6,8) != 0) {
                      _Var18 = 0xffffffffffffffff;
                    }
                    puVar19 = operator_new(_Var18);
                    memcpy(puVar19,local_6f0,(longlong)local_694 << 3);
                    if (local_6f0 != local_6e8) {
                      operator_delete__(local_6f0);
                    }
                    local_698 = (int)local_818;
                    local_6f0 = puVar19;
                  }
                  *(undefined8 **)(local_6f0 + (longlong)local_694 * 8) = puVar20;
                  local_694 = local_694 + 1;
                  if ((*(uint *)(puVar20 + 3) & 0x200) != 0) {
                    operator_delete__((void *)puVar20[4]);
                  }
                  *(undefined4 *)(puVar20 + 3) = 0;
                  puVar20[4] = 0;
                  puVar20[5] = 0;
                  pcVar14 = operator_new(6);
                  puVar20[4] = pcVar14;
                  *(undefined4 *)pcVar14 = s_Value_18022591c._0_4_;
                  *(undefined2 *)(pcVar14 + 4) = s_Value_18022591c._4_2_;
                  puVar20[5] = puVar20[4] + 5;
                  *(undefined4 *)(puVar20 + 3) = 0x200;
                  FUN_180103a80(puVar20);
                  if (puVar20[1] == puVar27[1]) {
                    FUN_180103050();
                    if (puVar27[8] == 0) {
                      puVar27[8] = puVar20;
                      puVar27[7] = puVar20;
                      puVar20[9] = 0;
                    }
                    else {
                      *(undefined8 **)(puVar27[8] + 0x50) = puVar20;
                      puVar20[9] = puVar27[8];
                      puVar27[8] = puVar20;
                    }
                    puVar20[10] = 0;
                    puVar20[2] = puVar27;
                  }
                  local_810 = local_810 + 1;
                  plVar24 = local_7f8;
                  plVar22 = local_800;
                } while (local_810 < *local_7e8);
              }
            }
          }
          plVar23 = (longlong *)*plVar23;
          param_2 = local_7a0;
          plVar12 = local_7c8;
        } while (plVar23 != plVar24);
      }
      plVar22 = (longlong *)*local_7f8;
      *local_7f8 = (longlong)local_7f8;
      local_7f8[1] = (longlong)local_7f8;
      local_7f0 = 0;
      plVar23 = local_7f8;
      if (plVar22 != local_7f8) {
        do {
          plVar24 = (longlong *)*plVar22;
          plVar3 = (longlong *)plVar22[3];
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar23 = plVar3 + 1;
            lVar16 = *plVar23;
            *(int *)plVar23 = (int)*plVar23 + -1;
            UNLOCK();
            plVar23 = local_7f8;
            if ((int)lVar16 == 1) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              iVar2 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar23 = local_7f8;
              if (iVar2 == 1) {
                (**(code **)(*plVar3 + 8))(plVar3);
                plVar23 = local_7f8;
              }
            }
          }
          operator_delete(plVar22);
          plVar22 = plVar24;
        } while (plVar24 != plVar23);
      }
      operator_delete(plVar23);
      plVar12 = (longlong *)*plVar12;
      plVar22 = local_800;
      uVar28 = extraout_XMM0_Da_00;
    } while (plVar12 != param_2);
    plVar23 = (longlong *)(ulonglong)local_80c;
    param_4 = local_7b8;
    local_7c8 = plVar12;
  }
  FUN_180104b00(local_458);
  cVar11 = (*(code *)local_458[0][2])(local_458,&local_798);
  plVar22 = local_760;
  if (cVar11 != '\0') {
    while ((plVar22 != (longlong *)0x0 &&
           (cVar11 = (**(code **)(*plVar22 + 0x70))(plVar22,local_458), cVar11 != '\0'))) {
      plVar22 = (longlong *)plVar22[10];
    }
  }
  (*(code *)local_458[0][4])(local_458,&local_798);
  local_328 = local_328 + -1;
  *param_4 = local_328;
  if (0 < local_328) {
    pvVar17 = operator_new((longlong)local_328);
    local_7d8 = 0;
    plStack_7d0 = (longlong *)0x0;
    FUN_180071f20(&local_7d8,pvVar17,local_808);
    puVar25 = local_7a8;
    FUN_18001d870(local_7a8,&local_7d8);
    plVar22 = plStack_7d0;
    if (plStack_7d0 != (longlong *)0x0) {
      LOCK();
      plVar12 = plStack_7d0 + 1;
      lVar16 = *plVar12;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)lVar16 == 1) {
        (**(code **)*plStack_7d0)(plStack_7d0);
        LOCK();
        piVar1 = (int *)((longlong)plVar22 + 0xc);
        iVar2 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar2 == 1) {
          (**(code **)(*plStack_7d0 + 8))();
        }
      }
    }
    memcpy((void *)*puVar25,local_348,(longlong)*param_4);
  }
  local_458[0] = tinyxml2::XMLPrinter::vftable;
  if (local_348 != local_340) {
    operator_delete__(local_348);
  }
  if (local_448 != local_440) {
    operator_delete__(local_448);
  }
  local_458[0] = tinyxml2::XMLVisitor::vftable;
  local_798 = tinyxml2::XMLDocument::vftable;
  FUN_180104680(&local_798);
  local_510 = tinyxml2::MemPoolT<104>::vftable;
  while (local_4ac != 0) {
    local_4ac = local_4ac + -1;
    operator_delete(*(void **)(local_508 + (longlong)local_4ac * 8));
  }
  local_4a8 = 0;
  local_4a0 = 0;
  local_498 = 0;
  if (local_508 != local_500) {
    operator_delete__(local_508);
  }
  local_510 = tinyxml2::MemPool::vftable;
  local_590 = tinyxml2::MemPoolT<112>::vftable;
  while (local_52c != 0) {
    local_52c = local_52c + -1;
    operator_delete(*(void **)(local_588 + (longlong)local_52c * 8));
  }
  local_528 = 0;
  local_520 = 0;
  local_518 = 0;
  if (local_588 != local_580) {
    operator_delete__(local_588);
  }
  local_590 = tinyxml2::MemPool::vftable;
  local_610 = tinyxml2::MemPoolT<80>::vftable;
  while (local_5ac != 0) {
    local_5ac = local_5ac + -1;
    operator_delete(*(void **)(local_608 + (longlong)local_5ac * 8));
  }
  local_5a8 = 0;
  local_5a0 = 0;
  local_598 = 0;
  if (local_608 != local_600) {
    operator_delete__(local_608);
  }
  local_610 = tinyxml2::MemPool::vftable;
  local_690 = tinyxml2::MemPoolT<120>::vftable;
  while (local_62c != 0) {
    local_62c = local_62c + -1;
    operator_delete(*(void **)(local_688 + (longlong)local_62c * 8));
  }
  local_628 = 0;
  local_620 = 0;
  local_618 = 0;
  if (local_688 != local_680) {
    operator_delete__(local_688);
  }
  local_690 = tinyxml2::MemPool::vftable;
  if (local_6f0 != local_6e8) {
    operator_delete__(local_6f0);
  }
  if ((local_720 & 0x200) != 0) {
    operator_delete__(local_718);
  }
  local_720 = 0;
  local_718 = (void *)0x0;
  uStack_710 = 0;
  local_798 = tinyxml2::XMLNode::vftable;
  FUN_180102a40(&local_798);
  if (local_788 != 0) {
    if (&local_798 == *(undefined ****)(local_788 + 0x38)) {
      *(undefined ***)(local_788 + 0x38) = (*(undefined ****)(local_788 + 0x38))[10];
    }
    if (&local_798 == *(undefined ****)(local_788 + 0x40)) {
      *(undefined ***)(local_788 + 0x40) = (*(undefined ****)(local_788 + 0x40))[9];
    }
    if (local_750 != 0) {
      *(longlong *)(local_750 + 0x50) = local_748;
    }
    if (local_748 != 0) {
      *(longlong *)(local_748 + 0x48) = local_750;
    }
    local_748 = 0;
    local_750 = 0;
    local_788 = 0;
  }
  if ((local_780 & 0x200) != 0) {
    operator_delete__(local_778);
  }
  local_780 = 0;
  local_778 = (void *)0x0;
  uStack_770 = 0;
  if (local_7e0 != (longlong *)0x0) {
    LOCK();
    plVar22 = local_7e0 + 1;
    lVar16 = *plVar22;
    *(int *)plVar22 = (int)*plVar22 + -1;
    UNLOCK();
    if ((int)lVar16 == 1) {
      (**(code **)*local_7e0)(local_7e0);
      LOCK();
      piVar1 = (int *)((longlong)local_7e0 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*local_7e0 + 8))(local_7e0);
      }
    }
  }
  return plVar23;
}

