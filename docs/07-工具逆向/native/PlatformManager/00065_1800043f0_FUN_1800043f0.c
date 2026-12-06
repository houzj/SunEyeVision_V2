
undefined8 FUN_1800043f0(char *param_1,uint param_2,longlong param_3,uint param_4,int param_5)

{
  byte bVar1;
  int iVar2;
  undefined4 *puVar3;
  undefined8 uVar4;
  int *piVar5;
  uint uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  byte *pbVar10;
  uint uStackX_10;
  undefined4 uVar11;
  uint uStack_48;
  uint uStack_44;
  undefined4 auStack_40 [2];
  longlong lStack_38;
  longlong lStack_30;
  
  uVar8 = (ulonglong)param_4;
  if (param_2 < 2) {
    return 7;
  }
  if ((*param_1 != '0') && (*param_1 != '1')) {
    return 7;
  }
  bVar1 = param_1[1];
  uStackX_10 = 1;
  if (bVar1 < 0x80) {
    uStackX_10 = 2;
    uVar9 = 2;
    uVar7 = (uint)bVar1;
  }
  else {
    uVar9 = 1;
    uVar7 = uStackX_10;
    if ((char)bVar1 < '\0') {
      if (bVar1 < 0x81) {
        return 7;
      }
      if (0x83 < bVar1) {
        return 7;
      }
      uStackX_10 = 2;
      uVar6 = bVar1 & 0x7f;
      if (param_2 < uVar6 + 2) {
        return 7;
      }
      uVar7 = 0;
      uVar9 = 2;
      if ((bVar1 & 0x7f) != 0) {
        pbVar10 = (byte *)(param_1 + 2);
        uStackX_10 = uVar6 + 2;
        uVar9 = (ulonglong)uStackX_10;
        do {
          bVar1 = *pbVar10;
          pbVar10 = pbVar10 + 1;
          uVar7 = uVar7 << 8 | (uint)bVar1;
          uVar6 = uVar6 - 1;
        } while (uVar6 != 0);
      }
    }
  }
  if (param_2 < uVar7 + (int)uVar9) {
    return 7;
  }
  if (param_4 != 0) {
    puVar3 = (undefined4 *)(param_3 + 0x14);
    do {
      *puVar3 = 0;
      puVar3 = puVar3 + 0xe;
      uVar8 = uVar8 - 1;
    } while (uVar8 != 0);
    uVar9 = (ulonglong)uStackX_10;
  }
  uStack_44 = 0;
  lStack_38 = 0;
  if (param_4 != 0) {
    do {
      lStack_30 = lStack_38 * 0x38;
      iVar2 = *(int *)(lStack_30 + param_3);
      auStack_40[0] = *(undefined4 *)(lStack_30 + 0x10 + param_3);
      puVar3 = *(undefined4 **)(lStack_30 + 8 + param_3);
      if ((param_5 != 0) || (*(int *)(lStack_30 + 0x14 + param_3) != 1)) {
        if (iVar2 == 0) break;
        uStack_48 = uVar7;
        if (iVar2 < 9) {
          if (iVar2 == 8) {
            uVar4 = FUN_180003ee4(param_1 + uVar9,uVar7,puVar3,auStack_40);
            if ((int)uVar4 != 0) goto code_r0x00018000456d;
            *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
            uVar4 = FUN_1800066b8(puVar3,auStack_40[0],&uStack_48);
          }
          else if (iVar2 == 1) {
            uVar4 = func_0x000180003ba8(param_1 + uVar9,uVar7,puVar3);
            if ((int)uVar4 != 0) {
              return uVar4;
            }
            uVar4 = func_0x000180006648(&uStack_48);
          }
          else if (iVar2 == 2) {
            uVar4 = FUN_180003fc8(param_1 + uVar9,uVar7,puVar3);
            if ((int)uVar4 != 0) goto code_r0x00018000456d;
            uVar4 = FUN_18000673c(puVar3);
          }
          else if (iVar2 == 3) {
            uVar4 = func_0x0001800049f8(param_1 + uVar9,uVar7,puVar3);
            if ((int)uVar4 != 0) goto code_r0x00018000456d;
            uVar4 = func_0x000180006bf8(*puVar3);
          }
          else if (iVar2 == 4) {
            uVar4 = FUN_180003a98(param_1 + uVar9,uVar7,puVar3,auStack_40);
            if ((int)uVar4 != 0) goto code_r0x00018000456d;
            *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
            uVar4 = func_0x000180006608();
          }
          else {
            if (iVar2 != 5) {
              if (iVar2 != 6) {
                if (iVar2 != 7) {
                  return 0x10;
                }
                uVar4 = FUN_1800040f0(param_1 + uVar9,uVar7,puVar3,auStack_40);
                if ((int)uVar4 != 0) goto code_r0x00018000456d;
                *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
                uVar4 = FUN_18000681c(puVar3,auStack_40[0],&uStack_48);
                goto code_r0x000180004888;
              }
              if (((uVar7 < 2) || (param_1[uVar9] != '\x05')) || (param_1[(int)uVar9 + 1] != '\0'))
              {
                if (param_5 != 0) {
                  return 7;
                }
                uVar9 = (ulonglong)uStackX_10;
                goto code_r0x000180004587;
              }
              uStack_48 = 2;
              goto code_r0x000180004890;
            }
            uVar4 = FUN_18000421c(param_1 + uVar9,uVar7,puVar3,auStack_40);
            if ((int)uVar4 != 0) goto code_r0x00018000456d;
            *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
            uVar4 = func_0x000180006928();
          }
code_r0x000180004888:
          if ((int)uVar4 != 0) {
            return uVar4;
          }
code_r0x000180004890:
          uStackX_10 = uStackX_10 + uStack_48;
          uVar9 = (ulonglong)uStackX_10;
          uVar7 = uVar7 - uStack_48;
          *(undefined4 *)(lStack_30 + 0x14 + param_3) = 1;
          if (param_5 == 0) {
            uStack_44 = 0xffffffff;
            lStack_38 = -1;
          }
        }
        else {
          if (iVar2 == 9) {
            uVar4 = FUN_18000430c(param_1 + uStackX_10,uVar7,puVar3,auStack_40);
            if ((int)uVar4 == 0) {
              *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
              uVar4 = FUN_1800069cc(puVar3,auStack_40[0],&uStack_48);
              goto code_r0x000180004888;
            }
          }
          else {
            if (iVar2 == 10) {
              uVar4 = FUN_180004cf8(param_1 + uStackX_10,uVar7,puVar3,auStack_40);
              if ((int)uVar4 != 0) goto code_r0x00018000456d;
              *(undefined4 *)(lStack_30 + 0x10 + param_3) = auStack_40[0];
              uVar4 = FUN_180006c8c(puVar3,auStack_40[0],&uStack_48);
              goto code_r0x000180004888;
            }
            if (iVar2 == 0xb) {
              uVar4 = FUN_180004ab0(param_1 + uStackX_10,&uStack_48,puVar3);
            }
            else {
              if (iVar2 != 0xc) {
                if (iVar2 == 0xd) {
code_r0x00018000475e:
                  if ((iVar2 == 0xf) && ((param_1[uStackX_10] & 0x3fU) != 0x31)) {
                    return 7;
                  }
                  if ((iVar2 == 0xd) && ((param_1[uStackX_10] & 0x3fU) != 0x30)) {
                    return 7;
                  }
                  uVar11 = 1;
                }
                else {
                  if (iVar2 != 0xe) {
                    if (iVar2 != 0xf) {
                      return 0x10;
                    }
                    goto code_r0x00018000475e;
                  }
                  uVar11 = 0;
                }
                uVar4 = FUN_1800043f0(param_1 + uStackX_10,uVar7,puVar3,auStack_40[0],uVar11);
                if ((int)uVar4 == 0) {
                  uVar4 = FUN_180006a50(puVar3,auStack_40[0],&uStack_48);
                  goto code_r0x000180004888;
                }
                goto code_r0x00018000456d;
              }
              uVar4 = FUN_180003bd8(param_1 + uStackX_10,&uStack_48,puVar3);
            }
            if ((int)uVar4 == 0) goto code_r0x000180004890;
          }
code_r0x00018000456d:
          if (param_5 != 0) {
            return uVar4;
          }
          uVar9 = (ulonglong)uStackX_10;
        }
      }
code_r0x000180004587:
      uStack_44 = uStack_44 + 1;
      lStack_38 = lStack_38 + 1;
    } while (uStack_44 < param_4);
  }
  uVar7 = 0;
  if (param_4 != 0) {
    piVar5 = (int *)(param_3 + 0x14);
    do {
      if (*piVar5 == 0) {
        return 7;
      }
      uVar7 = uVar7 + 1;
      piVar5 = piVar5 + 0xe;
    } while (uVar7 < param_4);
  }
  return 0;
}

