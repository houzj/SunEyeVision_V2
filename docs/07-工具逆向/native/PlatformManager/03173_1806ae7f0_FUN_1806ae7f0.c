
void FUN_1806ae7f0(int *param_1,byte *param_2,int param_3)

{
  byte bVar1;
  byte bVar2;
  byte *pbVar3;
  byte *pbVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  
  if (0 < param_1[4]) {
    iVar7 = *param_1;
    iVar6 = param_1[1];
    pbVar4 = *(byte **)(param_1 + 2);
joined_r0x0001806ae81e:
    pbVar3 = pbVar4;
    if (pbVar3 < param_2) {
      bVar1 = *pbVar3;
      if (bVar1 == 0) {
        return;
      }
      if (bVar1 == 9) {
        iVar6 = (iVar6 / param_1[4] + 1) * param_1[4];
        pbVar4 = pbVar3 + 1;
      }
      else {
        if (bVar1 != 10) {
          if (bVar1 == 0xd) {
            iVar7 = iVar7 + 1;
            iVar6 = 0;
            pbVar4 = pbVar3 + 1;
            if (pbVar3[1] == 10) {
              pbVar4 = pbVar3 + 2;
            }
            goto joined_r0x0001806ae81e;
          }
          if (bVar1 == 0xef) {
            if (param_3 == 1) {
              bVar1 = pbVar3[1];
              pbVar4 = pbVar3;
              if ((bVar1 != 0) && (bVar2 = pbVar3[2], bVar2 != 0)) {
                if ((bVar1 != 0xbb) || (bVar2 != 0xbf)) {
                  if (bVar1 == 0xbf) {
                    if (bVar2 == 0xbe) {
                      pbVar4 = pbVar3 + 3;
                      goto joined_r0x0001806ae81e;
                    }
                    if (bVar2 == 0xbf) {
                      pbVar4 = pbVar3 + 3;
                      goto joined_r0x0001806ae81e;
                    }
                  }
                  iVar6 = iVar6 + 1;
                  pbVar4 = pbVar3 + 3;
                  goto joined_r0x0001806ae81e;
                }
                pbVar4 = pbVar3 + 3;
              }
              goto joined_r0x0001806ae81e;
            }
          }
          else if (param_3 == 1) {
            iVar5 = *(int *)(&UNK_1807c8690 + (ulonglong)bVar1 * 4);
            if (iVar5 == 0) {
              iVar5 = 1;
            }
            iVar6 = iVar6 + 1;
            pbVar4 = pbVar3 + iVar5;
            goto joined_r0x0001806ae81e;
          }
          iVar6 = iVar6 + 1;
          pbVar4 = pbVar3 + 1;
          goto joined_r0x0001806ae81e;
        }
        iVar7 = iVar7 + 1;
        iVar6 = 0;
        pbVar4 = pbVar3 + 1;
        if (pbVar3[1] == 0xd) {
          pbVar4 = pbVar3 + 2;
        }
      }
      goto joined_r0x0001806ae81e;
    }
    *param_1 = iVar7;
    param_1[1] = iVar6;
    *(byte **)(param_1 + 2) = pbVar3;
  }
  return;
}

