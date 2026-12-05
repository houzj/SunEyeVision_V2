
void FUN_180022010(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  short sVar2;
  int iVar3;
  ushort uVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  
  uVar5 = 0;
  lVar7 = 0x20;
  lVar6 = param_2;
  do {
    uVar4 = *(ushort *)((param_1 - param_2) + lVar6);
    uVar1 = uVar5;
    do {
      *(char *)(uVar1 + lVar6) = (char)uVar4;
      uVar1 = uVar1 + 1;
      uVar4 = uVar4 >> 8;
    } while ((longlong)uVar1 < 2);
    lVar6 = lVar6 + 2;
    lVar7 = lVar7 + -1;
  } while (lVar7 != 0);
  sVar2 = *(short *)(param_1 + 0x40);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x40 + uVar1) = (char)sVar2;
    uVar1 = uVar1 + 1;
    sVar2 = sVar2 >> 8;
  } while (uVar1 < 2);
  *(undefined1 *)(param_2 + 0x42) = *(undefined1 *)(param_1 + 0x42);
  *(undefined1 *)(param_2 + 0x43) = *(undefined1 *)(param_1 + 0x43);
  iVar3 = *(int *)(param_1 + 0x44);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x44 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x48);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x48 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x4c);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x4c + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x50);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x50 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x54);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x54 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x58);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x58 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x5c);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x5c + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x60);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x60 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 100);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 100 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x68);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x68 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x6c);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x6c + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x70);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x70 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x74);
  uVar1 = uVar5;
  do {
    *(char *)(param_2 + 0x74 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)(param_1 + 0x78);
  do {
    *(char *)(param_2 + 0x78 + uVar5) = (char)iVar3;
    uVar5 = uVar5 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar5 < 4);
  return;
}

