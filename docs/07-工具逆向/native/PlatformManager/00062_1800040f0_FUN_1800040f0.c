
undefined8 FUN_1800040f0(byte *param_1,uint param_2,uint *param_3,uint *param_4)

{
  byte bVar1;
  uint uVar2;
  byte *pbVar3;
  uint uVar4;
  uint uVar5;
  int iVar6;
  longlong lVar7;
  
  if (2 < param_2) {
    if (*param_4 < 2) {
      return 6;
    }
    if ((*param_1 & 0x1f) == 6) {
      bVar1 = param_1[1];
      if (bVar1 < 0x80) {
        uVar5 = (uint)bVar1;
        iVar6 = 2;
      }
      else {
        if (bVar1 < 0x81) {
          return 7;
        }
        if (0x82 < bVar1) {
          return 7;
        }
        uVar5 = 0;
        uVar2 = bVar1 & 0x7f;
        if ((bVar1 & 0x7f) == 0) {
          return 7;
        }
        pbVar3 = param_1 + 2;
        iVar6 = uVar2 + 2;
        do {
          bVar1 = *pbVar3;
          pbVar3 = pbVar3 + 1;
          uVar5 = uVar5 << 8 | (uint)bVar1;
          uVar2 = uVar2 - 1;
        } while (uVar2 != 0);
      }
      if ((uVar5 != 0) && (uVar5 + iVar6 <= param_2)) {
        uVar4 = 0;
        uVar2 = 0;
        lVar7 = 0;
        if (uVar5 != 0) {
          param_1 = param_1 + iVar6;
          do {
            bVar1 = *param_1;
            uVar5 = uVar5 - 1;
            param_1 = param_1 + 1;
            uVar2 = bVar1 & 0x7f | uVar2 << 7;
            if ((bVar1 & 0x80) == 0) {
              if (*param_4 <= uVar4) {
                return 6;
              }
              if (uVar4 == 0) {
                uVar4 = 2;
                lVar7 = 2;
                *param_3 = uVar2 / 0x28;
                param_3[1] = uVar2 % 0x28;
              }
              else {
                param_3[lVar7] = uVar2;
                uVar4 = uVar4 + 1;
                lVar7 = lVar7 + 1;
              }
              uVar2 = 0;
            }
          } while (uVar5 != 0);
        }
        *param_4 = uVar4;
        return 0;
      }
    }
  }
  return 7;
}

