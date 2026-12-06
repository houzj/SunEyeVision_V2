
undefined8 FUN_18000e580(int *param_1,int *param_2)

{
  undefined4 *puVar1;
  int iVar2;
  byte *pbVar3;
  char cVar4;
  int iVar5;
  ulonglong *puVar6;
  undefined8 uVar7;
  undefined4 uVar8;
  ulonglong uVar9;
  int iVar10;
  uint uVar11;
  ulonglong uVar12;
  undefined4 *puVar13;
  uint uVar14;
  ulonglong uVar15;
  ulonglong local_38;
  ulonglong local_30;
  
  uVar12 = 0;
  local_30 = local_30 & 0xffffffff00000000;
  pbVar3 = *(byte **)param_1;
  if ((pbVar3 < *(byte **)(param_1 + 2)) && (uVar11 = (uint)*pbVar3, *pbVar3 < 0x80)) {
    *(byte **)param_1 = pbVar3 + 1;
  }
  else {
    uVar11 = FUN_1801a6bd0(param_1);
    if ((int)uVar11 < 0) {
      return 0;
    }
  }
  iVar2 = *param_2;
  iVar10 = (int)((ulonglong)(longlong)(int)uVar11 >> 2);
  uVar14 = iVar10 * 4;
  if (uVar14 == uVar11) {
    iVar5 = FUN_1801a5cf0(param_1);
    uVar15 = (ulonglong)iVar5;
    local_38 = uVar15;
    iVar5 = FUN_1801a5cd0(param_1);
    uVar9 = (ulonglong)iVar5;
    if (uVar15 != 0xffffffffffffffff) {
      puVar6 = &local_30;
      if ((longlong)uVar15 <= (longlong)uVar9) {
        puVar6 = &local_38;
      }
      local_30 = uVar9;
      uVar9 = *puVar6;
    }
    if ((longlong)uVar9 < (longlong)(int)uVar14) {
      if (0 < iVar10) {
        do {
          if (param_1[2] - *param_1 < 4) {
            cVar4 = FUN_1801a6250(param_1,&local_38);
            if (cVar4 == '\0') goto LAB_18000e6bd;
            uVar8 = (undefined4)local_38;
          }
          else {
            uVar8 = **(undefined4 **)param_1;
            *(undefined4 **)param_1 = *(undefined4 **)param_1 + 1;
            local_38 = CONCAT44(local_38._4_4_,uVar8);
          }
          local_30 = CONCAT44(local_30._4_4_,uVar8);
          if (*param_2 == param_2[1]) {
            FUN_18000ee00(param_2,param_2[1] + 1);
          }
          uVar11 = (int)uVar12 + 1;
          uVar12 = (ulonglong)uVar11;
          *(undefined4 *)(*(longlong *)(param_2 + 2) + (longlong)*param_2 * 4 + 8) =
               (undefined4)local_30;
          *param_2 = *param_2 + 1;
        } while ((int)uVar11 < iVar10);
      }
    }
    else {
      iVar10 = iVar10 + iVar2;
      if (*param_2 < iVar10) {
        FUN_18000ee00(param_2,iVar10);
        puVar1 = (undefined4 *)(*(longlong *)(param_2 + 2) + ((longlong)iVar10 + 2) * 4);
        puVar13 = (undefined4 *)(*(longlong *)(param_2 + 2) + ((longlong)*param_2 + 2) * 4);
        uVar9 = (ulonglong)((longlong)puVar1 + (3 - (longlong)puVar13)) >> 2;
        if (puVar1 < puVar13) {
          uVar9 = uVar12;
        }
        uVar15 = uVar12;
        if (uVar9 != 0) {
          do {
            uVar15 = uVar15 + 1;
            *puVar13 = 0;
            puVar13 = puVar13 + 1;
          } while (uVar15 != uVar9);
        }
      }
      *param_2 = iVar10;
      if (*(longlong *)(param_2 + 2) != 0) {
        uVar12 = *(longlong *)(param_2 + 2) + 8;
      }
      cVar4 = thunk_FUN_1801a5e10(param_1,uVar12 + (longlong)iVar2 * 4,uVar14);
      if (cVar4 == '\0') {
        if (0 < *param_2) {
          *param_2 = iVar2;
        }
        goto LAB_18000e6bd;
      }
    }
    uVar7 = 1;
  }
  else {
LAB_18000e6bd:
    uVar7 = 0;
  }
  return uVar7;
}

