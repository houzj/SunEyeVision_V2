
void FUN_1800279b0(longlong *param_1)

{
  byte bVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  FUN_180026020();
  uVar3 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x54) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x54) =
         *(ushort *)((longlong)param_1 + 0x54) |
         (ushort)*(byte *)(param_1[2] + 3 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x56) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x56) =
         *(ushort *)((longlong)param_1 + 0x56) |
         (ushort)*(byte *)(param_1[2] + 5 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)(param_1 + 0xb) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)(param_1 + 0xb) =
         *(ushort *)(param_1 + 0xb) | (ushort)*(byte *)(param_1[2] + 7 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5a) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x5a) =
         *(ushort *)((longlong)param_1 + 0x5a) |
         (ushort)*(byte *)(param_1[2] + 9 + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5c) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x5c) =
         *(ushort *)((longlong)param_1 + 0x5c) |
         (ushort)*(byte *)(param_1[2] + 0xb + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5e) = 0;
  uVar2 = uVar3;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)((longlong)param_1 + 0x5e) =
         *(ushort *)((longlong)param_1 + 0x5e) |
         (ushort)*(byte *)(param_1[2] + 0xd + uVar4) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  *(undefined2 *)(param_1 + 0xc) = 0;
  uVar4 = uVar3;
  do {
    uVar4 = uVar4 + 1;
    bVar1 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)(param_1 + 0xc) =
         *(ushort *)(param_1 + 0xc) | (ushort)*(byte *)(param_1[2] + 0xf + uVar4) << (bVar1 & 0x1f);
  } while (uVar3 < 0x10);
                    /* WARNING: Could not recover jumptable at 0x000180027b7a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

