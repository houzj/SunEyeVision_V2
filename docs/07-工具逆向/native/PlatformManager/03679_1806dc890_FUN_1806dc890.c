
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dc890(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 **ppuVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  uint uVar13;
  ulonglong uVar14;
  undefined1 auStack_178 [32];
  undefined8 *puStack_158;
  undefined1 auStack_148 [4];
  int iStack_144;
  undefined8 *puStack_140;
  undefined8 uStack_138;
  int *piStack_130;
  undefined8 *puStack_128;
  undefined8 *puStack_120;
  undefined8 *puStack_118;
  undefined8 *puStack_110;
  undefined8 uStack_108;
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
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  uStack_108 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  uVar11 = 0;
  iStack_144 = 0;
  if (((*(byte *)(*(longlong *)(param_2 + 0x20) + 0x28) & 1) == 0) ||
     (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) == '\0')) {
    puStack_140 = (undefined8 *)0x0;
    uStack_138 = 0;
    puVar5 = (undefined8 *)FUN_1805a1d90(&puStack_140);
    uVar14 = uVar11;
    puStack_140 = puVar5;
    if (0 < *(int *)(param_2 + 0x2c)) {
      do {
        lVar2 = *(longlong *)(param_2 + 0x30);
        iStack_144 = *(int *)(lVar2 + 0x10 + uVar14);
        puVar10 = (undefined8 *)puVar5[1];
        puVar6 = puVar10;
        puVar12 = puVar5;
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          do {
            if (*(int *)(puVar6 + 4) < iStack_144) {
              puVar7 = (undefined8 *)puVar6[2];
            }
            else {
              puVar7 = (undefined8 *)*puVar6;
              puVar12 = puVar6;
            }
            puVar6 = puVar7;
          } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
          if ((puVar12 == puVar5) || (iStack_144 < *(int *)(puVar12 + 4)))
          goto code_r0x0001806dc96f;
          puStack_118 = puVar12;
          ppuVar8 = &puStack_118;
        }
        else {
code_r0x0001806dc96f:
          puStack_120 = puVar5;
          ppuVar8 = &puStack_120;
        }
        if (*ppuVar8 == puVar5) {
          puVar6 = *(undefined8 **)(lVar2 + 8 + uVar14);
          cVar1 = *(char *)((longlong)puVar10 + 0x19);
          puVar12 = puVar5;
          while (puVar7 = puVar10, cVar1 == '\0') {
            if (*(int *)(puVar7 + 4) < iStack_144) {
              puVar10 = (undefined8 *)puVar7[2];
              puVar7 = puVar12;
            }
            else {
              puVar10 = (undefined8 *)*puVar7;
            }
            cVar1 = *(char *)((longlong)puVar10 + 0x19);
            puVar12 = puVar7;
          }
          if ((puVar12 == puVar5) || (iStack_144 < *(int *)(puVar12 + 4))) {
            piStack_130 = &iStack_144;
            puStack_158 = (undefined8 *)
                          FUN_180660590(&puStack_140,0x18085cdcb,&piStack_130,auStack_148);
            FUN_1806605d0(&puStack_140,&puStack_128,puVar12,puStack_158 + 4);
            puVar5 = puStack_140;
            puVar12 = puStack_128;
          }
          if (puVar12 + 5 != puVar6) {
            FUN_180577f30(puVar12 + 5,puVar6,0,0xffffffffffffffff);
            puVar5 = puStack_140;
          }
        }
        else {
          uVar9 = FUN_1805fb7b0(&uStack_e0,&UNK_1807ec9e8,*(undefined8 *)(lVar2 + 8 + uVar14));
          uVar9 = FUN_180583260(&uStack_c0,uVar9,&UNK_180766c58);
          cVar1 = *(char *)((longlong)puStack_140[1] + 0x19);
          puVar5 = (undefined8 *)puStack_140[1];
          puVar10 = puStack_140;
          while (puVar6 = puVar5, cVar1 == '\0') {
            if (*(int *)(puVar6 + 4) < iStack_144) {
              puVar5 = (undefined8 *)puVar6[2];
              puVar6 = puVar10;
            }
            else {
              puVar5 = (undefined8 *)*puVar6;
            }
            cVar1 = *(char *)((longlong)puVar5 + 0x19);
            puVar10 = puVar6;
          }
          if ((puVar10 == puStack_140) || (iStack_144 < *(int *)(puVar10 + 4))) {
            piStack_130 = &iStack_144;
            puStack_158 = (undefined8 *)
                          FUN_180660590(&puStack_140,0x18085cdcb,&piStack_130,auStack_148);
            FUN_1806605d0(&puStack_140,&puStack_110,puVar10,puStack_158 + 4);
            puVar10 = puStack_110;
          }
          uVar9 = FUN_1806c0350(&uStack_100,uVar9,puVar10 + 5);
          FUN_180583260(auStack_a0,uVar9,&UNK_180766c00);
          if (0xf < uStack_e8) {
            func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
          }
          uStack_e8 = 0xf;
          uStack_f0 = 0;
          uStack_100 = 0;
          if (0xf < uStack_a8) {
            func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
          }
          uStack_a8 = 0xf;
          uStack_b0 = 0;
          uStack_c0 = 0;
          if (0xf < uStack_c8) {
            func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
          }
          uStack_c8 = 0xf;
          uStack_d0 = 0;
          uStack_e0 = 0;
          if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) == '\0') {
            puStack_158 = auStack_a0;
            FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
          }
          else {
            auStack_148[0] = 0;
            uVar9 = func_0x0001806e5510(auStack_80,2,&UNK_1807655f8,0x14f4);
            uVar9 = FUN_1806e5640(uVar9,auStack_a0);
            func_0x0001806e5630(auStack_148,uVar9);
            FUN_1806e55d0(auStack_80);
          }
          puVar5 = puStack_140;
          if (0xf < uStack_88) {
            func_0x000180745cac(auStack_a0[0]);
            puVar5 = puStack_140;
          }
        }
        uVar13 = (int)uVar11 + 1;
        uVar11 = (ulonglong)uVar13;
        uVar14 = uVar14 + 0x28;
      } while ((int)uVar13 < *(int *)(param_2 + 0x2c));
    }
    cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
    plVar4 = (longlong *)puVar5[1];
    while (cVar1 == '\0') {
      FUN_1806601d0(&puStack_140,plVar4[2]);
      plVar3 = (longlong *)*plVar4;
      if (0xf < (ulonglong)plVar4[8]) {
        func_0x000180745cac(plVar4[5]);
      }
      plVar4[8] = 0xf;
      plVar4[7] = 0;
      *(undefined1 *)(plVar4 + 5) = 0;
      func_0x000180745cac(plVar4);
      plVar4 = plVar3;
      puVar5 = puStack_140;
      cVar1 = *(char *)((longlong)plVar3 + 0x19);
    }
    puVar5[1] = puVar5;
    *puStack_140 = puStack_140;
    puStack_140[2] = puStack_140;
    uStack_138 = 0;
    func_0x000180745cac(puStack_140);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_178);
  return;
}

