
void FUN_18002a8d0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  short sVar8;
  longlong lVar9;
  
  uVar3 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar3);
  sVar8 = (short)param_1[10];
  uVar6 = 0;
  do {
    uVar7 = uVar6 + 1;
    *(char *)(uVar6 + param_1[2]) = (char)sVar8;
    sVar8 = sVar8 >> 8;
    uVar6 = uVar7;
  } while (uVar7 < 2);
  sVar8 = *(short *)((longlong)param_1 + 0x52);
  uVar6 = 0;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 1 + uVar6) = (char)sVar8;
    sVar8 = sVar8 >> 8;
  } while (uVar6 < 2);
  lVar9 = param_1[5];
  sVar8 = (short)param_1[0xe];
  uVar6 = 0;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + (longlong)((int)lVar9 + -2) + -1 + uVar6) = (char)sVar8;
    sVar8 = sVar8 >> 8;
  } while (uVar6 < 2);
  uVar6 = 0;
  uVar7 = param_1[0xc] - param_1[0xb] >> 3;
  if (uVar7 != 0) {
    lVar9 = 0;
    do {
      lVar1 = param_1[0xb];
      lVar2 = param_1[2];
      sVar8 = *(short *)(lVar1 + uVar6 * 8);
      uVar4 = 0;
      do {
        *(char *)(uVar4 + 4 + lVar2 + lVar9) = (char)sVar8;
        uVar4 = uVar4 + 1;
        sVar8 = sVar8 >> 8;
      } while (uVar4 < 2);
      iVar5 = *(int *)(lVar1 + uVar6 * 8 + 4);
      uVar4 = 0;
      do {
        *(char *)(lVar2 + lVar9 + 6 + uVar4) = (char)iVar5;
        uVar4 = uVar4 + 1;
        iVar5 = iVar5 >> 8;
      } while (uVar4 < 4);
      uVar6 = uVar6 + 1;
      lVar9 = lVar9 + 6;
    } while (uVar6 < uVar7);
  }
  FUN_180026200(param_1,param_2);
  return;
}

