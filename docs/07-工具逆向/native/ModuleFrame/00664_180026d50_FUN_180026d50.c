
longlong FUN_180026d50(longlong *param_1,byte *param_2,ulonglong param_3)

{
  byte bVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  int iVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  ushort local_res18 [8];
  wchar_t *local_48 [4];
  
  if (param_3 != 0) {
    bVar1 = *param_2;
    if ((char)param_1[6] == -1) {
      *(byte *)(param_1 + 6) = bVar1;
    }
    iVar5 = (int)param_3;
    if ((*(byte *)(param_1 + 6) & 1) == 0) {
      lVar4 = 1;
      if (*(short *)((longlong)param_1 + 0x32) != 0) {
        lVar4 = 3;
      }
      if (*(int *)((longlong)param_1 + 0x34) != 0) {
        lVar4 = lVar4 + 4;
      }
      local_res18[0] = local_res18[0] & 0xff00;
      lVar8 = param_1[4] - param_1[3];
      FUN_1800310d0(param_1 + 3,lVar8 + param_3,local_res18);
      if ((bVar1 & 1) == 0) {
        lVar2 = param_1[3];
        uVar7 = 0;
        if (iVar5 != 0) {
          do {
            iVar3 = (int)uVar7;
            *(undefined1 *)(lVar2 + lVar8 + uVar7) = 0;
            uVar7 = uVar7 + 1;
            *(byte *)(lVar2 + lVar8 + -1 + uVar7) = param_2[iVar3 + (int)lVar4];
          } while (uVar7 < (ulonglong)(longlong)iVar5);
        }
        lVar4 = lVar4 + param_3;
      }
      else {
        FUN_180032530(local_48,param_3);
        FUN_180021130(param_2,local_48[0],lVar4,param_3 & 0xffffffff);
        wcstombs((char *)(lVar8 + param_1[3]),local_48[0],param_3);
        lVar4 = lVar4 + param_3 * 2;
        if (local_48[0] != (wchar_t *)0x0) {
          operator_delete(local_48[0]);
        }
      }
      if (*(short *)((longlong)param_1 + 0x32) != 0) {
        lVar4 = lVar4 + ((int)*(short *)((longlong)param_1 + 0x32) << 2);
      }
    }
    else {
      lVar4 = 1;
      if (*(short *)((longlong)param_1 + 0x32) != 0) {
        lVar4 = 3;
      }
      if (*(int *)((longlong)param_1 + 0x34) != 0) {
        lVar4 = lVar4 + 4;
      }
      uVar7 = 0;
      local_res18[0] = 0;
      lVar8 = param_1[1] - *param_1 >> 1;
      FUN_180032850(param_1,lVar8 + param_3,local_res18);
      if ((bVar1 & 1) == 0) {
        FUN_180030de0(local_48,param_3);
        if (iVar5 != 0) {
          do {
            *(char *)(uVar7 + (longlong)local_48[0]) = '\0';
            uVar6 = uVar7 + 1;
            *(byte *)(uVar7 + (longlong)local_48[0]) = param_2[(int)uVar7 + (int)lVar4];
            uVar7 = uVar6;
          } while (uVar6 < (ulonglong)(longlong)iVar5);
        }
        mbstowcs((wchar_t *)(*param_1 + lVar8 * 2),(char *)local_48[0],param_3);
        lVar4 = lVar4 + param_3;
        if (local_48[0] != (wchar_t *)0x0) {
          operator_delete(local_48[0]);
        }
      }
      else {
        FUN_180021130(param_2,*param_1 + lVar8 * 2,lVar4,param_3 & 0xffffffff);
        lVar4 = lVar4 + param_3 * 2;
      }
      if (*(short *)((longlong)param_1 + 0x32) != 0) {
        lVar4 = lVar4 + ((int)*(short *)((longlong)param_1 + 0x32) << 2);
      }
    }
    if (*(int *)((longlong)param_1 + 0x34) != 0) {
      lVar4 = lVar4 + *(int *)((longlong)param_1 + 0x34);
    }
    return lVar4;
  }
  return 0;
}

