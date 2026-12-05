
void FUN_180029ea0(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  short sVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  uVar6 = param_1[10];
  uVar4 = 0;
  uVar2 = uVar4;
  do {
    uVar5 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)uVar6;
    uVar6 = uVar6 >> 8;
    uVar2 = uVar5;
  } while (uVar5 < 4);
  uVar6 = param_1[0xb];
  uVar2 = uVar4;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 3 + uVar2) = (char)uVar6;
    uVar6 = uVar6 >> 8;
  } while (uVar2 < 4);
  sVar3 = (short)param_1[0xc];
  uVar6 = uVar4;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 7 + uVar6) = (char)sVar3;
    sVar3 = sVar3 >> 8;
  } while (uVar6 < 2);
  sVar3 = *(short *)((longlong)param_1 + 0x62);
  uVar6 = uVar4;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 9 + uVar6) = (char)sVar3;
    sVar3 = sVar3 >> 8;
  } while (uVar6 < 2);
  sVar3 = *(short *)((longlong)param_1 + 100);
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 0xb + uVar4) = (char)sVar3;
    sVar3 = sVar3 >> 8;
  } while (uVar4 < 2);
  FUN_180026200(param_1,param_2);
  return;
}

