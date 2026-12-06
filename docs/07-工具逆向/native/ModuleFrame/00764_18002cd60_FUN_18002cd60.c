
void FUN_18002cd60(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  short sVar3;
  ulonglong uVar4;
  int iVar5;
  ulonglong uVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  iVar5 = (int)param_1[10];
  uVar6 = 0;
  do {
    uVar4 = uVar6 + 1;
    *(char *)(uVar6 + param_1[2]) = (char)iVar5;
    iVar5 = iVar5 >> 8;
    uVar6 = uVar4;
  } while (uVar4 < 4);
  uVar6 = 0;
  uVar4 = param_1[0xc] - param_1[0xb] >> 1;
  if (uVar4 != 0) {
    do {
      sVar3 = *(short *)(param_1[0xb] + uVar6 * 2);
      uVar2 = 0;
      do {
        uVar2 = uVar2 + 1;
        *(char *)(param_1[2] + (longlong)((int)uVar6 * 2 + 4) + -1 + uVar2) = (char)sVar3;
        sVar3 = sVar3 >> 8;
      } while (uVar2 < 2);
      uVar6 = uVar6 + 1;
    } while (uVar6 < uVar4);
  }
  FUN_180026200(param_1,param_2);
  return;
}

