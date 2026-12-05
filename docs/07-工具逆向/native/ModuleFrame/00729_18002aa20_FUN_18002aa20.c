
void FUN_18002aa20(longlong *param_1)

{
  byte bVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  FUN_180026020();
  uVar3 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar2 = uVar3;
  uVar6 = uVar3;
  do {
    uVar6 = uVar6 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar6) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar2 = uVar3;
  uVar6 = uVar3;
  do {
    uVar6 = uVar6 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar6) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x54) = 0;
  uVar2 = uVar3;
  uVar6 = uVar3;
  do {
    uVar6 = uVar6 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x54) =
         *(ushort *)((longlong)param_1 + 0x54) |
         (ushort)*(byte *)(param_1[2] + 3 + uVar6) << (bVar1 & 0x1f);
    uVar4 = uVar3;
    uVar5 = uVar3;
  } while (uVar2 < 0x10);
  do {
    bVar1 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    uVar5 = uVar5 | (ulonglong)*(byte *)(param_1[2] + 6 + uVar4) << (bVar1 & 0x3f);
    uVar4 = uVar4 + 1;
  } while (uVar3 < 0x40);
  param_1[0xc] = uVar5;
  param_1[0xb] = uVar5;
                    /* WARNING: Could not recover jumptable at 0x00018002aafd. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

