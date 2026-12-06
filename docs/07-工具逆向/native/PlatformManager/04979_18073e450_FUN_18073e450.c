
/* WARNING: Type propagation algorithm not settling */

undefined8
FUN_18073e450(int param_1,ushort *param_2,uint param_3,longlong *param_4,uint *param_5,
             undefined *param_6)

{
  longlong lVar1;
  ushort uVar2;
  byte bVar3;
  undefined2 uVar5;
  longlong lVar6;
  ulonglong uVar7;
  uint uVar8;
  ushort *puVar9;
  ulonglong uVar10;
  byte bVar11;
  uint uVar12;
  ulonglong uVar13;
  uint uVar14;
  int iVar16;
  uint uVar17;
  uint uVar18;
  int iVar19;
  ulonglong uVar20;
  uint uVar21;
  uint uVar22;
  uint uVar23;
  bool bVar24;
  bool bVar25;
  undefined4 uStackX_18;
  uint uStack_b8;
  uint uStack_b0;
  undefined *puStack_a0;
  undefined *puStack_98;
  ushort auStack_90 [16];
  ushort auStack_70 [24];
  char cVar4;
  ulonglong uVar15;
  
  uVar7 = 0;
  uVar20 = (ulonglong)param_3;
  puVar9 = auStack_90;
  for (lVar6 = 0x10; lVar6 != 0; lVar6 = lVar6 + -1) {
    *puVar9 = 0;
    puVar9 = puVar9 + 1;
  }
  puVar9 = param_2;
  if (param_3 != 0) {
    do {
      auStack_90[*puVar9] = auStack_90[*puVar9] + 1;
      uVar20 = uVar20 - 1;
      puVar9 = puVar9 + 1;
    } while (uVar20 != 0);
  }
  uVar20 = 0xf;
  uVar18 = 0xffffffff;
  do {
    uVar21 = (uint)uVar20;
    if (auStack_90[uVar20] != 0) break;
    uVar22 = uVar21 - 1;
    uVar20 = (ulonglong)uVar22;
    uVar21 = 0;
  } while (uVar22 != 0);
  uVar22 = *param_5;
  if (uVar21 < *param_5) {
    uVar22 = uVar21;
  }
  if (uVar21 == 0) {
    *(undefined4 *)*param_4 = 0x140;
    *param_4 = *param_4 + 4;
    *(undefined4 *)*param_4 = 0x140;
    *param_4 = *param_4 + 4;
    *param_5 = 1;
    return 0;
  }
  uVar23 = 1;
  if (1 < uVar21) {
    puVar9 = auStack_90;
    do {
      puVar9 = puVar9 + 1;
      if (*puVar9 != 0) break;
      uVar23 = uVar23 + 1;
    } while (uVar23 < uVar21);
  }
  iVar16 = 1;
  if (uVar22 < uVar23) {
    uVar22 = uVar23;
  }
  uVar20 = 1;
  do {
    iVar16 = iVar16 * 2 - (uint)auStack_90[uVar20];
    if (iVar16 < 0) {
      return 0xffffffff;
    }
    uVar8 = (int)uVar20 + 1;
    uVar20 = (ulonglong)uVar8;
  } while (uVar8 < 0x10);
  if ((0 < iVar16) && ((param_1 == 0 || (uVar21 != 1)))) {
    return 0xffffffff;
  }
  auStack_70[1] = 0;
  lVar6 = 0xe;
  uVar20 = uVar7;
  do {
    *(short *)((longlong)auStack_70 + uVar20 + 4) =
         *(short *)((longlong)auStack_90 + uVar20 + 2) +
         *(short *)((longlong)auStack_70 + uVar20 + 2);
    lVar6 = lVar6 + -1;
    uVar20 = uVar20 + 2;
  } while (lVar6 != 0);
  puVar9 = param_2;
  uVar20 = uVar7;
  if (param_3 != 0) {
    do {
      if (*puVar9 != 0) {
        *(short *)(param_6 + (ulonglong)auStack_70[*puVar9] * 2) = (short)uVar20;
        auStack_70[*puVar9] = auStack_70[*puVar9] + 1;
      }
      uVar8 = (int)uVar20 + 1;
      puVar9 = puVar9 + 1;
      uVar20 = (ulonglong)uVar8;
    } while (uVar8 < param_3);
  }
  if (param_1 == 0) {
    puStack_98 = param_6;
    puStack_a0 = param_6;
    uVar20 = 0x14;
  }
  else if (param_1 == 1) {
    uVar20 = 0x101;
    puStack_a0 = &UNK_1807759d0;
    puStack_98 = &UNK_180775a10;
  }
  else {
    puStack_a0 = &UNK_180775a50;
    puStack_98 = &UNK_180775a90;
    uVar20 = uVar7;
  }
  lVar6 = *param_4;
  uVar14 = 1 << ((byte)uVar22 & 0x1f);
  uVar15 = (ulonglong)uVar14;
  uStack_b8 = 0;
  uVar8 = uVar14 - 1;
  uStack_b0 = 0;
  uVar13 = uVar7;
  uVar10 = uVar7;
  if (param_1 == 1) {
    bVar24 = uVar14 < 0x354;
    bVar25 = uVar14 == 0x354;
  }
  else {
    if (param_1 != 2) goto code_r0x00018073e690;
    bVar24 = uVar14 < 0x250;
    bVar25 = uVar14 == 0x250;
  }
  if (!bVar24 && !bVar25) {
    return 1;
  }
code_r0x00018073e690:
  do {
    do {
      cVar4 = (char)uVar23;
      bVar11 = (byte)uVar13;
      bVar3 = cVar4 - bVar11;
      uVar2 = *(ushort *)(param_6 + uVar7 * 2);
      uVar12 = (uint)uVar20;
      if (uVar2 + 1 < uVar12) {
        uStackX_18 = (uint)CONCAT21(uVar2,bVar3) << 8;
      }
      else {
        if (uVar2 < uVar12) {
          uStackX_18 = CONCAT31((uint3)bVar3,0x60);
          uVar5 = 0;
        }
        else {
          lVar1 = (ulonglong)(uVar2 - uVar12) * 2;
          uStackX_18._0_2_ = CONCAT11(bVar3,puStack_98[lVar1]);
          uVar5 = *(undefined2 *)(puStack_a0 + lVar1);
        }
        uStackX_18 = CONCAT22(uVar5,(ushort)uStackX_18);
      }
      uVar12 = (uint)uVar10;
      iVar16 = 1 << (cVar4 - bVar11 & 0x1f);
      uVar10 = (ulonglong)((uVar12 >> (bVar11 & 0x1f)) + (int)uVar15);
      uVar7 = uVar15;
      do {
        uVar10 = (ulonglong)(uint)((int)uVar10 - iVar16);
        *(uint *)(lVar6 + uVar10 * 4) = uStackX_18;
        uVar17 = (int)uVar7 - iVar16;
        uVar7 = (ulonglong)uVar17;
      } while (uVar17 != 0);
      for (uVar17 = 1 << (cVar4 - 1U & 0x1f); (uVar12 & uVar17) != 0; uVar17 = uVar17 >> 1) {
      }
      if (uVar17 == 0) {
        uVar10 = 0;
      }
      else {
        uVar10 = (ulonglong)((uVar12 & uVar17 - 1) + uVar17);
      }
      uStack_b8 = uStack_b8 + 1;
      puVar9 = auStack_90 + uVar23;
      *puVar9 = *puVar9 - 1;
      if (*puVar9 == 0) {
        if (uVar23 == uVar21) {
          if ((uint)uVar10 != 0) {
            uStackX_18._0_2_ = CONCAT11(cVar4 - bVar11,0x40);
            uStackX_18 = (uint)(ushort)uStackX_18;
            *(uint *)(lVar6 + uVar10 * 4) = uStackX_18;
          }
          *param_4 = *param_4 + (ulonglong)uVar14 * 4;
          *param_5 = uVar22;
          return 0;
        }
        uVar23 = (uint)param_2[*(ushort *)(param_6 + (ulonglong)uStack_b8 * 2)];
      }
      uVar7 = (ulonglong)uStack_b8;
    } while (uVar23 <= uVar22);
    uVar12 = uVar8 & (uint)uVar10;
    if (uVar12 != uVar18) {
      lVar6 = lVar6 + uVar15 * 4;
      if (uStack_b0 == 0) {
        uStack_b0 = uVar22;
      }
      iVar19 = uVar23 - uStack_b0;
      uVar18 = uStack_b0 + iVar19;
      for (iVar16 = 1 << ((byte)iVar19 & 0x1f);
          (uVar18 < uVar21 &&
          (uVar7 = (ulonglong)uVar18, 0 < (int)(iVar16 - (uint)auStack_90[uVar7])));
          iVar16 = (iVar16 - (uint)auStack_90[uVar7]) * 2) {
        uVar18 = uVar18 + 1;
        iVar19 = iVar19 + 1;
      }
      uVar18 = 1 << ((byte)iVar19 & 0x1f);
      uVar15 = (ulonglong)uVar18;
      uVar14 = uVar14 + uVar18;
      if (param_1 == 1) {
        bVar24 = uVar14 < 0x354;
        bVar25 = uVar14 == 0x354;
code_r0x00018073e7f4:
        if (!bVar24 && !bVar25) {
          return 1;
        }
      }
      else if (param_1 == 2) {
        bVar24 = uVar14 < 0x250;
        bVar25 = uVar14 == 0x250;
        goto code_r0x00018073e7f4;
      }
      lVar1 = (ulonglong)uVar12 * 4;
      *(byte *)(lVar1 + *param_4) = (byte)iVar19;
      *(byte *)(lVar1 + 1 + *param_4) = (byte)uVar22;
      *(short *)(lVar1 + 2 + *param_4) = (short)(lVar6 - *param_4 >> 2);
      uVar18 = uVar12;
    }
    uVar7 = (ulonglong)uStack_b8;
    uVar13 = (ulonglong)uStack_b0;
  } while( true );
}

