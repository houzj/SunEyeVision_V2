
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180088290(undefined8 param_1,longlong *param_2,undefined8 param_3,int *param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  int *piVar10;
  undefined2 uVar11;
  char cVar12;
  int iVar13;
  int iVar14;
  void *pvVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined1 *puVar18;
  char *pcVar19;
  __uint64 _Var20;
  undefined2 *puVar21;
  longlong lVar22;
  undefined4 *puVar23;
  undefined8 *puVar24;
  char (*pacVar25) [8];
  undefined8 uVar26;
  longlong lVar27;
  longlong lVar28;
  longlong lVar29;
  undefined8 uVar30;
  undefined8 uVar31;
  void *_Dst;
  int *piVar32;
  longlong *plVar33;
  longlong *plVar34;
  undefined8 *puVar35;
  undefined4 *puVar36;
  undefined4 uVar37;
  undefined1 auStack_1798 [32];
  undefined8 **local_1778;
  undefined4 local_1770;
  undefined8 *local_1768;
  undefined1 local_1758 [8];
  undefined8 *local_1750;
  undefined8 *local_1748;
  undefined8 *local_1740;
  undefined8 *local_1738;
  longlong *local_1730;
  undefined8 local_1728;
  undefined8 *local_1720;
  longlong *local_1718;
  undefined8 *local_1710;
  undefined8 local_1708;
  longlong *local_1700;
  undefined1 local_16f8 [8];
  longlong local_16f0;
  undefined8 *local_16c0;
  undefined8 *local_16b8;
  undefined1 *local_1650;
  undefined1 local_1648 [80];
  int local_15f8;
  int local_15f4;
  longlong local_15f0 [48];
  longlong local_1470 [17];
  int *local_13e8;
  char *local_13e0;
  undefined8 uStack_13d8;
  undefined8 local_13d0;
  longlong *local_13c8;
  undefined8 local_13c0;
  int local_13b8 [2];
  undefined4 *local_13b0;
  undefined4 *local_13a8;
  undefined4 *local_1398;
  undefined4 *puStack_1390;
  undefined8 local_1388;
  int *local_1380;
  int *local_1378;
  undefined8 uStack_1370;
  undefined4 local_1368;
  undefined4 local_1364;
  undefined4 local_1360;
  undefined4 local_135c;
  undefined4 local_1358;
  undefined4 local_1354;
  undefined4 local_1350;
  int local_134c;
  undefined4 local_1348;
  undefined4 local_1344;
  undefined4 local_1340;
  undefined4 local_133c;
  undefined4 local_1338;
  undefined4 local_1334;
  undefined4 local_1330;
  int local_132c;
  undefined4 local_1328;
  undefined4 local_1324;
  undefined4 local_1320;
  undefined4 local_131c;
  undefined4 local_1318;
  undefined4 local_1314;
  undefined4 local_1310;
  undefined4 local_130c;
  undefined4 local_1308;
  void *local_12f8 [3];
  ulonglong local_12e0;
  undefined1 local_12d8 [32];
  undefined1 local_12b8 [320];
  uint local_1178;
  undefined4 local_116c [1045];
  char local_118 [208];
  ulonglong local_48;
  undefined8 uStack_40;
  
  uStack_40 = 0x1800882ae;
  local_13c0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1798;
  local_13e8 = param_4;
  local_13d0 = param_3;
  pvVar15 = operator_new(0x200000);
  local_13e0 = (char *)0x0;
  uStack_13d8 = 0;
  FUN_180071f20(&local_13e0,pvVar15,local_1758[0]);
  FUN_1801043c0(local_16f8);
  puVar16 = (undefined8 *)(**(code **)(local_1470[0] + 0x10))(local_1470);
  puVar24 = (undefined8 *)0x0;
  if (puVar16 != (undefined8 *)0x0) {
    puVar16[1] = local_16f8;
    puVar16[2] = 0;
    *(undefined4 *)(puVar16 + 3) = 0;
    puVar16[4] = 0;
    puVar16[5] = 0;
    *(undefined4 *)(puVar16 + 6) = 0;
    puVar16[7] = 0;
    puVar16[8] = 0;
    puVar16[9] = 0;
    puVar16[10] = 0;
    puVar16[0xb] = 0;
    puVar16[0xc] = 0;
    *puVar16 = tinyxml2::XMLDeclaration::vftable;
    puVar24 = puVar16;
  }
  puVar24[0xc] = local_1470;
  FUN_180106160(&local_1650,puVar24);
  uVar37 = FUN_180101fb0(puVar24 + 3,"xml version=\"1.0\" encoding=\"utf-8\"");
  if (puVar24[1] == local_16f0) {
    FUN_180103050(uVar37,puVar24);
    if (local_16b8 == (undefined8 *)0x0) {
      puVar24[9] = 0;
      local_16c0 = puVar24;
    }
    else {
      local_16b8[10] = puVar24;
      puVar24[9] = local_16b8;
    }
    puVar24[10] = 0;
    puVar24[2] = local_16f8;
    local_16b8 = puVar24;
  }
  local_1750 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
  if (local_1750 == (undefined8 *)0x0) {
    local_1750 = (undefined8 *)0x0;
  }
  else {
    local_1750[1] = local_16f8;
    local_1750[2] = 0;
    *(undefined4 *)(local_1750 + 3) = 0;
    local_1750[4] = 0;
    local_1750[5] = 0;
    *(undefined4 *)(local_1750 + 6) = 0;
    local_1750[7] = 0;
    local_1750[8] = 0;
    local_1750[9] = 0;
    local_1750[10] = 0;
    local_1750[0xb] = 0;
    local_1750[0xc] = 0;
    *local_1750 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(local_1750 + 0xd) = 0;
    local_1750[0xe] = 0;
  }
  puVar24 = local_1750;
  local_1750[0xc] = local_15f0;
  FUN_180106160(&local_1650,local_1750);
  uVar37 = FUN_180101fb0(puVar24 + 3,"ModuleList");
  if (puVar24[1] == local_16f0) {
    uVar37 = FUN_180103050(uVar37,puVar24);
    if (local_16b8 == (undefined8 *)0x0) {
      puVar24[9] = 0;
      local_16c0 = puVar24;
    }
    else {
      local_16b8[10] = puVar24;
      puVar24[9] = local_16b8;
    }
    puVar24[10] = 0;
    puVar24[2] = local_16f8;
    local_16b8 = puVar24;
  }
  param_2 = (longlong *)*param_2;
  plVar33 = (longlong *)*param_2;
  local_1718 = plVar33;
  local_13c8 = param_2;
  if (plVar33 != param_2) {
    do {
      local_1728 = 0;
      local_1718 = plVar33;
      local_1730 = (longlong *)FUN_18001f150(uVar37,0,0);
      FUN_18008ba90();
      plVar34 = (longlong *)*local_1730;
      local_1700 = plVar34;
      if (plVar34 != local_1730) {
        do {
          puVar16 = (undefined8 *)0x0;
          if (*(int *)(plVar34[2] + 0x30) == 3) {
            local_1700 = plVar34;
            puVar17 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            puVar35 = puVar16;
            if (puVar17 != (undefined8 *)0x0) {
              puVar17[1] = local_16f8;
              puVar17[2] = 0;
              *(undefined4 *)(puVar17 + 3) = 0;
              puVar17[4] = 0;
              puVar17[5] = 0;
              *(undefined4 *)(puVar17 + 6) = 0;
              puVar17[7] = 0;
              puVar17[8] = 0;
              puVar17[9] = 0;
              puVar17[10] = 0;
              puVar17[0xb] = 0;
              puVar17[0xc] = 0;
              *puVar17 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(puVar17 + 0xd) = 0;
              puVar17[0xe] = 0;
              puVar35 = puVar17;
            }
            puVar35[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar1._8_8_ = 0;
              auVar1._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar1,0);
              if (SUB168(ZEXT816(8) * auVar1,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar35;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar35 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar35[4]);
            }
            *(undefined4 *)(puVar35 + 3) = 0;
            puVar35[4] = 0;
            puVar35[5] = 0;
            pcVar19 = operator_new(7);
            puVar35[4] = pcVar19;
            *(undefined4 *)pcVar19 = s_Module_180225474._0_4_;
            *(undefined2 *)(pcVar19 + 4) = s_Module_180225474._4_2_;
            cVar12 = s_Module_180225474[6];
            pcVar19[6] = s_Module_180225474[6];
            puVar35[5] = puVar35[4] + 6;
            *(undefined4 *)(puVar35 + 3) = 0x200;
            if (puVar35[1] == puVar24[1]) {
              FUN_180103050(cVar12,puVar35);
              if (puVar24[8] == 0) {
                puVar24[8] = puVar35;
                puVar24[7] = puVar35;
                puVar35[9] = 0;
              }
              else {
                *(undefined8 **)(puVar24[8] + 0x50) = puVar35;
                puVar35[9] = puVar24[8];
                puVar24[8] = puVar35;
              }
              puVar35[10] = 0;
              puVar35[2] = puVar24;
            }
            puVar17 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            puVar24 = puVar16;
            if (puVar17 != (undefined8 *)0x0) {
              puVar17[1] = local_16f8;
              puVar17[2] = 0;
              *(undefined4 *)(puVar17 + 3) = 0;
              puVar17[4] = 0;
              puVar17[5] = 0;
              *(undefined4 *)(puVar17 + 6) = 0;
              puVar17[7] = 0;
              puVar17[8] = 0;
              puVar17[9] = 0;
              puVar17[10] = 0;
              puVar17[0xb] = 0;
              puVar17[0xc] = 0;
              *puVar17 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(puVar17 + 0xd) = 0;
              puVar17[0xe] = 0;
              puVar24 = puVar17;
            }
            puVar24[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar2._8_8_ = 0;
              auVar2._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar2,0);
              if (SUB168(ZEXT816(8) * auVar2,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar24;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar24 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar24[4]);
            }
            *(undefined4 *)(puVar24 + 3) = 0;
            puVar24[4] = 0;
            puVar24[5] = 0;
            puVar21 = operator_new(3);
            puVar24[4] = puVar21;
            *puVar21 = DAT_18022547c;
            *(undefined1 *)(puVar21 + 1) = DAT_18022547e;
            puVar24[5] = puVar24[4] + 2;
            *(undefined4 *)(puVar24 + 3) = 0x200;
            FUN_180101f50(local_118,200,&DAT_18021dae4,*(undefined4 *)(plVar34[2] + 0x2c));
            if (((longlong *)puVar24[7] == (longlong *)0x0) ||
               (lVar22 = (**(code **)(*(longlong *)puVar24[7] + 0x18))(), lVar22 == 0)) {
              lVar22 = puVar24[1];
              plVar33 = (longlong *)(lVar22 + 0x208);
              local_1748 = (undefined8 *)(**(code **)(*plVar33 + 0x10))(plVar33);
              if (local_1748 == (undefined8 *)0x0) {
                local_1748 = (undefined8 *)0x0;
              }
              else {
                local_1748[1] = lVar22;
                local_1748[2] = 0;
                *(undefined4 *)(local_1748 + 3) = 0;
                local_1748[4] = 0;
                local_1748[5] = 0;
                *(undefined4 *)(local_1748 + 6) = 0;
                local_1748[7] = 0;
                local_1748[8] = 0;
                local_1748[9] = 0;
                local_1748[10] = 0;
                local_1748[0xb] = 0;
                local_1748[0xc] = 0;
                *local_1748 = tinyxml2::XMLText::vftable;
                *(undefined1 *)(local_1748 + 0xd) = 0;
              }
              puVar17 = local_1748;
              local_1748[0xc] = plVar33;
              iVar13 = *(int *)(lVar22 + 0x104) + 1;
              if (*(int *)(lVar22 + 0x100) < iVar13) {
                iVar13 = iVar13 * 2;
                auVar3._8_8_ = 0;
                auVar3._0_8_ = (longlong)iVar13;
                _Var20 = SUB168(ZEXT816(8) * auVar3,0);
                if (SUB168(ZEXT816(8) * auVar3,8) != 0) {
                  _Var20 = 0xffffffffffffffff;
                }
                local_1738 = operator_new(_Var20);
                memcpy(local_1738,*(void **)(lVar22 + 0xa8),(longlong)*(int *)(lVar22 + 0x104) << 3)
                ;
                if (*(void **)(lVar22 + 0xa8) != (void *)(lVar22 + 0xb0)) {
                  operator_delete__(*(void **)(lVar22 + 0xa8));
                }
                *(undefined8 **)(lVar22 + 0xa8) = local_1738;
                *(int *)(lVar22 + 0x100) = iVar13;
              }
              *(undefined8 **)
               (*(longlong *)(lVar22 + 0xa8) + (longlong)*(int *)(lVar22 + 0x104) * 8) = puVar17;
              *(int *)(lVar22 + 0x104) = *(int *)(lVar22 + 0x104) + 1;
              if ((*(uint *)(puVar17 + 3) & 0x200) != 0) {
                operator_delete__((void *)puVar17[4]);
              }
              *(undefined4 *)(puVar17 + 3) = 0;
              puVar17[4] = 0;
              puVar17[5] = 0;
              lVar22 = -1;
              do {
                lVar27 = lVar22;
                lVar22 = lVar27 + 1;
              } while (local_118[lVar27 + 1] != '\0');
              pvVar15 = operator_new(lVar27 + 2);
              local_1748[4] = pvVar15;
              memcpy(pvVar15,local_118,lVar27 + 2);
              puVar17 = local_1748;
              lVar22 = local_1748[4] + lVar27 + 1;
              local_1748[5] = lVar22;
              *(undefined4 *)(local_1748 + 3) = 0x200;
              if (local_1748[1] == puVar24[1]) {
                FUN_180103050(lVar22,local_1748);
                if (puVar24[7] == 0) {
                  puVar24[8] = puVar17;
                  puVar24[7] = puVar17;
                  puVar17[10] = 0;
                }
                else {
                  *(undefined8 **)(puVar24[7] + 0x48) = puVar17;
                  puVar17[10] = puVar24[7];
                  puVar24[7] = puVar17;
                }
                puVar17[9] = 0;
                puVar17[2] = puVar24;
              }
            }
            else {
              lVar22 = puVar24[7];
              if ((*(uint *)(lVar22 + 0x18) & 0x200) != 0) {
                operator_delete__(*(void **)(lVar22 + 0x20));
              }
              *(undefined4 *)(lVar22 + 0x18) = 0;
              *(undefined8 *)(lVar22 + 0x20) = 0;
              *(undefined8 *)(lVar22 + 0x28) = 0;
              lVar27 = -1;
              do {
                lVar28 = lVar27;
                lVar27 = lVar28 + 1;
              } while (local_118[lVar28 + 1] != '\0');
              pvVar15 = operator_new(lVar28 + 2);
              *(void **)(lVar22 + 0x20) = pvVar15;
              memcpy(pvVar15,local_118,lVar28 + 2);
              *(longlong *)(lVar22 + 0x28) = *(longlong *)(lVar22 + 0x20) + lVar28 + 1;
              *(undefined4 *)(lVar22 + 0x18) = 0x200;
            }
            if (puVar24[1] == puVar35[1]) {
              FUN_180103050();
              if (puVar35[8] == 0) {
                puVar35[8] = puVar24;
                puVar35[7] = puVar24;
                puVar24[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar24;
                puVar24[9] = puVar35[8];
                puVar35[8] = puVar24;
              }
              puVar24[10] = 0;
              puVar24[2] = puVar35;
            }
            puVar17 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            puVar24 = puVar16;
            if (puVar17 != (undefined8 *)0x0) {
              puVar17[1] = local_16f8;
              puVar17[2] = 0;
              *(undefined4 *)(puVar17 + 3) = 0;
              puVar17[4] = 0;
              puVar17[5] = 0;
              *(undefined4 *)(puVar17 + 6) = 0;
              puVar17[7] = 0;
              puVar17[8] = 0;
              puVar17[9] = 0;
              puVar17[10] = 0;
              puVar17[0xb] = 0;
              puVar17[0xc] = 0;
              *puVar17 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(puVar17 + 0xd) = 0;
              puVar17[0xe] = 0;
              puVar24 = puVar17;
            }
            puVar24[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar4._8_8_ = 0;
              auVar4._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar4,0);
              if (SUB168(ZEXT816(8) * auVar4,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar24;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar24 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar24[4]);
            }
            *(undefined4 *)(puVar24 + 3) = 0;
            puVar24[4] = 0;
            puVar24[5] = 0;
            puVar23 = operator_new(5);
            puVar24[4] = puVar23;
            *puVar23 = DAT_180225480;
            *(undefined1 *)(puVar23 + 1) = DAT_180225484;
            puVar24[5] = puVar24[4] + 4;
            *(undefined4 *)(puVar24 + 3) = 0x200;
            puVar17 = (undefined8 *)FUN_18001ec50(plVar34[2],local_12f8);
            if (0xf < (ulonglong)puVar17[3]) {
              puVar17 = (undefined8 *)*puVar17;
            }
            FUN_180103a80(puVar24,puVar17);
            if (0xf < local_12e0) {
              operator_delete(local_12f8[0]);
            }
            if (puVar24[1] == puVar35[1]) {
              FUN_180103050();
              if (puVar35[8] == 0) {
                puVar35[8] = puVar24;
                puVar35[7] = puVar24;
                puVar24[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar24;
                puVar24[9] = puVar35[8];
                puVar35[8] = puVar24;
              }
              puVar24[10] = 0;
              puVar24[2] = puVar35;
            }
            puVar24 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            if (puVar24 != (undefined8 *)0x0) {
              puVar24[1] = local_16f8;
              puVar24[2] = 0;
              *(undefined4 *)(puVar24 + 3) = 0;
              puVar24[4] = 0;
              puVar24[5] = 0;
              *(undefined4 *)(puVar24 + 6) = 0;
              puVar24[7] = 0;
              puVar24[8] = 0;
              puVar24[9] = 0;
              puVar24[10] = 0;
              puVar24[0xb] = 0;
              puVar24[0xc] = 0;
              *puVar24 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(puVar24 + 0xd) = 0;
              puVar24[0xe] = 0;
              puVar16 = puVar24;
            }
            puVar16[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar5._8_8_ = 0;
              auVar5._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar5,0);
              if (SUB168(ZEXT816(8) * auVar5,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar16;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar16 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar16[4]);
            }
            *(undefined4 *)(puVar16 + 3) = 0;
            puVar16[4] = 0;
            puVar16[5] = 0;
            pacVar25 = operator_new(8);
            puVar16[4] = pacVar25;
            *pacVar25 = s_Display_180225488;
            puVar16[5] = puVar16[4] + 7;
            *(undefined4 *)(puVar16 + 3) = 0x200;
            puVar24 = (undefined8 *)FUN_18001ec90(plVar34[2],local_12f8);
            if (0xf < (ulonglong)puVar24[3]) {
              puVar24 = (undefined8 *)*puVar24;
            }
            FUN_180103a80(puVar16,puVar24);
            if (0xf < local_12e0) {
              operator_delete(local_12f8[0]);
            }
            if (puVar16[1] == puVar35[1]) {
              FUN_180103050();
              if (puVar35[8] == 0) {
                puVar35[8] = puVar16;
                puVar35[7] = puVar16;
                puVar16[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar16;
                puVar16[9] = puVar35[8];
                puVar35[8] = puVar16;
              }
              puVar16[10] = 0;
              puVar16[2] = puVar35;
            }
            local_1710 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            if (local_1710 == (undefined8 *)0x0) {
              local_1710 = (undefined8 *)0x0;
            }
            else {
              local_1710[1] = local_16f8;
              local_1710[2] = 0;
              *(undefined4 *)(local_1710 + 3) = 0;
              local_1710[4] = 0;
              local_1710[5] = 0;
              *(undefined4 *)(local_1710 + 6) = 0;
              local_1710[7] = 0;
              local_1710[8] = 0;
              local_1710[9] = 0;
              local_1710[10] = 0;
              local_1710[0xb] = 0;
              local_1710[0xc] = 0;
              *local_1710 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(local_1710 + 0xd) = 0;
              local_1710[0xe] = 0;
            }
            puVar24 = local_1710;
            local_1710[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar6._8_8_ = 0;
              auVar6._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar6,0);
              if (SUB168(ZEXT816(8) * auVar6,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar24;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar24 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar24[4]);
            }
            *(undefined4 *)(puVar24 + 3) = 0;
            puVar24[4] = 0;
            puVar24[5] = 0;
            pcVar19 = operator_new(0xc);
            puVar24[4] = pcVar19;
            *(undefined8 *)pcVar19 = s_RoiAreaType_1802256d0._0_8_;
            uVar37 = s_RoiAreaType_1802256d0._8_4_;
            *(undefined4 *)(pcVar19 + 8) = s_RoiAreaType_1802256d0._8_4_;
            puVar24[5] = puVar24[4] + 0xb;
            *(undefined4 *)(puVar24 + 3) = 0x200;
            if (puVar24[1] == puVar35[1]) {
              FUN_180103050(uVar37,puVar24);
              if (puVar35[8] == 0) {
                puVar35[8] = puVar24;
                puVar35[7] = puVar24;
                puVar24[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar24;
                puVar24[9] = puVar35[8];
                puVar35[8] = puVar24;
              }
              puVar24[10] = 0;
              puVar24[2] = puVar35;
            }
            local_1720 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            if (local_1720 == (undefined8 *)0x0) {
              local_1720 = (undefined8 *)0x0;
            }
            else {
              local_1720[1] = local_16f8;
              local_1720[2] = 0;
              *(undefined4 *)(local_1720 + 3) = 0;
              local_1720[4] = 0;
              local_1720[5] = 0;
              *(undefined4 *)(local_1720 + 6) = 0;
              local_1720[7] = 0;
              local_1720[8] = 0;
              local_1720[9] = 0;
              local_1720[10] = 0;
              local_1720[0xb] = 0;
              local_1720[0xc] = 0;
              *local_1720 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(local_1720 + 0xd) = 0;
              local_1720[0xe] = 0;
            }
            puVar24 = local_1720;
            local_1720[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar7._8_8_ = 0;
              auVar7._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar7,0);
              if (SUB168(ZEXT816(8) * auVar7,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar24;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar24 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar24[4]);
            }
            *(undefined4 *)(puVar24 + 3) = 0;
            puVar24[4] = 0;
            puVar24[5] = 0;
            pacVar25 = operator_new(8);
            puVar24[4] = pacVar25;
            uVar37 = s_RoiType_1802256e0._0_4_;
            *pacVar25 = s_RoiType_1802256e0;
            puVar24[5] = puVar24[4] + 7;
            *(undefined4 *)(puVar24 + 3) = 0x200;
            if (puVar24[1] == puVar35[1]) {
              FUN_180103050(uVar37,puVar24);
              if (puVar35[8] == 0) {
                puVar35[8] = puVar24;
                puVar35[7] = puVar24;
                puVar24[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar24;
                puVar24[9] = puVar35[8];
                puVar35[8] = puVar24;
              }
              puVar24[10] = 0;
              puVar24[2] = puVar35;
            }
            local_1740 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            if (local_1740 == (undefined8 *)0x0) {
              local_1740 = (undefined8 *)0x0;
            }
            else {
              local_1740[1] = local_16f8;
              local_1740[2] = 0;
              *(undefined4 *)(local_1740 + 3) = 0;
              local_1740[4] = 0;
              local_1740[5] = 0;
              *(undefined4 *)(local_1740 + 6) = 0;
              local_1740[7] = 0;
              local_1740[8] = 0;
              local_1740[9] = 0;
              local_1740[10] = 0;
              local_1740[0xb] = 0;
              local_1740[0xc] = 0;
              *local_1740 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(local_1740 + 0xd) = 0;
              local_1740[0xe] = 0;
            }
            puVar16 = local_1740;
            local_1740[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar8._8_8_ = 0;
              auVar8._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar8,0);
              if (SUB168(ZEXT816(8) * auVar8,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar16;
            local_15f4 = local_15f4 + 1;
            if ((*(uint *)(puVar16 + 3) & 0x200) != 0) {
              operator_delete__((void *)puVar16[4]);
            }
            *(undefined4 *)(puVar16 + 3) = 0;
            puVar16[4] = 0;
            puVar16[5] = 0;
            pcVar19 = operator_new(10);
            puVar16[4] = pcVar19;
            *(undefined8 *)pcVar19 = s_RoiFromUI_1802256e8._0_8_;
            uVar11 = s_RoiFromUI_1802256e8._8_2_;
            *(undefined2 *)(pcVar19 + 8) = s_RoiFromUI_1802256e8._8_2_;
            puVar16[5] = puVar16[4] + 9;
            *(undefined4 *)(puVar16 + 3) = 0x200;
            if (puVar16[1] == puVar35[1]) {
              FUN_180103050(uVar11,puVar16);
              if (puVar35[8] == 0) {
                puVar35[8] = puVar16;
                puVar35[7] = puVar16;
                puVar16[9] = 0;
              }
              else {
                *(undefined8 **)(puVar35[8] + 0x50) = puVar16;
                puVar16[9] = puVar35[8];
                puVar35[8] = puVar16;
              }
              puVar16[10] = 0;
              puVar16[2] = puVar35;
            }
            local_1738 = (undefined8 *)(**(code **)(local_15f0[0] + 0x10))(local_15f0);
            if (local_1738 == (undefined8 *)0x0) {
              local_1738 = (undefined8 *)0x0;
            }
            else {
              local_1738[1] = local_16f8;
              local_1738[2] = 0;
              *(undefined4 *)(local_1738 + 3) = 0;
              local_1738[4] = 0;
              local_1738[5] = 0;
              *(undefined4 *)(local_1738 + 6) = 0;
              local_1738[7] = 0;
              local_1738[8] = 0;
              local_1738[9] = 0;
              local_1738[10] = 0;
              local_1738[0xb] = 0;
              local_1738[0xc] = 0;
              *local_1738 = tinyxml2::XMLElement::vftable;
              *(undefined4 *)(local_1738 + 0xd) = 0;
              local_1738[0xe] = 0;
            }
            puVar24 = local_1738;
            local_1738[0xc] = local_15f0;
            puVar18 = local_1650;
            iVar13 = local_15f8;
            if (local_15f8 < local_15f4 + 1) {
              iVar13 = (local_15f4 + 1) * 2;
              auVar9._8_8_ = 0;
              auVar9._0_8_ = (longlong)iVar13;
              _Var20 = SUB168(ZEXT816(8) * auVar9,0);
              if (SUB168(ZEXT816(8) * auVar9,8) != 0) {
                _Var20 = 0xffffffffffffffff;
              }
              puVar18 = operator_new(_Var20);
              memcpy(puVar18,local_1650,(longlong)local_15f4 << 3);
              if (local_1650 != local_1648) {
                operator_delete__(local_1650);
              }
            }
            local_15f8 = iVar13;
            local_1650 = puVar18;
            *(undefined8 **)(local_1650 + (longlong)local_15f4 * 8) = puVar24;
            local_15f4 = local_15f4 + 1;
            FUN_180101fb0(puVar24 + 3,"ShieldRegion");
            FUN_180102c10(puVar35);
            pcVar19 = local_13e0;
            local_1748 = (undefined8 *)((ulonglong)local_1748 & 0xffffffff00000000);
            memset(local_13e0,0,0x200000);
            local_1778 = &local_1748;
            iVar13 = VM_M_GetBinayData(*(undefined4 *)(plVar34[2] + 0x2c),"ROIAreaType",pcVar19,
                                       0x200000);
            puVar24 = local_1750;
            if (iVar13 == 0) {
              iVar13 = atoi(pcVar19);
              memset(pcVar19,0,0x200000);
              local_1778 = &local_1748;
              iVar14 = VM_M_GetBinayData(*(undefined4 *)(plVar34[2] + 0x2c),"DrawImageSize",pcVar19,
                                         0x200000);
              sscanf_s(pcVar19,"%d,%d",&local_1708,(longlong)&local_1708 + 4);
              puVar24 = local_1750;
              if (iVar14 == 0) {
                memset(pcVar19,0,0x200000);
                local_1778 = &local_1748;
                iVar14 = VM_M_GetBinayData(*(undefined4 *)(plVar34[2] + 0x2c),"RoiType",pcVar19,
                                           0x200000);
                puVar24 = local_1750;
                if (iVar14 == 0) {
                  FUN_180085f20(local_13b8);
                  if (pcVar19 == (char *)0x0) {
                    iVar14 = -0x1fffffff;
LAB_18008a179:
                    cVar12 = FUN_18001dbc0(4);
                    if (cVar12 != '\0') {
                      puVar24 = (undefined8 *)FUN_18008f870(local_12f8,iVar14);
                      if (0xf < (ulonglong)puVar24[3]) {
                        puVar24 = (undefined8 *)*puVar24;
                      }
                      uVar37 = *(undefined4 *)(plVar34[2] + 0x2c);
                      uVar26 = FUN_18001db50();
                      local_1778 = (undefined8 **)CONCAT44(local_1778._4_4_,0x1ee);
                      local_1770 = uVar37;
                      local_1768 = puVar24;
                      FUN_180015b40(uVar26,4,
                                    "[%s@%d] Module[%d] AnalyzeMultipleROIMsg failed, error code = %s"
                                    ,"CGenSolutionDesc::WriteROIXml");
LAB_18008a1db:
                      if (0xf < local_12e0) {
                        operator_delete(local_12f8[0]);
                      }
                    }
                  }
                  else {
                    local_1778 = (undefined8 **)CONCAT44(local_1778._4_4_,(int)(local_1708 >> 0x20))
                    ;
                    iVar14 = FUN_18008c540(pcVar19,(ulonglong)local_1748 & 0xffffffff,local_13b8,
                                           local_1708 & 0xffffffff);
                    if (iVar14 != 0) goto LAB_18008a179;
                    memset(pcVar19,0,0x200000);
                    local_1778 = &local_1748;
                    iVar14 = VM_M_GetBinayData(*(undefined4 *)(plVar34[2] + 0x2c),"ExternRoiType",
                                               pcVar19,0x200000);
                    if (iVar14 != 0) {
                      cVar12 = FUN_18001dbc0(4);
                      if (cVar12 == '\0') goto LAB_18008a1f3;
                      puVar24 = (undefined8 *)FUN_18008f870(local_12f8,iVar14);
                      if (0xf < (ulonglong)puVar24[3]) {
                        puVar24 = (undefined8 *)*puVar24;
                      }
                      uVar37 = *(undefined4 *)(plVar34[2] + 0x2c);
                      uVar26 = FUN_18001db50();
                      local_1778 = (undefined8 **)CONCAT44(local_1778._4_4_,0x1f6);
                      local_1770 = uVar37;
                      local_1768 = puVar24;
                      FUN_180015b40(uVar26,4,
                                    "[%s@%d] Module[%d] Get ExternRoiType failed, error code = %s",
                                    "CGenSolutionDesc::WriteROIXml");
                      goto LAB_18008a1db;
                    }
                    iVar14 = FUN_18008cec0(pcVar19);
                    if (iVar14 == 0) {
                      pcVar19 = "image";
                      if (iVar13 == 0) {
                        pcVar19 = "shape";
                      }
                      uVar37 = FUN_180103a80(local_1710,pcVar19);
                      FUN_18008bd00(uVar37,local_12d8);
                      FUN_180103a80(local_1720);
                      if (local_13b0 != local_13a8) {
                        puVar23 = local_13b0 + 2;
                        do {
                          lVar22 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar22 + 0x18,&DAT_1802257f8);
                          FUN_180102c10(puVar16,lVar22);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"CenterX");
                          FUN_180103ba0(lVar27,puVar23[-2]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"CenterY");
                          FUN_180103ba0(lVar27,puVar23[-1]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"Width");
                          FUN_180103ba0(lVar27,*puVar23);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"Height");
                          FUN_180103ba0(lVar27,puVar23[1]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"Angle");
                          FUN_180103ba0(lVar27,puVar23[2]);
                          FUN_180102c10(lVar22);
                          puVar36 = puVar23 + 8;
                          puVar23 = puVar23 + 10;
                        } while (puVar36 != local_13a8);
                      }
                      if (local_1398 != puStack_1390) {
                        puVar23 = local_1398 + 2;
                        do {
                          lVar22 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar22 + 0x18,"Annulus");
                          FUN_180102c10(puVar16,lVar22);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"CenterX");
                          FUN_180103ba0(lVar27,puVar23[-2]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"CenterY");
                          FUN_180103ba0(lVar27,puVar23[-1]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"InnerRadius");
                          FUN_180103ba0(lVar27,*puVar23);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"OuterRadius");
                          FUN_180103ba0(lVar27,puVar23[1]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"StartAngle");
                          FUN_180103ba0(lVar27,puVar23[2]);
                          FUN_180102c10(lVar22,lVar27);
                          lVar27 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar27 + 0x18,"EndAngle");
                          FUN_180103ba0(lVar27,puVar23[3]);
                          FUN_180102c10(lVar22);
                          puVar36 = puVar23 + 9;
                          puVar23 = puVar23 + 0xb;
                        } while (puVar36 != puStack_1390);
                      }
                      piVar32 = local_1380;
                      if (local_1380 != local_1378) {
                        do {
                          lVar22 = FUN_180106580(local_16f8,local_15f0);
                          FUN_180101fb0(lVar22 + 0x18,"Polygon");
                          FUN_180102c10(puVar16);
                          lVar27 = (longlong)*piVar32;
                          piVar10 = piVar32;
                          if (0 < lVar27) {
                            do {
                              lVar28 = FUN_180106580(local_16f8,local_15f0);
                              FUN_180101fb0(lVar28 + 0x18,"Point");
                              FUN_180102c10(lVar22,lVar28);
                              lVar29 = FUN_180106580(local_16f8,local_15f0);
                              FUN_180101fb0(lVar29 + 0x18,&DAT_180225880);
                              FUN_180103ba0(lVar29,piVar10[1]);
                              FUN_180102c10(lVar28,lVar29);
                              lVar29 = FUN_180106580(local_16f8,local_15f0);
                              FUN_180101fb0(lVar29 + 0x18,&DAT_180225884);
                              FUN_180103ba0(lVar29,piVar10[2]);
                              FUN_180102c10(lVar28);
                              lVar27 = lVar27 + -1;
                              puVar16 = local_1740;
                              piVar10 = piVar10 + 2;
                            } while (lVar27 != 0);
                          }
                          piVar32 = piVar32 + 0x41;
                        } while (piVar32 != local_1378);
                      }
                      if (0 < local_134c) {
                        lVar22 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar22 + 0x18,"LineCaliper");
                        FUN_180102c10(puVar16,lVar22);
                        lVar27 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar27 + 0x18,"StartX");
                        FUN_180103ba0(lVar27,local_1368);
                        FUN_180102c10(lVar22,lVar27);
                        lVar27 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar27 + 0x18,"StartY");
                        FUN_180103ba0(lVar27,local_1364);
                        FUN_180102c10(lVar22,lVar27);
                        lVar27 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar27 + 0x18,&DAT_1802258a4);
                        FUN_180103ba0(lVar27,local_1360);
                        FUN_180102c10(lVar22,lVar27);
                        lVar27 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar27 + 0x18,&DAT_1802258ac);
                        FUN_180103ba0(lVar27,local_135c);
                        FUN_180102c10(lVar22,lVar27);
                        lVar27 = FUN_180106580(local_16f8,local_15f0);
                        FUN_180101fb0(lVar27 + 0x18,"Width");
                        FUN_180103ba0(lVar27,local_1358);
                        thunk_FUN_180102c10(lVar22,lVar27);
                        uVar26 = FUN_1801047a0(local_16f8,"Height");
                        FUN_180103ba0(uVar26,local_1354);
                        thunk_FUN_180102c10(lVar22,uVar26);
                        uVar26 = FUN_1801047a0(local_16f8,"Angle");
                        FUN_180103ba0(uVar26,local_1350);
                        thunk_FUN_180102c10(lVar22,uVar26);
                        uVar26 = FUN_1801047a0(local_16f8,&DAT_1802258b4);
                        FUN_180103b40(uVar26,local_134c);
                        thunk_FUN_180102c10(lVar22);
                      }
                      if (0 < local_132c) {
                        uVar26 = FUN_1801047a0(local_16f8,"CircleCaliper");
                        thunk_FUN_180102c10(puVar16,uVar26);
                        uVar30 = FUN_1801047a0(local_16f8,"CenterX");
                        FUN_180103ba0(uVar30,local_1348);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"CenterY");
                        FUN_180103ba0(uVar30,local_1344);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"OuterRadius");
                        FUN_180103ba0(uVar30,local_1340);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"StartAngle");
                        FUN_180103ba0(uVar30,local_133c);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"EndAngle");
                        FUN_180103ba0(uVar30,local_1338);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"Width");
                        FUN_180103ba0(uVar30,local_1334);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"Height");
                        FUN_180103ba0(uVar30,local_1330);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,&DAT_1802258b4);
                        FUN_180103b40(uVar30,local_132c);
                        thunk_FUN_180102c10(uVar26);
                      }
                      if (local_13b8[0] == 0xb) {
                        uVar26 = FUN_1801047a0(local_16f8,"MartrixCircle");
                        thunk_FUN_180102c10(puVar16,uVar26);
                        uVar30 = FUN_1801047a0(local_16f8,&DAT_1802257f8);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar31 = FUN_1801047a0(local_16f8,"CenterX");
                        FUN_180103ba0(uVar31,local_1328);
                        thunk_FUN_180102c10(uVar30,uVar31);
                        uVar31 = FUN_1801047a0(local_16f8,"CenterY");
                        FUN_180103ba0(uVar31,local_1324);
                        thunk_FUN_180102c10(uVar30,uVar31);
                        uVar31 = FUN_1801047a0(local_16f8,"Width");
                        FUN_180103ba0(uVar31,local_1320);
                        thunk_FUN_180102c10(uVar30,uVar31);
                        uVar31 = FUN_1801047a0(local_16f8,"Height");
                        FUN_180103ba0(uVar31,local_131c);
                        thunk_FUN_180102c10(uVar30,uVar31);
                        uVar31 = FUN_1801047a0(local_16f8,"Angle");
                        FUN_180103ba0(uVar31,local_1318);
                        thunk_FUN_180102c10(uVar30,uVar31);
                        uVar30 = FUN_1801047a0(local_16f8,&DAT_1802258d8);
                        FUN_180103b40(uVar30,local_1314);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,&DAT_1802258e0);
                        FUN_180103b40(uVar30,local_1310);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"InnerRadius");
                        FUN_180103ba0(uVar30,local_1308);
                        thunk_FUN_180102c10(uVar26,uVar30);
                        uVar30 = FUN_1801047a0(local_16f8,"OuterRadius");
                        FUN_180103ba0(uVar30,local_130c);
                        thunk_FUN_180102c10(uVar26);
                      }
                      puVar24 = local_1738;
                      if (0 < (int)local_1178) {
                        puVar23 = local_116c;
                        local_1740 = (undefined8 *)(ulonglong)local_1178;
                        do {
                          puVar16 = local_1740;
                          uVar26 = FUN_1801047a0(local_16f8,"Polygon");
                          thunk_FUN_180102c10(puVar24);
                          lVar22 = (longlong)(int)puVar23[-2];
                          puVar36 = puVar23;
                          if (0 < lVar22) {
                            do {
                              uVar30 = FUN_1801047a0(local_16f8,"Point");
                              thunk_FUN_180102c10(uVar26,uVar30);
                              uVar31 = FUN_1801047a0(local_16f8,&DAT_180225880);
                              FUN_180103ba0(uVar31,puVar36[-1]);
                              thunk_FUN_180102c10(uVar30,uVar31);
                              uVar31 = FUN_1801047a0(local_16f8,&DAT_180225884);
                              FUN_180103ba0(uVar31,*puVar36);
                              thunk_FUN_180102c10(uVar30);
                              lVar22 = lVar22 + -1;
                              puVar16 = local_1740;
                              puVar36 = puVar36 + 2;
                            } while (lVar22 != 0);
                          }
                          puVar23 = puVar23 + 0x41;
                          local_1740 = (undefined8 *)((longlong)puVar16 - 1);
                        } while (local_1740 != (undefined8 *)0x0);
                        local_1740 = (undefined8 *)0x0;
                        plVar34 = local_1700;
                      }
                      FUN_1800062c0(local_12d8);
                      FUN_18008a3c0(local_13b8);
                      puVar24 = local_1750;
                      goto LAB_18008a28c;
                    }
                  }
