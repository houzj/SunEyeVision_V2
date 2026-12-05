
void FUN_18002bc80(longlong *param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  int iVar3;
  int iVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  short sVar9;
  
  uVar5 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar5);
  sVar9 = (short)param_1[10];
  uVar8 = 0;
  uVar6 = uVar8;
  do {
    uVar7 = uVar6 + 1;
    *(char *)(uVar6 + param_1[2]) = (char)sVar9;
    sVar9 = sVar9 >> 8;
    uVar6 = uVar7;
  } while (uVar7 < 2);
  sVar9 = *(short *)((longlong)param_1 + 0x52);
  uVar6 = uVar8;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 1 + uVar6) = (char)sVar9;
    sVar9 = sVar9 >> 8;
  } while (uVar6 < 2);
  *(undefined1 *)(param_1[2] + 4) = *(undefined1 *)((longlong)param_1 + 0x54);
  *(undefined1 *)(param_1[2] + 5) = *(undefined1 *)((longlong)param_1 + 0x55);
  sVar9 = *(short *)((longlong)param_1 + 0x56);
  uVar6 = uVar8;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 5 + uVar6) = (char)sVar9;
    sVar9 = sVar9 >> 8;
  } while (uVar6 < 2);
  lVar2 = param_1[0xb];
  iVar4 = (int)param_1[0xc] - (int)lVar2;
  if (iVar4 != 0) {
    do {
      puVar1 = (undefined1 *)(uVar8 + lVar2);
      iVar3 = (int)uVar8;
      uVar8 = uVar8 + 1;
      *(undefined1 *)((longlong)(iVar3 + 8) + param_1[2]) = *puVar1;
    } while (uVar8 < (ulonglong)(longlong)iVar4);
  }
  FUN_180026200(param_1,param_2);
  return;
}

