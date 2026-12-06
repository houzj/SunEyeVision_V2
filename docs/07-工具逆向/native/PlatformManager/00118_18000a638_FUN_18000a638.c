
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000a638(longlong param_1,longlong param_2)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  undefined1 *puVar4;
  uint *puVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  uint uVar9;
  uint uVar10;
  uint uVar11;
  longlong lVar12;
  uint uVar13;
  uint uVar14;
  undefined1 auStack_180 [8];
  uint auStack_178 [8];
  uint auStack_158 [5];
  uint auStack_144 [67];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  lVar12 = 0x10;
  puVar4 = (undefined1 *)(param_2 + 2);
  do {
    lVar12 = lVar12 + -1;
    *(uint *)(puVar4 + 4 + (longlong)auStack_178 + (-6 - param_2)) =
         CONCAT31(CONCAT21(CONCAT11(puVar4[-2],puVar4[-1]),*puVar4),puVar4[1]);
    puVar4 = puVar4 + 4;
  } while (lVar12 != 0);
  uVar14 = *(uint *)(param_1 + 8);
  uVar1 = *(uint *)(param_1 + 0xc);
  uVar2 = *(uint *)(param_1 + 0x10);
  uVar8 = *(uint *)(param_1 + 0x60);
  uVar10 = *(uint *)(param_1 + 0x14);
  uVar9 = *(uint *)(param_1 + 0x18);
  lVar12 = 0x40;
  puVar5 = auStack_178 + 2;
  do {
    uVar3 = puVar5[0xb] ^ puVar5[6] ^ puVar5[-2] ^ *puVar5;
    lVar12 = lVar12 + -1;
    puVar5[0xe] = uVar3 << 1 | (uint)((int)uVar3 < 0);
    puVar5 = puVar5 + 1;
  } while (lVar12 != 0);
  uVar11 = 0;
  uVar6 = uVar8 ^ 0xaf1e4c;
  puVar5 = auStack_178;
  uVar3 = uVar14;
  uVar13 = uVar1;
  uVar7 = uVar2;
  do {
    uVar11 = uVar11 + 5;
    uVar9 = uVar9 + ((uVar10 ^ uVar7) & uVar13 ^ uVar10) + (uVar3 << 5 | uVar3 >> 0x1b) + uVar6 +
                    *puVar5;
    uVar13 = uVar13 << 0x1e | uVar13 >> 2;
    uVar10 = uVar10 + ((uVar7 ^ uVar13) & uVar3 ^ uVar7) + (uVar9 * 0x20 | uVar9 >> 0x1b) + uVar6 +
                      puVar5[1];
    uVar3 = uVar3 << 0x1e | uVar3 >> 2;
    uVar7 = uVar7 + ((uVar13 ^ uVar3) & uVar9 ^ uVar13) + (uVar10 * 0x20 | uVar10 >> 0x1b) + uVar6 +
                    puVar5[2];
    uVar9 = uVar9 * 0x40000000 | uVar9 >> 2;
    uVar13 = uVar13 + ((uVar9 ^ uVar3) & uVar10 ^ uVar3) + (uVar7 * 0x20 | uVar7 >> 0x1b) + uVar6 +
                      puVar5[3];
    uVar10 = uVar10 * 0x40000000 | uVar10 >> 2;
    uVar3 = uVar3 + ((uVar9 ^ uVar10) & uVar7 ^ uVar9) + (uVar13 * 0x20 | uVar13 >> 0x1b) + uVar6 +
                    puVar5[4];
    uVar7 = uVar7 * 0x40000000 | uVar7 >> 2;
    puVar5 = puVar5 + 5;
  } while (uVar11 < 0x14);
  if (uVar11 < 0x28) {
    uVar6 = uVar8 ^ 0x34f48c74;
    puVar5 = auStack_178 + (int)uVar11;
    do {
      uVar11 = uVar11 + 5;
      uVar9 = uVar9 + (uVar10 ^ uVar7 ^ uVar13) + (uVar3 << 5 | uVar3 >> 0x1b) + uVar6 + *puVar5;
      uVar13 = uVar13 << 0x1e | uVar13 >> 2;
      uVar10 = uVar10 + (uVar7 ^ uVar13 ^ uVar3) + (uVar9 * 0x20 | uVar9 >> 0x1b) + uVar6 +
                        puVar5[1];
      uVar3 = uVar3 << 0x1e | uVar3 >> 2;
      uVar7 = uVar7 + (uVar9 ^ uVar13 ^ uVar3) + (uVar10 * 0x20 | uVar10 >> 0x1b) + uVar6 +
                      puVar5[2];
      uVar9 = uVar9 * 0x40000000 | uVar9 >> 2;
      uVar13 = uVar13 + (uVar9 ^ uVar10 ^ uVar3) + (uVar7 * 0x20 | uVar7 >> 0x1b) + uVar6 +
                        puVar5[3];
      uVar10 = uVar10 * 0x40000000 | uVar10 >> 2;
      uVar3 = uVar3 + (uVar9 ^ uVar10 ^ uVar7) + (uVar13 * 0x20 | uVar13 >> 0x1b) + uVar6 +
                      puVar5[4];
      uVar7 = uVar7 * 0x40000000 | uVar7 >> 2;
      puVar5 = puVar5 + 5;
    } while (uVar11 < 0x28);
  }
  if (uVar11 < 0x3c) {
    uVar14 = uVar8 ^ 0xd536db09;
    puVar5 = auStack_178 + (int)uVar11;
    do {
      uVar11 = uVar11 + 5;
      uVar9 = uVar9 + ((uVar7 | uVar13) & uVar10 | uVar7 & uVar13) +
                      uVar14 + (uVar3 << 5 | uVar3 >> 0x1b) + *puVar5;
      uVar13 = uVar13 << 0x1e | uVar13 >> 2;
      uVar10 = uVar10 + ((uVar13 | uVar3) & uVar7 | uVar13 & uVar3) +
                        uVar14 + (uVar9 * 0x20 | uVar9 >> 0x1b) + puVar5[1];
      uVar3 = uVar3 << 0x1e | uVar3 >> 2;
      uVar7 = uVar7 + ((uVar9 | uVar3) & uVar13 | uVar9 & uVar3) +
                      uVar14 + (uVar10 * 0x20 | uVar10 >> 0x1b) + puVar5[2];
      uVar9 = uVar9 * 0x40000000 | uVar9 >> 2;
      uVar13 = uVar13 + ((uVar9 | uVar10) & uVar3 | uVar9 & uVar10) +
                        uVar14 + (uVar7 * 0x20 | uVar7 >> 0x1b) + puVar5[3];
      uVar10 = uVar10 * 0x40000000 | uVar10 >> 2;
      uVar3 = uVar3 + ((uVar10 | uVar7) & uVar9 | uVar10 & uVar7) +
                      uVar14 + (uVar13 * 0x20 | uVar13 >> 0x1b) + puVar5[4];
      uVar7 = uVar7 * 0x40000000 | uVar7 >> 2;
      puVar5 = puVar5 + 5;
    } while (uVar11 < 0x3c);
    uVar14 = *(uint *)(param_1 + 8);
  }
  if (uVar11 < 0x50) {
    uVar8 = uVar8 ^ 0x904fa603;
    puVar5 = auStack_178 + (int)uVar11;
    do {
      uVar11 = uVar11 + 5;
      uVar9 = uVar9 + (uVar10 ^ uVar7 ^ uVar13) + (uVar3 << 5 | uVar3 >> 0x1b) + uVar8 + *puVar5;
      uVar13 = uVar13 << 0x1e | uVar13 >> 2;
      uVar10 = uVar10 + (uVar7 ^ uVar13 ^ uVar3) + (uVar9 * 0x20 | uVar9 >> 0x1b) + uVar8 +
                        puVar5[1];
      uVar3 = uVar3 << 0x1e | uVar3 >> 2;
      uVar7 = uVar7 + (uVar9 ^ uVar13 ^ uVar3) + (uVar10 * 0x20 | uVar10 >> 0x1b) + uVar8 +
                      puVar5[2];
      uVar9 = uVar9 * 0x40000000 | uVar9 >> 2;
      uVar13 = uVar13 + (uVar9 ^ uVar10 ^ uVar3) + (uVar7 * 0x20 | uVar7 >> 0x1b) + uVar8 +
                        puVar5[3];
      uVar10 = uVar10 * 0x40000000 | uVar10 >> 2;
      uVar3 = uVar3 + (uVar9 ^ uVar10 ^ uVar7) + (uVar13 * 0x20 | uVar13 >> 0x1b) + uVar8 +
                      puVar5[4];
      uVar7 = uVar7 * 0x40000000 | uVar7 >> 2;
      puVar5 = puVar5 + 5;
    } while (uVar11 < 0x50);
  }
  *(uint *)(param_1 + 8) = uVar14 + uVar3;
  *(uint *)(param_1 + 0xc) = uVar1 + uVar13;
  *(uint *)(param_1 + 0x10) = uVar2 + uVar7;
  *(uint *)(param_1 + 0x14) = *(int *)(param_1 + 0x14) + uVar10;
  *(uint *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) + uVar9;
  auStack_180 = (undefined1  [8])&UNK_18000aa19;
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_178);
  return;
}

