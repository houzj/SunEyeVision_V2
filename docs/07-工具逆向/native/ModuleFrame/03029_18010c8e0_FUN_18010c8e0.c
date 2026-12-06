
/* WARNING: Removing unreachable block (ram,0x00018010cabe) */
/* WARNING: Removing unreachable block (ram,0x00018010cac3) */
/* WARNING: Removing unreachable block (ram,0x00018010cacc) */
/* WARNING: Removing unreachable block (ram,0x00018010caf0) */
/* WARNING: Removing unreachable block (ram,0x00018010cafa) */
/* WARNING: Removing unreachable block (ram,0x00018010cb00) */
/* WARNING: Removing unreachable block (ram,0x00018010cb06) */
/* WARNING: Removing unreachable block (ram,0x00018010cb13) */
/* WARNING: Removing unreachable block (ram,0x00018010cad6) */
/* WARNING: Removing unreachable block (ram,0x00018010cae2) */
/* WARNING: Removing unreachable block (ram,0x00018010caee) */
/* WARNING: Removing unreachable block (ram,0x00018010cb16) */

undefined8 FUN_18010c8e0(longlong param_1,longlong param_2,int param_3,longlong *param_4)

{
  uint *puVar1;
  int *piVar2;
  uint uVar3;
  undefined8 *puVar4;
  code *pcVar5;
  bool bVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  longlong **pplVar15;
  undefined8 **ppuVar16;
  longlong lVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  undefined8 uVar20;
  undefined8 *puVar21;
  ulonglong uVar22;
  undefined8 *puVar23;
  undefined8 *puVar24;
  longlong lVar25;
  int iVar26;
  undefined4 uVar27;
  undefined8 local_res10;
  undefined8 in_stack_fffffffffffffdd8;
  longlong *local_218;
  undefined8 *local_210;
  undefined8 local_208;
  longlong *local_200;
  longlong *local_1f8 [2];
  longlong *local_1e8;
  undefined8 local_1e0;
  undefined8 *local_1d8 [2];
  longlong *local_1c8;
  uint *local_1c0;
  longlong *local_1b8;
  undefined8 local_1b0;
  undefined8 local_1a8;
  longlong local_1a0;
  longlong local_198;
  longlong *local_190 [2];
  longlong *local_180;
  longlong *local_178 [2];
  longlong *local_168;
  longlong local_160;
  longlong local_158;
  undefined8 local_150;
  undefined8 local_148;
  ulonglong local_140;
  ulonglong local_138;
  undefined4 local_130;
  longlong *local_128;
  undefined8 local_120;
  longlong local_118;
  longlong lStack_110;
  undefined8 local_108;
  ulonglong local_100;
  ulonglong local_f8;
  undefined4 local_f0;
  longlong *local_e8;
  undefined8 local_e0;
  undefined8 local_d8;
  undefined8 uStack_d0;
  undefined8 local_c8;
  undefined8 local_c0;
  undefined8 local_b8;
  undefined4 local_b0;
  undefined1 local_a8 [8];
  undefined8 *local_a0 [2];
  undefined8 local_90;
  undefined1 local_88 [16];
  undefined1 local_78 [16];
  undefined1 local_68 [24];
  undefined1 local_50 [24];
  
  uVar27 = (undefined4)((ulonglong)in_stack_fffffffffffffdd8 >> 0x20);
  local_90 = 0xfffffffffffffffe;
  if ((param_2 == 0) || (param_3 < 1)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Input param error","CTopoDataMgr::GetNodesDependency",
                    CONCAT44(uVar27,0x2cd));
    }
    uVar8 = 0xe0000001;
  }
  else {
    FUN_18006f270(param_4);
    iVar26 = 0;
    local_1e8 = (longlong *)0x0;
    local_1e0 = 0;
    local_1e8 = (longlong *)FUN_180079120(&local_1e8);
    lVar17 = param_1;
    if (0 < param_3) {
      do {
        lVar25 = (longlong)iVar26 * 4 + param_2;
        FUN_180071bb0(&local_1e8,local_1d8,0,lVar25,DAT_1802b2205);
        local_210 = (undefined8 *)0x0;
        local_208 = 0;
        local_210 = (undefined8 *)FUN_180079120(&local_210);
        uVar8 = FUN_18011bcd0(local_a8,lVar25,&local_210);
        lVar25 = *(longlong *)*param_4;
        lVar9 = FUN_18011ce70((longlong *)*param_4,lVar25,*(undefined8 *)(lVar25 + 8),uVar8);
        if (param_4[1] == 0x666666666666665) {
          std::_Xlength_error("list<T> too long");
          lVar17 = 0x666666666666665;
          break;
        }
        param_4[1] = param_4[1] + 1;
        *(longlong *)(lVar25 + 8) = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
        FUN_18011c470(param_4,local_190,*(longlong *)*param_4 + 0x10);
        FUN_18006f0c0(local_a0,&local_res10,*local_a0[0],local_a0[0]);
        operator_delete(local_a0[0]);
        cVar7 = *(char *)((longlong)local_210[1] + 0x19);
        plVar12 = (longlong *)local_210[1];
        while (cVar7 == '\0') {
          FUN_18003c700(&local_210,plVar12[2]);
          plVar11 = (longlong *)*plVar12;
          operator_delete(plVar12);
          plVar12 = plVar11;
          cVar7 = *(char *)((longlong)plVar11 + 0x19);
        }
        local_210[1] = local_210;
        *local_210 = local_210;
        local_210[2] = local_210;
        local_208 = 0;
        operator_delete(local_210);
        iVar26 = iVar26 + 1;
      } while (iVar26 < param_3);
    }
    uVar8 = *(undefined8 *)(lVar17 + 0xd8);
    local_168 = (longlong *)0x0;
    local_160 = 0;
    local_res10 = (longlong *)FUN_18011ba70();
    local_158 = 0;
    local_148 = 0;
    local_130 = 0x3f800000;
    local_150 = 0;
    local_168 = local_res10;
    FUN_1800705b0(&local_158,local_1f8,0,0x10,&local_res10);
    local_140 = 7;
    local_138 = 8;
    uVar27 = FUN_18011b640(&local_168,uVar8);
    puVar21 = *(undefined8 **)(lVar17 + 0xd0);
    puVar4 = (undefined8 *)*puVar21;
    while (puVar4 != puVar21) {
      puVar1 = (uint *)(puVar4 + 4);
      uVar27 = FUN_180071bb0(&local_1e8,&local_210,0,puVar1,DAT_1802b2205);
      puVar18 = (undefined8 *)puVar4[5];
      puVar19 = (undefined8 *)*puVar18;
      plVar12 = local_1e8;
      while (puVar19 != puVar18) {
        if (*(char *)(plVar12[1] + 0x19) == '\0') {
          plVar11 = (longlong *)plVar12[1];
          plVar14 = plVar12;
          do {
            if (*(int *)((longlong)plVar11 + 0x1c) < *(int *)((longlong)puVar19 + 0x1c)) {
              plVar10 = (longlong *)plVar11[2];
            }
            else {
              plVar10 = (longlong *)*plVar11;
              plVar14 = plVar11;
            }
            plVar11 = plVar10;
          } while (*(char *)((longlong)plVar10 + 0x19) == '\0');
          if ((plVar14 == plVar12) ||
             (*(int *)((longlong)puVar19 + 0x1c) < *(int *)((longlong)plVar14 + 0x1c)))
          goto LAB_18010cc81;
          pplVar15 = (longlong **)&local_res10;
          local_res10 = plVar14;
        }
        else {
LAB_18010cc81:
          local_200 = plVar12;
          pplVar15 = &local_200;
        }
        if (*pplVar15 != plVar12) {
          uVar22 = (((((ulonglong)(byte)*puVar1 ^ 0xcbf29ce484222325) * 0x100000001b3 ^
                     (ulonglong)*(byte *)((longlong)puVar4 + 0x21)) * 0x100000001b3 ^
                    (ulonglong)*(byte *)((longlong)puVar4 + 0x22)) * 0x100000001b3 ^
                   (ulonglong)*(byte *)((longlong)puVar4 + 0x23)) * 0x100000001b3;
          uVar22 = local_140 & (uVar22 ^ uVar22 >> 0x20);
          if (local_138 <= uVar22) {
            uVar22 = uVar22 + (-1 - (local_140 >> 1));
          }
          plVar12 = *(longlong **)(local_158 + uVar22 * 0x10);
          plVar11 = plVar12;
          while( true ) {
            plVar14 = local_168;
            if (plVar12 != local_168) {
              plVar14 = (longlong *)**(undefined8 **)(local_158 + 8 + uVar22 * 0x10);
            }
            if (plVar11 == plVar14) goto LAB_18010cd5a;
            if (*(uint *)(plVar11 + 2) == *puVar1) break;
            plVar11 = (longlong *)*plVar11;
          }
          plVar14 = (longlong *)(ulonglong)*(uint *)(plVar11 + 2);
          if (*puVar1 == *(uint *)(plVar11 + 2)) {
            local_1c8 = plVar11;
            pplVar15 = &local_1c8;
          }
          else {
            local_218 = local_168;
            pplVar15 = &local_218;
          }
          plVar11 = *pplVar15;
          if (*pplVar15 == local_168) {
LAB_18010cd5a:
            lVar17 = *local_168;
            local_1c0 = puVar1;
            lVar25 = FUN_18011cf70(plVar14,lVar17,*(undefined8 *)(lVar17 + 8),plVar12,&local_1c0);
            if (local_160 == 0x2e8ba2e8ba2e8b9) {
              std::_Xlength_error("list<T> too long");
              pcVar5 = (code *)swi(3);
              uVar8 = (*pcVar5)();
              return uVar8;
            }
            local_160 = local_160 + 1;
            *(longlong *)(lVar17 + 8) = lVar25;
            **(longlong **)(lVar25 + 8) = lVar25;
            FUN_18011c060(&local_168,local_1f8,*local_168 + 0x10);
            plVar11 = local_1f8[0];
          }
          uVar27 = FUN_18011be80(plVar11 + 3,local_1d8,(longlong)puVar19 + 0x1c,DAT_1802b2214);
          plVar12 = local_1e8;
        }
        if (*(char *)((longlong)puVar19 + 0x19) == '\0') {
          puVar23 = (undefined8 *)puVar19[2];
          if (*(char *)((longlong)puVar23 + 0x19) == '\0') {
            cVar7 = *(char *)((longlong)*puVar23 + 0x19);
            puVar19 = puVar23;
            puVar23 = (undefined8 *)*puVar23;
            while (cVar7 == '\0') {
              cVar7 = *(char *)((longlong)*puVar23 + 0x19);
              puVar19 = puVar23;
              puVar23 = (undefined8 *)*puVar23;
            }
          }
          else {
            cVar7 = *(char *)((longlong)puVar19[1] + 0x19);
            puVar24 = (undefined8 *)puVar19[1];
            puVar23 = puVar19;
            while ((puVar19 = puVar24, cVar7 == '\0' && (puVar23 == (undefined8 *)puVar19[2]))) {
              cVar7 = *(char *)((longlong)puVar19[1] + 0x19);
              puVar24 = (undefined8 *)puVar19[1];
              puVar23 = puVar19;
            }
          }
        }
      }
      lVar17 = param_1;
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar4[2];
        if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
          cVar7 = *(char *)((longlong)*puVar18 + 0x19);
          puVar4 = puVar18;
          puVar18 = (undefined8 *)*puVar18;
          while (cVar7 == '\0') {
            cVar7 = *(char *)((longlong)*puVar18 + 0x19);
            puVar4 = puVar18;
            puVar18 = (undefined8 *)*puVar18;
          }
        }
        else {
          cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar19 = (undefined8 *)puVar4[1];
          puVar18 = puVar4;
          while ((puVar4 = puVar19, cVar7 == '\0' && (puVar18 == (undefined8 *)puVar4[2]))) {
            cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
            puVar19 = (undefined8 *)puVar4[1];
            puVar18 = puVar4;
          }
        }
      }
    }
    uVar8 = *(undefined8 *)(lVar17 + 0xd8);
    local_e8 = (longlong *)0x0;
    local_e0 = 0;
    local_res10 = (longlong *)FUN_18011ba70(uVar27,0,0);
    local_d8 = 0;
    uStack_d0 = 0;
    local_c8 = 0;
    local_b0 = 0x3f800000;
    local_e8 = local_res10;
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_d8);
    uStack_d0 = local_d8;
    FUN_1800705b0(&local_d8,local_1f8,local_d8,0x10,&local_res10);
    local_c0 = 7;
    local_b8 = 8;
    uVar27 = FUN_18011b640(&local_e8,uVar8);
    local_128 = (longlong *)0x0;
    local_120 = 0;
    local_res10 = (longlong *)FUN_180082170(uVar27,0,0);
    local_118 = 0;
    lStack_110 = 0;
    local_108 = 0;
    local_f0 = 0x3f800000;
    local_128 = local_res10;
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_118);
    lStack_110 = local_118;
    FUN_1800705b0(&local_118,local_1f8,local_118,0x10,&local_res10);
    local_100 = 7;
    local_f8 = 8;
    std::_Container_base12::_Container_base12((_Container_base12 *)&local_1b8);
    local_1b0 = 0;
    local_1a8 = 0;
    local_1a0 = 0;
    local_198 = 0;
    local_1b8 = operator_new(0x10);
    if (local_1b8 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *local_1b8 = 0;
    local_1b8[1] = 0;
    *local_1b8 = (longlong)&local_1b8;
    local_1f8[0] = local_1e8;
    plVar12 = (longlong *)*local_1e8;
    plVar14 = local_168;
    plVar11 = local_1e8;
    local_218 = plVar12;
    lVar17 = local_198;
    if (plVar12 != local_1e8) {
      do {
        local_198 = lVar17;
        piVar2 = (int *)((longlong)plVar12 + 0x1c);
        FUN_18011b570(&local_1b8,piVar2);
        lVar17 = local_198;
        plVar14 = local_168;
        plVar10 = local_128;
        while (local_168 = plVar14, lVar17 != 0) {
          local_198 = lVar17;
          uVar8 = FUN_180081e10(&local_1b8,local_68);
          plVar12 = (longlong *)FUN_180081ff0(uVar8,local_50);
          lVar25 = 0;
          if ((longlong *)*plVar12 != (longlong *)0x0) {
            lVar25 = *(longlong *)*plVar12;
          }
          uVar3 = *(uint *)(*(longlong *)
                             (*(longlong *)(lVar25 + 8) +
                             (*(longlong *)(lVar25 + 0x10) - 1U & (ulonglong)plVar12[2] >> 2) * 8) +
                           (ulonglong)((uint)plVar12[2] & 3) * 4);
          local_res10 = (longlong *)CONCAT44(local_res10._4_4_,uVar3);
          plVar12 = local_res10;
          local_198 = lVar17 + -1;
          if (local_198 == 0) {
            local_1a0 = 0;
          }
          local_res10._1_1_ = (byte)(uVar3 >> 8);
          local_res10._2_1_ = (byte)(uVar3 >> 0x10);
          local_res10._3_1_ = (byte)(uVar3 >> 0x18);
          uVar22 = (((((ulonglong)(uVar3 & 0xff) ^ 0xcbf29ce484222325) * 0x100000001b3 ^
                     (ulonglong)local_res10._1_1_) * 0x100000001b3 ^ (ulonglong)local_res10._2_1_) *
                    0x100000001b3 ^ (ulonglong)local_res10._3_1_) * 0x100000001b3;
          uVar22 = (uVar22 ^ uVar22 >> 0x20) & local_100;
          if (local_f8 <= uVar22) {
            uVar22 = uVar22 + (-1 - (local_100 >> 1));
          }
          plVar11 = *(longlong **)(local_118 + uVar22 * 0x10);
          plVar13 = plVar11;
          while( true ) {
            plVar14 = plVar10;
            if (plVar11 != plVar10) {
              plVar14 = (longlong *)**(undefined8 **)(local_118 + 8 + uVar22 * 0x10);
            }
            local_res10 = plVar12;
            if (plVar13 == plVar14) goto LAB_18010d162;
            if (uVar3 == *(uint *)(plVar13 + 2)) break;
            plVar13 = (longlong *)*plVar13;
          }
          local_1c8 = plVar13;
          plVar12 = local_218;
          plVar11 = local_1f8[0];
          lVar17 = local_198;
          plVar14 = local_168;
          if (plVar13 == plVar10) {
LAB_18010d162:
            FUN_18011be80(&local_128,local_88,&local_res10,DAT_1802b2214);
            plVar12 = *(longlong **)(param_1 + 0x50);
            cVar7 = *(char *)(plVar12[1] + 0x19);
            plVar11 = plVar12;
            plVar14 = (longlong *)plVar12[1];
            while (cVar7 == '\0') {
              if ((int)plVar14[4] < (int)uVar3) {
                plVar10 = (longlong *)plVar14[2];
                plVar14 = plVar11;
              }
              else {
                plVar10 = (longlong *)*plVar14;
              }
              plVar11 = plVar14;
              plVar14 = plVar10;
              cVar7 = *(char *)((longlong)plVar10 + 0x19);
            }
            if ((plVar11 == plVar12) || ((int)uVar3 < (int)plVar11[4])) {
              local_180 = plVar12;
              pplVar15 = &local_180;
            }
            else {
              local_200 = plVar11;
              pplVar15 = &local_200;
            }
            plVar12 = local_218;
            plVar11 = local_1f8[0];
            lVar17 = local_198;
            plVar14 = local_168;
            plVar10 = local_128;
            if (*pplVar15 != *(longlong **)(param_1 + 0x50)) {
              puVar21 = (undefined8 *)(*pplVar15)[5];
              puVar4 = (undefined8 *)*puVar21;
              while (plVar12 = local_218, plVar11 = local_1f8[0], lVar17 = local_198,
                    plVar14 = local_168, plVar10 = local_128, puVar4 != puVar21) {
                if (*(char *)(local_1e8[1] + 0x19) == '\0') {
                  plVar12 = (longlong *)local_1e8[1];
                  plVar11 = local_1e8;
                  do {
                    if (*(int *)((longlong)plVar12 + 0x1c) < *(int *)((longlong)puVar4 + 0x1c)) {
                      plVar14 = (longlong *)plVar12[2];
                    }
                    else {
                      plVar14 = (longlong *)*plVar12;
                      plVar11 = plVar12;
                    }
                    plVar12 = plVar14;
                  } while (*(char *)((longlong)plVar14 + 0x19) == '\0');
                  if ((plVar11 == local_1e8) ||
                     (*(int *)((longlong)puVar4 + 0x1c) < *(int *)((longlong)plVar11 + 0x1c)))
                  goto LAB_18010d240;
                  local_178[0] = plVar11;
                  pplVar15 = local_178;
                }
                else {
LAB_18010d240:
                  local_190[0] = local_1e8;
                  pplVar15 = local_190;
                }
                if (*pplVar15 == local_1e8) {
                  FUN_18011b570(&local_1b8);
                }
                else {
                  uVar8 = FUN_18011b3f0(param_4,(longlong)puVar4 + 0x1c);
                  FUN_180071bb0(uVar8,local_78,0,piVar2,DAT_1802b2205);
                  puVar18 = *(undefined8 **)(param_1 + 0xd0);
                  puVar19 = puVar18;
                  if (*(char *)((longlong)puVar18[1] + 0x19) == '\0') {
                    puVar23 = (undefined8 *)puVar18[1];
                    do {
                      if (*(int *)(puVar23 + 4) < *piVar2) {
                        puVar24 = (undefined8 *)puVar23[2];
                      }
                      else {
                        puVar24 = (undefined8 *)*puVar23;
                        puVar19 = puVar23;
                      }
                      puVar23 = puVar24;
                    } while (*(char *)((longlong)puVar24 + 0x19) == '\0');
                  }
                  if ((puVar19 == puVar18) || (*piVar2 < *(int *)(puVar19 + 4))) {
                    local_210 = puVar18;
                    ppuVar16 = &local_210;
                  }
                  else {
                    local_1d8[0] = puVar19;
                    ppuVar16 = local_1d8;
                  }
                  if (*ppuVar16 != puVar18) {
                    uVar8 = FUN_18011b4c0(&local_e8,piVar2);
                    FUN_18011be80(uVar8,local_a8,(longlong)puVar4 + 0x1c,DAT_1802b2214);
                  }
                }
                if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
                  puVar18 = (undefined8 *)puVar4[2];
                  if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
                    cVar7 = *(char *)((longlong)*puVar18 + 0x19);
                    puVar4 = puVar18;
                    puVar18 = (undefined8 *)*puVar18;
                    while (cVar7 == '\0') {
                      cVar7 = *(char *)((longlong)*puVar18 + 0x19);
                      puVar4 = puVar18;
                      puVar18 = (undefined8 *)*puVar18;
                    }
                  }
                  else {
                    cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
                    puVar19 = (undefined8 *)puVar4[1];
                    puVar18 = puVar4;
                    while ((puVar4 = puVar19, cVar7 == '\0' && (puVar18 == (undefined8 *)puVar4[2]))
                          ) {
                      cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
                      puVar19 = (undefined8 *)puVar4[1];
                      puVar18 = puVar4;
                    }
                  }
                }
              }
            }
          }
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar10 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
            cVar7 = *(char *)(*plVar10 + 0x19);
            plVar12 = plVar10;
            plVar10 = (longlong *)*plVar10;
            while (local_218 = plVar12, cVar7 == '\0') {
              cVar7 = *(char *)(*plVar10 + 0x19);
              plVar12 = plVar10;
              plVar10 = (longlong *)*plVar10;
            }
          }
          else {
            cVar7 = *(char *)(plVar12[1] + 0x19);
            plVar13 = (longlong *)plVar12[1];
            plVar10 = plVar12;
            while ((plVar12 = plVar13, local_218 = plVar12, cVar7 == '\0' &&
                   (plVar10 == (longlong *)plVar12[2]))) {
              cVar7 = *(char *)(plVar12[1] + 0x19);
              plVar13 = (longlong *)plVar12[1];
              plVar10 = plVar12;
            }
          }
        }
        local_198 = 0;
      } while (plVar12 != plVar11);
    }
    do {
      bVar6 = true;
      local_190[0] = (longlong *)*param_4;
      plVar12 = (longlong *)*local_190[0];
      if (plVar12 == local_190[0]) break;
LAB_18010d430:
      do {
        plVar11 = plVar12 + 3;
        puVar21 = (undefined8 *)*plVar11;
        puVar4 = (undefined8 *)*puVar21;
joined_r0x00018010d43a:
        if (puVar4 != puVar21) {
          FUN_18009ac40(&local_168,local_1f8,(longlong)puVar4 + 0x1c);
          if (local_1f8[0] == plVar14) {
            if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
              puVar18 = (undefined8 *)puVar4[2];
              if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
                cVar7 = *(char *)((longlong)*puVar18 + 0x19);
                puVar4 = puVar18;
                puVar18 = (undefined8 *)*puVar18;
                while (cVar7 == '\0') {
                  cVar7 = *(char *)((longlong)*puVar18 + 0x19);
                  puVar4 = puVar18;
                  puVar18 = (undefined8 *)*puVar18;
                }
              }
              else {
                cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
                puVar19 = (undefined8 *)puVar4[1];
                puVar18 = puVar4;
                while ((puVar4 = puVar19, cVar7 == '\0' && (puVar18 == (undefined8 *)puVar4[2]))) {
                  cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
                  puVar19 = (undefined8 *)puVar4[1];
                  puVar18 = puVar4;
                }
              }
            }
            goto joined_r0x00018010d43a;
          }
          local_res10 = (longlong *)CONCAT44(local_res10._4_4_,*(int *)((longlong)puVar4 + 0x1c));
          if (*(int *)((longlong)puVar4 + 0x1c) == -1) goto LAB_18010d588;
          FUN_18009ac40(&local_168,&local_210,&local_res10);
          puVar21 = local_210;
          FUN_18011bd40(plVar11,*(undefined8 *)local_210[3],(undefined8 *)local_210[3]);
          FUN_18006ded0(plVar11,&local_res10);
          FUN_18009ac40(param_4,local_1d8,&local_res10);
          puVar4 = local_1d8[0];
          if (local_1d8[0] != (undefined8 *)*param_4) {
            puVar21 = (undefined8 *)puVar21[3];
            for (puVar18 = (undefined8 *)*puVar21; puVar18 != puVar21;
                puVar18 = (undefined8 *)*puVar18) {
              puVar19 = (undefined8 *)puVar4[3];
              uVar8 = *puVar19;
              uVar20 = FUN_18011b3f0(param_4,puVar18 + 2);
              FUN_180071840(uVar20,uVar8,puVar19);
            }
          }
          bVar6 = false;
          plVar14 = local_168;
          goto LAB_18010d430;
        }
