
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018b8d0(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  uint uVar6;
  undefined8 **ppuVar7;
  undefined8 uVar8;
  undefined1 *puVar9;
  undefined8 *puVar10;
  undefined1 *_Buf1;
  undefined8 *puVar11;
  undefined8 *puVar12;
  int iVar13;
  undefined8 *puVar14;
  longlong lVar15;
  longlong lVar16;
  ulonglong uVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  undefined1 *puVar20;
  undefined1 auStack_198 [32];
  undefined1 *local_178;
  undefined1 local_168 [8];
  longlong local_160;
  int local_158;
  undefined8 *local_150;
  undefined8 local_148;
  undefined8 *local_140;
  undefined1 *local_138;
  longlong local_130;
  undefined8 local_128;
  longlong local_120;
  undefined8 *local_118;
  undefined8 *local_110;
  undefined8 *local_108;
  undefined8 *local_100;
  undefined8 *local_f8;
  undefined8 local_f0;
  undefined1 local_e8;
  undefined7 uStack_e7;
  ulonglong local_d8;
  ulonglong local_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_f0 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  local_158 = 0;
  iVar13 = 0;
  local_160 = param_3;
  local_130 = param_2;
  local_128 = param_1;
  if (0 < *(int *)(param_2 + 0x48)) {
    lVar16 = 0;
    do {
      FUN_18018b8d0(local_128,(longlong)iVar13 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(local_160 + 0x60) + 8 + lVar16));
      iVar13 = iVar13 + 1;
      lVar16 = lVar16 + 8;
    } while (iVar13 < *(int *)(param_2 + 0x48));
  }
  iVar13 = 0;
  lVar16 = local_160;
  if (0 < *(int *)(param_2 + 0x58)) {
    lVar15 = 0;
    local_140 = (undefined8 *)0x0;
    do {
      local_120 = *(longlong *)((longlong)local_140 + *(longlong *)(lVar16 + 0x78) + 8);
      lVar2 = *(longlong *)(local_130 + 0x60);
      if ((0 < *(int *)(lVar2 + 0x2c + lVar15)) &&
         (*(int *)(*(longlong *)(lVar2 + 0x30 + lVar15) + 0x10) != 0)) {
        uVar8 = *(undefined8 *)(lVar2 + 8 + lVar15);
        local_d0 = 0xf;
        local_d8 = 0;
        local_e8 = 0;
        FUN_180006300(&local_e8,"The first enum value must be zero in proto3.",0x2c);
        local_178 = &local_e8;
        FUN_180176450(local_128,uVar8,local_120,9);
        lVar16 = local_160;
        if (0xf < local_d0) {
          operator_delete((void *)CONCAT71(uStack_e7,local_e8));
          lVar16 = local_160;
        }
      }
      iVar13 = iVar13 + 1;
      local_140 = local_140 + 1;
      lVar15 = lVar15 + 0x38;
      param_2 = local_130;
    } while (iVar13 < *(int *)(local_130 + 0x58));
  }
  iVar13 = 0;
  if (0 < *(int *)(param_2 + 0x2c)) {
    lVar15 = 0;
    do {
      FUN_18018b690(local_128,(longlong)iVar13 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(lVar16 + 0x30) + 8 + lVar15));
      iVar13 = iVar13 + 1;
      lVar15 = lVar15 + 8;
      lVar16 = local_160;
    } while (iVar13 < *(int *)(param_2 + 0x2c));
  }
  iVar13 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lVar16 = 0;
    do {
      FUN_18018b690(local_128,(longlong)iVar13 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(lVar16 + 8 + *(longlong *)(local_160 + 0x48)));
      iVar13 = iVar13 + 1;
      lVar16 = lVar16 + 8;
    } while (iVar13 < *(int *)(param_2 + 0x78));
  }
  lVar16 = local_160;
  if (0 < *(int *)(param_2 + 0x68)) {
    uVar8 = *(undefined8 *)(param_2 + 8);
    local_d0 = 0xf;
    local_d8 = 0;
    local_e8 = 0;
    FUN_180006300(&local_e8,"Extension ranges are not allowed in proto3.",0x2b);
    lVar16 = local_160;
    local_178 = &local_e8;
    FUN_180176450(local_128,uVar8,local_160,9);
    if (0xf < local_d0) {
      operator_delete((void *)CONCAT71(uStack_e7,local_e8));
    }
  }
  if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) != '\0') {
    uVar8 = *(undefined8 *)(param_2 + 8);
    local_d0 = 0xf;
    local_d8 = 0;
    local_e8 = 0;
    FUN_180006300(&local_e8,"MessageSet is not supported in proto3.",0x26);
    local_178 = &local_e8;
    FUN_180176450(local_128,uVar8,lVar16,9);
    if (0xf < local_d0) {
      operator_delete((void *)CONCAT71(uStack_e7,local_e8));
    }
  }
  local_150 = (undefined8 *)0x0;
  local_148 = 0;
  local_150 = (undefined8 *)FUN_18018c620(&local_150);
  local_158 = 0;
  if (0 < *(int *)(param_2 + 0x2c)) {
    local_120 = 0;
    do {
      local_138 = (undefined1 *)(local_120 * 0x90);
      FUN_18018a170(&local_e8,*(undefined8 *)(local_138 + *(longlong *)(param_2 + 0x30)));
      uVar3 = local_d8;
      puVar11 = (undefined8 *)local_150[1];
      local_140 = local_150;
      puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
      puVar10 = local_150;
      puVar12 = local_150;
      uVar19 = local_d0;
      local_118 = puVar11;
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        do {
          puVar10 = puVar11 + 4;
          puVar9 = &local_e8;
          if (0xf < uVar19) {
            puVar9 = puVar20;
          }
          uVar18 = puVar11[6];
          if (0xf < (ulonglong)puVar11[7]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          uVar17 = uVar3;
          if (uVar18 < uVar3) {
            uVar17 = uVar18;
          }
          if (uVar17 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar10,puVar9,uVar17);
            puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
            puVar12 = local_140;
            uVar19 = local_d0;
          }
          puVar10 = local_150;
          if (uVar6 == 0) {
            if (uVar18 < uVar3) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar18 != uVar3);
            }
          }
          if ((int)uVar6 < 0) {
            puVar14 = (undefined8 *)puVar11[2];
          }
          else {
            puVar14 = (undefined8 *)*puVar11;
            puVar12 = puVar11;
            local_140 = puVar11;
          }
          puVar11 = puVar14;
        } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
        if (puVar12 == local_150) goto LAB_18018bcf5;
        puVar11 = puVar12 + 4;
        uVar18 = puVar12[6];
        if (0xf < (ulonglong)puVar12[7]) {
          puVar11 = (undefined8 *)*puVar11;
        }
        puVar9 = &local_e8;
        if (0xf < uVar19) {
          puVar9 = puVar20;
        }
        uVar17 = uVar18;
        if (uVar3 < uVar18) {
          uVar17 = uVar3;
        }
        if (uVar17 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = memcmp(puVar9,puVar11,uVar17);
          puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
          puVar12 = local_140;
          uVar19 = local_d0;
        }
        if (uVar6 == 0) {
          if (uVar3 < uVar18) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar3 != uVar18);
          }
        }
        if ((int)uVar6 < 0) goto LAB_18018bcf5;
        local_f8 = puVar12;
        ppuVar7 = &local_f8;
      }
      else {
LAB_18018bcf5:
        local_110 = puVar10;
        ppuVar7 = &local_110;
      }
      if (*ppuVar7 == puVar10) {
        local_140 = (undefined8 *)((longlong)local_158 * 0x90 + *(longlong *)(local_130 + 0x30));
        cVar1 = *(char *)((longlong)local_118 + 0x19);
        puVar11 = puVar10;
        while (cVar1 == '\0') {
          puVar11 = local_118 + 4;
          puVar9 = &local_e8;
          if (0xf < uVar19) {
            puVar9 = puVar20;
          }
          uVar18 = local_118[6];
          if (0xf < (ulonglong)local_118[7]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          uVar17 = uVar3;
          if (uVar18 < uVar3) {
            uVar17 = uVar18;
          }
          if (uVar17 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar11,puVar9,uVar17);
            puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
            uVar19 = local_d0;
          }
          if (uVar6 == 0) {
            if (uVar18 < uVar3) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar18 != uVar3);
            }
          }
          if ((int)uVar6 < 0) {
            puVar12 = (undefined8 *)local_118[2];
            local_118 = puVar10;
          }
          else {
            puVar12 = (undefined8 *)*local_118;
          }
          puVar10 = local_118;
          puVar11 = local_150;
          local_118 = puVar12;
          cVar1 = *(char *)((longlong)puVar12 + 0x19);
        }
        if (puVar10 == puVar11) {
LAB_18018c09f:
          local_138 = &local_e8;
          local_178 = (undefined1 *)FUN_180170890(&local_150,&DAT_1802b1583,&local_138,local_168);
          FUN_180173630(&local_150,&local_108,puVar10,local_178 + 0x20);
          puVar10 = local_108;
        }
        else {
          puVar11 = puVar10 + 4;
          uVar18 = puVar10[6];
          if (0xf < (ulonglong)puVar10[7]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          puVar9 = &local_e8;
          if (0xf < uVar19) {
            puVar9 = puVar20;
          }
          uVar19 = uVar18;
          if (uVar3 < uVar18) {
            uVar19 = uVar3;
          }
          if (uVar19 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar9,puVar11,uVar19);
          }
          if (uVar6 == 0) {
            if (uVar3 < uVar18) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar3 != uVar18);
            }
          }
          if ((int)uVar6 < 0) goto LAB_18018c09f;
        }
        puVar10[8] = local_140;
        param_2 = local_130;
      }
      else {
        uVar8 = FUN_18016e4c0(local_48,"The JSON camel-case name of field \"",
                              *(undefined8 *)(local_138 + *(longlong *)(local_130 + 0x30)));
        puVar9 = (undefined1 *)FUN_18001f730(&local_88,uVar8,"\" conflicts with field \"");
        puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
        cVar1 = *(char *)((longlong)local_150[1] + 0x19);
        puVar11 = (undefined8 *)local_150[1];
        puVar10 = local_150;
        uVar19 = local_d8;
        while (puVar12 = puVar11, local_138 = puVar9, cVar1 == '\0') {
          puVar11 = puVar12 + 4;
          puVar9 = &local_e8;
          if (0xf < local_d0) {
            puVar9 = puVar20;
          }
          uVar3 = puVar12[6];
          if (0xf < (ulonglong)puVar12[7]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          uVar18 = uVar19;
          if (uVar3 < uVar19) {
            uVar18 = uVar3;
          }
          if (uVar18 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(puVar11,puVar9,uVar18);
            uVar19 = local_d8;
          }
          if (uVar6 == 0) {
            if (uVar3 < uVar19) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar3 != uVar19);
            }
          }
          if ((int)uVar6 < 0) {
            puVar11 = (undefined8 *)puVar12[2];
            puVar12 = puVar10;
          }
          else {
            puVar11 = (undefined8 *)*puVar12;
          }
          puVar20 = (undefined1 *)CONCAT71(uStack_e7,local_e8);
          cVar1 = *(char *)((longlong)puVar11 + 0x19);
          puVar9 = local_138;
          puVar10 = puVar12;
        }
        if (puVar10 == local_150) {
LAB_18018be4e:
          local_138 = &local_e8;
          local_178 = (undefined1 *)FUN_180170890(&local_150,&DAT_1802b1583,&local_138,local_168);
          FUN_180173630(&local_150,&local_100,puVar10,local_178 + 0x20);
          puVar10 = local_100;
        }
        else {
          puVar11 = puVar10 + 4;
          uVar3 = puVar10[6];
          if (0xf < (ulonglong)puVar10[7]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          _Buf1 = &local_e8;
          if (0xf < local_d0) {
            _Buf1 = puVar20;
          }
          uVar18 = uVar3;
          if (uVar19 < uVar3) {
            uVar18 = uVar19;
          }
          if (uVar18 == 0) {
            uVar6 = 0;
          }
          else {
            uVar6 = memcmp(_Buf1,puVar11,uVar18);
            uVar19 = local_d8;
          }
          if (uVar6 == 0) {
            if (uVar19 < uVar3) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar19 != uVar3);
            }
          }
          if ((int)uVar6 < 0) goto LAB_18018be4e;
        }
        uVar8 = FUN_18016e480(&local_a8,puVar9,*(undefined8 *)puVar10[8]);
        uVar8 = FUN_18001f730(&local_c8,uVar8,"\". This is not ");
        local_178 = (undefined1 *)FUN_18001f730(&local_68,uVar8,"allowed in proto3.");
        param_2 = local_130;
        FUN_180176450(local_128,*(undefined8 *)(local_130 + 8),local_160,9);
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
        if (0xf < local_b0) {
          operator_delete((void *)CONCAT71(uStack_c7,local_c8));
        }
        local_b0 = 0xf;
        local_b8 = 0;
        local_c8 = 0;
        if (0xf < local_90) {
          operator_delete((void *)CONCAT71(uStack_a7,local_a8));
        }
        local_90 = 0xf;
        local_98 = 0;
        local_a8 = 0;
        if (0xf < local_70) {
          operator_delete((void *)CONCAT71(uStack_87,local_88));
        }
        local_70 = 0xf;
        local_78 = 0;
        local_88 = 0;
        if (0xf < local_30) {
          operator_delete(local_48[0]);
        }
      }
      if (0xf < local_d0) {
        operator_delete((void *)CONCAT71(uStack_e7,local_e8));
      }
      local_158 = local_158 + 1;
      local_120 = local_120 + 1;
    } while (local_158 < *(int *)(param_2 + 0x2c));
  }
  cVar1 = *(char *)((longlong)local_150[1] + 0x19);
  plVar5 = (longlong *)local_150[1];
  while (cVar1 == '\0') {
    FUN_18018d490(&local_150,plVar5[2]);
    plVar4 = (longlong *)*plVar5;
    if (0xf < (ulonglong)plVar5[7]) {
      operator_delete((void *)plVar5[4]);
    }
    plVar5[7] = 0xf;
    plVar5[6] = 0;
    *(undefined1 *)(plVar5 + 4) = 0;
    operator_delete(plVar5);
    plVar5 = plVar4;
    cVar1 = *(char *)((longlong)plVar4 + 0x19);
  }
  local_150[1] = local_150;
  *local_150 = local_150;
  local_150[2] = local_150;
  local_148 = 0;
  operator_delete(local_150);
  return;
}

