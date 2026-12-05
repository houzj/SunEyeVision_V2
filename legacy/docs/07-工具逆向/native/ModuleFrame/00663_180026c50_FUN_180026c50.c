
longlong FUN_180026c50(undefined8 *param_1,longlong param_2)

{
  byte *pbVar1;
  int iVar2;
  longlong lVar3;
  byte bVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  
  uVar6 = 0;
  uVar5 = uVar6;
  uVar7 = uVar6;
  uVar8 = uVar6;
  do {
    pbVar1 = (byte *)(uVar7 + param_2);
    uVar7 = uVar7 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    uVar8 = uVar8 | (ulonglong)*pbVar1 << (bVar4 & 0x3f);
  } while (uVar5 < 0x10);
  *(undefined1 *)(param_1 + 6) = 0;
  *(undefined1 *)(param_1 + 6) = *(undefined1 *)(param_2 + 2);
  iVar2 = 3;
  if ((*(byte *)(param_1 + 6) & 8) != 0) {
    *(undefined2 *)((longlong)param_1 + 0x32) = 0;
    uVar5 = uVar6;
    uVar7 = uVar6;
    do {
      pbVar1 = (byte *)(param_2 + 3 + uVar7);
      uVar7 = uVar7 + 1;
      bVar4 = (byte)uVar5;
      uVar5 = uVar5 + 8;
      *(ushort *)((longlong)param_1 + 0x32) =
           *(ushort *)((longlong)param_1 + 0x32) | (ushort)*pbVar1 << (bVar4 & 0x1f);
    } while (uVar5 < 0x10);
    iVar2 = 5;
  }
  if ((*(byte *)(param_1 + 6) & 4) != 0) {
    *(undefined4 *)((longlong)param_1 + 0x34) = 0;
    uVar7 = uVar6;
    do {
      pbVar1 = (byte *)(iVar2 + param_2 + uVar7);
      uVar7 = uVar7 + 1;
      bVar4 = (byte)uVar6;
      uVar6 = uVar6 + 8;
      *(uint *)((longlong)param_1 + 0x34) =
           *(uint *)((longlong)param_1 + 0x34) | (uint)*pbVar1 << (bVar4 & 0x1f);
    } while (uVar6 < 0x20);
  }
  param_1[4] = param_1[3];
  param_1[1] = *param_1;
  if (uVar8 != 0) {
    lVar3 = FUN_180026d50(param_1,param_2 + 2,uVar8);
    return lVar3 + 2;
  }
  return 3;
}

