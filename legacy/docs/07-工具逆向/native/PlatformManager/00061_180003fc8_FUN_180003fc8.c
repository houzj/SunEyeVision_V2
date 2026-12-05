
undefined8 FUN_180003fc8(byte *param_1,uint param_2,undefined8 param_3)

{
  uint uVar1;
  byte bVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar7;
  uint uVar8;
  byte *pbVar9;
  undefined8 uStackX_20;
  
  if (param_2 < 3) {
    return 7;
  }
  uVar7 = 2;
  if ((*param_1 & 0x1f) != 2) {
    return 7;
  }
  bVar2 = param_1[1];
  uVar8 = (uint)bVar2;
  if ((char)bVar2 < '\0') {
    uVar6 = uVar8 & 0x7f;
    if (((param_2 < uVar6 + 2) || (4 < uVar6)) || ((bVar2 & 0x7f) == 0)) {
      return 7;
    }
    uVar8 = 0;
    pbVar9 = param_1 + 2;
    uVar1 = uVar6 + 2;
    uVar7 = (ulonglong)uVar1;
    do {
      bVar2 = *pbVar9;
      pbVar9 = pbVar9 + 1;
      uVar8 = uVar8 << 8 | (uint)bVar2;
      uVar6 = uVar6 - 1;
    } while (uVar6 != 0);
    if (param_2 < uVar8 + uVar1) {
      return 7;
    }
    pbVar9 = param_1 + uVar7;
  }
  else {
    if (param_2 < bVar2 + 2) {
      return 7;
    }
    pbVar9 = param_1 + 2;
  }
  uVar5 = (*pcRam0000000180853630)(param_3,pbVar9,uVar8);
  if ((int)uVar5 != 0) {
    return uVar5;
  }
  if ((param_1[uVar7] & 0x80) == 0) {
    return 0;
  }
  iVar3 = (*pcRam00000001808535a0)(&uStackX_20);
  if (iVar3 == 0) {
    uVar4 = (*pcRam00000001808535f8)(param_3);
    iVar3 = (*pcRam0000000180853608)(uStackX_20,uVar4);
    if ((iVar3 == 0) && (iVar3 = (*pcRam0000000180853648)(param_3,uStackX_20,param_3), iVar3 == 0))
    {
      (*pcRam00000001808535b0)(uStackX_20);
      return 0;
    }
    (*pcRam00000001808535b0)(uStackX_20);
  }
  return 0xd;
}

