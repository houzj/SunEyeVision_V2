
void FUN_1800294b0(longlong *param_1,undefined8 param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  int iVar3;
  ulonglong uVar4;
  short sVar5;
  int iVar6;
  
  (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2);
  sVar5 = (short)param_1[10];
  uVar2 = 0;
  do {
    uVar4 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar2 = uVar4;
  } while (uVar4 < 2);
  uVar4 = 0;
  iVar6 = 2;
  uVar2 = param_1[0xc] - param_1[0xb] >> 2;
  if (uVar2 != 0) {
    do {
      uVar1 = 0;
      iVar3 = *(int *)(param_1[0xb] + uVar4 * 4);
      do {
        uVar1 = uVar1 + 1;
        *(char *)(param_1[2] + (longlong)iVar6 + -1 + uVar1) = (char)iVar3;
        iVar3 = iVar3 >> 8;
      } while (uVar1 < 4);
      uVar1 = 0;
      sVar5 = *(short *)(param_1[0xe] + uVar4 * 2);
      do {
        uVar1 = uVar1 + 1;
        *(char *)(param_1[2] + (longlong)(iVar6 + 4) + -1 + uVar1) = (char)sVar5;
        sVar5 = sVar5 >> 8;
      } while (uVar1 < 2);
      sVar5 = *(short *)(param_1[0x11] + uVar4 * 2);
      uVar1 = 0;
      do {
        uVar1 = uVar1 + 1;
        *(char *)(param_1[2] + (longlong)(iVar6 + 6) + -1 + uVar1) = (char)sVar5;
        sVar5 = sVar5 >> 8;
      } while (uVar1 < 2);
      uVar4 = uVar4 + 1;
      iVar6 = iVar6 + 8;
    } while (uVar4 < uVar2);
  }
  FUN_180026200(param_1,param_2);
  return;
}

