
void FUN_18073f420(longlong param_1,longlong *param_2)

{
  short *psVar1;
  byte bVar2;
  ushort uVar3;
  longlong lVar4;
  uint uVar5;
  byte bVar6;
  undefined2 uVar7;
  int iVar8;
  longlong lVar9;
  longlong lVar10;
  int iVar11;
  int iVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  short asStack_2a [9];
  
  lVar4 = *param_2;
  iVar8 = *(int *)(param_2[2] + 0x14);
  uVar14 = (ulonglong)iVar8;
  lVar10 = *(longlong *)param_2[2];
  iVar11 = -1;
  *(undefined4 *)(param_1 + 0x149c) = 0;
  *(undefined4 *)(param_1 + 0x14a0) = 0x23d;
  iVar12 = 0;
  lVar9 = 0;
  if (0 < iVar8) {
    do {
      if (*(short *)(lVar4 + lVar9 * 4) == 0) {
        *(undefined2 *)(lVar4 + 2 + lVar9 * 4) = 0;
      }
      else {
        *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + 1;
        *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4) = iVar12;
        *(undefined1 *)(lVar9 + 0x14a4 + param_1) = 0;
        iVar11 = iVar12;
      }
      lVar9 = lVar9 + 1;
      iVar12 = iVar12 + 1;
    } while (lVar9 < (longlong)uVar14);
  }
  iVar8 = *(int *)(param_1 + 0x149c);
  while (iVar8 < 2) {
    if (iVar11 < 2) {
      iVar11 = iVar11 + 1;
      iVar8 = iVar11;
    }
    else {
      iVar8 = 0;
    }
    *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + 1;
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4) = iVar8;
    lVar9 = (longlong)iVar8;
    *(undefined2 *)(lVar4 + lVar9 * 4) = 1;
    *(undefined1 *)(lVar9 + 0x14a4 + param_1) = 0;
    *(int *)(param_1 + 0x1700) = *(int *)(param_1 + 0x1700) + -1;
    if (lVar10 != 0) {
      *(int *)(param_1 + 0x1704) =
           *(int *)(param_1 + 0x1704) - (uint)*(ushort *)(lVar10 + 2 + lVar9 * 4);
    }
    iVar8 = *(int *)(param_1 + 0x149c);
  }
  *(int *)(param_2 + 1) = iVar11;
  for (iVar8 = *(int *)(param_1 + 0x149c) / 2; 0 < iVar8; iVar8 = iVar8 + -1) {
    FUN_18073fe60(param_1,lVar4,iVar8);
  }
  do {
    iVar8 = *(int *)(param_1 + 0xbac);
    *(undefined4 *)(param_1 + 0xbac) =
         *(undefined4 *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4);
    *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + -1;
    FUN_18073fe60(param_1,lVar4,1);
    iVar12 = *(int *)(param_1 + 0xbac);
    lVar10 = (longlong)iVar12;
    *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
    psVar1 = (short *)(lVar4 + (longlong)iVar8 * 4);
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) = iVar8;
    *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) = iVar12;
    iVar12 = (int)uVar14;
    *(short *)(lVar4 + (longlong)iVar12 * 4) = *(short *)(lVar4 + lVar10 * 4) + *psVar1;
    bVar6 = *(byte *)((longlong)iVar8 + 0x14a4 + param_1);
    bVar2 = *(byte *)(lVar10 + 0x14a4 + param_1);
    if (bVar6 < bVar2) {
      bVar6 = bVar2;
    }
    *(byte *)((longlong)iVar12 + 0x14a4 + param_1) = bVar6 + 1;
    *(short *)(lVar4 + 2 + lVar10 * 4) = (short)uVar14;
    psVar1[1] = (short)uVar14;
    *(int *)(param_1 + 0xbac) = iVar12;
    uVar14 = (ulonglong)(iVar12 + 1);
    FUN_18073fe60(param_1,lVar4,1);
  } while (1 < *(int *)(param_1 + 0x149c));
  *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
  *(undefined4 *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) =
       *(undefined4 *)(param_1 + 0xbac);
  FUN_18073fb40();
  uVar13 = 0;
  lVar10 = 1;
  uVar14 = uVar13;
  do {
    lVar9 = lVar10 * 2;
    lVar10 = lVar10 + 1;
    uVar5 = ((int)uVar14 + (uint)*(ushort *)(param_1 + 0xb86 + lVar9)) * 2;
    uVar14 = (ulonglong)uVar5;
    asStack_2a[lVar10] = (short)uVar5;
  } while (lVar10 < 0x10);
  if (-1 < iVar11) {
    do {
      uVar3 = *(ushort *)(lVar4 + 2 + uVar13 * 4);
      if (uVar3 != 0) {
        asStack_2a[(ulonglong)uVar3 + 1] = asStack_2a[(ulonglong)uVar3 + 1] + 1;
        uVar7 = func_0x00018073f2d0();
        *(undefined2 *)(lVar4 + uVar13 * 4) = uVar7;
      }
      uVar13 = uVar13 + 1;
    } while ((longlong)uVar13 <= (longlong)iVar11);
  }
  return;
}

