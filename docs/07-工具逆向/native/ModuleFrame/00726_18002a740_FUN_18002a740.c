
void FUN_18002a740(longlong *param_1)

{
  ushort *puVar1;
  longlong lVar2;
  byte *pbVar3;
  uint *puVar4;
  longlong lVar5;
  longlong lVar6;
  byte bVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  
  FUN_180026020();
  uVar11 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar8 = uVar11;
  uVar13 = uVar11;
  do {
    uVar13 = uVar13 + 1;
    bVar7 = (byte)uVar8;
    uVar8 = uVar8 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar13) << (bVar7 & 0x1f);
  } while (uVar8 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar8 = uVar11;
  uVar13 = uVar11;
  do {
    uVar13 = uVar13 + 1;
    bVar7 = (byte)uVar8;
    uVar8 = uVar8 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar13) << (bVar7 & 0x1f);
  } while (uVar8 < 0x10);
  *(undefined2 *)(param_1 + 0xe) = 0;
  uVar8 = uVar11;
  uVar13 = uVar11;
  do {
    uVar13 = uVar13 + 1;
    uVar10 = uVar8 + 8;
    *(ushort *)(param_1 + 0xe) =
         *(ushort *)(param_1 + 0xe) |
         (ushort)*(byte *)(param_1[2] + (longlong)((int)param_1[5] + -2) + -1 + uVar13) <<
         ((byte)uVar8 & 0x1f);
    uVar8 = uVar10;
  } while (uVar10 < 0x10);
  param_1[0xc] = param_1[0xb];
  uVar10 = (ulonglong)(((int)(short)param_1[0xe] - (int)*(short *)((longlong)param_1 + 0x52)) + 1);
  FUN_180033ee0(param_1 + 0xb,uVar10);
  uVar13 = uVar11;
  uVar8 = uVar11;
  if (uVar10 != 0) {
    do {
      lVar5 = param_1[2];
      lVar6 = param_1[0xb];
      *(undefined2 *)(lVar6 + uVar13 * 8) = 0;
      uVar9 = uVar11;
      uVar12 = uVar11;
      do {
        lVar2 = uVar12 + 4;
        uVar12 = uVar12 + 1;
        bVar7 = (byte)uVar9;
        uVar9 = uVar9 + 8;
        puVar1 = (ushort *)(lVar6 + uVar13 * 8);
        *puVar1 = *puVar1 | (ushort)*(byte *)(lVar2 + lVar5 + uVar8) << (bVar7 & 0x1f);
      } while (uVar9 < 0x10);
      *(undefined4 *)(lVar6 + 4 + uVar13 * 8) = 0;
      uVar9 = uVar11;
      uVar12 = uVar11;
      do {
        pbVar3 = (byte *)(lVar5 + uVar8 + 6 + uVar12);
        uVar12 = uVar12 + 1;
        bVar7 = (byte)uVar9;
        uVar9 = uVar9 + 8;
        puVar4 = (uint *)(lVar6 + 4 + uVar13 * 8);
        *puVar4 = *puVar4 | (uint)*pbVar3 << (bVar7 & 0x1f);
      } while (uVar9 < 0x20);
      uVar13 = uVar13 + 1;
      uVar8 = uVar8 + 6;
    } while (uVar13 < uVar10);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002a8c1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

