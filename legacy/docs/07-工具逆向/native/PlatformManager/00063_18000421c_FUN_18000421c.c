
undefined8 FUN_18000421c(byte *param_1,uint param_2,byte *param_3,uint *param_4)

{
  byte bVar1;
  longlong lVar2;
  ulonglong uVar3;
  byte bVar4;
  byte *pbVar5;
  uint uVar6;
  uint uVar7;
  int iVar8;
  ulonglong uVar9;
  
  uVar9 = 2;
  if ((1 < param_2) && ((bVar4 = *param_1 & 0x1f, bVar4 == 4 || (bVar4 == 3)))) {
    bVar1 = param_1[1];
    uVar3 = 0;
    if ((char)bVar1 < '\0') {
      uVar7 = bVar1 & 0x7f;
      if ((bVar1 & 0x7f) == 0) {
        return 7;
      }
      if (3 < uVar7) {
        return 7;
      }
      if (param_2 < uVar7 + 1) {
        return 7;
      }
      pbVar5 = param_1 + 2;
      uVar9 = (ulonglong)(uVar7 + 2);
      do {
        bVar1 = *pbVar5;
        pbVar5 = pbVar5 + 1;
        uVar3 = (ulonglong)((int)uVar3 << 8 | (uint)bVar1);
        uVar7 = uVar7 - 1;
      } while (uVar7 != 0);
    }
    else {
      uVar3 = (ulonglong)(bVar1 & 0x7f);
    }
    iVar8 = (int)uVar9;
    if (bVar4 == 3) {
      if (param_1[uVar9] != 0) {
        return 7;
      }
      iVar8 = iVar8 + 1;
      uVar3 = (ulonglong)((int)uVar3 - 1);
    }
    uVar7 = (uint)uVar3;
    if (*param_4 < uVar7) {
      *param_4 = uVar7;
      return 6;
    }
    if (uVar7 + iVar8 <= param_2) {
      uVar6 = 0;
      if (uVar7 != 0) {
        lVar2 = (longlong)iVar8 - (longlong)param_3;
        do {
          *param_3 = (param_1 + lVar2)[(longlong)param_3];
          param_3 = param_3 + 1;
          uVar3 = uVar3 - 1;
          uVar6 = uVar7;
        } while (uVar3 != 0);
      }
      *param_4 = uVar6;
      return 0;
    }
  }
  return 7;
}

