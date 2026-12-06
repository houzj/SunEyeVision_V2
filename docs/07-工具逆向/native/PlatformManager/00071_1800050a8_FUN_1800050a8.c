
ulonglong FUN_1800050a8(undefined8 param_1,undefined1 *param_2,uint *param_3)

{
  undefined1 uVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  undefined1 uVar5;
  uint uVar6;
  int iVar7;
  undefined1 *puVar8;
  uint auStackX_20 [2];
  undefined8 auStack_38 [2];
  
  uVar4 = FUN_18000673c(param_1,auStackX_20);
  if ((int)uVar4 != 0) {
    return uVar4;
  }
  if (*param_3 < auStackX_20[0]) {
    *param_3 = auStackX_20[0];
    return 6;
  }
  iVar2 = (*pcRam00000001808535f0)(param_1,0);
  if (iVar2 == -1) {
    iVar7 = 0;
    uVar6 = (*pcRam00000001808535f8)(param_1);
    uVar6 = (uVar6 - (uVar6 & 7)) + 8 >> 3;
    iVar2 = (*pcRam0000000180853600)(param_1);
    iVar3 = (*pcRam00000001808535f8)(param_1);
    if ((iVar2 + 1 == iVar3) && (uVar4 = (*pcRam00000001808535f8)(param_1), (uVar4 & 7) == 0)) {
      uVar6 = uVar6 - 1;
    }
  }
  else {
    uVar4 = (*pcRam00000001808535f8)();
    if (((uVar4 & 7) == 0) || (iVar2 = (*pcRam00000001808535f0)(param_1,0), iVar2 == 0)) {
      iVar7 = 1;
    }
    else {
      iVar7 = 0;
    }
    iVar2 = (*pcRam0000000180853620)(param_1);
    uVar6 = iVar7 + iVar2;
  }
  *param_2 = 2;
  uVar5 = (undefined1)uVar6;
  if (uVar6 < 0x80) {
    param_2[1] = uVar5;
    puVar8 = param_2 + 2;
  }
  else if (uVar6 < 0x100) {
    param_2[1] = 0x81;
    param_2[2] = uVar5;
    puVar8 = param_2 + 3;
  }
  else {
    uVar1 = (undefined1)(uVar6 >> 8);
    if (uVar6 < 0x10000) {
      param_2[1] = 0x82;
      puVar8 = param_2 + 4;
      param_2[2] = uVar1;
      param_2[3] = uVar5;
    }
    else {
      if (0xffffff < uVar6) {
        return 0x10;
      }
      param_2[1] = 0x83;
      param_2[2] = (char)(uVar6 >> 0x10);
      puVar8 = param_2 + 5;
      param_2[3] = uVar1;
      param_2[4] = uVar5;
    }
  }
  if (iVar7 != 0) {
    *puVar8 = 0;
    puVar8 = puVar8 + 1;
  }
  iVar2 = (*pcRam00000001808535f0)(param_1,0);
  if (iVar2 == 1) {
    uVar4 = (*pcRam0000000180853628)(param_1,puVar8);
    if ((int)uVar4 != 0) {
      return uVar4;
    }
  }
  else {
    iVar2 = (*pcRam00000001808535f0)(param_1,0);
    if (iVar2 != 0) {
      iVar2 = (*pcRam00000001808535a0)(auStack_38);
      if (iVar2 != 0) {
        return 0xd;
      }
      uVar6 = (*pcRam00000001808535f8)(param_1);
      iVar7 = (8 - (uVar6 & 7)) + uVar6;
      iVar2 = (*pcRam0000000180853600)(param_1);
      iVar3 = (*pcRam00000001808535f8)(param_1);
      if ((iVar2 + 1 == iVar3) && (uVar4 = (*pcRam00000001808535f8)(param_1), (uVar4 & 7) == 0)) {
        iVar7 = iVar7 + -8;
      }
      iVar2 = (*pcRam0000000180853608)(auStack_38[0],iVar7);
      if ((iVar2 == 0) &&
         (iVar2 = (*pcRam0000000180853638)(auStack_38[0],param_1,auStack_38[0]), iVar2 == 0)) {
        uVar6 = (*pcRam0000000180853628)(auStack_38[0],puVar8);
        uVar4 = (ulonglong)uVar6;
        if (uVar6 == 0) {
          (*pcRam00000001808535b0)(auStack_38[0]);
          goto code_r0x00018000521b;
        }
      }
      else {
        uVar4 = 0xd;
      }
      (*pcRam00000001808535b0)(auStack_38[0]);
      return uVar4;
    }
  }
code_r0x00018000521b:
  *param_3 = auStackX_20[0];
  return 0;
}