LAB_18010d588:
        plVar12 = (longlong *)*plVar12;
      } while (plVar12 != local_190[0]);
    } while (!bVar6);
    puVar21 = *(undefined8 **)(param_1 + 0xd0);
    puVar4 = (undefined8 *)*puVar21;
    while (puVar4 != puVar21) {
      FUN_18009ac40(param_4,&local_218,puVar4 + 4);
      if (local_218 != (longlong *)*param_4) {
        FUN_180070410(&local_res10,*(longlong *)*param_4);
        FUN_18001ee10(param_4,&local_200);
        cVar7 = FUN_18001eff0(&local_res10,&local_200);
        while (cVar7 != '\0') {
          lVar17 = FUN_180020df0(&local_res10);
          lVar17 = lVar17 + 8;
          FUN_18006e050(lVar17,local_1f8,puVar4 + 4);
          uVar8 = FUN_18001ee10(lVar17,&local_210);
          cVar7 = FUN_18001eff0(local_1f8,uVar8);
          if (cVar7 != '\0') {
            lVar25 = FUN_180020df0(&local_218);
            puVar18 = (undefined8 *)FUN_18001ee10(lVar25 + 8,local_1d8);
            puVar19 = (undefined8 *)FUN_18001ee00(lVar25 + 8,local_190);
            FUN_180071840(lVar17,*puVar19,*puVar18);
          }
          FUN_18001f1a0(&local_res10);
          cVar7 = FUN_18001eff0(&local_res10,&local_200);
        }
        FUN_18006e5a0(param_4,puVar4 + 4);
      }
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar4[2];
        if (*(char *)((longlong)puVar18 + 0x19) == '\0') {
          cVar7 = *(char *)((longlong)*puVar18 + 0x19);
          puVar4 = puVar18;
          puVar18 = (undefined8 *)*puVar18;
          while (cVar7 == '\0') {
            cVar7 = *(char *)((longlong)*puVar18 + 0x19);
            puVar4 = puVar18;
            puVar18 = (undefined8 *)*puVar18;
          }
        }
        else {
          cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar19 = (undefined8 *)puVar4[1];
          puVar18 = puVar4;
          while ((puVar4 = puVar19, cVar7 == '\0' && (puVar18 == (undefined8 *)puVar4[2]))) {
            cVar7 = *(char *)((longlong)puVar4[1] + 0x19);
            puVar19 = (undefined8 *)puVar4[1];
            puVar18 = puVar4;
          }
        }
      }
    }
    FUN_18001ee00(param_4,&local_218);
    FUN_18001ee10(param_4,&local_200);
    cVar7 = FUN_18001eff0(&local_218,&local_200);
    while (cVar7 != '\0') {
      lVar17 = FUN_180020df0(&local_218);
      lVar17 = lVar17 + 8;
      FUN_18001ee00(lVar17,&local_res10);
      uVar8 = FUN_18001ee10(lVar17,local_1f8);
      cVar7 = FUN_18001eff0(&local_res10,uVar8);
      while (cVar7 != '\0') {
        uVar8 = FUN_18001ee10(param_4,&local_210);
        uVar20 = FUN_18006e0b0(&local_res10);
        uVar20 = FUN_18011b4a0(param_4,local_1d8,uVar20);
        cVar7 = FUN_18006eaf0(uVar20,uVar8);
        if (cVar7 == '\0') {
          FUN_180079170(&local_res10,&local_180,0);
        }
        else {
          puVar21 = (undefined8 *)FUN_180079170(&local_res10,local_190,0);
          FUN_18006fef0(lVar17,local_178,*puVar21);
        }
        uVar8 = FUN_18001ee10(lVar17,local_1f8);
        cVar7 = FUN_18001eff0(&local_res10,uVar8);
      }
      FUN_18001f1a0(&local_218);
      cVar7 = FUN_18001eff0(&local_218,&local_200);
    }
    FUN_18007fd00(&local_1b8);
    thunk_FUN_1800816d0(&local_128);
    FUN_18010d900(&local_e8);
    FUN_18010d900(&local_168);
    FUN_180061590(&local_1e8);
    uVar8 = 0;
  }
  return uVar8;
}

