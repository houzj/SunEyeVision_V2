
void FUN_1800280c0(longlong *param_1)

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
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x54) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    lVar1 = param_1[2];
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(ushort *)((longlong)param_1 + 0x54) =
         *(ushort *)((longlong)param_1 + 0x54) |
         (ushort)*(byte *)(lVar1 + 3 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x10);
  *(undefined1 *)((longlong)param_1 + 0x56) = 0;
  *(undefined1 *)((longlong)param_1 + 0x56) = *(undefined1 *)(lVar1 + 6);
  *(undefined1 *)((longlong)param_1 + 0x57) = 0;
  *(undefined1 *)((longlong)param_1 + 0x57) = *(undefined1 *)(lVar1 + 7);
  *(undefined1 *)(param_1 + 0xb) = 0;
  *(undefined1 *)(param_1 + 0xb) = *(undefined1 *)(param_1[2] + 8);
  *(undefined1 *)((longlong)param_1 + 0x59) = 0;
  *(undefined1 *)((longlong)param_1 + 0x59) = *(undefined1 *)(param_1[2] + 9);
  *(undefined4 *)((longlong)param_1 + 0x5c) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(uint *)((longlong)param_1 + 0x5c) =
         *(uint *)((longlong)param_1 + 0x5c) |
         (uint)*(byte *)(param_1[2] + 9 + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x20);
  *(undefined4 *)(param_1 + 0xc) = 0;
  uVar3 = uVar4;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(uint *)(param_1 + 0xc) =
         *(uint *)(param_1 + 0xc) | (uint)*(byte *)(param_1[2] + 0xd + uVar5) << (bVar2 & 0x1f);
  } while (uVar3 < 0x20);
  *(undefined2 *)((longlong)param_1 + 100) = 0;
  uVar5 = uVar4;
  do {
    uVar5 = uVar5 + 1;
    bVar2 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)((longlong)param_1 + 100) =
         *(ushort *)((longlong)param_1 + 100) |
         (ushort)*(byte *)(param_1[2] + 0x11 + uVar5) << (bVar2 & 0x1f);
  } while (uVar4 < 0x10);
                    /* WARNING: Could not recover jumptable at 0x00018002822a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

