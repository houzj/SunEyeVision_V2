
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d4080(longlong param_1,undefined8 *param_2,longlong param_3)

{
  ulonglong *puVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 ****ppppuVar7;
  undefined1 *puVar8;
  longlong *plVar9;
  char *pcVar10;
  int iVar11;
  undefined4 *puVar12;
  longlong *plVar13;
  undefined8 uVar14;
  longlong lVar15;
  undefined1 auStack_1b8 [32];
  int local_198;
  longlong local_190;
  longlong local_188;
  undefined8 *local_180;
  longlong local_178;
  uint local_168;
  undefined4 uStack_164;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  ulonglong local_158;
  undefined4 uStack_150;
  undefined4 uStack_14c;
  undefined8 local_148;
  undefined8 uStack_140;
  undefined8 local_138;
  undefined4 uStack_130;
  undefined4 uStack_12c;
  undefined8 local_128;
  undefined8 ***local_120 [2];
  undefined8 local_110;
  ulonglong local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80 [48];
  undefined1 local_50 [48];
  ulonglong local_20;
  
  local_128 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_1b8;
  local_198 = 0;
  local_180 = param_2;
  local_178 = param_1;
  iVar5 = FUN_180191bd0(param_2);
  if (0 < iVar5) {
    local_188 = 0;
    do {
      puVar12 = (undefined4 *)(*(longlong *)*param_2 + local_188);
      FUN_1801afc70(local_120,*puVar12);
      iVar5 = puVar12[1];
      if (iVar5 == 0) {
        ppppuVar7 = local_120;
        if (0xf < local_108) {
          ppppuVar7 = (undefined8 ****)local_120[0];
        }
        FUN_1801d24c0(param_3,ppppuVar7,local_110);
        FUN_1801d24c0(param_3,&DAT_18022ff24,2);
        puVar6 = (undefined8 *)FUN_1801afdf0(&local_e0,*(undefined8 *)(puVar12 + 2));
        puVar2 = puVar6 + 2;
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        FUN_1801d24c0(param_3,puVar6,*puVar2);
        if (0xf < local_c8) {
          operator_delete((void *)CONCAT71(uStack_df,local_e0));
        }
        local_c8 = 0xf;
        local_d0 = 0;
        local_e0 = 0;
        uVar14 = 1;
        puVar8 = &DAT_18020cd84;
        if (*(char *)(param_1 + 4) == '\0') {
          puVar8 = &DAT_180229030;
        }
LAB_1801d45a4:
        FUN_1801d24c0(param_3,puVar8,uVar14);
      }
      else {
        if (iVar5 == 1) {
          ppppuVar7 = local_120;
          if (0xf < local_108) {
            ppppuVar7 = (undefined8 ****)local_120[0];
          }
          FUN_1801d24c0(param_3,ppppuVar7,local_110);
          FUN_1801d24c0(param_3,&DAT_180217d34,4);
          uStack_150 = 8;
          local_168 = puVar12[2];
          local_158 = (ulonglong)local_168;
          uStack_164 = 0;
          uStack_160 = 8;
          uStack_15c = uStack_14c;
          FUN_1801af030(local_50,&local_168);
          puVar6 = (undefined8 *)FUN_1801d57a0(&local_a0,local_50);
          puVar2 = puVar6 + 2;
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_1801d24c0(param_3,puVar6,*puVar2);
          if (0xf < local_88) {
            operator_delete((void *)CONCAT71(uStack_9f,local_a0));
          }
          local_88 = 0xf;
          local_90 = 0;
          local_a0 = 0;
LAB_1801d443c:
          uVar14 = 1;
          if (*(char *)(param_1 + 4) == '\0') {
            puVar8 = &DAT_180229030;
          }
          else {
            puVar8 = &DAT_18020cd84;
          }
          goto LAB_1801d45a4;
        }
        if (iVar5 == 2) {
          ppppuVar7 = local_120;
          if (0xf < local_108) {
            ppppuVar7 = (undefined8 ****)local_120[0];
          }
          FUN_1801d24c0(param_3,ppppuVar7,local_110);
          FUN_1801d24c0(param_3,&DAT_180217d34,4);
          uVar14 = *(undefined8 *)(puVar12 + 2);
          uStack_130 = 0x10;
          local_138._0_4_ = (uint)uVar14;
          local_138._4_4_ = (undefined4)((ulonglong)uVar14 >> 0x20);
          local_168 = (uint)local_138;
          uStack_164 = local_138._4_4_;
          uStack_160 = 0x10;
          uStack_15c = uStack_12c;
          local_138 = uVar14;
          FUN_1801af030(local_80,&local_168);
          puVar6 = (undefined8 *)FUN_1801d57a0(&local_c0,local_80);
          puVar2 = puVar6 + 2;
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_1801d24c0(param_3,puVar6,*puVar2);
          if (0xf < local_a8) {
            operator_delete((void *)CONCAT71(uStack_bf,local_c0));
          }
          local_a8 = 0xf;
          local_b0 = 0;
          local_c0 = 0;
          goto LAB_1801d443c;
        }
        if (iVar5 == 3) {
          ppppuVar7 = local_120;
          if (0xf < local_108) {
            ppppuVar7 = (undefined8 ****)local_120[0];
          }
          FUN_1801d24c0(param_3,ppppuVar7,local_110);
          plVar13 = *(longlong **)(puVar12 + 2);
          local_190 = 0;
          puVar1 = (ulonglong *)(plVar13 + 2);
          uVar3 = *puVar1;
          if (uVar3 == 0) {
LAB_1801d42b8:
            local_e8 = 0xf;
            local_f0 = 0;
            local_100 = 0;
            FUN_180006300(&local_100,&DAT_180217d3c);
            if (0xf < (ulonglong)plVar13[3]) {
              plVar13 = (longlong *)*plVar13;
            }
            uVar3 = *puVar1;
            local_148._0_4_ = (uint)plVar13;
            local_148._4_4_ = (undefined4)((ulonglong)plVar13 >> 0x20);
            uStack_140._0_4_ = (undefined4)uVar3;
            uStack_140._4_4_ = (undefined4)(uVar3 >> 0x20);
            local_168 = (uint)local_148;
            uStack_164 = local_148._4_4_;
            uStack_160 = (undefined4)uStack_140;
            uStack_15c = uStack_140._4_4_;
            local_148 = (longlong)plVar13;
            uStack_140 = uVar3;
            FUN_1801af110(&local_168,&local_100);
            param_1 = local_178;
            pcVar10 = "\"\n";
            if (*(char *)(local_178 + 4) != '\0') {
              pcVar10 = "\" ";
            }
            if (*pcVar10 == '\0') {
              lVar15 = 0;
            }
            else {
              lVar15 = -1;
              do {
                lVar15 = lVar15 + 1;
              } while (pcVar10[lVar15] != '\0');
            }
            FUN_18001f5e0(&local_100,pcVar10,lVar15);
            puVar8 = &local_100;
            if (0xf < local_e8) {
              puVar8 = (undefined1 *)CONCAT71(uStack_ff,local_100);
            }
            FUN_1801d24c0(param_3,puVar8,local_f0);
            if (0xf < local_e8) {
              operator_delete((void *)CONCAT71(uStack_ff,local_100));
            }
          }
          else {
            plVar9 = plVar13;
            if (0xf < (ulonglong)plVar13[3]) {
              plVar9 = (longlong *)*plVar13;
            }
            cVar4 = FUN_1801a5700(&local_190,plVar9,uVar3 & 0xffffffff);
            param_1 = local_178;
            if (cVar4 == '\0') goto LAB_1801d42b8;
            if (*(char *)(local_178 + 4) == '\0') {
              FUN_1801d24c0(param_3,&DAT_18020cad8,3);
              FUN_18001f5e0(param_3 + 0x18,&DAT_18020cc30,2);
            }
            else {
              FUN_1801d24c0(param_3,&DAT_180212ea0,3);
            }
            FUN_1801d4080(param_1,&local_190,param_3);
            if (*(char *)(param_1 + 4) == '\0') {
              FUN_1801d2090(param_3);
              FUN_1801d24c0(param_3,&DAT_18020cb58,2);
            }
            else {
              FUN_1801d24c0(param_3,&DAT_180217cb4,2);
            }
          }
          if (local_190 != 0) {
            FUN_1801a50f0(&local_190);
          }
        }
        else if (iVar5 == 4) {
          ppppuVar7 = local_120;
          if (0xf < local_108) {
            ppppuVar7 = (undefined8 ****)local_120[0];
          }
          FUN_1801d24c0(param_3,ppppuVar7,local_110);
          if (*(char *)(param_1 + 4) == '\0') {
            FUN_1801d24c0(param_3,&DAT_18020cad8,3);
            FUN_18001f5e0(param_3 + 0x18,&DAT_18020cc30,2);
          }
          else {
            FUN_1801d24c0(param_3,&DAT_180212ea0,3);
          }
          FUN_1801d4080(param_1,*(undefined8 *)(puVar12 + 2),param_3);
          if (*(char *)(param_1 + 4) == '\0') {
            FUN_1801d2090(param_3);
            uVar14 = 2;
            puVar8 = &DAT_18020cb58;
          }
          else {
            uVar14 = 2;
            puVar8 = &DAT_180217cb4;
          }
          goto LAB_1801d45a4;
        }
      }
      if (0xf < local_108) {
        operator_delete(local_120[0]);
      }
      iVar11 = local_198 + 1;
      local_188 = local_188 + 0x10;
      local_198 = iVar11;
      iVar5 = FUN_180191bd0(local_180);
      param_2 = local_180;
    } while (iVar11 < iVar5);
  }
  return;
}

