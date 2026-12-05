
void FUN_180021bf0(longlong *param_1,longlong param_2)

{
  ulonglong uVar1;
  short sVar2;
  int iVar3;
  ulonglong uVar4;
  longlong lVar5;
  int *piVar6;
  
  lVar5 = *param_1;
  uVar1 = 0;
  do {
    *(char *)(uVar1 + param_2) = (char)lVar5;
    uVar1 = uVar1 + 1;
    lVar5 = lVar5 >> 8;
  } while (uVar1 < 8);
  iVar3 = (int)param_1[1];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 8 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0xc);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0xc + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[2];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x10 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x14);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x14 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  sVar2 = (short)param_1[3];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x18 + uVar1) = (char)sVar2;
    uVar1 = uVar1 + 1;
    sVar2 = sVar2 >> 8;
  } while (uVar1 < 2);
  sVar2 = *(short *)((longlong)param_1 + 0x1a);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x1a + uVar1) = (char)sVar2;
    uVar1 = uVar1 + 1;
    sVar2 = sVar2 >> 8;
  } while (uVar1 < 2);
  sVar2 = *(short *)((longlong)param_1 + 0x1c);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x1c + uVar1) = (char)sVar2;
    uVar1 = uVar1 + 1;
    sVar2 = sVar2 >> 8;
  } while (uVar1 < 2);
  sVar2 = *(short *)((longlong)param_1 + 0x1e);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x1e + uVar1) = (char)sVar2;
    uVar1 = uVar1 + 1;
    sVar2 = sVar2 >> 8;
  } while (uVar1 < 2);
  iVar3 = (int)param_1[4];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x20 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x24);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x24 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[5];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x28 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x2c);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x2c + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[6];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x30 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x34);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x34 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[7];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x38 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x3c);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x3c + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[8];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x40 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = *(int *)((longlong)param_1 + 0x44);
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x44 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  iVar3 = (int)param_1[9];
  uVar1 = 0;
  do {
    *(char *)(param_2 + 0x48 + uVar1) = (char)iVar3;
    uVar1 = uVar1 + 1;
    iVar3 = iVar3 >> 8;
  } while (uVar1 < 4);
  uVar1 = 0;
  piVar6 = (int *)((longlong)param_1 + 0x4c);
  do {
    iVar3 = *piVar6;
    uVar4 = 0;
    do {
      *(char *)(((int)uVar1 * 4 + 0x4c) + param_2 + uVar4) = (char)iVar3;
      uVar4 = uVar4 + 1;
      iVar3 = iVar3 >> 8;
    } while (uVar4 < 4);
    uVar1 = uVar1 + 1;
    piVar6 = piVar6 + 1;
  } while (uVar1 < 0x6d);
  return;
}

