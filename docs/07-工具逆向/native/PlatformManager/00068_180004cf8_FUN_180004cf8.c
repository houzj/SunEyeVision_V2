
undefined4 FUN_180004cf8(byte *param_1,uint param_2,ushort *param_3,uint *param_4)

{
  byte bVar1;
  uint uVar2;
  ushort uVar3;
  uint uVar4;
  longlong lVar5;
  undefined4 uVar6;
  uint uVar7;
  byte *pbVar8;
  
  if ((1 < param_2) && ((*param_1 & 0x1f) == 0xc)) {
    bVar1 = param_1[1];
    uVar6 = 0;
    if ((char)bVar1 < '\0') {
      uVar2 = bVar1 & 0x7f;
      if ((bVar1 & 0x7f) == 0) {
        return 7;
      }
      if (3 < uVar2) {
        return 7;
      }
      if (param_2 < uVar2 + 1) {
        return 7;
      }
      uVar4 = 0;
      pbVar8 = param_1 + 2;
      uVar7 = uVar2 + 2;
      do {
        bVar1 = *pbVar8;
        pbVar8 = pbVar8 + 1;
        uVar4 = uVar4 << 8 | (uint)bVar1;
        uVar2 = uVar2 - 1;
      } while (uVar2 != 0);
    }
    else {
      uVar7 = 2;
      uVar4 = bVar1 & 0x7f;
    }
    if (uVar4 + uVar7 <= param_2) {
      uVar4 = 0;
      lVar5 = (longlong)(int)uVar7;
      do {
        if (param_2 <= uVar7) {
code_r0x000180004e26:
          *param_4 = uVar4;
          return uVar6;
        }
        pbVar8 = param_1 + lVar5;
        uVar3 = (ushort)*pbVar8;
        uVar7 = uVar7 + 1;
        lVar5 = lVar5 + 1;
        uVar2 = 0;
        if ((char)*pbVar8 < '\0') {
          do {
            if (4 < uVar2) break;
            uVar2 = uVar2 + 1;
            uVar3 = (uVar3 & 0x7f) * 2;
          } while ((char)uVar3 < '\0');
          if (uVar2 == 1) {
            return 7;
          }
          if (4 < uVar2) {
            return 7;
          }
        }
        if (param_2 < (uVar2 - 1) + uVar7) {
          return 7;
        }
        uVar3 = uVar3 >> ((byte)uVar2 & 0x1f);
        if (1 < uVar2) {
          uVar2 = uVar2 - 1;
        }
        while (uVar2 != 0) {
          uVar2 = uVar2 - 1;
          if ((param_1[lVar5] & 0xc0) != 0x80) {
            return 7;
          }
          uVar7 = uVar7 + 1;
          uVar3 = uVar3 << 6 | (ushort)(param_1[lVar5] & 0x3f);
          lVar5 = lVar5 + 1;
        }
        if (*param_4 < uVar4) {
          uVar6 = 6;
          goto code_r0x000180004e26;
        }
        *param_3 = uVar3;
        uVar4 = uVar4 + 1;
        param_3 = param_3 + 1;
      } while( true );
    }
  }
  return 7;
}

