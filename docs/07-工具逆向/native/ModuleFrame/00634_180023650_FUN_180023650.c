
void FUN_180023650(longlong *param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int *piVar3;
  ulonglong uVar4;
  int iVar5;
  ulonglong uVar6;
  longlong lVar7;
  
  uVar2 = 0;
  if (*(int *)((longlong)param_1 + 0x194) != 0) {
    piVar3 = (int *)((longlong)param_1 + 0x1b4);
    do {
      uVar6 = 0;
      lVar7 = uVar2 << 9;
      do {
        uVar4 = 0;
        iVar5 = *(int *)(lVar7 + param_1[0x6f]);
        lVar1 = *param_1;
        do {
          *(char *)((int)uVar6 * 4 + lVar1 + uVar4) = (char)iVar5;
          uVar4 = uVar4 + 1;
          iVar5 = iVar5 >> 8;
        } while (uVar4 < 4);
        uVar6 = uVar6 + 1;
        lVar7 = lVar7 + 4;
      } while (uVar6 < 0x80);
      FUN_180021560(param_1 + 3,(longlong)(*piVar3 + 1));
      uVar2 = uVar2 + 1;
      piVar3 = piVar3 + 1;
    } while (uVar2 < (ulonglong)(longlong)*(int *)((longlong)param_1 + 0x194));
  }
  uVar2 = 0;
  if ((int)param_1[0x36] != 0) {
    lVar7 = 0xda00;
    do {
      uVar6 = 0;
      do {
        uVar4 = 0;
        iVar5 = *(int *)(lVar7 + param_1[0x6f]);
        lVar1 = *param_1;
        do {
          *(char *)((int)uVar6 * 4 + lVar1 + uVar4) = (char)iVar5;
          uVar4 = uVar4 + 1;
          iVar5 = iVar5 >> 8;
        } while (uVar4 < 4);
        uVar6 = uVar6 + 1;
        lVar7 = lVar7 + 4;
      } while (uVar6 < 0x80);
      FUN_180021560(param_1 + 3,(longlong)*(int *)((longlong)param_1 + 0x1ac) + 1 + uVar2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < (ulonglong)(longlong)(int)param_1[0x36]);
  }
  uVar2 = 0;
  if ((int)param_1[0x35] != 0) {
    do {
      uVar6 = 0;
      lVar7 = uVar2 << 9;
      do {
        iVar5 = *(int *)(lVar7 + param_1[0x72]);
        uVar4 = 0;
        lVar1 = *param_1;
        do {
          *(char *)((int)uVar6 * 4 + lVar1 + uVar4) = (char)iVar5;
          uVar4 = uVar4 + 1;
          iVar5 = iVar5 >> 8;
        } while (uVar4 < 4);
        uVar6 = uVar6 + 1;
        lVar7 = lVar7 + 4;
      } while (uVar6 < 0x80);
      FUN_180021560(param_1 + 3,(longlong)*(int *)((longlong)param_1 + 0x1a4) + 1 + uVar2,*param_1);
      uVar2 = uVar2 + 1;
    } while (uVar2 < (ulonglong)(longlong)(int)param_1[0x35]);
  }
  return;
}

