
longlong FUN_180026f80(longlong *param_1,longlong param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  int iVar3;
  ulonglong uVar4;
  ushort uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ushort *puVar8;
  ulonglong uVar9;
  
  if ((*(byte *)(param_1 + 6) & 1) == 0) {
    *(undefined1 *)(param_1 + 6) = 0;
    if (param_1[3] != param_1[4]) {
      uVar9 = param_1[4] - param_1[3];
      uVar7 = 0;
      uVar4 = uVar7;
      uVar6 = uVar9;
      do {
        *(char *)(uVar4 + param_2) = (char)uVar6;
        uVar4 = uVar4 + 1;
        uVar6 = uVar6 >> 8;
      } while (uVar4 < 2);
      *(char *)(param_2 + 2) = (char)param_1[6];
      lVar2 = param_1[3];
      if ((int)uVar9 != 0) {
        do {
          puVar1 = (undefined1 *)(uVar7 + lVar2);
          iVar3 = (int)uVar7;
          uVar7 = uVar7 + 1;
          *(undefined1 *)((iVar3 + 3) + param_2) = *puVar1;
        } while (uVar7 < (ulonglong)(longlong)(int)uVar9);
      }
      return uVar9 + 3;
    }
    uVar4 = 0;
    do {
      *(undefined1 *)(uVar4 + param_2) = 0;
      uVar4 = uVar4 + 1;
    } while (uVar4 < 2);
  }
  else {
    *(undefined1 *)(param_1 + 6) = 1;
    if (*param_1 != param_1[1]) {
      uVar9 = param_1[1] - *param_1 >> 1;
      uVar4 = 0;
      uVar6 = uVar9;
      do {
        *(char *)(uVar4 + param_2) = (char)uVar6;
        uVar4 = uVar4 + 1;
        uVar6 = uVar6 >> 8;
      } while (uVar4 < 2);
      *(char *)(param_2 + 2) = (char)param_1[6];
      puVar8 = (ushort *)*param_1;
      if (0 < (int)uVar9) {
        param_2 = param_2 - (longlong)puVar8;
        uVar4 = uVar9 & 0xffffffff;
        do {
          uVar5 = *puVar8;
          uVar6 = 0;
          do {
            *(char *)((longlong)puVar8 + uVar6 + param_2 + 3) = (char)uVar5;
            uVar6 = uVar6 + 1;
            uVar5 = uVar5 >> 8;
          } while ((longlong)uVar6 < 2);
          puVar8 = puVar8 + 1;
          uVar4 = uVar4 - 1;
        } while (uVar4 != 0);
      }
      return uVar9 * 2 + 3;
    }
    uVar4 = 0;
    do {
      *(undefined1 *)(uVar4 + param_2) = 0;
      uVar4 = uVar4 + 1;
    } while (uVar4 < 2);
  }
  *(char *)(param_2 + 2) = (char)param_1[6];
  return 3;
}

