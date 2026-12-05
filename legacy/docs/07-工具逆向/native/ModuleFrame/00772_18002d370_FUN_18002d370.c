
void FUN_18002d370(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  int iVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  short sVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar6 = (short)param_1[10];
  uVar4 = 0;
  uVar3 = uVar4;
  do {
    uVar5 = uVar3 + 1;
    *(char *)(uVar3 + param_1[2]) = (char)sVar6;
    sVar6 = sVar6 >> 8;
    uVar3 = uVar5;
  } while (uVar5 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x52);
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 1 + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x54);
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 3 + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x56);
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 5 + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  sVar6 = (short)param_1[0xb];
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 7 + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x5a);
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 9 + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x5c);
  uVar3 = uVar4;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 0xb + uVar3) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar3 < 2);
  iVar2 = (int)param_1[0xc];
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 0xd + uVar4) = (char)iVar2;
    iVar2 = iVar2 >> 8;
  } while (uVar4 < 4);
  FUN_180026200(param_1,param_2);
  return;
}

