
void FUN_180029d90(longlong *param_1)

{
  byte bVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  FUN_180026020();
  uVar3 = 0;
  param_1[10] = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    param_1[10] = param_1[10] | (ulonglong)*(byte *)(param_1[2] + -1 + uVar4) << (bVar1 & 0x3f);
  } while (uVar2 < 0x20);
  param_1[0xb] = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    param_1[0xb] = param_1[0xb] | (ulonglong)*(byte *)(param_1[2] + 3 + uVar4) << (bVar1 & 0x3f);
  } while (uVar2 < 0x20);
  *(undefined2 *)(param_1 + 0xc) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)(param_1 + 0xc) =
         *(ushort *)(param_1 + 0xc) | (ushort)*(byte *)(param_1[2] + 7 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x62) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x62) =
         *(ushort *)((longlong)param_1 + 0x62) |
         (ushort)*(byte *)(param_1[2] + 9 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 100) = 0;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 100) =
         *(ushort *)((longlong)param_1 + 100) |
         (ushort)*(byte *)(param_1[2] + 0xb + uVar4) << (bVar1 & 0x1f);
  } while (uVar3 < 0x10);
                    /* WARNING: Could not recover jumptable at 0x000180029e9a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

