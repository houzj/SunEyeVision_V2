
void FUN_180029c50(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  int iVar6;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  iVar6 = (int)param_1[10];
  uVar3 = 0;
  do {
    uVar4 = uVar3 + 1;
    *(char *)(uVar3 + param_1[2]) = (char)iVar6;
    iVar6 = iVar6 >> 8;
    uVar3 = uVar4;
  } while (uVar4 < 4);
  uVar3 = param_1[0xb];
  uVar4 = 0;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 3 + uVar4) = (char)uVar3;
    uVar3 = uVar3 >> 8;
  } while (uVar4 < 4);
  uVar3 = param_1[0xc];
  uVar4 = 0;
  do {
    uVar4 = uVar4 + 1;
    *(char *)(param_1[2] + 7 + uVar4) = (char)uVar3;
    uVar3 = uVar3 >> 8;
  } while (uVar4 < 4);
  iVar6 = (int)param_1[0xd];
  uVar3 = 0;
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 0xb + uVar3) = (char)iVar6;
    iVar6 = iVar6 >> 8;
  } while (uVar3 < 4);
  uVar3 = 0;
  uVar4 = param_1[0xf] - param_1[0xe] >> 3;
  if (uVar4 != 0) {
    do {
      uVar5 = *(ulonglong *)(param_1[0xe] + uVar3 * 8);
      uVar2 = 0;
      do {
        uVar2 = uVar2 + 1;
        *(char *)(param_1[2] + (longlong)((int)uVar3 * 4 + 0x10) + -1 + uVar2) = (char)uVar5;
        uVar5 = uVar5 >> 8;
      } while (uVar2 < 4);
      uVar3 = uVar3 + 1;
    } while (uVar3 < uVar4);
  }
  FUN_180026200(param_1,param_2);
  return;
}

