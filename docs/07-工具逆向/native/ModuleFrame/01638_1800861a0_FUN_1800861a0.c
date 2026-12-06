
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1800861a0(undefined8 param_1,longlong *param_2,undefined8 param_3,int *param_4)

{
  longlong **pplVar1;
  int *piVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  longlong lVar6;
  undefined2 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  char cVar10;
  int iVar11;
  undefined8 *puVar12;
  undefined1 *puVar13;
  char *pcVar14;
  undefined8 uVar15;
  longlong lVar16;
  void *pvVar17;
  longlong *plVar18;
  undefined8 *puVar19;
  longlong lVar20;
  undefined8 *puVar21;
  longlong lVar22;
  ulonglong uVar23;
  undefined8 uVar24;
  undefined8 uVar25;
  ulonglong uVar26;
  undefined4 *puVar27;
  undefined8 uVar28;
  void *_Dst;
  longlong *plVar29;
  longlong *plVar30;
  longlong *plVar31;
  __uint64 _Var32;
  longlong lVar34;
  undefined4 uVar35;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_11b8 [32];
  undefined4 *local_1198;
  ulonglong local_1188;
  uint local_1180;
  undefined1 local_117c [4];
  undefined4 local_1178 [2];
  undefined8 *local_1170;
  undefined1 local_1168 [8];
  undefined1 local_1160 [8];
  undefined1 local_1158 [8];
  undefined1 local_1150 [8];
  longlong *local_1148;
  longlong local_1140;
  longlong *local_1138;
  undefined8 local_1130;
  longlong *local_1128;
  undefined8 local_1120;
  undefined8 *local_1118;
  undefined8 *local_1110;
  undefined1 local_1108 [8];
  undefined8 *local_1100;
  undefined1 local_10f8 [8];
  undefined8 *local_10f0;
  longlong *local_10e8;
  undefined1 local_10e0 [8];
  undefined8 *local_10d8;
  longlong *local_10d0 [2];
  undefined1 local_10c0 [8];
  longlong *local_10b8;
  undefined8 local_10b0;
  int *local_10a8;
  longlong local_10a0;
  undefined1 local_1098 [16];
  undefined1 local_1088 [16];
  undefined4 local_1078 [4];
  longlong *local_1068 [2];
  undefined1 local_1058 [16];
  longlong local_1048;
  int *local_1040;
  undefined8 local_1038;
  longlong local_1030 [3];
  undefined1 local_1018 [8];
  longlong local_1010;
  undefined8 *local_fe0;
  undefined8 *local_fd8;
  undefined1 *local_f70;
  undefined1 local_f68 [80];
  int local_f18;
  int local_f14;
  longlong local_f10 [48];
  longlong local_d90 [17];
  undefined1 local_d08 [16];
  undefined1 local_cf8 [16];
  undefined8 local_ce8;
  undefined1 local_ce0 [16];
  undefined1 local_cd0;
  undefined7 uStack_ccf;
  longlong local_cc0;
  ulonglong local_cb8;
  undefined1 local_cb0 [32];
  void *local_c90 [3];
  ulonglong local_c78;
  undefined1 local_c70 [32];
  void *local_c50 [3];
  ulonglong local_c38;
  void *local_c30 [3];
  ulonglong local_c18;
  void *local_c10 [3];
  ulonglong local_bf8;
  void *local_bf0 [3];
  ulonglong local_bd8;
  void *local_bd0 [3];
  ulonglong local_bb8;
  undefined1 local_bb0 [32];
  undefined1 local_b90 [32];
  undefined1 local_b70 [32];
  undefined1 local_b50 [32];
  undefined1 local_b30 [40];
  undefined1 local_b08 [320];
  undefined8 local_9c8;
  undefined8 uStack_9c0;
  undefined8 local_9b8;
  undefined8 uStack_9b0;
  undefined8 local_9a8;
  undefined8 uStack_9a0;
  char local_998;
  undefined1 local_997 [127];
  undefined1 local_918 [208];
  char local_848;
  undefined1 local_847 [1023];
  undefined1 local_448;
  undefined1 local_447 [1023];
  ulonglong local_48;
  undefined8 uStack_40;
  __uint64 _Var33;
  
  uStack_40 = 0x1800861be;
  local_ce8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_11b8;
  local_1040 = param_4;
  local_1038 = param_3;
  FUN_1801043c0(local_1018);
  puVar12 = (undefined8 *)(**(code **)(local_d90[0] + 0x10))(local_d90);
  puVar19 = (undefined8 *)0x0;
  puVar21 = puVar19;
  if (puVar12 != (undefined8 *)0x0) {
    puVar12[1] = local_1018;
    puVar12[2] = 0;
    *(undefined4 *)(puVar12 + 3) = 0;
    puVar12[4] = 0;
    puVar12[5] = 0;
    *(undefined4 *)(puVar12 + 6) = 0;
    puVar12[7] = 0;
    puVar12[8] = 0;
    puVar12[9] = 0;
    puVar12[10] = 0;
    puVar12[0xb] = 0;
    puVar12[0xc] = 0;
    *puVar12 = tinyxml2::XMLDeclaration::vftable;
    puVar21 = puVar12;
  }
  puVar21[0xc] = local_d90;
  FUN_180106160(&local_f70,puVar21);
  uVar35 = FUN_180101fb0(puVar21 + 3,"xml version=\"1.0\" encoding=\"utf-8\"");
  if (puVar21[1] == local_1010) {
    FUN_180103050(uVar35,puVar21);
    if (local_fd8 == (undefined8 *)0x0) {
      puVar21[9] = 0;
      local_fe0 = puVar21;
    }
    else {
      local_fd8[10] = puVar21;
      puVar21[9] = local_fd8;
    }
    puVar21[10] = 0;
    puVar21[2] = local_1018;
    local_fd8 = puVar21;
  }
  puVar12 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  puVar21 = puVar19;
  if (puVar12 != (undefined8 *)0x0) {
    puVar12[1] = local_1018;
    puVar12[2] = 0;
    *(undefined4 *)(puVar12 + 3) = 0;
    puVar12[4] = 0;
    puVar12[5] = 0;
    *(undefined4 *)(puVar12 + 6) = 0;
    puVar12[7] = 0;
    puVar12[8] = 0;
    puVar12[9] = 0;
    puVar12[10] = 0;
    puVar12[0xb] = 0;
    puVar12[0xc] = 0;
    *puVar12 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(puVar12 + 0xd) = 0;
    puVar12[0xe] = 0;
    puVar21 = puVar12;
  }
  puVar21[0xc] = local_f10;
  FUN_180106160(&local_f70,puVar21);
  uVar35 = FUN_180101fb0(puVar21 + 3,"Topology");
  if (puVar21[1] == local_1010) {
    FUN_180103050(uVar35,puVar21);
    if (local_fd8 == (undefined8 *)0x0) {
      puVar21[9] = 0;
      local_fe0 = puVar21;
    }
    else {
      local_fd8[10] = puVar21;
      puVar21[9] = local_fd8;
    }
    puVar21[10] = 0;
    puVar21[2] = local_1018;
    local_fd8 = puVar21;
  }
  local_1110 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  if (local_1110 == (undefined8 *)0x0) {
    local_1110 = (undefined8 *)0x0;
  }
  else {
    local_1110[1] = local_1018;
    local_1110[2] = 0;
    *(undefined4 *)(local_1110 + 3) = 0;
    local_1110[4] = 0;
    local_1110[5] = 0;
    *(undefined4 *)(local_1110 + 6) = 0;
    local_1110[7] = 0;
    local_1110[8] = 0;
    local_1110[9] = 0;
    local_1110[10] = 0;
    local_1110[0xb] = 0;
    local_1110[0xc] = 0;
    *local_1110 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_1110 + 0xd) = 0;
    local_1110[0xe] = 0;
  }
  puVar12 = local_1110;
  local_1110[0xc] = local_f10;
  FUN_180106160(&local_f70,local_1110);
  FUN_180101fb0(puVar12 + 3,"ProcedureList");
  FUN_180102c10(puVar21,puVar12);
  local_10f0 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  if (local_10f0 == (undefined8 *)0x0) {
    local_10f0 = (undefined8 *)0x0;
  }
  else {
    local_10f0[1] = local_1018;
    local_10f0[2] = 0;
    *(undefined4 *)(local_10f0 + 3) = 0;
    local_10f0[4] = 0;
    local_10f0[5] = 0;
    *(undefined4 *)(local_10f0 + 6) = 0;
    local_10f0[7] = 0;
    local_10f0[8] = 0;
    local_10f0[9] = 0;
    local_10f0[10] = 0;
    local_10f0[0xb] = 0;
    local_10f0[0xc] = 0;
    *local_10f0 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_10f0 + 0xd) = 0;
    local_10f0[0xe] = 0;
  }
  puVar8 = local_10f0;
  local_10f0[0xc] = local_f10;
  FUN_180106160(&local_f70,local_10f0);
  FUN_180101fb0(puVar8 + 3,"SubscriptionList");
  FUN_180102c10(puVar21,puVar8);
  local_1100 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  if (local_1100 == (undefined8 *)0x0) {
    local_1100 = (undefined8 *)0x0;
  }
  else {
    local_1100[1] = local_1018;
    local_1100[2] = 0;
    *(undefined4 *)(local_1100 + 3) = 0;
    local_1100[4] = 0;
    local_1100[5] = 0;
    *(undefined4 *)(local_1100 + 6) = 0;
    local_1100[7] = 0;
    local_1100[8] = 0;
    local_1100[9] = 0;
    local_1100[10] = 0;
    local_1100[0xb] = 0;
    local_1100[0xc] = 0;
    *local_1100 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_1100 + 0xd) = 0;
    local_1100[0xe] = 0;
  }
  puVar8 = local_1100;
  local_1100[0xc] = local_f10;
  FUN_180106160(&local_f70,local_1100);
  FUN_180101fb0(puVar8 + 3,"BranchList");
  FUN_180102c10(puVar21,puVar8);
  local_1118 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  if (local_1118 == (undefined8 *)0x0) {
    local_1118 = (undefined8 *)0x0;
  }
  else {
    local_1118[1] = local_1018;
    local_1118[2] = 0;
    *(undefined4 *)(local_1118 + 3) = 0;
    local_1118[4] = 0;
    local_1118[5] = 0;
    *(undefined4 *)(local_1118 + 6) = 0;
    local_1118[7] = 0;
    local_1118[8] = 0;
    local_1118[9] = 0;
    local_1118[10] = 0;
    local_1118[0xb] = 0;
    local_1118[0xc] = 0;
    *local_1118 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_1118 + 0xd) = 0;
    local_1118[0xe] = 0;
  }
  puVar8 = local_1118;
  local_1118[0xc] = local_f10;
  FUN_180106160(&local_f70,local_1118);
  FUN_180101fb0(puVar8 + 3,"GroupList");
  FUN_180102c10(puVar21,puVar8);
  local_10d8 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
  if (local_10d8 == (undefined8 *)0x0) {
    local_10d8 = (undefined8 *)0x0;
  }
  else {
    local_10d8[1] = local_1018;
    local_10d8[2] = 0;
    *(undefined4 *)(local_10d8 + 3) = 0;
    local_10d8[4] = 0;
    local_10d8[5] = 0;
    *(undefined4 *)(local_10d8 + 6) = 0;
    local_10d8[7] = 0;
    local_10d8[8] = 0;
    local_10d8[9] = 0;
    local_10d8[10] = 0;
    local_10d8[0xb] = 0;
    local_10d8[0xc] = 0;
    *local_10d8 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_10d8 + 0xd) = 0;
    local_10d8[0xe] = 0;
  }
  puVar8 = local_10d8;
  local_10d8[0xc] = local_f10;
  FUN_180106160(&local_f70,local_10d8);
  FUN_180101fb0(puVar8 + 3,"ImageSourcList");
  uVar35 = FUN_180102c10(puVar21,puVar8);
  local_1180 = 0;
  param_2 = (longlong *)*param_2;
  plVar29 = (longlong *)*param_2;
  local_1148 = plVar29;
  local_10e8 = param_2;
  if (plVar29 != param_2) {
    do {
      local_1130 = 0;
      local_1148 = plVar29;
      local_1138 = (longlong *)FUN_18001f150(uVar35,0,0);
      FUN_18008ba90(extraout_XMM0_Da,*(undefined4 *)(plVar29[2] + 0x50),&local_1138);
      local_1170 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
      if (local_1170 == (undefined8 *)0x0) {
        local_1170 = (undefined8 *)0x0;
      }
      else {
        local_1170[1] = local_1018;
        local_1170[2] = 0;
        *(undefined4 *)(local_1170 + 3) = 0;
        local_1170[4] = 0;
        local_1170[5] = 0;
        *(undefined4 *)(local_1170 + 6) = 0;
        local_1170[7] = 0;
        local_1170[8] = 0;
        local_1170[9] = 0;
        local_1170[10] = 0;
        local_1170[0xb] = 0;
        local_1170[0xc] = 0;
        *local_1170 = tinyxml2::XMLElement::vftable;
        *(undefined4 *)(local_1170 + 0xd) = 0;
        local_1170[0xe] = 0;
      }
      puVar21 = local_1170;
      local_1170[0xc] = local_f10;
      puVar13 = local_f70;
      iVar11 = local_f18;
      if (local_f18 < local_f14 + 1) {
        iVar11 = (local_f14 + 1) * 2;
        auVar3._8_8_ = 0;
        auVar3._0_8_ = (longlong)iVar11;
        _Var32 = SUB168(ZEXT816(8) * auVar3,0);
        if (SUB168(ZEXT816(8) * auVar3,8) != 0) {
          _Var32 = 0xffffffffffffffff;
        }
        puVar13 = operator_new(_Var32);
        memcpy(puVar13,local_f70,(longlong)local_f14 << 3);
        if (local_f70 != local_f68) {
          operator_delete__(local_f70);
        }
      }
      local_f18 = iVar11;
      local_f70 = puVar13;
      *(undefined8 **)(local_f70 + (longlong)local_f14 * 8) = puVar21;
      local_f14 = local_f14 + 1;
      if ((*(uint *)(puVar21 + 3) & 0x200) != 0) {
        operator_delete__((void *)puVar21[4]);
      }
      *(undefined4 *)(puVar21 + 3) = 0;
      puVar21[4] = 0;
      puVar21[5] = 0;
      pcVar14 = operator_new(10);
      puVar21[4] = pcVar14;
      *(undefined8 *)pcVar14 = s_Procedure_180225418._0_8_;
      uVar7 = s_Procedure_180225418._8_2_;
      *(undefined2 *)(pcVar14 + 8) = s_Procedure_180225418._8_2_;
      puVar21[5] = puVar21[4] + 9;
      *(undefined4 *)(puVar21 + 3) = 0x200;
      if (puVar21[1] == puVar12[1]) {
        FUN_180103050(uVar7,puVar21);
        if (puVar12[8] == 0) {
          puVar12[8] = puVar21;
          puVar12[7] = puVar21;
          puVar21[9] = 0;
        }
        else {
          *(undefined8 **)(puVar12[8] + 0x50) = puVar21;
          puVar21[9] = puVar12[8];
          puVar12[8] = puVar21;
        }
        puVar21[10] = 0;
        puVar21[2] = puVar12;
      }
      uVar35 = *(undefined4 *)(plVar29[2] + 0x50);
      uVar15 = FUN_180103c90(puVar21,&DAT_180225424);
      FUN_1801038f0(uVar15,uVar35);
      puVar12 = (undefined8 *)FUN_1800dcef0(plVar29[2],local_bf0);
      if (0xf < (ulonglong)puVar12[3]) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar16 = FUN_180103c90(puVar21,&DAT_180225428);
      if ((*(uint *)(lVar16 + 0x20) & 0x200) != 0) {
        operator_delete__(*(void **)(lVar16 + 0x28));
      }
      *(undefined4 *)(lVar16 + 0x20) = 0;
      *(undefined8 *)(lVar16 + 0x28) = 0;
      *(undefined8 *)(lVar16 + 0x30) = 0;
      _Var32 = 0xffffffffffffffff;
      do {
        _Var33 = _Var32;
        _Var32 = _Var33 + 1;
      } while (*(char *)((longlong)puVar12 + _Var32) != '\0');
      pvVar17 = operator_new(_Var33 + 2);
      *(void **)(lVar16 + 0x28) = pvVar17;
      memcpy(pvVar17,puVar12,_Var33 + 2);
      *(__uint64 *)(lVar16 + 0x30) = *(longlong *)(lVar16 + 0x28) + _Var32;
      *(undefined4 *)(lVar16 + 0x20) = 0x200;
      if (0xf < local_bd8) {
        operator_delete(local_bf0[0]);
      }
      puVar21 = (undefined8 *)0x0;
      local_1120 = 0;
      plVar18 = (longlong *)FUN_180070420();
      local_10b0 = 0;
      local_1128 = plVar18;
      local_10b8 = (longlong *)FUN_180070420(extraout_XMM0_Da_00,0);
      lVar16 = plVar29[2];
      pplVar1 = (longlong **)(lVar16 + 0x150);
      if (&local_1128 != pplVar1) {
        FUN_1800e2cd0(&local_1128,**pplVar1);
        plVar18 = local_1128;
      }
      pplVar1 = (longlong **)(lVar16 + 0x160);
      if (&local_10b8 != pplVar1) {
        FUN_1800e2cd0(&local_10b8,**pplVar1);
      }
      puVar12 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
      if (puVar12 != (undefined8 *)0x0) {
        puVar12[1] = local_1018;
        puVar12[2] = 0;
        *(undefined4 *)(puVar12 + 3) = 0;
        puVar12[4] = 0;
        puVar12[5] = 0;
        *(undefined4 *)(puVar12 + 6) = 0;
        puVar12[7] = 0;
        puVar12[8] = 0;
        puVar12[9] = 0;
        puVar12[10] = 0;
        puVar12[0xb] = 0;
        puVar12[0xc] = 0;
        *puVar12 = tinyxml2::XMLElement::vftable;
        *(undefined4 *)(puVar12 + 0xd) = 0;
        puVar12[0xe] = 0;
        puVar21 = puVar12;
      }
      puVar21[0xc] = local_f10;
      puVar13 = local_f70;
      iVar11 = local_f18;
      if (local_f18 < local_f14 + 1) {
        iVar11 = (local_f14 + 1) * 2;
        auVar4._8_8_ = 0;
        auVar4._0_8_ = (longlong)iVar11;
        _Var32 = SUB168(ZEXT816(8) * auVar4,0);
        if (SUB168(ZEXT816(8) * auVar4,8) != 0) {
          _Var32 = 0xffffffffffffffff;
        }
        puVar13 = operator_new(_Var32);
        memcpy(puVar13,local_f70,(longlong)local_f14 << 3);
        if (local_f70 != local_f68) {
          operator_delete__(local_f70);
        }
      }
      local_f18 = iVar11;
      local_f70 = puVar13;
      *(undefined8 **)(local_f70 + (longlong)local_f14 * 8) = puVar21;
      local_f14 = local_f14 + 1;
      if ((*(uint *)(puVar21 + 3) & 0x200) != 0) {
        operator_delete__((void *)puVar21[4]);
      }
      *(undefined4 *)(puVar21 + 3) = 0;
      puVar21[4] = 0;
      puVar21[5] = 0;
      pcVar14 = operator_new(10);
      puVar12 = local_1170;
      puVar21[4] = pcVar14;
      *(undefined8 *)pcVar14 = s_InputList_180225430._0_8_;
      uVar7 = s_InputList_180225430._8_2_;
      *(undefined2 *)(pcVar14 + 8) = s_InputList_180225430._8_2_;
      puVar21[5] = puVar21[4] + 9;
      *(undefined4 *)(puVar21 + 3) = 0x200;
      if (puVar21[1] == local_1170[1]) {
        FUN_180103050(uVar7,puVar21);
        if (puVar12[8] == 0) {
          puVar12[8] = puVar21;
          puVar12[7] = puVar21;
          puVar21[9] = 0;
        }
        else {
          *(undefined8 **)(puVar12[8] + 0x50) = puVar21;
          puVar21[9] = puVar12[8];
          puVar12[8] = puVar21;
        }
        puVar21[10] = 0;
        puVar21[2] = puVar12;
      }
      plVar31 = (longlong *)*plVar18;
      if (plVar31 != plVar18) {
        do {
          puVar12 = (undefined8 *)0x0;
          puVar19 = (undefined8 *)(**(code **)(local_f10[0] + 0x10))(local_f10);
          if (puVar19 != (undefined8 *)0x0) {
            puVar19[1] = local_1018;
            puVar19[2] = 0;
            *(undefined4 *)(puVar19 + 3) = 0;
            puVar19[4] = 0;
            puVar19[5] = 0;
            *(undefined4 *)(puVar19 + 6) = 0;
            puVar19[7] = 0;
            puVar19[8] = 0;
            puVar19[9] = 0;
            puVar19[10] = 0;
            puVar19[0xb] = 0;
            puVar19[0xc] = 0;
            *puVar19 = tinyxml2::XMLElement::vftable;
            *(undefined4 *)(puVar19 + 0xd) = 0;
            puVar19[0xe] = 0;
            puVar12 = puVar19;
          }
          puVar12[0xc] = local_f10;
          puVar13 = local_f70;
          iVar11 = local_f18;
          if (local_f18 < local_f14 + 1) {
            iVar11 = (local_f14 + 1) * 2;
            auVar5._8_8_ = 0;
            auVar5._0_8_ = (longlong)iVar11;
            _Var32 = SUB168(ZEXT816(8) * auVar5,0);
            if (SUB168(ZEXT816(8) * auVar5,8) != 0) {
              _Var32 = 0xffffffffffffffff;
            }
            puVar13 = operator_new(_Var32);
            memcpy(puVar13,local_f70,(longlong)local_f14 << 3);
            plVar18 = local_1128;
            if (local_f70 != local_f68) {
              operator_delete__(local_f70);
              plVar18 = local_1128;
            }
          }
          local_f18 = iVar11;
          local_f70 = puVar13;
          *(undefined8 **)(local_f70 + (longlong)local_f14 * 8) = puVar12;
          local_f14 = local_f14 + 1;
          if ((*(uint *)(puVar12 + 3) & 0x200) != 0) {
            operator_delete__((void *)puVar12[4]);
          }
          *(undefined4 *)(puVar12 + 3) = 0;
          puVar12[4] = 0;
          puVar12[5] = 0;
          pcVar14 = operator_new(10);
          puVar12[4] = pcVar14;
          *(undefined8 *)pcVar14 = s_FieldName_180225440._0_8_;
          *(undefined2 *)(pcVar14 + 8) = s_FieldName_180225440._8_2_;
          puVar12[5] = puVar12[4] + 9;
          *(undefined4 *)(puVar12 + 3) = 0x200;
          plVar29 = plVar31 + 3;
          if (0xf < (ulonglong)plVar31[6]) {
            plVar29 = (longlong *)*plVar29;
          }
          FUN_180103a80(puVar12,plVar29);
          puVar19 = (undefined8 *)FUN_180107710(local_c30,(int)plVar31[2]);
          if (0xf < (ulonglong)puVar19[3]) {
            puVar19 = (undefined8 *)*puVar19;
          }
          lVar16 = FUN_180103c90(puVar12,&DAT_18022544c);
          FUN_180101fb0(lVar16 + 0x20,puVar19);
          if (0xf < local_c18) {
            operator_delete(local_c30[0]);
          }
          FUN_180102c10(puVar21,puVar12);
          plVar31 = (longlong *)*plVar31;
          puVar12 = local_1170;
          plVar29 = local_1148;
          param_2 = local_10e8;
        } while (plVar31 != plVar18);
      }
      lVar16 = FUN_180106580(local_1018,local_f10);
      FUN_180101fb0(lVar16 + 0x18,"OutputList");
      FUN_180102c10(puVar12,lVar16);
      plVar31 = local_10b8;
      for (plVar18 = (longlong *)*local_10b8; plVar18 != plVar31; plVar18 = (longlong *)*plVar18) {
        lVar20 = FUN_180106580(local_1018,local_f10);
        FUN_180101fb0(lVar20 + 0x18,"FieldName");
        plVar30 = plVar18 + 3;
        if (0xf < (ulonglong)plVar18[6]) {
          plVar30 = (longlong *)*plVar30;
        }
        FUN_180103a80(lVar20,plVar30);
        puVar21 = (undefined8 *)FUN_180107710(local_c90,(int)plVar18[2]);
        if (0xf < (ulonglong)puVar21[3]) {
          puVar21 = (undefined8 *)*puVar21;
        }
        lVar22 = FUN_180103c90(lVar20,&DAT_18022544c);
        FUN_180101fb0(lVar22 + 0x20,puVar21);
        if (0xf < local_c78) {
          operator_delete(local_c90[0]);
        }
        FUN_180102c10(lVar16,lVar20);
        puVar12 = local_1170;
      }
      local_1048 = FUN_180106580(local_1018,local_f10);
      FUN_180101fb0(local_1048 + 0x18,"ModuleList");
      FUN_180102c10(puVar12);
      plVar18 = (longlong *)*local_1138;
      plVar31 = local_1138;
      if (plVar18 != local_1138) {
        do {
          lVar16 = FUN_180106580(local_1018,local_f10);
          FUN_180101fb0(lVar16 + 0x18,"Module");
          FUN_180102c10(puVar12,lVar16);
          lVar20 = FUN_180106580(local_1018,local_f10);
          FUN_180101fb0(lVar20 + 0x18,&DAT_18022547c);
          FUN_180101f50(local_918,200,&DAT_18021dae4,*(undefined4 *)(plVar18[2] + 0x2c));
          FUN_180103a80(lVar20,local_918);
          FUN_180102c10(lVar16,lVar20);
          lVar20 = FUN_180106580(local_1018,local_f10);
          FUN_180101fb0(lVar20 + 0x18,&DAT_180225480);
          puVar21 = (undefined8 *)FUN_18001ec50(plVar18[2],local_c50);
          if (0xf < (ulonglong)puVar21[3]) {
            puVar21 = (undefined8 *)*puVar21;
          }
          FUN_180103a80(lVar20,puVar21);
          if (0xf < local_c38) {
            operator_delete(local_c50[0]);
          }
          FUN_180102c10(lVar16,lVar20);
          lVar20 = FUN_180106580(local_1018,local_f10);
          FUN_180101fb0(lVar20 + 0x18,"Display");
          puVar21 = (undefined8 *)FUN_18001ec90(plVar18[2],local_c10);
          if (0xf < (ulonglong)puVar21[3]) {
            puVar21 = (undefined8 *)*puVar21;
          }
          FUN_180103a80(lVar20,puVar21);
          if (0xf < local_bf8) {
            operator_delete(local_c10[0]);
          }
          FUN_180102c10(lVar16,lVar20);
          local_cb8 = 0xf;
          local_cc0 = 0;
          local_cd0 = 0;
          FUN_180006300(&local_cd0,&DAT_18021cf35,0);
          lVar20 = FUN_180106580(local_1018,local_f10);
          FUN_180101fb0(lVar20 + 0x18,"Successor");
          FUN_18001e310(plVar18[2],local_1068);
          plVar30 = local_1068[0];
          local_9c8 = 0;
          uStack_9c0 = 0;
          for (plVar29 = (longlong *)*local_1068[0]; plVar29 != plVar30;
              plVar29 = (longlong *)*plVar29) {
            if ((*(int *)(plVar29[2] + 0x30) == 3) || (*(int *)(plVar29[2] + 0x30) == 5)) {
              sprintf_s((char *)&local_9c8,0x10,"%d");
              lVar22 = 0;
              if ((char)local_9c8 != '\0') {
                lVar34 = -1;
                do {
                  lVar6 = lVar34 + 1;
                  lVar22 = lVar34 + 1;
                  lVar34 = lVar34 + 1;
                } while (*(char *)((longlong)&local_9c8 + lVar6) != '\0');
              }
              FUN_18001f5e0(&local_cd0,&local_9c8,lVar22);
              FUN_18001f5e0(&local_cd0,&DAT_18022549c,1);
            }
            plVar31 = local_1138;
          }
          puVar13 = (undefined1 *)FUN_18008d0b0(&local_cd0,local_bd0,0,local_cc0 + -1);
          if (&local_cd0 != puVar13) {
            if (0xf < local_cb8) {
              operator_delete((void *)CONCAT71(uStack_ccf,local_cd0));
            }
            local_cb8 = 0xf;
            local_cc0 = 0;
            local_cd0 = 0;
            FUN_18001f540(&local_cd0,puVar13);
          }
          if (0xf < local_bb8) {
            operator_delete(local_bd0[0]);
          }
          puVar13 = &local_cd0;
          if (0xf < local_cb8) {
            puVar13 = (undefined1 *)CONCAT71(uStack_ccf,local_cd0);
          }
          FUN_180103a80(lVar20,puVar13);
          FUN_180102c10(lVar16,lVar20);
          FUN_180102c10(local_1048,lVar16);
          if ((DAT_1802b3cd8 & 1) == 0) {
            DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
            FUN_1800fb080();
            atexit(FUN_180202fd0);
          }
          FUN_1800fb480(&DAT_1802b3ce0,local_10d0);
          if ((local_10d0[0] != (longlong *)0x0) &&
             (plVar29 = *(longlong **)*local_10d0[0], plVar30 = local_10d0[0],
             plVar29 != (longlong *)*local_10d0[0])) {
            do {
              uVar23 = FUN_180106580(local_1018,local_f10);
              local_1188 = uVar23;
              FUN_180101fb0(uVar23 + 0x18,"SubscriptionItem");
              FUN_180102c10(local_10f0,uVar23);
              lVar16 = FUN_180106580(local_1018,local_f10);
              FUN_180101fb0(lVar16 + 0x18,"SrcVar");
              FUN_180102c10(uVar23,lVar16);
              lVar20 = FUN_180106580(local_1018,local_f10);
              FUN_180101fb0(lVar20 + 0x18,"SrcModuleId");
              FUN_180103b40(lVar20,*(undefined4 *)(plVar18[2] + 0x2c));
              FUN_180102c10(lVar16,lVar20);
              lVar20 = FUN_180106580(local_1018,local_f10);
              FUN_180101fb0(lVar20 + 0x18,"SrcVarName");
              if ((ulonglong)plVar29[7] < 0x10) {
                plVar31 = plVar29 + 4;
              }
              else {
                plVar31 = (longlong *)plVar29[4];
              }
              FUN_180103a80(lVar20,plVar31);
              FUN_180102c10(lVar16,lVar20);
              lVar16 = FUN_180106580(local_1018,local_f10);
              local_1140 = lVar16;
              FUN_180101fb0(lVar16 + 0x18,"DstVar");
              FUN_180102c10(local_1188,lVar16);
              local_10a0 = plVar29[9];
              piVar2 = (int *)plVar29[8];
              if (local_10a0 != 0) {
                LOCK();
                *(int *)(local_10a0 + 8) = *(int *)(local_10a0 + 8) + 1;
                UNLOCK();
                plVar30 = local_10d0[0];
              }
              iVar11 = *piVar2;
              local_10a8 = piVar2;
              if (iVar11 == 1) {
                lVar20 = FUN_180106580(local_1018,local_f10);
                FUN_180101fb0(lVar20 + 0x18,"ConstantValue");
                pcVar14 = (char *)(piVar2 + 1);
LAB_180087420:
                FUN_180103a80(lVar20,pcVar14);
                FUN_180102c10(lVar16,lVar20);
              }
              else {
                if (iVar11 == 2) {
                  lVar20 = FUN_180106580(local_1018,local_f10);
                  FUN_180101fb0(lVar20 + 0x18,"GlobalValue");
                  pcVar14 = "Trigger String";
                  goto LAB_180087420;
                }
                if (iVar11 == 3) {
                  lVar16 = FUN_180106580(local_1018,local_f10);
                  FUN_180101fb0(lVar16 + 0x18,"VariableValue");
                  FUN_180102c10(local_1140,lVar16);
                  lVar20 = FUN_180106580(local_1018,local_f10);
                  FUN_180101fb0(lVar20 + 0x18,"DstModuleId");
                  FUN_180103b40(lVar20,piVar2[0x23]);
                  FUN_180102c10(lVar16,lVar20);
                  lVar20 = FUN_180106580(local_1018,local_f10);
                  FUN_180101fb0(lVar20 + 0x18,"DstVarName");
                  FUN_180103a80(lVar20,piVar2 + 0x24);
                  FUN_180102c10(lVar16,lVar20);
                  uVar23 = FUN_180106580(local_1018,local_f10);
                  local_1188 = uVar23;
                  FUN_180101fb0(uVar23 + 0x18,"Index");
                  FUN_180102c10(lVar16,uVar23);
                  iVar11 = piVar2[1];
                  if (iVar11 == 0) {
                    lVar16 = FUN_180106580(local_1018,local_f10);
                    FUN_180101fb0(lVar16 + 0x18,"Invalid");
                    FUN_180102c10(local_1188,lVar16);
                  }
                  else if (iVar11 == 1) {
                    lVar16 = FUN_180106580(local_1018,local_f10);
                    FUN_180101fb0(lVar16 + 0x18,&DAT_180225558);
                    FUN_180103a80(lVar16,&DAT_18022555c);
                    FUN_180102c10(local_1188,lVar16);
                  }
                  else {
                    if (iVar11 == 2) {
                      lVar16 = FUN_180106580(local_1018,local_f10);
                      FUN_180101fb0(lVar16 + 0x18,"Constant");
                      lVar20 = FUN_18001efe0(&local_10a8);
                      FUN_180103b40(lVar16,*(undefined4 *)(lVar20 + 8));
                      uVar26 = local_1188;
                    }
                    else {
                      if (iVar11 != 3) goto LAB_180087692;
                      uVar26 = FUN_1801047a0(local_1018,"Variable");
                      thunk_FUN_180102c10(uVar23,uVar26);
                      uVar15 = FUN_1801047a0(local_1018,"ModuleId");
                      lVar20 = FUN_18001efe0(&local_10a8);
                      FUN_180103b40(uVar15,*(undefined4 *)(lVar20 + 8));
                      thunk_FUN_180102c10(uVar26,uVar15);
                      lVar16 = FUN_1801047a0(local_1018,"VarName");
                      FUN_180103a80(lVar16,lVar20 + 0xc);
                    }
                    thunk_FUN_180102c10(uVar26,lVar16);
                  }
                }
              }
LAB_180087692:
              FUN_18001d910(&local_10a8);
              if (*(char *)((longlong)plVar29 + 0x19) == '\0') {
                plVar31 = (longlong *)plVar29[2];
                if (*(char *)((longlong)plVar31 + 0x19) == '\0') {
                  cVar10 = *(char *)(*plVar31 + 0x19);
                  plVar29 = plVar31;
                  plVar31 = (longlong *)*plVar31;
                  while (cVar10 == '\0') {
                    cVar10 = *(char *)(*plVar31 + 0x19);
                    plVar29 = plVar31;
                    plVar31 = (longlong *)*plVar31;
                  }
                }
                else {
                  cVar10 = *(char *)(plVar29[1] + 0x19);
                  plVar9 = (longlong *)plVar29[1];
                  plVar31 = plVar29;
                  while ((plVar29 = plVar9, cVar10 == '\0' && (plVar31 == (longlong *)plVar29[2])))
                  {
                    cVar10 = *(char *)(plVar29[1] + 0x19);
                    plVar9 = (longlong *)plVar29[1];
                    plVar31 = plVar29;
                  }
                }
              }
              plVar31 = local_1138;
            } while (plVar29 != (longlong *)*plVar30);
          }
          uVar23 = 0;
          plVar29 = plVar18 + 2;
          uVar15 = FUN_18001efe0(plVar29);
          uVar15 = FUN_18001ec50(uVar15,local_bb0);
          cVar10 = FUN_180071b70(uVar15,"BranchModule_STD");
          FUN_1800062c0(local_bb0);
          if (cVar10 == '\0') {
LAB_180087a50:
            plVar29 = plVar18 + 2;
            uVar15 = FUN_18001efe0(plVar29);
            iVar11 = FUN_18001e3d0(uVar15);
            if (iVar11 == 5) {
              uVar15 = FUN_1801047a0(local_1018,"Group");
              thunk_FUN_180102c10(local_1118,uVar15);
              uVar24 = FUN_1801047a0(local_1018,&DAT_18022547c);
              uVar25 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar25);
              FUN_180103b40(uVar24,uVar35);
              thunk_FUN_180102c10(uVar15,uVar24);
              FUN_180006280(local_cb0,&DAT_18021cf35);
              FUN_1800791d0(local_1098);
              FUN_1800791d0(local_cf8);
              FUN_1800791d0(local_1078);
              uVar24 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar24);
              uVar24 = FUN_18008e6f0();
              local_1198 = local_1078;
              FUN_1801120c0(uVar24,uVar35,local_1098,local_cf8);
              local_9b8 = 0;
              uStack_9b0 = 0;
              FUN_18001ee00(local_1098,local_1158);
              FUN_18001ee10(local_1098,local_10e0);
              cVar10 = FUN_18001eff0(local_1158,local_10e0);
              while (cVar10 != '\0') {
                FUN_18006e0b0(local_1158);
                sprintf_s((char *)&local_9b8,0x10,"%d");
                FUN_18008e350(local_cb0,&local_9b8);
                FUN_18008e350(local_cb0,&DAT_18022549c);
                FUN_180079200(local_1158);
                cVar10 = FUN_18001eff0(local_1158,local_10e0);
              }
              FUN_18001ee00(local_1078,local_1168);
              FUN_18001ee10(local_1078,local_1108);
              cVar10 = FUN_18001eff0(local_1168,local_1108);
              while (cVar10 != '\0') {
                FUN_18006e0b0(local_1168);
                sprintf_s((char *)&local_9b8,0x10,"%d");
                FUN_18008e350(local_cb0,&local_9b8);
                FUN_18008e350(local_cb0,&DAT_18022549c);
                FUN_180079200(local_1168);
                cVar10 = FUN_18001eff0(local_1168,local_1108);
              }
              lVar16 = FUN_180006460(local_cb0);
              uVar24 = FUN_18008d0b0(local_cb0,local_b30,0,lVar16 + -1);
              FUN_180079060(local_cb0,uVar24);
              FUN_1800062c0(local_b30);
              uVar24 = FUN_1801047a0(local_1018,"InnerNode");
              uVar25 = FUN_180006450(local_cb0);
              FUN_180103a80(uVar24,uVar25);
              thunk_FUN_180102c10(uVar15,uVar24);
              uVar24 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar24);
              uVar24 = FUN_18008e6f0();
              FUN_1801115d0(uVar24,local_d08,uVar35);
              FUN_18006e4d0(local_1088);
              FUN_18006e4d0(local_1058);
              uVar24 = FUN_18001efe0(local_d08);
              FUN_1800a2cc0(uVar24,local_1088);
              uVar24 = FUN_1801047a0(local_1018,"InputList");
              thunk_FUN_180102c10(uVar15,uVar24);
              FUN_18001ee00(local_1088,local_1160);
              FUN_18001ee10(local_1088,local_10c0);
              cVar10 = FUN_18001eff0(local_1160,local_10c0);
              while (cVar10 != '\0') {
                puVar27 = (undefined4 *)FUN_180020df0(local_1160);
                uVar25 = FUN_1801047a0(local_1018,"FieldName");
                uVar28 = FUN_180006450(puVar27 + 2);
                FUN_180103a80(uVar25,uVar28);
                uVar28 = FUN_180107710(local_b50,*puVar27);
                FUN_180006450(uVar28);
                FUN_180086090(uVar25,&DAT_18022544c);
                FUN_1800062c0(local_b50);
                thunk_FUN_180102c10(uVar24,uVar25);
                FUN_18001f1a0(local_1160);
                cVar10 = FUN_18001eff0(local_1160,local_10c0);
              }
              uVar24 = FUN_1801047a0(local_1018,"OutputList");
              thunk_FUN_180102c10(uVar15,uVar24);
              FUN_18001ee00(local_1058,local_1150);
              FUN_18001ee10(local_1058,local_10f8);
              cVar10 = FUN_18001eff0(local_1150,local_10f8);
              while (cVar10 != '\0') {
                puVar27 = (undefined4 *)FUN_180020df0(local_1150);
                uVar15 = FUN_1801047a0(local_1018,"FieldName");
                uVar25 = FUN_180006450(puVar27 + 2);
                FUN_180103a80(uVar15,uVar25);
                uVar25 = FUN_180107710(local_b70,*puVar27);
                FUN_180006450(uVar25);
                FUN_180086090(uVar15,&DAT_18022544c);
                FUN_1800062c0(local_b70);
                thunk_FUN_180102c10(uVar24,uVar15);
                FUN_18001f1a0(local_1150);
                cVar10 = FUN_18001eff0(local_1150,local_10f8);
              }
              FUN_18006e3d0(local_1058);
              FUN_18006e3d0(local_1088);
              FUN_18001d910(local_d08);
              FUN_180061590(local_1078);
              FUN_180061590(local_cf8);
              FUN_180061590(local_1098);
              FUN_1800062c0(local_cb0);
            }
            uVar15 = FUN_18001efe0(plVar29);
            uVar15 = FUN_18001ec50(uVar15,local_b90);
            cVar10 = FUN_180071b70(uVar15);
            FUN_1800062c0(local_b90);
            if (cVar10 != '\0') {
              uVar15 = FUN_1801047a0(local_1018,"ImageSource");
              thunk_FUN_180102c10(local_10d8,uVar15);
              uVar24 = FUN_1801047a0(local_1018,&DAT_18022547c);
              uVar25 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar25);
              FUN_180103b40(uVar24,uVar35);
              thunk_FUN_180102c10(uVar15,uVar24);
              local_9a8 = 0;
              uStack_9a0 = 0;
              uVar24 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar24);
              local_1198 = (undefined4 *)0x0;
              VM_M_GetBinayData(uVar35,"PixelFormat",&local_9a8,0x10);
              iVar11 = atoi((char *)&local_9a8);
              uVar24 = FUN_1801047a0(local_1018,"PixelFormat");
              pcVar14 = "MONO8";
              if (iVar11 == 2) {
                pcVar14 = "RGB24";
              }
              FUN_180103a80(uVar24,pcVar14);
              thunk_FUN_180102c10(uVar15,uVar24);
              uVar24 = FUN_1801047a0(local_1018,"ImagePathList");
              thunk_FUN_180102c10(uVar15,uVar24);
              uVar15 = FUN_1801047a0(local_1018,"ImagePath");
              thunk_FUN_180102c10(uVar24);
              local_448 = 0;
              memset(local_447,0,0x3ff);
              uVar24 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar24);
              local_1198 = (undefined4 *)0x0;
              VM_M_GetBinayData(uVar35,"ImagePath0",&local_448,0x400);
              FUN_180103a80(uVar15);
            }
          }
          else {
            uVar15 = FUN_1801047a0(local_1018,"BranchStd");
            thunk_FUN_180102c10(local_1100,uVar15);
            uVar24 = FUN_1801047a0(local_1018,&DAT_18022547c);
            uVar25 = FUN_18001efe0(plVar29);
            uVar35 = FUN_18001e3f0(uVar25);
            FUN_180103b40(uVar24,uVar35);
            thunk_FUN_180102c10(uVar15);
            local_1178[0] = 0;
            local_998 = '\0';
            memset(local_997,0,0x7f);
            uVar24 = FUN_18001efe0(plVar29);
            uVar35 = FUN_18001e3f0(uVar24);
            local_1198 = local_1178;
            local_1180 = VM_M_GetBinayData(uVar35,"IndexUserSet",&local_998,0x80);
            if (local_1180 == 0) {
              uVar24 = FUN_1801047a0(local_1018,"CmpType");
              iVar11 = atoi(&local_998);
              pcVar14 = "CmpByBit";
              if (iVar11 == 0) {
                pcVar14 = "CmpByValue";
              }
              FUN_180103a80(uVar24,pcVar14);
              thunk_FUN_180102c10(uVar15);
              local_848 = '\0';
              memset(local_847,0,0x3ff);
              uVar24 = FUN_18001efe0(plVar29);
              uVar35 = FUN_18001e3f0(uVar24);
              local_1198 = local_1178;
              local_1180 = VM_M_GetBinayData(uVar35,"ModuleInfoList",&local_848,0x400);
              if (local_1180 == 0) {
                local_1140 = FUN_1801047a0(local_1018,"NextModuleList");
                thunk_FUN_180102c10(uVar15,local_1140);
                FUN_180032160(local_1030);
                pcVar14 = strtok(&local_848,"$");
                while (pcVar14 != (char *)0x0) {
                  FUN_180006280(local_c70,pcVar14);
                  FUN_18008d420(local_1030,local_c70);
                  pcVar14 = strtok((char *)0x0,"$");
                  FUN_1800062c0(local_c70);
                }
                local_1188 = local_1188 & 0xffffffff00000000;
                uVar26 = FUN_18008d3f0(local_1030);
                lVar16 = local_1140;
                if (uVar26 != 0) {
                  do {
                    uVar15 = FUN_1801047a0(local_1018,"NextModule");
                    thunk_FUN_180102c10(lVar16,uVar15);
                    if (uVar23 < uVar26) {
                      lVar20 = uVar23 * 0x20 + local_1030[0];
                    }
                    else {
                      lVar20 = FUN_18008d400(local_1030,uVar23);
                    }
                    pcVar14 = (char *)FUN_180006450(lVar20);
                    pcVar14 = strtok(pcVar14,"#");
                    uVar24 = FUN_1801047a0(local_1018,"ModuleId");
                    FUN_180103a80(uVar24,pcVar14);
                    thunk_FUN_180102c10(uVar15,uVar24);
                    pcVar14 = strtok((char *)0x0,"#");
                    uVar24 = FUN_1801047a0(local_1018,"CmpValue");
                    FUN_180103a80(uVar24,pcVar14);
                    thunk_FUN_180102c10(uVar15,uVar24);
                    iVar11 = (int)local_1188 + 1;
                    local_1188 = CONCAT44(local_1188._4_4_,iVar11);
                    uVar23 = (ulonglong)iVar11;
                  } while (uVar23 < uVar26);
                }
                thunk_FUN_18008d790(local_1030);
                goto LAB_180087a50;
              }
            }
          }
          FUN_18001d910(local_10d0);
          FUN_18001ede0(local_1068);
          FUN_1800062c0(&local_cd0);
          plVar18 = (longlong *)*plVar18;
          puVar12 = local_1170;
          plVar29 = local_1148;
          param_2 = local_10e8;
        } while (plVar18 != plVar31);
      }
      FUN_18006e3d0(&local_10b8);
      FUN_18006e3d0(&local_1128);
      uVar35 = FUN_18001ede0(&local_1138);
      plVar29 = (longlong *)*plVar29;
      puVar12 = local_1110;
    } while (plVar29 != param_2);
    puVar19 = (undefined8 *)(ulonglong)local_1180;
    param_4 = local_1040;
    local_1148 = plVar29;
  }
  FUN_180104b00(local_b08);
  FUN_1801028f0(local_1018,local_b08);
  iVar11 = FUN_180086110(local_b08);
  iVar11 = iVar11 + -1;
  *param_4 = iVar11;
  if (0 < iVar11) {
    pvVar17 = operator_new((longlong)iVar11);
    puVar13 = (undefined1 *)FUN_180006880(local_117c);
    uVar15 = FUN_180071750(local_ce0,pvVar17,*puVar13);
    FUN_18001d870(local_1038,uVar15);
    FUN_18001d910(local_ce0);
    iVar11 = *param_4;
    pvVar17 = (void *)FUN_180086100(local_b08);
    _Dst = (void *)FUN_18001efe0(local_1038);
    memcpy(_Dst,pvVar17,(longlong)iVar11);
  }
  FUN_1800860b0(local_b08);
  FUN_180104570(local_1018);
  return puVar19;
}

