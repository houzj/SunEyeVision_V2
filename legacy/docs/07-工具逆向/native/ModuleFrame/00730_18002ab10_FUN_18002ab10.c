
void FUN_18002ab10(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  short sVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar6 = (short)param_1[10];
  uVar4 = 0;
  uVar2 = uVar4;
  do {
    uVar5 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)sVar6;
    sVar6 = sVar6 >> 8;
    uVar2 = uVar5;
  } while (uVar5 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x52);
  uVar2 = uVar4;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 1 + uVar2) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar2 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x54);
  uVar2 = uVar4;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 3 + uVar2) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar2 < 2);
  lVar3 = param_1[0xb];
  param_1[0xc] = lVar3;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 5 + uVar4) = (char)lVar3;
    lVar3 = lVar3 >> 8;
  } while (uVar4 < 8);
  FUN_180026200(param_1,param_2);
  return;
}

