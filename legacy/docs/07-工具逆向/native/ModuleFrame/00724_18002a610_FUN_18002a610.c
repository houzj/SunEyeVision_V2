
void FUN_18002a610(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  short sVar6;
  
  uVar2 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar2);
  sVar6 = (short)param_1[10];
  uVar4 = 0;
  do {
    uVar5 = uVar4 + 1;
    *(char *)(uVar4 + param_1[2]) = (char)sVar6;
    sVar6 = sVar6 >> 8;
    uVar4 = uVar5;
  } while (uVar5 < 2);
  sVar6 = *(short *)((longlong)param_1 + 0x52);
  uVar4 = 0;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 1 + uVar4) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar4 < 2);
  lVar1 = param_1[5];
  sVar6 = (short)param_1[0xe];
  uVar4 = 0;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + (longlong)((int)lVar1 + -2) + -1 + uVar4) = (char)sVar6;
    sVar6 = sVar6 >> 8;
  } while (uVar4 < 2);
  uVar4 = 0;
  uVar5 = param_1[0xc] - param_1[0xb] >> 1;
  if (uVar5 != 0) {
    do {
      sVar6 = *(short *)(param_1[0xb] + uVar4 * 2);
      uVar3 = 0;
      do {
        uVar3 = uVar3 + 1;
        *(char *)(param_1[2] + (longlong)((int)uVar4 * 2 + 4) + -1 + uVar3) = (char)sVar6;
        sVar6 = sVar6 >> 8;
      } while (uVar3 < 2);
      uVar4 = uVar4 + 1;
    } while (uVar4 < uVar5);
  }
  FUN_180026200(param_1,param_2);
  return;
}

