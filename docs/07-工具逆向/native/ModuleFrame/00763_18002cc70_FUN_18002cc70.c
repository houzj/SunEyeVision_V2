
void FUN_18002cc70(longlong *param_1)

{
  ushort *puVar1;
  byte bVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  
  FUN_180026020();
  uVar5 = 0;
  *(undefined4 *)(param_1 + 10) = 0;
  uVar3 = uVar5;
  uVar7 = uVar5;
  do {
    uVar7 = uVar7 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(uint *)(param_1 + 10) =
         *(uint *)(param_1 + 10) | (uint)*(byte *)(param_1[2] + -1 + uVar7) << (bVar2 & 0x1f);
  } while (uVar3 < 0x20);
  param_1[0xc] = param_1[0xb];
  uVar3 = param_1[5] - 4U >> 1;
  FUN_180032e80(param_1 + 0xb,uVar3);
  uVar7 = uVar5;
  if (uVar3 != 0) {
    do {
      puVar1 = (ushort *)(param_1[0xb] + uVar7 * 2);
      *puVar1 = 0;
      uVar4 = uVar5;
      uVar6 = uVar5;
      do {
        uVar6 = uVar6 + 1;
        bVar2 = (byte)uVar4;
        uVar4 = uVar4 + 8;
        *puVar1 = *puVar1 | (ushort)*(byte *)(param_1[2] + (longlong)((int)uVar7 * 2 + 4) + -1 +
                                             uVar6) << (bVar2 & 0x1f);
      } while (uVar4 < 0x10);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar3);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002cd54. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

