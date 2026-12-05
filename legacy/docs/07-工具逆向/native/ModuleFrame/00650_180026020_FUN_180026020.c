
undefined8 FUN_180026020(longlong param_1,longlong param_2)

{
  byte *pbVar1;
  longlong lVar2;
  byte bVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ushort uVar7;
  ulonglong uVar8;
  
  uVar8 = 0;
  *(undefined2 *)(param_1 + 8) = 0;
  uVar4 = uVar8;
  uVar5 = uVar8;
  do {
    pbVar1 = (byte *)(uVar5 + param_2);
    uVar5 = uVar5 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)(param_1 + 8) = *(ushort *)(param_1 + 8) | (ushort)*pbVar1 << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  *(undefined8 *)(param_1 + 0x28) = 0;
  uVar4 = uVar8;
  uVar5 = uVar8;
  do {
    lVar2 = uVar5 + 2;
    uVar5 = uVar5 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ulonglong *)(param_1 + 0x28) =
         *(ulonglong *)(param_1 + 0x28) | (ulonglong)*(byte *)(lVar2 + param_2) << (bVar3 & 0x3f);
  } while (uVar4 < 0x10);
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_1 + 0x10);
  FUN_180037b80(param_1 + 0x10,param_2 + 4,param_2 + 4 + *(longlong *)(param_1 + 0x28));
  uVar7 = 0;
  *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x28) + 4;
  *(undefined8 *)(param_1 + 0x40) = *(undefined8 *)(param_1 + 0x38);
  uVar4 = uVar8;
  uVar5 = uVar8;
  do {
    pbVar1 = (byte *)((*(int *)(param_1 + 0x28) + 4) + param_2 + uVar5);
    uVar5 = uVar5 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    uVar7 = uVar7 | (ushort)*pbVar1 << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  while (uVar7 == 0x3c) {
    FUN_1800324a0(param_1 + 0x38,param_1 + 0x28);
    uVar4 = uVar8;
    uVar5 = uVar8;
    uVar6 = uVar8;
    do {
      pbVar1 = (byte *)((*(int *)(param_1 + 0x30) + 2) + param_2 + uVar5);
      uVar5 = uVar5 + 1;
      bVar3 = (byte)uVar4;
      uVar4 = uVar4 + 8;
      uVar6 = uVar6 | (ulonglong)*pbVar1 << (bVar3 & 0x3f);
    } while (uVar4 < 0x10);
    FUN_180037c40(param_1 + 0x10,*(undefined8 *)(param_1 + 0x18),
                  param_2 + 4 + *(longlong *)(param_1 + 0x30),
                  param_2 + 4 + *(longlong *)(param_1 + 0x30) + uVar6);
    *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + uVar6;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + uVar6 + 4;
    uVar7 = 0;
    uVar4 = uVar8;
    uVar5 = uVar8;
    do {
      pbVar1 = (byte *)(*(int *)(param_1 + 0x30) + param_2 + uVar5);
      uVar5 = uVar5 + 1;
      bVar3 = (byte)uVar4;
      uVar4 = uVar4 + 8;
      uVar7 = uVar7 | (ushort)*pbVar1 << (bVar3 & 0x1f);
    } while (uVar4 < 0x10);
  }
  return *(undefined8 *)(param_1 + 0x30);
}

