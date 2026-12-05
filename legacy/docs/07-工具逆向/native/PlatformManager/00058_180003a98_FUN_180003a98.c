
undefined8 FUN_180003a98(byte *param_1,uint param_2,longlong param_3,uint *param_4)

{
  byte bVar1;
  uint uVar2;
  ulonglong uVar3;
  byte *pbVar4;
  uint uVar5;
  uint uVar6;
  
  if (param_2 < 4) {
    return 0x10;
  }
  if ((*param_1 & 0x1f) == 3) {
    bVar1 = param_1[1];
    uVar6 = 0;
    if ((char)bVar1 < '\0') {
      uVar2 = bVar1 & 0x7f;
      if ((bVar1 & 0x7f) == 0) {
        return 7;
      }
      if (2 < uVar2) {
        return 7;
      }
      uVar5 = 0;
      pbVar4 = param_1 + 2;
      uVar3 = (ulonglong)(uVar2 + 2);
      do {
        bVar1 = *pbVar4;
        pbVar4 = pbVar4 + 1;
        uVar5 = uVar5 << 8 | (uint)bVar1;
        uVar2 = uVar2 - 1;
      } while (uVar2 != 0);
    }
    else {
      uVar3 = 2;
      uVar5 = bVar1 & 0x7f;
    }
    if ((uVar5 != 0) && (uVar5 + (int)uVar3 <= param_2)) {
      uVar5 = (uVar5 * 8 + -8) - (param_1[uVar3] & 7);
      if (uVar5 <= *param_4) {
        if (uVar5 != 0) {
          param_1 = param_1 + ((int)uVar3 + 1);
          do {
            *(bool *)param_3 = (*param_1 & (byte)(1 << (7U - (char)(uVar6 & 7) & 0x1f))) != 0;
            if ((uVar6 & 7) == 7) {
              param_1 = param_1 + 1;
            }
            uVar6 = uVar6 + 1;
            param_3 = param_3 + 1;
          } while (uVar6 < uVar5);
        }
        *param_4 = uVar5;
        return 0;
      }
      *param_4 = uVar5;
      return 6;
    }
  }
  return 7;
}

