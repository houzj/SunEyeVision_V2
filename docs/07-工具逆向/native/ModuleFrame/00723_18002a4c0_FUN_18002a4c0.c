
void FUN_18002a4c0(longlong *param_1)

{
  ushort *puVar1;
  byte bVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  
  FUN_180026020();
  uVar7 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar3 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar8) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar3 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar8) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)(param_1 + 0xe) = 0;
  uVar3 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    uVar4 = uVar3 + 8;
    *(ushort *)(param_1 + 0xe) =
         *(ushort *)(param_1 + 0xe) |
         (ushort)*(byte *)(param_1[2] + (longlong)((int)param_1[5] + -2) + -1 + uVar8) <<
         ((byte)uVar3 & 0x1f);
    uVar3 = uVar4;
  } while (uVar4 < 0x10);
  param_1[0xc] = param_1[0xb];
  uVar3 = (ulonglong)(((int)(short)param_1[0xe] - (int)*(short *)((longlong)param_1 + 0x52)) + 1);
  FUN_180032e80(param_1 + 0xb,uVar3);
  uVar8 = uVar7;
  if (uVar3 != 0) {
    do {
      puVar1 = (ushort *)(param_1[0xb] + uVar8 * 2);
      *puVar1 = 0;
      uVar5 = uVar7;
      uVar4 = uVar7;
      do {
        uVar4 = uVar4 + 1;
        uVar6 = uVar5 + 8;
        *puVar1 = *puVar1 | (ushort)*(byte *)(param_1[2] + (longlong)((int)uVar8 * 2 + 4) + -1 +
                                             uVar4) << ((byte)uVar5 & 0x1f);
        uVar5 = uVar6;
      } while (uVar6 < 0x10);
      uVar8 = uVar8 + 1;
    } while (uVar8 < uVar3);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002a607. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

