
void FUN_18002a350(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  short sVar5;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar5 = (short)param_1[10];
  uVar2 = 0;
  uVar3 = uVar2;
  do {
    uVar4 = uVar3 + 1;
    *(char *)(uVar3 + param_1[2]) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar3 = uVar4;
  } while (uVar4 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x52);
  uVar3 = uVar2;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 1 + uVar3) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar3 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x54);
  uVar3 = uVar2;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 3 + uVar3) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar3 < 2);
  uVar3 = param_1[0xb];
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 5 + uVar2) = (char)uVar3;
    uVar3 = uVar3 >> 8;
  } while (uVar2 < 4);
  FUN_180026200(param_1,param_2);
  return;
}

