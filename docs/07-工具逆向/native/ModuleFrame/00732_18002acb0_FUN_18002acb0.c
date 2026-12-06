
void FUN_18002acb0(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  int iVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  short sVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar6 = (short)param_1[10];
  uVar2 = 0;
  uVar4 = uVar2;
  do {
    uVar5 = uVar4 + 1;
    *(char *)(uVar4 + param_1[2]) = (char)sVar6;
    sVar6 = sVar6 >> 8;
    uVar4 = uVar5;
  } while (uVar5 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x52);
  uVar4 = uVar2;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 1 + uVar4) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar4 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x54);
  uVar4 = uVar2;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 3 + uVar4) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar4 < 2);
  iVar3 = (int)param_1[0xb];
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 5 + uVar2) = (char)iVar3;
    iVar3 = iVar3 >> 8;
  } while (uVar2 < 4);
  FUN_180026200(param_1,param_2);
  return;
}

