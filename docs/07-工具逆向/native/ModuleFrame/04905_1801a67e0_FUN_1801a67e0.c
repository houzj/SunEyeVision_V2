
undefined1 * FUN_1801a67e0(undefined1 *param_1,byte *param_2,ulonglong *param_3)

{
  byte bVar1;
  byte bVar2;
  uint uVar3;
  byte *pbVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  
  bVar1 = *param_2;
  uVar7 = (uint)bVar1;
  uVar5 = 0;
  uVar3 = 0;
  pbVar4 = param_2 + 1;
  uVar6 = 0;
  if ((char)bVar1 < '\0') {
    bVar2 = *pbVar4;
    pbVar4 = param_2 + 2;
    uVar7 = (bVar1 - 0x80) + (uint)bVar2 * 0x80;
    uVar6 = uVar5;
    if ((char)bVar2 < '\0') {
      bVar1 = *pbVar4;
      pbVar4 = param_2 + 3;
      uVar7 = (uVar7 - 0x4000) + (uint)bVar1 * 0x4000;
      if ((char)bVar1 < '\0') {
        bVar1 = *pbVar4;
        pbVar4 = param_2 + 4;
        uVar7 = uVar7 + (bVar1 + 0x7ff) * 0x200000;
        if ((char)bVar1 < '\0') {
          bVar1 = *pbVar4;
          uVar6 = (uint)bVar1;
          uVar7 = uVar7 + 0xf0000000;
          pbVar4 = param_2 + 5;
          if ((char)bVar1 < '\0') {
            bVar1 = *pbVar4;
            pbVar4 = param_2 + 6;
            uVar6 = (uVar6 - 0x80) + (uint)bVar1 * 0x80;
            if ((char)bVar1 < '\0') {
              bVar1 = *pbVar4;
              pbVar4 = param_2 + 7;
              uVar6 = (uVar6 - 0x4000) + (uint)bVar1 * 0x4000;
              if ((char)bVar1 < '\0') {
                bVar1 = *pbVar4;
                pbVar4 = param_2 + 8;
                uVar6 = uVar6 + (bVar1 + 0x7ff) * 0x200000;
                if ((char)bVar1 < '\0') {
                  bVar1 = *pbVar4;
                  uVar3 = (uint)bVar1;
                  uVar6 = uVar6 + 0xf0000000;
                  pbVar4 = param_2 + 9;
                  if ((char)bVar1 < '\0') {
                    bVar1 = *pbVar4;
                    pbVar4 = param_2 + 10;
                    uVar3 = (uVar3 - 0x80) + (uint)bVar1 * 0x80;
                    if ((char)bVar1 < '\0') {
                      *param_1 = 0;
                      *(byte **)(param_1 + 8) = pbVar4;
                      return param_1;
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
  *param_1 = 1;
  *(byte **)(param_1 + 8) = pbVar4;
  *param_3 = ((ulonglong)uVar3 << 0x1c | (ulonglong)uVar6) << 0x1c | (ulonglong)uVar7;
  return param_1;
}

