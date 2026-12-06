
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000c82c(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  undefined1 *puVar7;
  undefined1 auStack_328 [32];
  longlong *plStack_308;
  longlong alStack_300 [4];
  ulonglong uStack_2e0;
  ulonglong uStack_2d8;
  ulonglong uStack_2d0;
  ulonglong uStack_2c8;
  undefined1 auStack_2c0 [8];
  ulonglong auStack_2b8 [14];
  ulonglong auStack_248 [66];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_328;
  plStack_308 = (longlong *)(param_1 + 8);
  func_0x000180746604(alStack_300 + 1,plStack_308,0x40);
  lVar4 = 0x10;
  puVar7 = (undefined1 *)(param_2 + 2);
  do {
    lVar4 = lVar4 + -1;
    *(ulonglong *)(puVar7 + 8 + (longlong)&uStack_2c8 + (6 - param_2)) =
         CONCAT71(CONCAT61(CONCAT51(CONCAT41(CONCAT31(CONCAT21(CONCAT11(puVar7[-2],puVar7[-1]),
                                                               *puVar7),puVar7[1]),puVar7[2]),
                                    puVar7[3]),puVar7[4]),puVar7[5]);
    puVar7 = puVar7 + 8;
  } while (lVar4 != 0);
  lVar4 = 0x40;
  puVar5 = auStack_248;
  do {
    uVar6 = puVar5[-0xd];
    uVar1 = *puVar5;
    lVar4 = lVar4 + -1;
    puVar5[2] = ((uVar6 >> 8 | uVar6 << 0x38) ^ (uVar6 >> 1 | (ulonglong)((uVar6 & 1) != 0) << 0x3f)
                ^ uVar6 >> 7) +
                ((uVar1 >> 0x13 | uVar1 << 0x2d) ^ (uVar1 << 3 | uVar1 >> 0x3d) ^ uVar1 >> 6) +
                puVar5[-0xe] + puVar5[-5];
    puVar5 = puVar5 + 1;
  } while (lVar4 != 0);
  lVar4 = 0;
  do {
    lVar2 = ((uStack_2d8 << 0x17 | uStack_2d8 >> 0x29) ^ (uStack_2d8 >> 0x12 | uStack_2d8 << 0x2e) ^
            (uStack_2d8 >> 0xe | uStack_2d8 << 0x32)) +
            ((uStack_2d0 ^ uStack_2c8) & uStack_2d8 ^ uStack_2c8) +
            *(longlong *)(&UNK_180777920 + lVar4) + *(longlong *)((longlong)auStack_2b8 + lVar4) +
            (longlong)auStack_2c0;
    uStack_2e0 = uStack_2e0 + lVar2;
    uVar6 = ((alStack_300[2] | alStack_300[1]) & alStack_300[3] | alStack_300[2] & alStack_300[1]) +
            lVar2 + ((alStack_300[1] << 0x1e | (ulonglong)alStack_300[1] >> 0x22) ^
                     ((ulonglong)alStack_300[1] >> 0x1c | alStack_300[1] << 0x24) ^
                    (alStack_300[1] << 0x19 | (ulonglong)alStack_300[1] >> 0x27));
    lVar2 = ((uStack_2e0 * 0x800000 | uStack_2e0 >> 0x29) ^
             (uStack_2e0 >> 0x12 | uStack_2e0 << 0x2e) ^ (uStack_2e0 >> 0xe | uStack_2e0 << 0x32)) +
            ((uStack_2d0 ^ uStack_2d8) & uStack_2e0 ^ uStack_2d0) +
            *(longlong *)(&UNK_180777928 + lVar4) + *(longlong *)((longlong)auStack_2b8 + lVar4 + 8)
            + uStack_2c8;
    alStack_300[3] = alStack_300[3] + lVar2;
    uStack_2c8 = ((alStack_300[1] | uVar6) & alStack_300[2] | alStack_300[1] & uVar6) +
                 lVar2 + ((uVar6 * 0x40000000 | uVar6 >> 0x22) ^ (uVar6 >> 0x1c | uVar6 << 0x24) ^
                         (uVar6 * 0x2000000 | uVar6 >> 0x27));
    lVar2 = ((alStack_300[3] * 0x800000 | (ulonglong)alStack_300[3] >> 0x29) ^
             ((ulonglong)alStack_300[3] >> 0x12 | alStack_300[3] << 0x2e) ^
            ((ulonglong)alStack_300[3] >> 0xe | alStack_300[3] << 0x32)) +
            ((uStack_2e0 ^ uStack_2d8) & alStack_300[3] ^ uStack_2d8) +
            *(longlong *)(&UNK_180777930 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x10) + uStack_2d0;
    alStack_300[2] = alStack_300[2] + lVar2;
    uStack_2d0 = ((uStack_2c8 | uVar6) & alStack_300[1] | uStack_2c8 & uVar6) +
                 lVar2 + ((uStack_2c8 * 0x40000000 | uStack_2c8 >> 0x22) ^
                          (uStack_2c8 >> 0x1c | uStack_2c8 << 0x24) ^
                         (uStack_2c8 * 0x2000000 | uStack_2c8 >> 0x27));
    lVar2 = ((alStack_300[2] * 0x800000 | (ulonglong)alStack_300[2] >> 0x29) ^
             ((ulonglong)alStack_300[2] >> 0x12 | alStack_300[2] << 0x2e) ^
            ((ulonglong)alStack_300[2] >> 0xe | alStack_300[2] << 0x32)) +
            ((uStack_2e0 ^ alStack_300[3]) & alStack_300[2] ^ uStack_2e0) +
            *(longlong *)(&UNK_180777938 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x18) + uStack_2d8;
    alStack_300[1] = alStack_300[1] + lVar2;
    uStack_2d8 = ((uStack_2d0 | uStack_2c8) & uVar6 | uStack_2d0 & uStack_2c8) +
                 lVar2 + ((uStack_2d0 * 0x40000000 | uStack_2d0 >> 0x22) ^
                          (uStack_2d0 >> 0x1c | uStack_2d0 << 0x24) ^
                         (uStack_2d0 * 0x2000000 | uStack_2d0 >> 0x27));
    lVar2 = ((alStack_300[1] * 0x800000 | (ulonglong)alStack_300[1] >> 0x29) ^
             ((ulonglong)alStack_300[1] >> 0x12 | alStack_300[1] << 0x2e) ^
            ((ulonglong)alStack_300[1] >> 0xe | alStack_300[1] << 0x32)) +
            ((alStack_300[3] ^ alStack_300[2]) & alStack_300[1] ^ alStack_300[3]) +
            *(longlong *)(&UNK_180777940 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x20) + uStack_2e0;
    auStack_2c0 = (undefined1  [8])(uVar6 + lVar2);
    uStack_2e0 = ((uStack_2d0 | uStack_2d8) & uStack_2c8 | uStack_2d0 & uStack_2d8) +
                 lVar2 + ((uStack_2d8 * 0x40000000 | uStack_2d8 >> 0x22) ^
                          (uStack_2d8 >> 0x1c | uStack_2d8 << 0x24) ^
                         (uStack_2d8 * 0x2000000 | uStack_2d8 >> 0x27));
    lVar2 = (((longlong)auStack_2c0 * 0x800000 | (ulonglong)auStack_2c0 >> 0x29) ^
             ((ulonglong)auStack_2c0 >> 0x12 | (longlong)auStack_2c0 << 0x2e) ^
            ((ulonglong)auStack_2c0 >> 0xe | (longlong)auStack_2c0 << 0x32)) +
            ((alStack_300[2] ^ alStack_300[1]) & (ulonglong)auStack_2c0 ^ alStack_300[2]) +
            *(longlong *)(&UNK_180777948 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x28) + alStack_300[3];
    uStack_2c8 = uStack_2c8 + lVar2;
    alStack_300[3] =
         ((uStack_2e0 | uStack_2d8) & uStack_2d0 | uStack_2e0 & uStack_2d8) +
         lVar2 + ((uStack_2e0 * 0x40000000 | uStack_2e0 >> 0x22) ^
                  (uStack_2e0 >> 0x1c | uStack_2e0 << 0x24) ^
                 (uStack_2e0 * 0x2000000 | uStack_2e0 >> 0x27));
    lVar2 = ((uStack_2c8 * 0x800000 | uStack_2c8 >> 0x29) ^
             (uStack_2c8 >> 0x12 | uStack_2c8 << 0x2e) ^ (uStack_2c8 >> 0xe | uStack_2c8 << 0x32)) +
            ((alStack_300[1] ^ (ulonglong)auStack_2c0) & uStack_2c8 ^ alStack_300[1]) +
            *(longlong *)(&UNK_180777950 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x30) + alStack_300[2];
    uStack_2d0 = uStack_2d0 + lVar2;
    alStack_300[2] =
         ((uStack_2e0 | alStack_300[3]) & uStack_2d8 | uStack_2e0 & alStack_300[3]) +
         lVar2 + ((alStack_300[3] * 0x40000000 | (ulonglong)alStack_300[3] >> 0x22) ^
                  ((ulonglong)alStack_300[3] >> 0x1c | alStack_300[3] << 0x24) ^
                 (alStack_300[3] * 0x2000000 | (ulonglong)alStack_300[3] >> 0x27));
    lVar2 = lVar4 + 0x40;
    lVar4 = ((uStack_2d0 * 0x800000 | uStack_2d0 >> 0x29) ^
             (uStack_2d0 >> 0x12 | uStack_2d0 << 0x2e) ^ (uStack_2d0 >> 0xe | uStack_2d0 << 0x32)) +
            ((uStack_2c8 ^ (ulonglong)auStack_2c0) & uStack_2d0 ^ (ulonglong)auStack_2c0) +
            *(longlong *)(&UNK_180777958 + lVar4) +
            *(longlong *)((longlong)auStack_2b8 + lVar4 + 0x38) + alStack_300[1];
    uStack_2d8 = uStack_2d8 + lVar4;
    alStack_300[1] =
         ((alStack_300[3] | alStack_300[2]) & uStack_2e0 | alStack_300[3] & alStack_300[2]) +
         lVar4 + ((alStack_300[2] * 0x40000000 | (ulonglong)alStack_300[2] >> 0x22) ^
                  ((ulonglong)alStack_300[2] >> 0x1c | alStack_300[2] << 0x24) ^
                 (alStack_300[2] * 0x2000000 | (ulonglong)alStack_300[2] >> 0x27));
    lVar4 = lVar2;
  } while (lVar2 < 0x280);
  lVar4 = 8;
  plVar3 = plStack_308;
  do {
    *plVar3 = *plVar3 + *(longlong *)(((longlong)alStack_300 - param_1) + (longlong)plVar3);
    plVar3 = plVar3 + 1;
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_328);
  return;
}

