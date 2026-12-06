
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180725b70(longlong param_1,undefined8 *param_2,longlong param_3)

{
  ulonglong *puVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 ****ppppuVar7;
  undefined *puVar8;
  longlong *plVar9;
  char *pcVar10;
  undefined1 *puVar11;
  int iVar12;
  undefined4 *puVar13;
  longlong *plVar14;
  undefined8 uVar15;
  longlong lVar16;
  undefined1 auStack_1b8 [32];
  int iStack_198;
  longlong lStack_190;
  longlong lStack_188;
  undefined8 *puStack_180;
  longlong lStack_178;
  uint uStack_168;
  undefined4 uStack_164;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  ulonglong uStack_158;
  undefined4 uStack_150;
  undefined4 uStack_14c;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined4 uStack_12c;
  undefined8 uStack_128;
  undefined8 ***apppuStack_120 [2];
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 auStack_80 [48];
  undefined1 auStack_50 [48];
  ulonglong uStack_20;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  iStack_198 = 0;
  puStack_180 = param_2;
  lStack_178 = param_1;
  iVar5 = func_0x0001806e3770(param_2);
  if (0 < iVar5) {
    lStack_188 = 0;
    do {
      puVar13 = (undefined4 *)(*(longlong *)*param_2 + lStack_188);
      FUN_180701630(apppuStack_120,*puVar13);
      iVar5 = puVar13[1];
      if (iVar5 == 0) {
        ppppuVar7 = apppuStack_120;
        if (0xf < uStack_108) {
          ppppuVar7 = (undefined8 ****)apppuStack_120[0];
        }
        FUN_180723fb0(param_3,ppppuVar7,uStack_110);
        FUN_180723fb0(param_3,&UNK_1807e4830,2);
        puVar6 = (undefined8 *)FUN_1807017b0(&uStack_e0,*(undefined8 *)(puVar13 + 2));
        puVar2 = puVar6 + 2;
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        FUN_180723fb0(param_3,puVar6,*puVar2);
        if (0xf < uStack_c8) {
          func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
        }
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        uStack_e0 = 0;
        uVar15 = 1;
        puVar8 = &UNK_1807eca04;
        if (*(char *)(param_1 + 4) == '\0') {
          puVar8 = &UNK_1807d1954;
        }
code_r0x000180726094:
        FUN_180723fb0(param_3,puVar8,uVar15);
      }
      else {
        if (iVar5 == 1) {
          ppppuVar7 = apppuStack_120;
          if (0xf < uStack_108) {
            ppppuVar7 = (undefined8 ****)apppuStack_120[0];
          }
          FUN_180723fb0(param_3,ppppuVar7,uStack_110);
          FUN_180723fb0(param_3,&UNK_1807709e4,4);
          uStack_150 = 8;
          uStack_168 = puVar13[2];
          uStack_158 = (ulonglong)uStack_168;
          uStack_164 = 0;
          uStack_160 = 8;
          uStack_15c = uStack_14c;
          func_0x0001807009e0(auStack_50,&uStack_168);
          puVar6 = (undefined8 *)FUN_180727290(&uStack_a0,auStack_50);
          puVar2 = puVar6 + 2;
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_180723fb0(param_3,puVar6,*puVar2);
          if (0xf < uStack_88) {
            func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
          }
          uStack_88 = 0xf;
          uStack_90 = 0;
          uStack_a0 = 0;
code_r0x000180725f2c:
          uVar15 = 1;
          if (*(char *)(param_1 + 4) == '\0') {
            puVar8 = &UNK_1807d1954;
          }
          else {
            puVar8 = &UNK_1807eca04;
          }
          goto code_r0x000180726094;
        }
        if (iVar5 == 2) {
          ppppuVar7 = apppuStack_120;
          if (0xf < uStack_108) {
            ppppuVar7 = (undefined8 ****)apppuStack_120[0];
          }
          FUN_180723fb0(param_3,ppppuVar7,uStack_110);
          FUN_180723fb0(param_3,&UNK_1807709e4,4);
          uVar15 = *(undefined8 *)(puVar13 + 2);
          uStack_130 = 0x10;
          uStack_138._0_4_ = (uint)uVar15;
          uStack_138._4_4_ = (undefined4)((ulonglong)uVar15 >> 0x20);
          uStack_168 = (uint)uStack_138;
          uStack_164 = uStack_138._4_4_;
          uStack_160 = 0x10;
          uStack_15c = uStack_12c;
          uStack_138 = uVar15;
          func_0x0001807009e0(auStack_80,&uStack_168);
          puVar6 = (undefined8 *)FUN_180727290(&uStack_c0,auStack_80);
          puVar2 = puVar6 + 2;
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          FUN_180723fb0(param_3,puVar6,*puVar2);
          if (0xf < uStack_a8) {
            func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
          }
          uStack_a8 = 0xf;
          uStack_b0 = 0;
          uStack_c0 = 0;
          goto code_r0x000180725f2c;
        }
        if (iVar5 == 3) {
          ppppuVar7 = apppuStack_120;
          if (0xf < uStack_108) {
            ppppuVar7 = (undefined8 ****)apppuStack_120[0];
          }
          FUN_180723fb0(param_3,ppppuVar7,uStack_110);
          plVar14 = *(longlong **)(puVar13 + 2);
          lStack_190 = 0;
          puVar1 = (ulonglong *)(plVar14 + 2);
          uVar3 = *puVar1;
          if (uVar3 == 0) {
code_r0x000180725da8:
            uStack_e8 = 0xf;
            uStack_f0 = 0;
            uStack_100 = 0;
            FUN_180577de0(&uStack_100,&UNK_1807709ec);
            if (0xf < (ulonglong)plVar14[3]) {
              plVar14 = (longlong *)*plVar14;
            }
            uVar3 = *puVar1;
            uStack_148._0_4_ = (uint)plVar14;
            uStack_148._4_4_ = (undefined4)((ulonglong)plVar14 >> 0x20);
            uStack_140._0_4_ = (undefined4)uVar3;
            uStack_140._4_4_ = (undefined4)(uVar3 >> 0x20);
            uStack_168 = (uint)uStack_148;
            uStack_164 = uStack_148._4_4_;
            uStack_160 = (undefined4)uStack_140;
            uStack_15c = uStack_140._4_4_;
            uStack_148 = (longlong)plVar14;
            uStack_140 = uVar3;
            FUN_180700ad0(&uStack_168,&uStack_100);
            param_1 = lStack_178;
            pcVar10 = "\"\n";
            if (*(char *)(lStack_178 + 4) != '\0') {
              pcVar10 = "\" ";
            }
            if (*pcVar10 == '\0') {
              lVar16 = 0;
            }
            else {
              lVar16 = -1;
              do {
                lVar16 = lVar16 + 1;
              } while (pcVar10[lVar16] != '\0');
            }
            FUN_180581e20(&uStack_100,pcVar10,lVar16);
            puVar11 = &uStack_100;
            if (0xf < uStack_e8) {
              puVar11 = (undefined1 *)CONCAT71(uStack_ff,uStack_100);
            }
            FUN_180723fb0(param_3,puVar11,uStack_f0);
            if (0xf < uStack_e8) {
              func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
            }
          }
          else {
            plVar9 = plVar14;
            if (0xf < (ulonglong)plVar14[3]) {
              plVar9 = (longlong *)*plVar14;
            }
            cVar4 = FUN_1806f6fb0(&lStack_190,plVar9,uVar3 & 0xffffffff);
            param_1 = lStack_178;
            if (cVar4 == '\0') goto code_r0x000180725da8;
            if (*(char *)(lStack_178 + 4) == '\0') {
              FUN_180723fb0(param_3,&UNK_180765848,3);
              FUN_180581e20(param_3 + 0x18,&UNK_1807659a0,2);
            }
            else {
              FUN_180723fb0(param_3,&UNK_18076bb50,3);
            }
            FUN_180725b70(param_1,&lStack_190,param_3);
            if (*(char *)(param_1 + 4) == '\0') {
              FUN_180723b80(param_3);
              FUN_180723fb0(param_3,&UNK_1807658c8,2);
            }
            else {
              FUN_180723fb0(param_3,&UNK_180770964,2);
            }
          }
          if (lStack_190 != 0) {
            FUN_1806f69a0(&lStack_190);
          }
        }
        else if (iVar5 == 4) {
          ppppuVar7 = apppuStack_120;
          if (0xf < uStack_108) {
            ppppuVar7 = (undefined8 ****)apppuStack_120[0];
          }
          FUN_180723fb0(param_3,ppppuVar7,uStack_110);
          if (*(char *)(param_1 + 4) == '\0') {
            FUN_180723fb0(param_3,&UNK_180765848,3);
            FUN_180581e20(param_3 + 0x18,&UNK_1807659a0,2);
          }
          else {
            FUN_180723fb0(param_3,&UNK_18076bb50,3);
          }
          FUN_180725b70(param_1,*(undefined8 *)(puVar13 + 2),param_3);
          if (*(char *)(param_1 + 4) == '\0') {
            FUN_180723b80(param_3);
            uVar15 = 2;
            puVar8 = &UNK_1807658c8;
          }
          else {
            uVar15 = 2;
            puVar8 = &UNK_180770964;
          }
          goto code_r0x000180726094;
        }
      }
      if (0xf < uStack_108) {
        func_0x000180745cac(apppuStack_120[0]);
      }
      iVar12 = iStack_198 + 1;
      lStack_188 = lStack_188 + 0x10;
      iStack_198 = iVar12;
      iVar5 = func_0x0001806e3770(puStack_180);
      param_2 = puStack_180;
    } while (iVar12 < iVar5);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_1b8);
  return;
}

