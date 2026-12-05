
void FUN_18002bda0(longlong *param_1)

{
  longlong lVar1;
  byte bVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  
  FUN_180026020();
  uVar4 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    lVar1 = param_1[2];
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(lVar1 + 1 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined1 *)((longlong)param_1 + 0x54) = 0;
  *(undefined1 *)((longlong)param_1 + 0x54) = *(undefined1 *)(lVar1 + 4);
  *(undefined1 *)((longlong)param_1 + 0x55) = 0;
  *(undefined1 *)((longlong)param_1 + 0x55) = *(undefined1 *)(lVar1 + 5);
  *(undefined2 *)((longlong)param_1 + 0x56) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x56) =
         *(ushort *)((longlong)param_1 + 0x56) |
         (ushort)*(byte *)(param_1[2] + 5 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)(param_1 + 0xb) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)(param_1 + 0xb) =
         *(ushort *)(param_1 + 0xb) | (ushort)*(byte *)(param_1[2] + 7 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5a) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x5a) =
         *(ushort *)((longlong)param_1 + 0x5a) |
         (ushort)*(byte *)(param_1[2] + 9 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5c) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x5c) =
         *(ushort *)((longlong)param_1 + 0x5c) |
         (ushort)*(byte *)(param_1[2] + 0xb + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x5e) = 0;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)((longlong)param_1 + 0x5e) =
         *(ushort *)((longlong)param_1 + 0x5e) |
         (ushort)*(byte *)(param_1[2] + 0xd + uVar5) << (bVar2 & 0x1f);
  } while (uVar4 < 0x10);
                    /* WARNING: Could not recover jumptable at 0x00018002bf1a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

