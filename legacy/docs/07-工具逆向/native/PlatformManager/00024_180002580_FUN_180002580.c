
undefined8 FUN_180002580(longlong param_1,int param_2,undefined1 *param_3,int param_4,uint *param_5)

{
  uint uVar1;
  ulonglong uVar2;
  undefined7 uVar3;
  int iVar4;
  ulonglong uVar5;
  uint uVar6;
  longlong lVar7;
  uint uVar8;
  undefined1 *puVar10;
  undefined1 *puVar11;
  ulonglong uVar9;
  
  if (param_2 == 0) {
    *param_5 = 0;
  }
  else {
    uVar8 = param_2 + (param_2 / 3 + (param_2 >> 0x1f) +
                      (int)(((longlong)param_2 / 3 + ((longlong)param_2 >> 0x3f) & 0xffffffffU) >>
                           0x1f)) * -3;
    uVar9 = (ulonglong)uVar8;
    param_2 = param_2 - uVar8;
    iVar4 = param_2 / 3 + (param_2 >> 0x1f) +
            (int)(((longlong)param_2 / 3 + ((longlong)param_2 >> 0x3f) & 0xffffffffU) >> 0x1f);
    if ((int)uVar8 < 1) {
      uVar6 = iVar4 * 4;
    }
    else {
      uVar6 = iVar4 * 4 + 4;
    }
    uVar5 = (ulonglong)uVar6;
    if (param_3 == (undefined1 *)0x0) {
      *param_5 = uVar6;
    }
    else {
      if (param_4 < (int)uVar6) {
        return 4;
      }
      uVar6 = 0;
      iVar4 = 0;
      uVar2 = (ulonglong)param_2;
      if (0 < param_2) {
        uVar2 = uVar2 - 1;
        puVar11 = (undefined1 *)(param_1 + 1);
        uVar5 = uVar2 / 3;
        lVar7 = uVar5 + 1;
        iVar4 = (int)lVar7 * 3;
        puVar10 = param_3;
        do {
          uVar1 = func_0x0001800024f4(CONCAT71((int7)(uVar2 >> 8),puVar11[-1]),
                                      CONCAT71((int7)(uVar5 >> 8),*puVar11),puVar11[1]);
          uVar8 = (uint)uVar9;
          uVar6 = uVar6 + 4;
          puVar11 = puVar11 + 3;
          *puVar10 = (&UNK_180776690)[(byte)uVar1];
          puVar10[1] = (&UNK_180776690)[uVar1 >> 8 & 0xff];
          lVar7 = lVar7 + -1;
          uVar5 = (ulonglong)(uVar1 >> 0x10 & 0xff);
          puVar10[2] = (&UNK_180776690)[uVar5];
          uVar2 = (ulonglong)(uVar1 >> 0x18);
          puVar10[3] = (&UNK_180776690)[uVar2];
          puVar10 = puVar10 + 4;
        } while (lVar7 != 0);
      }
      if (uVar8 != 0) {
        uVar3 = (undefined7)(uVar2 >> 8);
        if (uVar8 == 1) {
          uVar8 = func_0x0001800024f4(CONCAT71(uVar3,*(undefined1 *)(iVar4 + param_1)),0,0);
          param_3[(int)uVar6] = (&UNK_180776690)[(byte)uVar8];
          param_3[(int)(uVar6 + 1)] = (&UNK_180776690)[uVar8 >> 8 & 0xff];
          param_3[(int)(uVar6 + 2)] = 0x3d;
        }
        else {
          if (uVar8 != 2) {
            return 1;
          }
          uVar8 = func_0x0001800024f4(CONCAT71(uVar3,*(undefined1 *)(iVar4 + param_1)),
                                      CONCAT71((int7)(uVar5 >> 8),
                                               *(undefined1 *)((longlong)iVar4 + 1 + param_1)),0);
          param_3[(int)uVar6] = (&UNK_180776690)[(byte)uVar8];
          param_3[(int)(uVar6 + 1)] = (&UNK_180776690)[uVar8 >> 8 & 0xff];
          param_3[(int)(uVar6 + 2)] = (&UNK_180776690)[uVar8 >> 0x10 & 0xff];
        }
        iVar4 = uVar6 + 3;
        uVar6 = uVar6 + 4;
        param_3[iVar4] = 0x3d;
      }
      param_3[(int)uVar6] = 0;
      if (param_5 != (uint *)0x0) {
        *param_5 = uVar6;
      }
    }
  }
  return 0;
}

