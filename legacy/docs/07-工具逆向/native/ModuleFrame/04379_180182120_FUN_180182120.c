
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180182120(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  uint uVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  int iVar12;
  longlong lVar13;
  undefined8 *puVar14;
  longlong lVar15;
  ulonglong uVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined1 auStack_118 [32];
  longlong local_f8;
  int local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  longlong local_d0;
  undefined8 *local_c8;
  undefined8 *local_c0;
  undefined8 local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  undefined8 *local_a0;
  undefined8 local_98;
  longlong local_90;
  undefined8 *local_88;
  char local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_28;
  
  local_78 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_e8 = 0;
  local_c0 = (undefined8 *)0x0;
  local_b8 = 0;
  local_d0 = param_2;
  local_98 = param_1;
  local_90 = param_3;
  local_e0 = (undefined8 *)FUN_18018c5d0(&local_c0);
  iVar12 = 0;
  local_c0 = local_e0;
  if (0 < *(int *)(local_d0 + 0x48)) {
    lVar13 = 0;
    do {
      local_d8 = (undefined8 *)((longlong)iVar12 * 0xa8);
      puVar14 = (undefined8 *)(*(longlong *)(local_d0 + 0x50) + (longlong)local_d8);
      local_c8 = puVar14;
      uVar7 = FUN_180174a80(local_50,*puVar14,&local_c8);
      local_f8 = FUN_180170950(&local_c0,uVar7);
      FUN_180173aa0(&local_c0,&local_88,0,local_f8 + 0x20);
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
      lVar15 = local_d0;
      if ((local_80 == '\0') &&
         ((*(char *)(*(longlong *)(local_88[8] + 0x20) + 0x4b) != '\0' ||
          (*(char *)(puVar14[4] + 0x4b) != '\0')))) {
        uVar7 = FUN_18016e4c0(local_50,"Expanded map entry type ",*puVar14);
        local_f8 = FUN_18001f730(&local_70,uVar7," conflicts with an existing nested message type.")
        ;
        lVar15 = local_d0;
        FUN_180176450(local_98,*(undefined8 *)(local_d0 + 8),local_90,0);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        local_58 = 0xf;
        local_60 = 0;
        local_70 = 0;
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
      }
      FUN_180182120(local_98,(longlong)local_d8 + *(longlong *)(lVar15 + 0x50),
                    *(undefined8 *)(lVar13 + 8 + *(longlong *)(local_90 + 0x60)));
      iVar12 = iVar12 + 1;
      lVar13 = lVar13 + 8;
    } while (iVar12 < *(int *)(local_d0 + 0x48));
  }
  local_e8 = 0;
  local_e0 = local_c0;
  if (0 < *(int *)(local_d0 + 0x2c)) {
    local_c8 = (undefined8 *)0x0;
    do {
      local_d8 = local_e0;
      puVar14 = *(undefined8 **)((longlong)local_c8 + *(longlong *)(local_d0 + 0x30));
      local_b0 = puVar14;
      if (*(char *)((longlong)local_e0[1] + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar14[3];
        local_a8 = puVar18;
        uVar2 = puVar14[2];
        puVar11 = (undefined8 *)local_e0[1];
        puVar17 = local_e0;
        do {
          puVar9 = puVar11 + 4;
          puVar10 = puVar14;
          if ((undefined8 *)0xf < puVar18) {
            puVar10 = (undefined8 *)*puVar14;
          }
          uVar3 = puVar11[6];
          if (0xf < (ulonglong)puVar11[7]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          uVar16 = uVar2;
          if (uVar3 < uVar2) {
            uVar16 = uVar3;
          }
          if (uVar16 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar9,puVar10,uVar16);
            puVar14 = local_b0;
            puVar17 = local_d8;
            puVar18 = local_a8;
          }
          if (uVar6 == 0) {
            if (uVar3 < uVar2) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar6 < 0) {
            puVar9 = (undefined8 *)puVar11[2];
          }
          else {
            puVar9 = (undefined8 *)*puVar11;
            puVar17 = puVar11;
            local_d8 = puVar11;
          }
          puVar11 = puVar9;
        } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
        if (puVar17 == local_e0) goto LAB_180182408;
        puVar11 = puVar17 + 4;
        uVar2 = puVar17[6];
        if (0xf < (ulonglong)puVar17[7]) {
          puVar11 = (undefined8 *)*puVar11;
        }
        uVar3 = puVar14[2];
        if ((undefined8 *)0xf < puVar18) {
          puVar14 = (undefined8 *)*puVar14;
        }
        uVar16 = uVar2;
        if (uVar3 < uVar2) {
          uVar16 = uVar3;
        }
        if (uVar16 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar14,puVar11,uVar16);
          puVar17 = local_d8;
        }
        if (uVar6 == 0) {
          if (uVar3 < uVar2) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar6 < 0) goto LAB_180182408;
        local_a0 = puVar17;
        ppuVar8 = &local_a0;
      }
      else {
LAB_180182408:
        local_88 = local_e0;
        ppuVar8 = &local_88;
      }
      if ((*ppuVar8 != local_e0) &&
         (puVar14 = (undefined8 *)(*ppuVar8)[8], *(char *)(puVar14[4] + 0x4b) != '\0')) {
        uVar7 = FUN_18016e4c0(local_50,"Expanded map entry type ",*puVar14);
        local_f8 = FUN_18001f730(&local_70,uVar7," conflicts with an existing field.");
        FUN_180176450(local_98,*(undefined8 *)(local_d0 + 8),local_90,0);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        local_58 = 0xf;
        local_60 = 0;
        local_70 = 0;
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
        local_e0 = local_c0;
      }
      local_e8 = local_e8 + 1;
      local_c8 = local_c8 + 0x12;
    } while (local_e8 < *(int *)(local_d0 + 0x2c));
  }
  local_e8 = 0;
  if (0 < *(int *)(local_d0 + 0x58)) {
    local_c8 = (undefined8 *)0x0;
    do {
      local_d8 = local_e0;
      puVar14 = *(undefined8 **)((longlong)local_c8 + *(longlong *)(local_d0 + 0x60));
      local_88 = puVar14;
      if (*(char *)((longlong)local_e0[1] + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar14[3];
        local_a0 = puVar18;
        uVar2 = puVar14[2];
        puVar11 = (undefined8 *)local_e0[1];
        puVar17 = local_e0;
        do {
          puVar9 = puVar11 + 4;
          puVar10 = puVar14;
          if ((undefined8 *)0xf < puVar18) {
            puVar10 = (undefined8 *)*puVar14;
          }
          uVar3 = puVar11[6];
          if (0xf < (ulonglong)puVar11[7]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          uVar16 = uVar2;
          if (uVar3 < uVar2) {
            uVar16 = uVar3;
          }
          if (uVar16 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar9,puVar10,uVar16);
            puVar14 = local_88;
            puVar17 = local_d8;
            puVar18 = local_a0;
          }
          if (uVar6 == 0) {
            if (uVar3 < uVar2) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar6 < 0) {
            puVar9 = (undefined8 *)puVar11[2];
          }
          else {
            puVar9 = (undefined8 *)*puVar11;
            puVar17 = puVar11;
            local_d8 = puVar11;
          }
          puVar11 = puVar9;
        } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
        if (puVar17 == local_e0) goto LAB_180182618;
        puVar11 = puVar17 + 4;
        uVar2 = puVar17[6];
        if (0xf < (ulonglong)puVar17[7]) {
          puVar11 = (undefined8 *)*puVar11;
        }
        uVar3 = puVar14[2];
        if ((undefined8 *)0xf < puVar18) {
          puVar14 = (undefined8 *)*puVar14;
        }
        uVar16 = uVar2;
        if (uVar3 < uVar2) {
          uVar16 = uVar3;
        }
        if (uVar16 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar14,puVar11,uVar16);
          puVar17 = local_d8;
        }
        if (uVar6 == 0) {
          if (uVar3 < uVar2) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar6 < 0) goto LAB_180182618;
        local_a8 = puVar17;
        ppuVar8 = &local_a8;
      }
      else {
LAB_180182618:
        local_b0 = local_e0;
        ppuVar8 = &local_b0;
      }
      if ((*ppuVar8 != local_e0) &&
         (puVar14 = (undefined8 *)(*ppuVar8)[8], *(char *)(puVar14[4] + 0x4b) != '\0')) {
        uVar7 = FUN_18016e4c0(local_50,"Expanded map entry type ",*puVar14);
        local_f8 = FUN_18001f730(&local_70,uVar7," conflicts with an existing enum type.");
        FUN_180176450(local_98,*(undefined8 *)(local_d0 + 8),local_90,0);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        local_58 = 0xf;
        local_60 = 0;
        local_70 = 0;
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
        local_e0 = local_c0;
      }
      local_e8 = local_e8 + 1;
      local_c8 = local_c8 + 7;
    } while (local_e8 < *(int *)(local_d0 + 0x58));
  }
  local_e8 = 0;
  if (0 < *(int *)(local_d0 + 0x38)) {
    local_c8 = (undefined8 *)0x0;
    do {
      local_d8 = local_e0;
      puVar14 = *(undefined8 **)((longlong)local_c8 + *(longlong *)(local_d0 + 0x40));
      local_88 = puVar14;
      if (*(char *)((longlong)local_e0[1] + 0x19) == '\0') {
        puVar18 = (undefined8 *)puVar14[3];
        local_a0 = puVar18;
        uVar2 = puVar14[2];
        puVar11 = (undefined8 *)local_e0[1];
        puVar17 = local_e0;
        do {
          puVar9 = puVar11 + 4;
          puVar10 = puVar14;
          if ((undefined8 *)0xf < puVar18) {
            puVar10 = (undefined8 *)*puVar14;
          }
          uVar3 = puVar11[6];
          if (0xf < (ulonglong)puVar11[7]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          uVar16 = uVar2;
          if (uVar3 < uVar2) {
            uVar16 = uVar3;
          }
          if (uVar16 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar9,puVar10,uVar16);
            puVar14 = local_88;
            puVar17 = local_d8;
            puVar18 = local_a0;
          }
          if (uVar6 == 0) {
            if (uVar3 < uVar2) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar3 != uVar2);
            }
          }
          if ((int)uVar6 < 0) {
            puVar9 = (undefined8 *)puVar11[2];
          }
          else {
            puVar9 = (undefined8 *)*puVar11;
            puVar17 = puVar11;
            local_d8 = puVar11;
          }
          puVar11 = puVar9;
        } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
        if (puVar17 == local_e0) goto LAB_180182828;
        puVar11 = puVar17 + 4;
        uVar2 = puVar17[6];
        if (0xf < (ulonglong)puVar17[7]) {
          puVar11 = (undefined8 *)*puVar11;
        }
        uVar3 = puVar14[2];
        if ((undefined8 *)0xf < puVar18) {
          puVar14 = (undefined8 *)*puVar14;
        }
        uVar16 = uVar2;
        if (uVar3 < uVar2) {
          uVar16 = uVar3;
        }
        if (uVar16 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar14,puVar11,uVar16);
          puVar17 = local_d8;
        }
        if (uVar6 == 0) {
          if (uVar3 < uVar2) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar3 != uVar2);
          }
        }
        if ((int)uVar6 < 0) goto LAB_180182828;
        local_a8 = puVar17;
        ppuVar8 = &local_a8;
      }
      else {
LAB_180182828:
        local_b0 = local_e0;
        ppuVar8 = &local_b0;
      }
      if ((*ppuVar8 != local_e0) &&
         (puVar14 = (undefined8 *)(*ppuVar8)[8], *(char *)(puVar14[4] + 0x4b) != '\0')) {
        uVar7 = FUN_18016e4c0(local_50,"Expanded map entry type ",*puVar14);
        local_f8 = FUN_18001f730(&local_70,uVar7," conflicts with an existing oneof type.");
        FUN_180176450(local_98,*(undefined8 *)(local_d0 + 8),local_90,0);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
        local_58 = 0xf;
        local_60 = 0;
        local_70 = 0;
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
        local_e0 = local_c0;
      }
      local_e8 = local_e8 + 1;
      local_c8 = local_c8 + 6;
    } while (local_e8 < *(int *)(local_d0 + 0x38));
  }
  cVar1 = *(char *)((longlong)local_e0[1] + 0x19);
  plVar5 = (longlong *)local_e0[1];
  puVar14 = local_e0;
  while (cVar1 == '\0') {
    FUN_18018d490(&local_c0,plVar5[2]);
    plVar4 = (longlong *)*plVar5;
    if (0xf < (ulonglong)plVar5[7]) {
      operator_delete((void *)plVar5[4]);
    }
    plVar5[7] = 0xf;
    plVar5[6] = 0;
    *(undefined1 *)(plVar5 + 4) = 0;
    operator_delete(plVar5);
    plVar5 = plVar4;
    puVar14 = local_c0;
    cVar1 = *(char *)((longlong)plVar4 + 0x19);
  }
  puVar14[1] = puVar14;
  *local_c0 = local_c0;
  local_c0[2] = local_c0;
  local_b8 = 0;
  operator_delete(local_c0);
  return;
}

