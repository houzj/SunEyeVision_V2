
void FUN_18073e890(longlong *param_1,int param_2)

{
  byte bVar1;
  undefined1 uVar2;
  uint uVar3;
  uint uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  longlong lVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined1 *puVar10;
  longlong lVar11;
  uint uVar12;
  undefined *puVar13;
  ulonglong uVar14;
  uint uVar15;
  uint uVar16;
  byte *pbVar17;
  byte *pbVar18;
  longlong lVar19;
  undefined1 *puVar20;
  undefined1 *puVar21;
  undefined1 *puVar22;
  longlong lVar23;
  undefined1 *puVar24;
  char cVar25;
  uint uVar26;
  uint uVar27;
  uint uVar28;
  int iVar29;
  byte *pbVar30;
  int iStack_60;
  
  lVar7 = param_1[5];
  lVar11 = param_1[3];
  puVar8 = (undefined1 *)param_1[2];
  pbVar17 = (byte *)*param_1;
  lVar19 = *(longlong *)(lVar7 + 0x68);
  uVar3 = *(uint *)(lVar7 + 0x3c);
  uVar16 = *(uint *)(lVar7 + 0x48);
  uVar27 = *(uint *)(lVar7 + 0x4c);
  lVar9 = *(longlong *)(lVar7 + 0x60);
  iStack_60 = (int)puVar8 - (param_2 - (int)lVar11);
  iVar29 = *(int *)(lVar7 + 0x34);
  uVar4 = *(uint *)(lVar7 + 0x38);
  uVar5 = *(undefined4 *)(lVar7 + 0x70);
  puVar10 = *(undefined1 **)(lVar7 + 0x40);
  uVar6 = *(undefined4 *)(lVar7 + 0x74);
  pbVar30 = pbVar17 + ((int)param_1[1] - 5);
  puVar20 = puVar8;
code_r0x00018073e946:
  if (uVar27 < 0xf) {
    uVar16 = uVar16 + ((uint)*pbVar17 << ((byte)uVar27 & 0x1f)) +
             ((uint)pbVar17[1] << ((byte)uVar27 + 8 & 0x1f));
    uVar27 = uVar27 + 0x10;
    pbVar17 = pbVar17 + 2;
  }
  uVar15 = *(uint *)(lVar9 + (ulonglong)(uVar16 & (1 << ((byte)uVar5 & 0x1f)) - 1U) * 4);
  uVar16 = uVar16 >> ((byte)(uVar15 >> 8) & 0x1f);
  uVar27 = uVar27 - (uVar15 >> 8 & 0xff);
  cVar25 = (char)uVar15;
  while (cVar25 != '\0') {
    puVar21 = puVar20;
    if ((uVar15 & 0x10) != 0) {
      uVar26 = uVar15 >> 0x10;
      uVar15 = uVar15 & 0xf;
      if (uVar15 != 0) {
        if (uVar27 < uVar15) {
          bVar1 = *pbVar17;
          pbVar17 = pbVar17 + 1;
          uVar16 = uVar16 + ((uint)bVar1 << ((byte)uVar27 & 0x1f));
          uVar27 = uVar27 + 8;
        }
        uVar12 = (1 << (sbyte)uVar15) - 1U & uVar16;
        uVar16 = uVar16 >> (sbyte)uVar15;
        uVar26 = uVar26 + uVar12;
        uVar27 = uVar27 - uVar15;
      }
      pbVar18 = pbVar17;
      if (uVar27 < 0xf) {
        pbVar18 = pbVar17 + 2;
        uVar16 = uVar16 + ((uint)*pbVar17 << ((byte)uVar27 & 0x1f)) +
                 ((uint)pbVar17[1] << ((byte)uVar27 + 8 & 0x1f));
        uVar27 = uVar27 + 0x10;
      }
      uVar15 = *(uint *)(lVar19 + (ulonglong)((1 << ((byte)uVar6 & 0x1f)) - 1U & uVar16) * 4);
      uVar12 = uVar15 & 0xff;
      uVar16 = uVar16 >> ((byte)(uVar15 >> 8) & 0x1f);
      uVar27 = uVar27 - (uVar15 >> 8 & 0xff);
      if ((uVar15 & 0x10) == 0) goto code_r0x00018073ea54;
      goto code_r0x00018073ea89;
    }
    if ((uVar15 & 0x40) != 0) {
      if ((uVar15 & 0x20) == 0) {
        param_1[4] = (longlong)&UNK_180775730;
        *(undefined4 *)(lVar7 + 8) = 0x3f51;
      }
      else {
        *(undefined4 *)(lVar7 + 8) = 0x3f3f;
      }
      goto code_r0x00018073ed28;
    }
    uVar15 = *(uint *)(lVar9 + (ulonglong)
                               (((1 << ((byte)uVar15 & 0x1f)) - 1U & uVar16) + (uVar15 >> 0x10)) * 4
                      );
    uVar16 = uVar16 >> ((byte)(uVar15 >> 8) & 0x1f);
    uVar27 = uVar27 - (uVar15 >> 8 & 0xff);
    cVar25 = (char)uVar15;
  }
  *puVar20 = (char)(uVar15 >> 0x10);
  puVar21 = puVar20 + 1;
  goto code_r0x00018073ecb7;
  while( true ) {
    uVar15 = *(uint *)(lVar19 + (ulonglong)
                                (((1 << ((byte)uVar12 & 0x1f)) - 1U & uVar16) + (uVar15 >> 0x10)) *
                                4);
    uVar12 = uVar15 & 0xff;
    uVar16 = uVar16 >> ((byte)(uVar15 >> 8) & 0x1f);
    uVar27 = uVar27 - (uVar15 >> 8 & 0xff);
    if ((uVar15 & 0x10) != 0) break;
code_r0x00018073ea54:
    if ((uVar12 & 0x40) != 0) {
      puVar13 = &UNK_180775750;
      goto code_r0x00018073ed00;
    }
  }
code_r0x00018073ea89:
  uVar12 = uVar12 & 0xf;
  pbVar17 = pbVar18;
  uVar28 = uVar27;
  if (uVar27 < uVar12) {
    uVar28 = uVar27 + 8;
    pbVar17 = pbVar18 + 1;
    uVar16 = uVar16 + ((uint)*pbVar18 << ((byte)uVar27 & 0x1f));
    if (uVar28 < uVar12) {
      bVar1 = *pbVar17;
      pbVar17 = pbVar18 + 2;
      uVar16 = uVar16 + ((uint)bVar1 << ((byte)uVar28 & 0x1f));
      uVar28 = uVar27 + 0x10;
    }
  }
  uVar27 = uVar28 - uVar12;
  uVar28 = (1 << (sbyte)uVar12) - 1U & uVar16;
  uVar16 = uVar16 >> (sbyte)uVar12;
  uVar28 = (uVar15 >> 0x10) + uVar28;
  uVar15 = (int)puVar20 - iStack_60;
  if (uVar28 <= uVar15) {
    puVar21 = puVar20 + -(ulonglong)uVar28;
    do {
      puVar24 = puVar20;
      puVar22 = puVar21;
      uVar26 = uVar26 - 3;
      *puVar24 = *puVar22;
      puVar24[1] = puVar22[1];
      puVar24[2] = puVar22[2];
      puVar21 = puVar22 + 3;
      puVar20 = puVar24 + 3;
    } while (2 < uVar26);
    puVar21 = puVar24 + 3;
    if (uVar26 != 0) {
      puVar24[3] = puVar22[3];
      puVar21 = puVar24 + 4;
      if (1 < uVar26) {
        puVar24[4] = puVar22[4];
        puVar21 = puVar24 + 5;
      }
    }
    goto code_r0x00018073ecb7;
  }
  uVar15 = uVar28 - uVar15;
  if ((uVar4 < uVar15) && (*(int *)(lVar7 + 0x1be0) != 0)) {
    puVar13 = &UNK_180775768;
    pbVar18 = pbVar17;
code_r0x00018073ed00:
    param_1[4] = (longlong)puVar13;
    *(undefined4 *)(lVar7 + 8) = 0x3f51;
    pbVar17 = pbVar18;
code_r0x00018073ed28:
    param_1[2] = (longlong)puVar21;
    lVar19 = (longlong)pbVar17 - (ulonglong)(uVar27 >> 3);
    iVar29 = uVar27 + (uVar27 >> 3) * -8;
    *param_1 = lVar19;
    *(int *)(param_1 + 1) = ((int)pbVar30 - (int)lVar19) + 5;
    *(int *)(param_1 + 3) = ((int)(puVar8 + ((int)lVar11 - 0x101)) - (int)puVar21) + 0x101;
    *(uint *)(lVar7 + 0x48) = uVar16 & (1 << ((byte)iVar29 & 0x1f)) - 1U;
    *(int *)(lVar7 + 0x4c) = iVar29;
    return;
  }
  if (uVar3 == 0) {
    puVar22 = puVar10 + (iVar29 - uVar15);
    if (uVar15 < uVar26) {
      uVar26 = uVar26 - uVar15;
      do {
        uVar2 = *puVar22;
        puVar20 = puVar21 + 1;
        puVar22 = puVar22 + 1;
        *puVar21 = uVar2;
        uVar15 = uVar15 - 1;
        puVar21 = puVar20;
      } while (uVar15 != 0);
code_r0x00018073ebd3:
      puVar22 = puVar20 + -(ulonglong)uVar28;
    }
  }
  else if (uVar3 < uVar15) {
    uVar12 = uVar15 - uVar3;
    puVar22 = puVar10 + ((uVar3 - uVar15) + iVar29);
    if (uVar12 < uVar26) {
      uVar26 = uVar26 - uVar12;
      lVar23 = (longlong)(puVar10 + ((uVar3 - uVar15) + iVar29)) - (longlong)puVar20;
      do {
        puVar20 = puVar21 + 1;
        *puVar21 = puVar21[lVar23];
        uVar12 = uVar12 - 1;
        puVar21 = puVar20;
      } while (uVar12 != 0);
      puVar22 = puVar10;
      if (uVar3 < uVar26) {
        uVar26 = uVar26 - uVar3;
        puVar22 = puVar20;
        puVar21 = puVar10;
        uVar15 = uVar3;
        do {
          uVar2 = *puVar21;
          puVar20 = puVar22 + 1;
          puVar21 = puVar21 + 1;
          *puVar22 = uVar2;
          uVar15 = uVar15 - 1;
          puVar22 = puVar20;
        } while (uVar15 != 0);
        goto code_r0x00018073ebd3;
      }
    }
  }
  else {
    puVar22 = puVar10 + (uVar3 - uVar15);
    if (uVar15 < uVar26) {
      uVar26 = uVar26 - uVar15;
      do {
        uVar2 = *puVar22;
        puVar20 = puVar21 + 1;
        puVar22 = puVar22 + 1;
        *puVar21 = uVar2;
        uVar15 = uVar15 - 1;
        puVar21 = puVar20;
      } while (uVar15 != 0);
      goto code_r0x00018073ebd3;
    }
  }
  if (2 < uVar26) {
    uVar14 = (ulonglong)((uVar26 - 3) / 3 + 1);
    puVar21 = puVar20;
    puVar24 = puVar22;
    do {
      puVar20 = puVar21 + 3;
      puVar22 = puVar24 + 3;
      *puVar21 = *puVar24;
      uVar26 = uVar26 - 3;
      puVar21[1] = puVar24[1];
      puVar21[2] = puVar24[2];
      uVar14 = uVar14 - 1;
      puVar21 = puVar20;
      puVar24 = puVar22;
    } while (uVar14 != 0);
  }
  puVar21 = puVar20;
  if (uVar26 != 0) {
    *puVar20 = *puVar22;
    puVar21 = puVar20 + 1;
    if (1 < uVar26) {
      puVar20[1] = puVar22[1];
      puVar21 = puVar20 + 2;
    }
  }
code_r0x00018073ecb7:
  if ((pbVar30 <= pbVar17) || (puVar20 = puVar21, puVar8 + ((int)lVar11 - 0x101) <= puVar21))
  goto code_r0x00018073ed28;
  goto code_r0x00018073e946;
}

