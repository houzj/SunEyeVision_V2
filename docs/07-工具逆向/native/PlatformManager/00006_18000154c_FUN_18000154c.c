
byte * FUN_18000154c(longlong param_1,char *param_2)

{
  char *pcVar1;
  uint uVar2;
  uint uVar3;
  byte *pbVar4;
  byte bVar5;
  byte *pbVar6;
  byte *pbVar7;
  byte *pbVar8;
  int iVar9;
  longlong lVar10;
  
  pbVar8 = (byte *)(param_2 + 1);
  iVar9 = 0;
  pcVar1 = param_2;
  if (*param_2 == '\"') {
    bVar5 = *pbVar8;
    pbVar6 = pbVar8;
    while (((bVar5 != 0x22 && (bVar5 != 0)) && (iVar9 = iVar9 + 1, iVar9 != 0))) {
      pbVar4 = pbVar6 + 1;
      if (bVar5 == 0x5c) {
        pbVar4 = pbVar6 + 2;
      }
      bVar5 = *pbVar4;
      pbVar6 = pbVar4;
    }
    pbVar4 = (byte *)(*pcRam00000001808521f8)((longlong)(iVar9 + 1));
    pbVar6 = pbVar4;
    pcVar1 = pcRam000000018085d220;
    if (pbVar4 != (byte *)0x0) {
      do {
        bVar5 = *pbVar8;
        if ((bVar5 == 0x22) || (bVar5 == 0)) {
          *pbVar6 = 0;
          if (*pbVar8 == 0x22) {
            pbVar8 = pbVar8 + 1;
          }
          *(byte **)(param_1 + 0x20) = pbVar4;
          *(undefined4 *)(param_1 + 0x18) = 4;
          return pbVar8;
        }
        if (bVar5 == 0x5c) {
          pbVar7 = pbVar8 + 1;
          bVar5 = *pbVar7;
          if (bVar5 == 0x62) {
            *pbVar6 = 8;
            goto code_r0x000180001745;
          }
          if (bVar5 == 0x66) {
            *pbVar6 = 0xc;
            goto code_r0x000180001745;
          }
          if (bVar5 == 0x6e) {
            *pbVar6 = 10;
            goto code_r0x000180001745;
          }
          if (bVar5 == 0x72) {
            *pbVar6 = 0xd;
            goto code_r0x000180001745;
          }
          if (bVar5 == 0x74) {
            *pbVar6 = 9;
            goto code_r0x000180001745;
          }
          if (bVar5 != 0x75) {
            *pbVar6 = bVar5;
            goto code_r0x000180001745;
          }
          uVar2 = func_0x000180001454(pbVar8 + 2);
          pbVar7 = pbVar8 + 5;
          if (((uVar2 < 0xdc00) || (0xdfff < uVar2)) && (uVar2 != 0)) {
            if (uVar2 - 0xd800 < 0x400) {
              if ((pbVar8[6] == 0x5c) && (pbVar8[7] == 0x75)) {
                uVar3 = func_0x000180001454(pbVar8 + 8);
                pbVar7 = pbVar8 + 0xb;
                if (uVar3 - 0xdc00 < 0x400) {
                  uVar2 = ((uVar2 & 0x3ff) << 10 | uVar3 & 0x3ff) + 0x10000;
                  goto code_r0x000180001693;
                }
              }
            }
            else {
code_r0x000180001693:
              iVar9 = 4;
              lVar10 = 4;
              if (uVar2 < 0x80) {
                iVar9 = 1;
                lVar10 = 1;
              }
              else if (uVar2 < 0x800) {
                iVar9 = 2;
                lVar10 = 2;
              }
              else if (uVar2 < 0x10000) {
                iVar9 = 3;
                lVar10 = 3;
              }
              pbVar6 = pbVar6 + lVar10;
              if (iVar9 == 1) {
code_r0x000180001713:
                pbVar6 = pbVar6 + -1;
                *pbVar6 = (&UNK_1807765ec)[lVar10] | (byte)uVar2;
              }
              else {
                if (iVar9 == 2) {
code_r0x000180001704:
                  bVar5 = (byte)uVar2;
                  pbVar6 = pbVar6 + -1;
                  uVar2 = uVar2 >> 6;
                  *pbVar6 = bVar5 & 0x3f | 0x80;
                  goto code_r0x000180001713;
                }
                if (iVar9 == 3) {
code_r0x0001800016f5:
                  bVar5 = (byte)uVar2;
                  pbVar6 = pbVar6 + -1;
                  uVar2 = uVar2 >> 6;
                  *pbVar6 = bVar5 & 0x3f | 0x80;
                  goto code_r0x000180001704;
                }
                if (iVar9 == 4) {
                  bVar5 = (byte)uVar2;
                  pbVar6 = pbVar6 + -1;
                  uVar2 = uVar2 >> 6;
                  *pbVar6 = bVar5 & 0x3f | 0x80;
                  goto code_r0x0001800016f5;
                }
              }
              pbVar6 = pbVar6 + iVar9;
            }
          }
        }
        else {
          *pbVar6 = bVar5;
          pbVar7 = pbVar8;
code_r0x000180001745:
          pbVar6 = pbVar6 + 1;
        }
        pbVar8 = pbVar7 + 1;
      } while( true );
    }
  }
  pcRam000000018085d220 = pcVar1;
  return (byte *)0x0;
}

