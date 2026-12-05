
undefined4 FUN_180002794(longlong param_1,int param_2,longlong param_3,int param_4,int *param_5)

{
  char cVar1;
  char cVar2;
  uint uVar3;
  undefined4 uVar4;
  char *pcVar5;
  int iVar6;
  uint uVar7;
  longlong lVar8;
  int iVar9;
  longlong lVar10;
  int iVar11;
  longlong lVar12;
  ulonglong uVar13;
  undefined1 *puVar14;
  char *pcVar15;
  undefined4 auStackX_10 [2];
  longlong lStackX_18;
  
  lVar10 = (longlong)param_2;
  if (param_2 == 0) {
    *param_5 = 0;
  }
  else {
    if (param_1 == 0) {
      return 6;
    }
    lVar12 = 3;
    uVar7 = param_2 >> 0x1f & 3;
    uVar3 = param_2 + uVar7;
    if ((uVar3 & 3) != uVar7) {
      return 7;
    }
    pcVar15 = (char *)(lVar10 + -1 + param_1);
    iVar9 = 0;
    lVar8 = 2;
    pcVar5 = pcVar15;
    do {
      if (*pcVar5 == '=') {
        iVar9 = iVar9 + 1;
      }
      pcVar5 = pcVar5 + -1;
      lVar8 = lVar8 + -1;
    } while (lVar8 != 0);
    iVar6 = ((int)uVar3 >> 2) * 3 - iVar9;
    if (param_3 == 0) {
      *param_5 = iVar6;
    }
    else {
      if (param_4 < iVar6) {
        return 4;
      }
      iVar6 = 0;
      lStackX_18 = param_3;
      if (0 < param_2 + -4) {
        puVar14 = (undefined1 *)(param_3 + 1);
        pcVar15 = (char *)(param_1 + 2);
        uVar3 = (param_2 - 5U >> 2) + 1;
        uVar13 = (ulonglong)uVar3;
        iVar6 = uVar3 * 3;
        do {
          uVar4 = func_0x000180002540(CONCAT71(pcVar15[-1] >> 7,
                                               *(undefined1 *)((longlong)pcVar15[-2] + 0x180852210))
                                      ,CONCAT71(*pcVar15 >> 7,
                                                *(undefined1 *)((longlong)pcVar15[-1] + 0x180852210)
                                               ),
                                      CONCAT71(pcVar15[1] >> 7,
                                               *(undefined1 *)((longlong)*pcVar15 + 0x180852210)),
                                      *(undefined1 *)((longlong)pcVar15[1] + 0x180852210));
          pcVar15 = pcVar15 + 4;
          puVar14[-1] = (char)uVar4;
          puVar14[1] = (char)((uint)uVar4 >> 0x10);
          *puVar14 = (char)((uint)uVar4 >> 8);
          puVar14 = puVar14 + lVar12;
          uVar13 = uVar13 - 1;
        } while (uVar13 != 0);
        pcVar15 = (char *)(lVar10 + -1 + param_1);
      }
      lVar8 = lStackX_18;
      iVar11 = (int)lVar12;
      cVar1 = *(char *)(lVar10 + -2 + param_1);
      cVar2 = *(char *)(lVar10 + -3 + param_1);
      auStackX_10[0] =
           func_0x000180002540(CONCAT71(0x1808522,
                                        *(undefined1 *)
                                         ((longlong)*(char *)(lVar10 + -4 + param_1) + 0x180852210))
                               ,CONCAT71(cVar2 >> 7,*(undefined1 *)((longlong)cVar2 + 0x180852210)),
                               CONCAT71(cVar1 >> 7,*(undefined1 *)((longlong)cVar1 + 0x180852210)),
                               CONCAT71(*pcVar15 >> 7,
                                        *(undefined1 *)((longlong)*pcVar15 + 0x180852210)));
      iVar11 = iVar11 - iVar9;
      if (0 < iVar11) {
        func_0x000180746604(iVar6 + lVar8,auStackX_10,iVar11);
        iVar6 = iVar6 + iVar11;
      }
      if (param_5 != (int *)0x0) {
        *param_5 = iVar6;
      }
    }
  }
  return 0;
}

