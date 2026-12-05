
void FUN_1806cf290(longlong *param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong lVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined8 uVar11;
  
  uVar11 = 0xfffffffffffffffe;
  lVar3 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar6 = *(longlong *)(param_2 + 0x18);
  if (lVar6 == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x18);
  }
  else if (lVar6 != lVar3) {
    FUN_180577f30(lVar6,lVar3,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  lVar3 = param_1[1];
  if (*(longlong *)(lVar3 + 0x10) != 0) {
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
    lVar6 = *(longlong *)(param_2 + 0x20);
    if (lVar6 == lRam000000018085ce30) {
      FUN_180571410(param_2 + 0x20);
    }
    else if (lVar6 != lVar3) {
      FUN_180577f30(lVar6,lVar3,0,0xffffffffffffffff,uVar11);
    }
  }
  if (*(int *)((longlong)param_1 + 0x7c) == 3) {
    uVar11 = FUN_1806dc150();
    FUN_1806e5300(param_2,uVar11);
  }
  uVar7 = 0;
  uVar9 = uVar7;
  uVar10 = uVar7;
  if (0 < (int)param_1[3]) {
    do {
      uVar11 = **(undefined8 **)(uVar10 + param_1[4]);
      piVar4 = *(int **)(param_2 + 0x38);
      if (piVar4 == (int *)0x0) {
code_r0x0001806cf382:
        func_0x0001806f5760(param_2 + 0x28,*(int *)(param_2 + 0x34) + 1);
code_r0x0001806cf391:
        **(int **)(param_2 + 0x38) = **(int **)(param_2 + 0x38) + 1;
        uVar5 = FUN_180578400(*(undefined8 *)(param_2 + 0x28));
        *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)*(int *)(param_2 + 0x30) * 8)
             = uVar5;
        *(int *)(param_2 + 0x30) = *(int *)(param_2 + 0x30) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x30);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x34)) goto code_r0x0001806cf382;
          goto code_r0x0001806cf391;
        }
        uVar5 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x30) = iVar1 + 1;
      }
      FUN_180577f30(uVar5,uVar11,0,0xffffffffffffffff);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      uVar10 = uVar10 + 8;
    } while ((int)uVar8 < (int)param_1[3]);
  }
  uVar9 = uVar7;
  uVar10 = uVar7;
  if (0 < (int)param_1[5]) {
    do {
      uVar2 = *(undefined4 *)(uVar10 + param_1[6]);
      if (*(int *)(param_2 + 0x40) == *(int *)(param_2 + 0x44)) {
        FUN_180578ca0(param_2 + 0x40,*(int *)(param_2 + 0x44) + 1);
      }
      *(undefined4 *)(*(longlong *)(param_2 + 0x48) + 8 + (longlong)*(int *)(param_2 + 0x40) * 4) =
           uVar2;
      *(int *)(param_2 + 0x40) = *(int *)(param_2 + 0x40) + 1;
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      uVar10 = uVar10 + 4;
    } while ((int)uVar8 < (int)param_1[5]);
  }
  uVar9 = uVar7;
  uVar10 = uVar7;
  if (0 < (int)param_1[7]) {
    do {
      uVar2 = *(undefined4 *)(uVar10 + param_1[8]);
      if (*(int *)(param_2 + 0x50) == *(int *)(param_2 + 0x54)) {
        FUN_180578ca0(param_2 + 0x50,*(int *)(param_2 + 0x54) + 1);
      }
      *(undefined4 *)(*(longlong *)(param_2 + 0x58) + 8 + (longlong)*(int *)(param_2 + 0x50) * 4) =
           uVar2;
      *(int *)(param_2 + 0x50) = *(int *)(param_2 + 0x50) + 1;
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      uVar10 = uVar10 + 4;
    } while ((int)uVar8 < (int)param_1[7]);
  }
  uVar9 = uVar7;
  if (0 < (int)param_1[9]) {
    do {
      piVar4 = *(int **)(param_2 + 0x70);
      if (piVar4 == (int *)0x0) {
code_r0x0001806cf499:
        func_0x0001806f5760(param_2 + 0x60,*(int *)(param_2 + 0x6c) + 1);
code_r0x0001806cf4a8:
        **(int **)(param_2 + 0x70) = **(int **)(param_2 + 0x70) + 1;
        uVar11 = func_0x0001806d9980(0,*(undefined8 *)(param_2 + 0x60));
        *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8 + (longlong)*(int *)(param_2 + 0x68) * 8)
             = uVar11;
        *(int *)(param_2 + 0x68) = *(int *)(param_2 + 0x68) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x68);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x6c)) goto code_r0x0001806cf499;
          goto code_r0x0001806cf4a8;
        }
        uVar11 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x68) = iVar1 + 1;
      }
      FUN_1806ce820((longlong)(int)uVar9 * 0xa8 + param_1[10],uVar11);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < (int)param_1[9]);
  }
  uVar9 = uVar7;
  if (0 < (int)param_1[0xb]) {
    do {
      piVar4 = *(int **)(param_2 + 0x88);
      if (piVar4 == (int *)0x0) {
code_r0x0001806cf533:
        func_0x0001806f5760(param_2 + 0x78,*(int *)(param_2 + 0x84) + 1);
code_r0x0001806cf545:
        **(int **)(param_2 + 0x88) = **(int **)(param_2 + 0x88) + 1;
        uVar11 = func_0x0001806d99b0(0,*(undefined8 *)(param_2 + 0x78));
        *(undefined8 *)(*(longlong *)(param_2 + 0x88) + 8 + (longlong)*(int *)(param_2 + 0x80) * 8)
             = uVar11;
        *(int *)(param_2 + 0x80) = *(int *)(param_2 + 0x80) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x80);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x84)) goto code_r0x0001806cf533;
          goto code_r0x0001806cf545;
        }
        uVar11 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x80) = iVar1 + 1;
      }
      FUN_1806cede0((longlong)(int)uVar9 * 0x38 + param_1[0xc],uVar11);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < (int)param_1[0xb]);
  }
  if (0 < (int)param_1[0xd]) {
    uVar9 = uVar7;
    do {
      piVar4 = *(int **)(param_2 + 0xa0);
      if (piVar4 == (int *)0x0) {
code_r0x0001806cf5c9:
        func_0x0001806f5760((undefined8 *)(param_2 + 0x90),*(int *)(param_2 + 0x9c) + 1);
code_r0x0001806cf5d6:
        **(int **)(param_2 + 0xa0) = **(int **)(param_2 + 0xa0) + 1;
        uVar11 = func_0x0001806d9a00(0,*(undefined8 *)(param_2 + 0x90));
        *(undefined8 *)(*(longlong *)(param_2 + 0xa0) + 8 + (longlong)*(int *)(param_2 + 0x98) * 8)
             = uVar11;
        *(int *)(param_2 + 0x98) = *(int *)(param_2 + 0x98) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x98);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x9c)) goto code_r0x0001806cf5c9;
          goto code_r0x0001806cf5d6;
        }
        uVar11 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x98) = iVar1 + 1;
      }
      FUN_1806cf940((longlong)(int)uVar9 * 0x30 + param_1[0xe],uVar11);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < (int)param_1[0xd]);
  }
  if (0 < (int)param_1[0xf]) {
    uVar9 = uVar7;
    do {
      piVar4 = *(int **)(param_2 + 0xb8);
      if (piVar4 == (int *)0x0) {
code_r0x0001806cf64c:
        func_0x0001806f5760((undefined8 *)(param_2 + 0xa8),*(int *)(param_2 + 0xb4) + 1);
code_r0x0001806cf659:
        **(int **)(param_2 + 0xb8) = **(int **)(param_2 + 0xb8) + 1;
        uVar11 = func_0x0001806d99d0(0,*(undefined8 *)(param_2 + 0xa8));
        *(undefined8 *)(*(longlong *)(param_2 + 0xb8) + 8 + (longlong)*(int *)(param_2 + 0xb0) * 8)
             = uVar11;
        *(int *)(param_2 + 0xb0) = *(int *)(param_2 + 0xb0) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0xb0);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0xb4)) goto code_r0x0001806cf64c;
          goto code_r0x0001806cf659;
        }
        uVar11 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0xb0) = iVar1 + 1;
      }
      FUN_1806cefe0((longlong)(int)uVar9 * 0x90 + param_1[0x11],uVar11);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < (int)param_1[0xf]);
  }
  lVar3 = param_1[0x12];
  lVar6 = FUN_180718a70();
  if (lVar3 != lVar6) {
    lVar3 = param_1[0x12];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x200;
    if (*(longlong *)(param_2 + 0xc0) == 0) {
      lVar6 = func_0x000180745d1e(0x80);
      if (lVar6 != 0) {
        uVar7 = FUN_180706d10(lVar6);
      }
      *(ulonglong *)(param_2 + 0xc0) = uVar7;
    }
    FUN_18070ada0(*(undefined8 *)(param_2 + 0xc0),lVar3);
  }
  return;
}

