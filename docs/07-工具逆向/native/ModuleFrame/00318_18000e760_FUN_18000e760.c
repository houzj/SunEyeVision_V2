
undefined8 FUN_18000e760(longlong *param_1,int *param_2)

{
  undefined8 *puVar1;
  int iVar2;
  byte *pbVar3;
  char cVar4;
  int iVar5;
  ulonglong *puVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  int iVar9;
  uint uVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  uint uVar13;
  ulonglong uVar14;
  ulonglong local_38;
  ulonglong local_30;
  
  uVar11 = 0;
  local_38 = local_38 & 0xffffffff00000000;
  pbVar3 = (byte *)*param_1;
  if ((pbVar3 < (byte *)param_1[1]) && (uVar10 = (uint)*pbVar3, *pbVar3 < 0x80)) {
    *param_1 = (longlong)(pbVar3 + 1);
  }
  else {
    uVar10 = FUN_1801a6bd0(param_1);
    if ((int)uVar10 < 0) {
      return 0;
    }
  }
  iVar2 = *param_2;
  iVar9 = (int)((ulonglong)(longlong)(int)uVar10 >> 3);
  uVar13 = iVar9 * 8;
  if (uVar13 == uVar10) {
    iVar5 = FUN_1801a5cf0(param_1);
    uVar14 = (ulonglong)iVar5;
    local_30 = uVar14;
    iVar5 = FUN_1801a5cd0(param_1);
    uVar8 = (ulonglong)iVar5;
    if (uVar14 != 0xffffffffffffffff) {
      puVar6 = &local_38;
      if ((longlong)uVar14 <= (longlong)uVar8) {
        puVar6 = &local_30;
      }
      local_38 = uVar8;
      uVar8 = *puVar6;
    }
    if ((longlong)uVar8 < (longlong)(int)uVar13) {
      if (0 < iVar9) {
        do {
          if ((int)param_1[1] - (int)*param_1 < 8) {
            cVar4 = FUN_1801a62b0(param_1,&local_38);
            if (cVar4 == '\0') goto LAB_18000e89d;
          }
          else {
            local_38 = *(ulonglong *)*param_1;
            *param_1 = (longlong)((ulonglong *)*param_1 + 1);
          }
          local_30 = local_38;
          if (*param_2 == param_2[1]) {
            FUN_18000efb0(param_2,param_2[1] + 1);
          }
          uVar10 = (int)uVar11 + 1;
          uVar11 = (ulonglong)uVar10;
          *(ulonglong *)(*(longlong *)(param_2 + 2) + (longlong)*param_2 * 8 + 8) = local_30;
          *param_2 = *param_2 + 1;
        } while ((int)uVar10 < iVar9);
      }
    }
    else {
      iVar9 = iVar9 + iVar2;
      if (*param_2 < iVar9) {
        FUN_18000efb0(param_2,iVar9);
        puVar1 = (undefined8 *)(*(longlong *)(param_2 + 2) + ((longlong)iVar9 + 1) * 8);
        puVar12 = (undefined8 *)(*(longlong *)(param_2 + 2) + ((longlong)*param_2 + 1) * 8);
        uVar8 = (ulonglong)((longlong)puVar1 + (7 - (longlong)puVar12)) >> 3;
        if (puVar1 < puVar12) {
          uVar8 = uVar11;
        }
        uVar14 = uVar11;
        if (uVar8 != 0) {
          do {
            uVar14 = uVar14 + 1;
            *puVar12 = 0;
            puVar12 = puVar12 + 1;
          } while (uVar14 != uVar8);
        }
      }
      *param_2 = iVar9;
      if (*(longlong *)(param_2 + 2) != 0) {
        uVar11 = *(longlong *)(param_2 + 2) + 8;
      }
      cVar4 = thunk_FUN_1801a5e10(param_1,uVar11 + (longlong)iVar2 * 8,uVar13);
      if (cVar4 == '\0') {
        if (0 < *param_2) {
          *param_2 = iVar2;
        }
        goto LAB_18000e89d;
      }
    }
    uVar7 = 1;
  }
  else {
LAB_18000e89d:
    uVar7 = 0;
  }
  return uVar7;
}

