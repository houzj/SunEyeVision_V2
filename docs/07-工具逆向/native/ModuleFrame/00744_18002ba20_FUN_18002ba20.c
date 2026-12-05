
void FUN_18002ba20(longlong *param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  int iVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  short sVar9;
  
  uVar4 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar4);
  sVar9 = (short)param_1[10];
  uVar8 = 0;
  uVar5 = uVar8;
  do {
    uVar7 = uVar5 + 1;
    *(char *)(uVar5 + param_1[2]) = (char)sVar9;
    sVar9 = sVar9 >> 8;
    uVar5 = uVar7;
  } while (uVar7 < 2);
  sVar9 = *(short *)((longlong)param_1 + 0x52);
  uVar5 = uVar8;
  do {
    uVar5 = uVar5 + 1;
    *(char *)(param_1[2] + 1 + uVar5) = (char)sVar9;
    sVar9 = sVar9 >> 8;
  } while (uVar5 < 2);
  *(undefined1 *)(param_1[2] + 4) = *(undefined1 *)((longlong)param_1 + 0x54);
  *(undefined1 *)(param_1[2] + 5) = *(undefined1 *)((longlong)param_1 + 0x55);
  sVar9 = *(short *)((longlong)param_1 + 0x56);
  uVar5 = uVar8;
  do {
    uVar5 = uVar5 + 1;
    *(char *)(param_1[2] + 5 + uVar5) = (char)sVar9;
    sVar9 = sVar9 >> 8;
  } while (uVar5 < 2);
  iVar6 = (int)param_1[0xb];
  uVar5 = uVar8;
  do {
    uVar5 = uVar5 + 1;
    *(char *)(param_1[2] + 7 + uVar5) = (char)iVar6;
    iVar6 = iVar6 >> 8;
  } while (uVar5 < 4);
  lVar2 = param_1[0xc];
  iVar6 = (int)param_1[0xd] - (int)lVar2;
  if (iVar6 != 0) {
    do {
      puVar1 = (undefined1 *)(uVar8 + lVar2);
      iVar3 = (int)uVar8;
      uVar8 = uVar8 + 1;
      *(undefined1 *)((longlong)(iVar3 + 0xc) + param_1[2]) = *puVar1;
    } while (uVar8 < (ulonglong)(longlong)iVar6);
  }
  FUN_180026200(param_1,param_2);
  return;
}

