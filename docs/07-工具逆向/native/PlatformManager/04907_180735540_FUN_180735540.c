
byte FUN_180735540(uint *param_1,uint *param_2,uint param_3,int *param_4)

{
  uint *puVar1;
  longlong lVar2;
  longlong lVar3;
  byte *pbVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  byte *pbVar8;
  int iVar9;
  int iVar10;
  byte *pbVar11;
  longlong lVar12;
  byte *pbVar13;
  byte bVar14;
  uint *puVar15;
  
  uVar7 = (ulonglong)(int)param_3;
  *param_4 = 0;
  if (param_3 == 0) {
    return 0xf1;
  }
  puVar1 = (uint *)((longlong)param_2 + uVar7);
  puVar15 = param_2;
code_r0x0001807355b0:
  uVar5 = (uint)uVar7;
  if (((ulonglong)puVar15 & 7) == 0) {
joined_r0x0001807355d3:
    for (; (puVar15 < (uint *)((longlong)puVar1 - 7U) &&
           (uVar5 = param_3, ((puVar15[1] | *puVar15) & 0x80808080) == 0)); puVar15 = puVar15 + 2) {
    }
  }
  else {
    do {
      if ((puVar1 <= puVar15) || (0x7f < (byte)*puVar15)) break;
      puVar15 = (uint *)((longlong)puVar15 + 1);
    } while (((ulonglong)puVar15 & 7) != 0);
    if (((ulonglong)puVar15 & 7) == 0) goto joined_r0x0001807355d3;
  }
  for (; (puVar15 < puVar1 && ((byte)*puVar15 < 0x80)); puVar15 = (uint *)((longlong)puVar15 + 1)) {
  }
  iVar6 = 0;
  iVar9 = (int)puVar15 - (int)param_2;
  iVar10 = uVar5 - iVar9;
  if (iVar10 != 0) {
    lVar2 = *(longlong *)(param_1 + 0xe);
    pbVar13 = (byte *)((longlong)iVar9 + (longlong)param_2);
    uVar5 = *param_1;
    pbVar11 = pbVar13 + iVar10;
    lVar12 = (ulonglong)uVar5 + *(longlong *)(param_1 + 8);
    pbVar8 = pbVar13;
code_r0x000180735660:
    pbVar4 = pbVar8;
    lVar3 = lVar12;
    if (((ulonglong)pbVar8 & 7) != 0) {
      do {
        if ((pbVar11 <= pbVar8) || (*(char *)((ulonglong)*pbVar8 + lVar2) != '\0')) break;
        pbVar8 = pbVar8 + 1;
      } while (((ulonglong)pbVar8 & 7) != 0);
      pbVar4 = pbVar8;
      if (((ulonglong)pbVar8 & 7) != 0) goto joined_r0x00018073571b;
    }
    do {
      do {
        pbVar8 = pbVar4;
        if (pbVar11 + -7 <= pbVar8) goto joined_r0x00018073571b;
        pbVar4 = pbVar8 + 8;
      } while (((*(int *)(pbVar8 + 4) + param_1[7] | *(int *)pbVar8 + param_1[7] |
                 *(int *)(pbVar8 + 4) - param_1[6] | *(int *)pbVar8 - param_1[6]) & 0x80808080) == 0
              );
      if (((*(char *)((ulonglong)*pbVar8 + lVar2) != '\0' ||
           *(char *)((ulonglong)pbVar8[1] + lVar2) != '\0') ||
          *(char *)((ulonglong)pbVar8[2] + lVar2) != '\0') ||
          *(char *)((ulonglong)pbVar8[3] + lVar2) != '\0') goto joined_r0x00018073571b;
    } while (((*(char *)((ulonglong)pbVar8[4] + lVar2) == '\0' &&
              *(char *)((ulonglong)pbVar8[5] + lVar2) == '\0') &&
             *(char *)((ulonglong)pbVar8[6] + lVar2) == '\0') &&
             *(char *)((ulonglong)pbVar8[7] + lVar2) == '\0');
    pbVar8 = pbVar8 + 4;
joined_r0x00018073571b:
    do {
      if (pbVar11 <= pbVar8) {
        if (param_1[1] <= ((int)lVar3 - uVar5) - param_1[8]) {
          bVar14 = 0xf0;
          goto code_r0x000180735761;
        }
        bVar14 = 0xf1;
        goto code_r0x0001807357b5;
      }
      bVar14 = *(byte *)((ulonglong)*pbVar8 + lVar3);
      if (0xef < bVar14) goto code_r0x000180735776;
      lVar3 = (int)((uint)bVar14 << ((byte)param_1[4] & 0x1f)) + lVar12;
      pbVar8 = pbVar8 + 1;
    } while( true );
  }
  bVar14 = 0xf1;
  goto code_r0x0001807357bc;
  while ((*pbVar8 & 0xc0) == 0x80) {
code_r0x000180735761:
    pbVar8 = pbVar8 + -1;
    if (pbVar8 <= pbVar13) break;
  }
code_r0x0001807357b5:
  iVar6 = (int)pbVar8 - (int)pbVar13;
code_r0x0001807357bc:
  uVar7 = (ulonglong)param_3;
  puVar15 = (uint *)((longlong)puVar15 + (longlong)iVar6);
  if (bVar14 != 0xfd) {
    *param_4 = (int)puVar15 - (int)param_2;
    return bVar14;
  }
  goto code_r0x0001807355b0;
code_r0x000180735776:
  if (param_1[1] <= ((int)lVar3 - uVar5) - param_1[8]) {
    do {
      pbVar8 = pbVar8 + -1;
      if (pbVar8 <= pbVar13) break;
    } while ((*pbVar8 & 0xc0) == 0x80);
  }
  if (bVar14 != 0xfd) goto code_r0x0001807357b5;
  goto code_r0x000180735660;
}