LAB_18008a1f3:
                  if (local_1380 != (int *)0x0) {
                    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_1380);
                    operator_delete(local_1380);
                    local_1380 = (int *)0x0;
                    local_1378 = (int *)0x0;
                    uStack_1370 = 0;
                  }
                  if (local_1398 != (undefined4 *)0x0) {
                    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_1398);
                    operator_delete(local_1398);
                    local_1398 = (undefined4 *)0x0;
                    puStack_1390 = (undefined4 *)0x0;
                    local_1388 = 0;
                  }
                  puVar24 = local_1750;
                  if (local_13b0 != (undefined4 *)0x0) {
                    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_13b0);
                    operator_delete(local_13b0);
                    puVar24 = local_1750;
                  }
                }
              }
            }
          }
LAB_18008a28c:
          plVar34 = (longlong *)*plVar34;
          plVar33 = local_1718;
          param_2 = local_13c8;
          local_1700 = plVar34;
        } while (plVar34 != local_1730);
      }
      uVar37 = FUN_18001ede0(&local_1730);
      plVar33 = (longlong *)*plVar33;
      param_4 = local_13e8;
      param_3 = local_13d0;
      local_1718 = plVar33;
    } while (plVar33 != param_2);
  }
  FUN_180104b00(local_12b8);
  FUN_1801028f0(local_16f8,local_12b8);
  iVar13 = FUN_180086110(local_12b8);
  iVar13 = iVar13 + -1;
  *param_4 = iVar13;
  if (0 < iVar13) {
    pvVar15 = operator_new((longlong)iVar13);
    puVar18 = (undefined1 *)FUN_180006880(local_1758);
    uVar26 = FUN_180071750(&local_1730,pvVar15,*puVar18);
    FUN_18001d870(param_3,uVar26);
    FUN_18001d910(&local_1730);
    iVar13 = *param_4;
    pvVar15 = (void *)FUN_180086100(local_12b8);
    _Dst = (void *)FUN_18001efe0(param_3);
    memcpy(_Dst,pvVar15,(longlong)iVar13);
  }
  FUN_1800860b0(local_12b8);
  FUN_180104570(local_16f8);
  FUN_18001d910(&local_13e0);
  return 0;
}

