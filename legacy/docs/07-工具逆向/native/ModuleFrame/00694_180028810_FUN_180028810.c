
longlong FUN_180028810(longlong param_1)

{
  byte *pbVar1;
  ulonglong *puVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  byte bVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  longlong lVar12;
  ulonglong uVar13;
  longlong local_res8;
  ulonglong local_res20;
  
  FUN_180026020();
  uVar11 = 0;
  *(undefined4 *)(param_1 + 0x50) = 0;
  uVar7 = uVar11;
  uVar9 = uVar11;
  do {
    uVar9 = uVar9 + 1;
    bVar6 = (byte)uVar7;
    uVar7 = uVar7 + 8;
    *(uint *)(param_1 + 0x50) =
         *(uint *)(param_1 + 0x50) |
         (uint)*(byte *)(*(longlong *)(param_1 + 0x10) + -1 + uVar9) << (bVar6 & 0x1f);
  } while (uVar7 < 0x20);
  *(undefined4 *)(param_1 + 0x54) = 0;
  uVar7 = uVar11;
  uVar9 = uVar11;
  do {
    uVar9 = uVar9 + 1;
    bVar6 = (byte)uVar7;
    uVar7 = uVar7 + 8;
    *(uint *)(param_1 + 0x54) =
         *(uint *)(param_1 + 0x54) |
         (uint)*(byte *)(*(longlong *)(param_1 + 0x10) + 3 + uVar9) << (bVar6 & 0x1f);
  } while (uVar7 < 0x20);
  FUN_180035690(uVar7,*(undefined8 *)(param_1 + 0x58),*(undefined8 *)(param_1 + 0x60));
  *(undefined8 *)(param_1 + 0x60) = *(undefined8 *)(param_1 + 0x58);
  FUN_180032b00((undefined8 *)(param_1 + 0x58),(longlong)*(int *)(param_1 + 0x54));
  uVar9 = 8;
  if (*(longlong *)(param_1 + 0x38) == *(longlong *)(param_1 + 0x40)) {
    uVar7 = uVar11;
    if (*(int *)(param_1 + 0x54) != 0) {
      do {
        lVar5 = FUN_180026c50(*(longlong *)(param_1 + 0x58) + uVar11,
                              *(longlong *)(param_1 + 0x10) + uVar9);
        uVar7 = uVar7 + 1;
        uVar11 = uVar11 + 0x38;
        uVar9 = uVar9 + lVar5;
      } while (uVar7 < (ulonglong)(longlong)*(int *)(param_1 + 0x54));
    }
  }
  else {
    uVar7 = *(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) >> 3;
    local_res20 = 0;
    if (*(int *)(param_1 + 0x54) != 0) {
      local_res8 = 0;
      do {
        uVar8 = 0;
        lVar5 = *(longlong *)(param_1 + 0x10);
        iVar3 = (int)uVar9;
        uVar13 = uVar8;
        uVar10 = uVar8;
        do {
          pbVar1 = (byte *)(iVar3 + lVar5 + uVar13);
          uVar13 = uVar13 + 1;
          bVar6 = (byte)uVar8;
          uVar8 = uVar8 + 8;
          uVar10 = uVar10 | (ulonglong)*pbVar1 << (bVar6 & 0x3f);
        } while (uVar8 < 0x10);
        uVar13 = (ulonglong)((*(byte *)((iVar3 + 2) + lVar5) & 1) != 0) + 1;
        if ((uVar11 < uVar7) &&
           (puVar2 = (ulonglong *)(*(longlong *)(param_1 + 0x38) + uVar11 * 8),
           *puVar2 < uVar13 * uVar10 + 3 + uVar9)) {
          iVar4 = 2;
          iVar3 = ((int)*puVar2 - iVar3) + -3;
          if (0 < iVar3) {
            lVar12 = (longlong)(int)((ulonglong)(longlong)iVar3 / uVar13);
            iVar4 = FUN_180026d50(*(longlong *)(param_1 + 0x58) + local_res8,lVar5 + 2 + uVar9,
                                  lVar12);
            uVar10 = uVar10 - lVar12;
            iVar4 = iVar4 + 2;
          }
          while (uVar11 = uVar11 + 1, uVar11 < uVar7) {
            uVar8 = *(ulonglong *)(*(longlong *)(param_1 + 0x38) + uVar11 * 8);
            if (uVar9 + 1 + uVar10 <= uVar8) break;
            uVar8 = ((uVar8 - *(longlong *)(*(longlong *)(param_1 + 0x38) + uVar11 * 8 + -8)) - 1) /
                    uVar13;
            iVar3 = FUN_180026d50(*(longlong *)(param_1 + 0x58) + local_res8,
                                  (longlong)iVar4 + *(longlong *)(param_1 + 0x10) + uVar9,uVar8);
            iVar4 = iVar4 + iVar3;
            uVar10 = uVar10 + (-1 - uVar8);
          }
          if (uVar10 != 0) {
            iVar3 = FUN_180026d50(local_res8 + *(longlong *)(param_1 + 0x58),
                                  (longlong)iVar4 + *(longlong *)(param_1 + 0x10) + uVar9,uVar10);
            iVar4 = iVar4 + iVar3;
          }
          lVar5 = (longlong)iVar4;
        }
        else {
          lVar5 = FUN_180026c50(*(longlong *)(param_1 + 0x58) + local_res8,lVar5 + uVar9);
        }
        uVar9 = uVar9 + lVar5;
        local_res20 = local_res20 + 1;
        local_res8 = local_res8 + 0x38;
      } while (local_res20 < (ulonglong)(longlong)*(int *)(param_1 + 0x54));
    }
  }
  return uVar9 + 4 + (uVar9 / 0x2020) * 4;
}

