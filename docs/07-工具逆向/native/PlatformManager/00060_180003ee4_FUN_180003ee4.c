
undefined8 FUN_180003ee4(byte *param_1,uint param_2,undefined1 *param_3,uint *param_4)

{
  byte bVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  uint uVar5;
  byte *pbVar6;
  
  iVar2 = 2;
  if ((1 < param_2) && ((*param_1 & 0x1f) == 0x16)) {
    bVar1 = param_1[1];
    uVar5 = 0;
    if ((char)bVar1 < '\0') {
      uVar3 = bVar1 & 0x7f;
      if ((bVar1 & 0x7f) == 0) {
        return 7;
      }
      if (3 < uVar3) {
        return 7;
      }
      if (param_2 < uVar3 + 1) {
        return 7;
      }
      uVar4 = 0;
      pbVar6 = param_1 + 2;
      iVar2 = uVar3 + 2;
      do {
        bVar1 = *pbVar6;
        pbVar6 = pbVar6 + 1;
        uVar4 = uVar4 << 8 | (uint)bVar1;
        uVar3 = uVar3 - 1;
      } while (uVar3 != 0);
    }
    else {
      uVar4 = bVar1 & 0x7f;
    }
    if (*param_4 < uVar4) {
      *param_4 = uVar4;
      return 6;
    }
    if (uVar4 + iVar2 <= param_2) {
      if (uVar4 != 0) {
        param_1 = param_1 + iVar2;
        do {
          iVar2 = func_0x000180006684(*param_1);
          param_1 = param_1 + 1;
          if (iVar2 == -1) {
            return 0x10;
          }
          uVar5 = uVar5 + 1;
          *param_3 = (char)iVar2;
          param_3 = param_3 + 1;
        } while (uVar5 < uVar4);
      }
      *param_4 = uVar5;
      return 0;
    }
  }
  return 7;
}

