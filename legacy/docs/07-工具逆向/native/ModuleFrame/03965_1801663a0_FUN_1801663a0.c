
void FUN_1801663a0(longlong param_1,longlong *param_2)

{
  short *psVar1;
  byte bVar2;
  longlong lVar3;
  byte bVar4;
  int iVar5;
  longlong lVar6;
  longlong lVar7;
  int iVar8;
  int iVar9;
  ulonglong uVar10;
  
  lVar3 = *param_2;
  iVar5 = *(int *)(param_2[2] + 0x14);
  uVar10 = (ulonglong)iVar5;
  lVar7 = *(longlong *)param_2[2];
  iVar8 = -1;
  *(undefined4 *)(param_1 + 0x149c) = 0;
  *(undefined4 *)(param_1 + 0x14a0) = 0x23d;
  iVar9 = 0;
  lVar6 = 0;
  if (0 < iVar5) {
    do {
      if (*(short *)(lVar3 + lVar6 * 4) == 0) {
        *(undefined2 *)(lVar3 + 2 + lVar6 * 4) = 0;
      }
      else {
        *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + 1;
        *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4) = iVar9;
        *(undefined1 *)(lVar6 + 0x14a4 + param_1) = 0;
        iVar8 = iVar9;
      }
      lVar6 = lVar6 + 1;
      iVar9 = iVar9 + 1;
    } while (lVar6 < (longlong)uVar10);
  }
  iVar5 = *(int *)(param_1 + 0x149c);
  while (iVar5 < 2) {
    if (iVar8 < 2) {
      iVar8 = iVar8 + 1;
      iVar5 = iVar8;
    }
    else {
      iVar5 = 0;
    }
    *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + 1;
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4) = iVar5;
    lVar6 = (longlong)iVar5;
    *(undefined2 *)(lVar3 + lVar6 * 4) = 1;
    *(undefined1 *)(lVar6 + 0x14a4 + param_1) = 0;
    *(int *)(param_1 + 0x1700) = *(int *)(param_1 + 0x1700) + -1;
    if (lVar7 != 0) {
      *(int *)(param_1 + 0x1704) =
           *(int *)(param_1 + 0x1704) - (uint)*(ushort *)(lVar7 + 2 + lVar6 * 4);
    }
    iVar5 = *(int *)(param_1 + 0x149c);
  }
  *(int *)(param_2 + 1) = iVar8;
  for (iVar5 = *(int *)(param_1 + 0x149c) / 2; 0 < iVar5; iVar5 = iVar5 + -1) {
    FUN_180166de0(param_1,lVar3,iVar5);
  }
  do {
    iVar5 = *(int *)(param_1 + 0xbac);
    *(undefined4 *)(param_1 + 0xbac) =
         *(undefined4 *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x149c) * 4);
    *(int *)(param_1 + 0x149c) = *(int *)(param_1 + 0x149c) + -1;
    FUN_180166de0(param_1,lVar3,1);
    iVar9 = *(int *)(param_1 + 0xbac);
    lVar7 = (longlong)iVar9;
    *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
    psVar1 = (short *)(lVar3 + (longlong)iVar5 * 4);
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) = iVar5;
    *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
    *(int *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) = iVar9;
    iVar9 = (int)uVar10;
    *(short *)(lVar3 + (longlong)iVar9 * 4) = *(short *)(lVar3 + lVar7 * 4) + *psVar1;
    bVar4 = *(byte *)((longlong)iVar5 + 0x14a4 + param_1);
    bVar2 = *(byte *)(lVar7 + 0x14a4 + param_1);
    if (bVar4 < bVar2) {
      bVar4 = bVar2;
    }
    *(byte *)((longlong)iVar9 + 0x14a4 + param_1) = bVar4 + 1;
    *(short *)(lVar3 + 2 + lVar7 * 4) = (short)uVar10;
    psVar1[1] = (short)uVar10;
    *(int *)(param_1 + 0xbac) = iVar9;
    uVar10 = (ulonglong)(iVar9 + 1);
    FUN_180166de0(param_1,lVar3,1);
  } while (1 < *(int *)(param_1 + 0x149c));
  *(int *)(param_1 + 0x14a0) = *(int *)(param_1 + 0x14a0) + -1;
  *(undefined4 *)(param_1 + 0xba8 + (longlong)*(int *)(param_1 + 0x14a0) * 4) =
       *(undefined4 *)(param_1 + 0xbac);
  FUN_180166ac0();
  FUN_180166cd0(lVar3,iVar8,param_1 + 0xb88);
  return;
}

