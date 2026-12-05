
void FUN_1806012d0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  undefined1 *puVar1;
  longlong lVar2;
  char cVar3;
  byte *pbVar4;
  byte *pbVar5;
  longlong lVar6;
  byte bVar7;
  int iVar8;
  uint uVar9;
  longlong lVar10;
  int iVar11;
  undefined8 uVar12;
  longlong lStack_50;
  int iStack_48;
  byte *pbStack_40;
  longlong lStack_38;
  longlong *plStack_30;
  
  uVar12 = 0xfffffffffffffffe;
  lVar2 = param_2[1];
  pbVar4 = (byte *)(*param_2 + 1);
  iVar11 = 0;
  lVar6 = param_1;
  lStack_50 = param_1;
  iStack_48 = iVar11;
  pbStack_40 = pbVar4;
  lStack_38 = lVar2;
  plStack_30 = param_2;
  while (bVar7 = *pbVar4, bVar7 == 0x5c) {
    lVar10 = (longlong)pbVar4 - lVar2;
    pbStack_40 = pbVar4 + 1;
    bVar7 = (&UNK_1807ddbf0)[*pbStack_40];
    pbVar5 = pbStack_40;
    if (bVar7 == 0) {
      if (*pbStack_40 == 0x75) {
        pbStack_40 = pbVar4 + 2;
        iVar11 = 0;
        iVar8 = 0;
        do {
          bVar7 = *pbStack_40;
          iVar11 = iVar11 * 0x10 + (int)(char)bVar7;
          if ((byte)(bVar7 - 0x30) < 10) {
            iVar11 = iVar11 + -0x30;
          }
          else if ((byte)(bVar7 + 0xbf) < 6) {
            iVar11 = iVar11 + -0x37;
          }
          else if ((byte)(bVar7 + 0x9f) < 6) {
            iVar11 = iVar11 + -0x57;
          }
          else {
            *(undefined4 *)(param_1 + 0x30) = 8;
            *(longlong *)(param_1 + 0x38) = lVar10;
            if (*(int *)(param_1 + 0x30) != 0) {
              iVar11 = 0;
              break;
            }
          }
          pbStack_40 = pbStack_40 + 1;
          iVar8 = iVar8 + 1;
        } while (iVar8 < 4);
        if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001806015d3;
        uVar9 = iVar11 - 0xd800;
        if (uVar9 < 0x400) {
          pbVar4 = pbStack_40;
          if ((*pbStack_40 == 0x5c) && (pbVar4 = pbStack_40 + 1, pbStack_40[1] == 0x75)) {
            pbStack_40 = pbStack_40 + 2;
          }
          else {
            pbStack_40 = pbVar4;
            *(undefined4 *)(param_1 + 0x30) = 9;
            *(longlong *)(param_1 + 0x38) = lVar10;
            if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001806015d3;
          }
          iVar11 = 0;
          iVar8 = 0;
          do {
            bVar7 = *pbStack_40;
            iVar11 = iVar11 * 0x10 + (int)(char)bVar7;
            if ((byte)(bVar7 - 0x30) < 10) {
              iVar11 = iVar11 + -0x30;
            }
            else if ((byte)(bVar7 + 0xbf) < 6) {
              iVar11 = iVar11 + -0x37;
            }
            else if ((byte)(bVar7 + 0x9f) < 6) {
              iVar11 = iVar11 + -0x57;
            }
            else {
              *(undefined4 *)(param_1 + 0x30) = 8;
              *(longlong *)(param_1 + 0x38) = lVar10;
              if (*(int *)(param_1 + 0x30) != 0) {
                iVar11 = 0;
                break;
              }
            }
            pbStack_40 = pbStack_40 + 1;
            iVar8 = iVar8 + 1;
          } while (iVar8 < 4);
          if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001806015d3;
          if (0x3ff < iVar11 - 0xdc00U) {
            *(undefined4 *)(param_1 + 0x30) = 9;
            *(longlong *)(param_1 + 0x38) = lVar10;
            if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001806015d3;
          }
          uVar9 = uVar9 * 0x400;
          iVar11 = (iVar11 - 0xdc00U | uVar9) + 0x10000;
        }
        pbVar4 = pbStack_40;
        FUN_1805fdd80(&lStack_50,iVar11,iVar8,uVar9,uVar12);
        lVar6 = lStack_50;
        iVar11 = iStack_48;
      }
      else {
        *(undefined4 *)(param_1 + 0x30) = 10;
        *(longlong *)(param_1 + 0x38) = lVar10;
        iVar8 = *(int *)(param_1 + 0x30);
        pbVar4 = pbStack_40;
joined_r0x000180601521:
        if (iVar8 != 0) {
code_r0x0001806015d3:
          *param_2 = (longlong)pbStack_40;
          param_2[1] = lStack_38;
          return;
        }
      }
    }
    else {
code_r0x000180601359:
      pbVar4 = pbVar5 + 1;
      pbStack_40 = pbVar4;
      if (*(longlong *)(lVar6 + 0x20) - *(longlong *)(lVar6 + 0x18) < 1) {
        FUN_1805fbdb0(lVar6,1);
      }
      pbVar5 = *(byte **)(lVar6 + 0x18);
      *(byte **)(lVar6 + 0x18) = pbVar5 + 1;
      *pbVar5 = bVar7;
      iVar11 = iVar11 + 1;
      iStack_48 = iVar11;
    }
  }
  if (bVar7 == 0x22) {
    pbVar4 = pbVar4 + 1;
    pbStack_40 = pbVar4;
    if (*(longlong *)(lVar6 + 0x20) - *(longlong *)(lVar6 + 0x18) < 1) {
      FUN_1805fbdb0(lVar6,1);
    }
    puVar1 = *(undefined1 **)(lVar6 + 0x18);
    *(undefined1 **)(lVar6 + 0x18) = puVar1 + 1;
    *puVar1 = 0;
    if (*(int *)(param_1 + 0x30) == 0) {
      *(longlong *)(lVar6 + 0x18) = *(longlong *)(lVar6 + 0x18) - (ulonglong)(iVar11 + 1);
      cVar3 = FUN_1805fd9b0(param_3,*(undefined8 *)(lVar6 + 0x18),iVar11);
      if (cVar3 == '\0') {
        *(undefined4 *)(param_1 + 0x30) = 0x10;
        *(longlong *)(param_1 + 0x38) = (longlong)pbVar4 - lVar2;
      }
    }
    goto code_r0x0001806015d3;
  }
  pbVar5 = pbVar4;
  if (0x1f < bVar7) goto code_r0x000180601359;
  *(longlong *)(param_1 + 0x38) = (longlong)pbVar4 - lVar2;
  if (bVar7 == 0) {
    *(undefined4 *)(param_1 + 0x30) = 0xb;
    iVar8 = *(int *)(param_1 + 0x30);
  }
  else {
    *(undefined4 *)(param_1 + 0x30) = 0xc;
    iVar8 = *(int *)(param_1 + 0x30);
  }
  goto joined_r0x000180601521;
}

