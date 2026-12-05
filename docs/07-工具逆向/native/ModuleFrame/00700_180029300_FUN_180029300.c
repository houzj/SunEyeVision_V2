
void FUN_180029300(longlong *param_1)

{
  uint *puVar1;
  ushort *puVar2;
  byte bVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  int iVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  
  FUN_180026020();
  uVar10 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar4 = uVar10;
  uVar9 = uVar10;
  do {
    uVar9 = uVar9 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar9) << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  param_1[0xc] = param_1[0xb];
  uVar4 = param_1[5] - 2U >> 3;
  FUN_180031f10(param_1 + 0xb,uVar4);
  param_1[0xf] = param_1[0xe];
  FUN_180032e80(param_1 + 0xe,uVar4);
  param_1[0x12] = param_1[0x11];
  FUN_180032e80(param_1 + 0x11,uVar4);
  iVar7 = 2;
  uVar9 = uVar10;
  if (uVar4 != 0) {
    do {
      puVar1 = (uint *)(param_1[0xb] + uVar9 * 4);
      *puVar1 = 0;
      uVar6 = uVar10;
      uVar8 = uVar10;
      do {
        uVar8 = uVar8 + 1;
        uVar5 = uVar6 + 8;
        *puVar1 = *puVar1 | (uint)*(byte *)(param_1[2] + (longlong)iVar7 + -1 + uVar8) <<
                            ((byte)uVar6 & 0x1f);
        uVar6 = uVar5;
      } while (uVar5 < 0x20);
      puVar2 = (ushort *)(param_1[0xe] + uVar9 * 2);
      *puVar2 = 0;
      uVar6 = uVar10;
      uVar8 = uVar10;
      do {
        uVar8 = uVar8 + 1;
        uVar5 = uVar6 + 8;
        *puVar2 = *puVar2 | (ushort)*(byte *)(param_1[2] + (longlong)(iVar7 + 4) + -1 + uVar8) <<
                            ((byte)uVar6 & 0x1f);
        uVar6 = uVar5;
      } while (uVar5 < 0x10);
      puVar2 = (ushort *)(param_1[0x11] + uVar9 * 2);
      *puVar2 = 0;
      uVar6 = uVar10;
      uVar8 = uVar10;
      do {
        uVar8 = uVar8 + 1;
        uVar5 = uVar6 + 8;
        *puVar2 = *puVar2 | (ushort)*(byte *)(param_1[2] + (longlong)(iVar7 + 6) + -1 + uVar8) <<
                            ((byte)uVar6 & 0x1f);
        uVar6 = uVar5;
      } while (uVar5 < 0x10);
      uVar9 = uVar9 + 1;
      iVar7 = iVar7 + 8;
    } while (uVar9 < uVar4);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800294a9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

