
void FUN_180076e30(longlong param_1,longlong *param_2,undefined8 param_3)

{
  undefined1 *puVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  byte *pbVar5;
  byte *pbVar6;
  byte bVar7;
  int iVar8;
  longlong lVar9;
  uint uVar10;
  longlong lVar11;
  longlong lVar12;
  longlong local_60;
  uint local_58;
  byte *local_50;
  longlong lStack_48;
  longlong *local_40;
  
  lVar11 = param_2[1];
  pbVar5 = (byte *)(*param_2 + 1);
  uVar10 = 0;
  lVar12 = param_1;
  local_60 = param_1;
  local_58 = uVar10;
  local_50 = pbVar5;
  lStack_48 = lVar11;
  local_40 = param_2;
  do {
    while (bVar7 = *pbVar5, bVar7 == 0x5c) {
      lVar9 = (longlong)pbVar5 - lVar11;
      local_50 = pbVar5 + 1;
      bVar7 = (&DAT_18021df50)[*local_50];
      pbVar6 = local_50;
      if (bVar7 == 0) {
        if (*local_50 == 0x75) {
          local_50 = pbVar5 + 2;
          iVar3 = FUN_180078740(param_1,&local_50);
          pbVar5 = local_50;
          lVar11 = lStack_48;
          if (*(int *)(param_1 + 0x30) != 0) {
LAB_1800770a8:
            if (*(int *)(param_1 + 0x30) == 0) {
              *(longlong *)(lVar12 + 0x18) = *(longlong *)(lVar12 + 0x18) - (ulonglong)uVar10;
              cVar2 = FUN_180077e80(param_3,*(undefined8 *)(lVar12 + 0x18),uVar10 - 1);
              if (cVar2 == '\0') {
                *(undefined4 *)(param_1 + 0x30) = 0x10;
                *(longlong *)(param_1 + 0x38) = (longlong)pbVar5 - lVar11;
              }
            }
            goto LAB_1800770d8;
          }
          if (iVar3 - 0xd800U < 0x400) {
            if ((*local_50 == 0x5c) && (pbVar5 = local_50 + 1, local_50[1] == 0x75)) {
              local_50 = local_50 + 2;
            }
            else {
              local_50 = pbVar5;
              *(undefined4 *)(param_1 + 0x30) = 9;
              *(longlong *)(param_1 + 0x38) = lVar9;
              pbVar5 = local_50;
              if (*(int *)(param_1 + 0x30) != 0) goto LAB_1800770a8;
            }
            iVar4 = 0;
            iVar8 = 0;
            do {
              bVar7 = *local_50;
              iVar4 = iVar4 * 0x10 + (int)(char)bVar7;
              if ((byte)(bVar7 - 0x30) < 10) {
                iVar4 = iVar4 + -0x30;
              }
              else if ((byte)(bVar7 + 0xbf) < 6) {
                iVar4 = iVar4 + -0x37;
              }
              else if ((byte)(bVar7 + 0x9f) < 6) {
                iVar4 = iVar4 + -0x57;
              }
              else {
                *(undefined4 *)(param_1 + 0x30) = 8;
                *(longlong *)(param_1 + 0x38) = lVar9;
                if (*(int *)(param_1 + 0x30) != 0) {
                  iVar4 = 0;
                  break;
                }
              }
              local_50 = local_50 + 1;
              iVar8 = iVar8 + 1;
            } while (iVar8 < 4);
            pbVar5 = local_50;
            if (*(int *)(param_1 + 0x30) != 0) goto LAB_1800770a8;
            if (0x3ff < iVar4 - 0xdc00U) {
              *(undefined4 *)(param_1 + 0x30) = 9;
              *(longlong *)(param_1 + 0x38) = lVar9;
              if (*(int *)(param_1 + 0x30) != 0) goto LAB_1800770a8;
            }
            iVar3 = (iVar4 - 0xdc00U | (iVar3 - 0xd800U) * 0x400) + 0x10000;
          }
          pbVar5 = local_50;
          FUN_1800787c0(&local_60,iVar3);
          lVar11 = lStack_48;
          lVar12 = local_60;
          uVar10 = local_58;
        }
        else {
          *(undefined4 *)(param_1 + 0x30) = 10;
          *(longlong *)(param_1 + 0x38) = lVar9;
          iVar3 = *(int *)(param_1 + 0x30);
          pbVar5 = local_50;
joined_r0x00018007706c:
          if (iVar3 != 0) goto LAB_1800770d8;
        }
      }
      else {
LAB_180076eb6:
        pbVar5 = pbVar6 + 1;
        local_50 = pbVar5;
        if (*(longlong *)(lVar12 + 0x20) - *(longlong *)(lVar12 + 0x18) < 1) {
          FUN_1800789f0(lVar12);
        }
        pbVar6 = *(byte **)(lVar12 + 0x18);
        *(byte **)(lVar12 + 0x18) = pbVar6 + 1;
        *pbVar6 = bVar7;
        uVar10 = uVar10 + 1;
        local_58 = uVar10;
      }
    }
    if (bVar7 == 0x22) {
      pbVar5 = pbVar5 + 1;
      local_50 = pbVar5;
      if (*(longlong *)(lVar12 + 0x20) - *(longlong *)(lVar12 + 0x18) < 1) {
        FUN_1800789f0(lVar12);
      }
      puVar1 = *(undefined1 **)(lVar12 + 0x18);
      *(undefined1 **)(lVar12 + 0x18) = puVar1 + 1;
      *puVar1 = 0;
      uVar10 = uVar10 + 1;
      goto LAB_1800770a8;
    }
    pbVar6 = pbVar5;
    if (0x1f < bVar7) goto LAB_180076eb6;
    *(longlong *)(param_1 + 0x38) = (longlong)pbVar5 - lVar11;
    if (bVar7 != 0) {
      *(undefined4 *)(param_1 + 0x30) = 0xc;
      iVar3 = *(int *)(param_1 + 0x30);
      goto joined_r0x00018007706c;
    }
    *(undefined4 *)(param_1 + 0x30) = 0xb;
  } while (*(int *)(param_1 + 0x30) == 0);
LAB_1800770d8:
  *local_40 = (longlong)local_50;
  local_40[1] = lStack_48;
  return;
}

