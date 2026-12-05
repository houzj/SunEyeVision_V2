
longlong FUN_180026b00(longlong *param_1,undefined1 *param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  ushort uVar5;
  longlong lVar6;
  ulonglong uVar7;
  ushort *puVar8;
  ulonglong uVar9;
  
  if ((char)param_1[2] == '\0') {
    if (param_1[1] != 0) {
      lVar6 = -1;
      do {
        lVar4 = lVar6;
        lVar6 = lVar4 + 1;
      } while (*(char *)(param_1[1] + lVar6) != '\0');
      *param_2 = (char)lVar6;
      uVar7 = 0;
      param_2[1] = (char)param_1[2];
      lVar2 = param_1[1];
      if ((int)lVar6 != 0) {
        do {
          puVar1 = (undefined1 *)(uVar7 + lVar2);
          iVar3 = (int)uVar7;
          uVar7 = uVar7 + 1;
          param_2[iVar3 + 2] = *puVar1;
        } while (uVar7 < (ulonglong)(longlong)(int)lVar6);
      }
      return lVar4 + 3;
    }
  }
  else if (*param_1 != 0) {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (*(short *)(*param_1 + uVar7 * 2) != 0);
    *param_2 = (char)uVar7;
    param_2[1] = (char)param_1[2];
    puVar8 = (ushort *)*param_1;
    if (0 < (int)uVar7) {
      lVar6 = 2 - (longlong)puVar8;
      uVar9 = uVar7 & 0xffffffff;
      do {
        uVar5 = *puVar8;
        lVar4 = 0;
        do {
          *(char *)((longlong)puVar8 + (longlong)(param_2 + lVar4 + lVar6)) = (char)uVar5;
          lVar4 = lVar4 + 1;
          uVar5 = uVar5 >> 8;
        } while (lVar4 < 2);
        puVar8 = puVar8 + 1;
        uVar9 = uVar9 - 1;
      } while (uVar9 != 0);
    }
    return uVar7 * 2 + 2;
  }
  *param_2 = 0;
  param_2[1] = (char)param_1[2];
  return 2;
}

