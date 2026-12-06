
uint FUN_1801638f0(longlong param_1,uint param_2)

{
  char *pcVar1;
  char *pcVar2;
  ushort uVar3;
  uint uVar4;
  uint uVar5;
  char *pcVar6;
  char *pcVar7;
  longlong lVar8;
  char *pcVar9;
  char cVar10;
  uint uVar11;
  uint uVar12;
  int iVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  uint uVar16;
  char cVar17;
  
  uVar12 = *(uint *)(param_1 + 0x94);
  uVar11 = *(uint *)(param_1 + 0xa4);
  uVar14 = (ulonglong)(int)*(uint *)(param_1 + 0xa0);
  uVar15 = (ulonglong)param_2;
  lVar8 = *(longlong *)(param_1 + 0x50);
  pcVar2 = (char *)((ulonglong)uVar12 + lVar8);
  if (*(int *)(param_1 + 0x44) - 0x106U < uVar12) {
    uVar12 = (uVar12 - *(int *)(param_1 + 0x44)) + 0x106;
  }
  else {
    uVar12 = 0;
  }
  cVar10 = pcVar2[uVar14 - 1];
  cVar17 = pcVar2[uVar14];
  if (*(uint *)(param_1 + 0xb4) <= *(uint *)(param_1 + 0xa0)) {
    uVar11 = uVar11 >> 2;
  }
  uVar4 = *(uint *)(param_1 + 0x9c);
  uVar16 = *(uint *)(param_1 + 0xb8);
  if (uVar4 < *(uint *)(param_1 + 0xb8)) {
    uVar16 = uVar4;
  }
  do {
    iVar13 = (int)uVar14;
    pcVar9 = (char *)(lVar8 + uVar15);
    if ((((pcVar9[iVar13] == cVar17) && (pcVar9[(longlong)iVar13 + -1] == cVar10)) &&
        (*pcVar9 == *pcVar2)) && (pcVar9[1] == pcVar2[1])) {
      pcVar9 = pcVar9 + 2;
      pcVar6 = pcVar2 + 2;
      while (((((pcVar7 = pcVar6 + 1, *pcVar7 == pcVar9[1] &&
                (pcVar7 = pcVar6 + 2, *pcVar7 == pcVar9[2])) &&
               ((pcVar7 = pcVar6 + 3, *pcVar7 == pcVar9[3] &&
                ((pcVar7 = pcVar6 + 4, *pcVar7 == pcVar9[4] &&
                 (pcVar7 = pcVar6 + 5, *pcVar7 == pcVar9[5])))))) &&
              (pcVar7 = pcVar6 + 6, *pcVar7 == pcVar9[6])) &&
             (pcVar7 = pcVar6 + 7, *pcVar7 == pcVar9[7]))) {
        pcVar1 = pcVar9 + 8;
        pcVar9 = pcVar9 + 8;
        pcVar7 = pcVar6 + 8;
        if ((*pcVar7 != *pcVar1) || (pcVar6 = pcVar7, pcVar2 + 0x102 <= pcVar7)) break;
      }
      uVar5 = ((int)pcVar7 - (int)(pcVar2 + 0x102)) + 0x102;
      if (iVar13 < (int)uVar5) {
        *(int *)(param_1 + 0x98) = (int)uVar15;
        uVar14 = (ulonglong)uVar5;
        if ((int)uVar16 <= (int)uVar5) break;
        cVar10 = pcVar2[(longlong)(int)uVar5 + -1];
        cVar17 = pcVar2[(int)uVar5];
      }
    }
    uVar5 = (uint)uVar14;
    uVar3 = *(ushort *)(*(longlong *)(param_1 + 0x60) + (*(uint *)(param_1 + 0x4c) & uVar15) * 2);
    uVar15 = (ulonglong)uVar3;
    if (uVar3 <= uVar12) break;
    lVar8 = *(longlong *)(param_1 + 0x50);
    uVar11 = uVar11 - 1;
  } while (uVar11 != 0);
  if (uVar5 <= uVar4) {
    uVar4 = uVar5;
  }
  return uVar4;
}

