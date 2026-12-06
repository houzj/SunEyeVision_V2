
void FUN_180028af0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  int iVar10;
  undefined1 local_res8 [8];
  
  uVar4 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar4);
  iVar10 = (int)param_1[10];
  uVar8 = 0;
  uVar7 = uVar8;
  do {
    uVar5 = uVar7 + 1;
    *(char *)(uVar7 + param_1[2]) = (char)iVar10;
    iVar10 = iVar10 >> 8;
    uVar7 = uVar5;
  } while (uVar5 < 4);
  iVar10 = *(int *)((longlong)param_1 + 0x54);
  uVar7 = uVar8;
  do {
    uVar7 = uVar7 + 1;
    *(char *)(param_1[2] + 3 + uVar7) = (char)iVar10;
    iVar10 = iVar10 >> 8;
  } while (uVar7 < 4);
  lVar1 = param_1[8];
  lVar2 = param_1[7];
  uVar9 = 8;
  uVar7 = uVar8;
  uVar5 = uVar8;
  if (*(int *)((longlong)param_1 + 0x54) != 0) {
    do {
      lVar6 = FUN_180026f80(param_1[0xb] + uVar5,param_1[2] + uVar9);
      uVar9 = uVar9 + lVar6;
      if (uVar8 < (ulonglong)(lVar1 - lVar2 >> 3)) {
        uVar3 = *(ulonglong *)(param_1[7] + uVar8 * 8);
        if (uVar9 == uVar3) {
          uVar8 = uVar8 + 1;
        }
        else if (uVar3 < uVar9) {
          FUN_180034a80(param_1 + 2,local_res8,param_1[2] + uVar3,1,param_1[0xb] + 0x30 + uVar5);
          param_1[3] = param_1[3] + -1;
          uVar8 = uVar8 + 1;
          uVar9 = uVar9 + 1;
        }
      }
      uVar7 = uVar7 + 1;
      uVar5 = uVar5 + 0x38;
    } while (uVar7 < (ulonglong)(longlong)*(int *)((longlong)param_1 + 0x54));
  }
  FUN_180026200(param_1,param_2);
  return;
}

