
void FUN_1806ce820(longlong *param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  int *piVar3;
  undefined1 *puVar4;
  longlong lVar5;
  undefined8 uVar6;
  int iVar7;
  uint uVar8;
  int iVar10;
  longlong lVar11;
  ulonglong uVar12;
  int iStackX_8;
  longlong lStackX_18;
  ulonglong uVar9;
  
  lVar11 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar5 = *(longlong *)(param_2 + 0x18);
  if (lVar5 == lRam000000018085ce30) {
    FUN_180571410();
  }
  else if (lVar5 != lVar11) {
    FUN_180577f30(lVar5,lVar11,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  iVar7 = 0;
  iVar10 = 0;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      piVar3 = *(int **)(param_2 + 0x30);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ce89a:
        func_0x0001806f5760(param_2 + 0x20,*(int *)(param_2 + 0x2c) + 1);
code_r0x0001806ce8a8:
        **(int **)(param_2 + 0x30) = **(int **)(param_2 + 0x30) + 1;
        uVar6 = func_0x0001806d99d0(0,*(undefined8 *)(param_2 + 0x20));
        *(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + (longlong)*(int *)(param_2 + 0x28) * 8)
             = uVar6;
        *(int *)(param_2 + 0x28) = *(int *)(param_2 + 0x28) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x28);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x2c)) goto code_r0x0001806ce89a;
          goto code_r0x0001806ce8a8;
        }
        uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x28) = iVar1 + 1;
      }
      FUN_1806cefe0((longlong)iVar10 * 0x90 + param_1[6],uVar6);
      iVar10 = iVar10 + 1;
    } while (iVar10 < *(int *)((longlong)param_1 + 0x2c));
  }
  iVar10 = 0;
  if (0 < (int)param_1[7]) {
    do {
      piVar3 = *(int **)(param_2 + 0xa8);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ce925:
        func_0x0001806f5760((undefined8 *)(param_2 + 0x98),*(int *)(param_2 + 0xa4) + 1);
code_r0x0001806ce932:
        **(int **)(param_2 + 0xa8) = **(int **)(param_2 + 0xa8) + 1;
        uVar6 = func_0x0001806d99f0(0,*(undefined8 *)(param_2 + 0x98));
        *(undefined8 *)(*(longlong *)(param_2 + 0xa8) + 8 + (longlong)*(int *)(param_2 + 0xa0) * 8)
             = uVar6;
        *(int *)(param_2 + 0xa0) = *(int *)(param_2 + 0xa0) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0xa0);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0xa4)) goto code_r0x0001806ce925;
          goto code_r0x0001806ce932;
        }
        uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0xa0) = iVar1 + 1;
      }
      FUN_1806cf890((longlong)iVar10 * 0x30 + param_1[8],uVar6);
      iVar10 = iVar10 + 1;
    } while (iVar10 < (int)param_1[7]);
  }
  iVar10 = 0;
  if (0 < (int)param_1[9]) {
    do {
      piVar3 = *(int **)(param_2 + 0x60);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ce9a5:
        func_0x0001806f5760(param_2 + 0x50,*(int *)(param_2 + 0x5c) + 1);
code_r0x0001806ce9b3:
        **(int **)(param_2 + 0x60) = **(int **)(param_2 + 0x60) + 1;
        uVar6 = func_0x0001806d9980(0,*(undefined8 *)(param_2 + 0x50));
        *(undefined8 *)(*(longlong *)(param_2 + 0x60) + 8 + (longlong)*(int *)(param_2 + 0x58) * 8)
             = uVar6;
        *(int *)(param_2 + 0x58) = *(int *)(param_2 + 0x58) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x58);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x5c)) goto code_r0x0001806ce9a5;
          goto code_r0x0001806ce9b3;
        }
        uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x58) = iVar1 + 1;
      }
      FUN_1806ce820((longlong)iVar10 * 0xa8 + param_1[10],uVar6);
      iVar10 = iVar10 + 1;
    } while (iVar10 < (int)param_1[9]);
  }
  iVar10 = 0;
  if (0 < (int)param_1[0xb]) {
    do {
      piVar3 = *(int **)(param_2 + 0x78);
      if (piVar3 == (int *)0x0) {
code_r0x0001806cea25:
        func_0x0001806f5760(param_2 + 0x68,*(int *)(param_2 + 0x74) + 1);
code_r0x0001806cea33:
        **(int **)(param_2 + 0x78) = **(int **)(param_2 + 0x78) + 1;
        uVar6 = func_0x0001806d99b0(0,*(undefined8 *)(param_2 + 0x68));
        *(undefined8 *)(*(longlong *)(param_2 + 0x78) + 8 + (longlong)*(int *)(param_2 + 0x70) * 8)
             = uVar6;
        *(int *)(param_2 + 0x70) = *(int *)(param_2 + 0x70) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x70);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x74)) goto code_r0x0001806cea25;
          goto code_r0x0001806cea33;
        }
        uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x70) = iVar1 + 1;
      }
      FUN_1806cede0((longlong)iVar10 * 0x38 + param_1[0xc],uVar6);
      iVar10 = iVar10 + 1;
    } while (iVar10 < (int)param_1[0xb]);
  }
  if (0 < (int)param_1[0xd]) {
    lVar11 = 0;
    do {
      piVar3 = *(int **)(param_2 + 0x90);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ceaab:
        func_0x0001806f5760((undefined8 *)(param_2 + 0x80),*(int *)(param_2 + 0x8c) + 1);
code_r0x0001806ceab8:
        **(int **)(param_2 + 0x90) = **(int **)(param_2 + 0x90) + 1;
        lVar5 = func_0x0001806d9990(0,*(undefined8 *)(param_2 + 0x80));
        *(longlong *)(*(longlong *)(param_2 + 0x90) + 8 + (longlong)*(int *)(param_2 + 0x88) * 8) =
             lVar5;
        *(int *)(param_2 + 0x88) = *(int *)(param_2 + 0x88) + 1;
      }
      else {
        iVar10 = *(int *)(param_2 + 0x88);
        if (*piVar3 <= iVar10) {
          if (*piVar3 == *(int *)(param_2 + 0x8c)) goto code_r0x0001806ceaab;
          goto code_r0x0001806ceab8;
        }
        lVar5 = *(longlong *)(piVar3 + (longlong)iVar10 * 2 + 2);
        *(int *)(param_2 + 0x88) = iVar10 + 1;
      }
      uVar2 = *(undefined4 *)(lVar11 + param_1[0xe]);
      *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 1;
      *(undefined4 *)(lVar5 + 0x18) = uVar2;
      uVar2 = *(undefined4 *)(lVar11 + 4 + param_1[0xe]);
      *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 2;
      *(undefined4 *)(lVar5 + 0x1c) = uVar2;
      iVar7 = iVar7 + 1;
      lVar11 = lVar11 + 8;
    } while (iVar7 < (int)param_1[0xd]);
  }
  iVar7 = 0;
  if (0 < (int)param_1[0xf]) {
    do {
      piVar3 = *(int **)(param_2 + 0x48);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ceb3c:
        func_0x0001806f5760(param_2 + 0x38,*(int *)(param_2 + 0x44) + 1);
code_r0x0001806ceb4a:
        **(int **)(param_2 + 0x48) = **(int **)(param_2 + 0x48) + 1;
        uVar6 = func_0x0001806d99d0(0,*(undefined8 *)(param_2 + 0x38));
        *(undefined8 *)(*(longlong *)(param_2 + 0x48) + 8 + (longlong)*(int *)(param_2 + 0x40) * 8)
             = uVar6;
        *(int *)(param_2 + 0x40) = *(int *)(param_2 + 0x40) + 1;
      }
      else {
        iVar10 = *(int *)(param_2 + 0x40);
        if (*piVar3 <= iVar10) {
          if (*piVar3 == *(int *)(param_2 + 0x44)) goto code_r0x0001806ceb3c;
          goto code_r0x0001806ceb4a;
        }
        uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar10 * 2 + 2);
        *(int *)(param_2 + 0x40) = iVar10 + 1;
      }
      FUN_1806cefe0((longlong)iVar7 * 0x90 + param_1[0x10],uVar6);
      iVar7 = iVar7 + 1;
    } while (iVar7 < (int)param_1[0xf]);
  }
  uVar9 = 0;
  if (0 < (int)param_1[0x11]) {
    uVar12 = uVar9;
    do {
      piVar3 = *(int **)(param_2 + 200);
      if (piVar3 == (int *)0x0) {
code_r0x0001806cebd6:
        func_0x0001806f5760((undefined8 *)(param_2 + 0xb8),*(int *)(param_2 + 0xc4) + 1);
code_r0x0001806cebe3:
        **(int **)(param_2 + 200) = **(int **)(param_2 + 200) + 1;
        lVar11 = func_0x0001806d99a0(0,*(undefined8 *)(param_2 + 0xb8));
        *(longlong *)(*(longlong *)(param_2 + 200) + 8 + (longlong)*(int *)(param_2 + 0xc0) * 8) =
             lVar11;
        *(int *)(param_2 + 0xc0) = *(int *)(param_2 + 0xc0) + 1;
      }
      else {
        iVar7 = *(int *)(param_2 + 0xc0);
        if (*piVar3 <= iVar7) {
          if (*piVar3 == *(int *)(param_2 + 0xc4)) goto code_r0x0001806cebd6;
          goto code_r0x0001806cebe3;
        }
        lVar11 = *(longlong *)(piVar3 + (longlong)iVar7 * 2 + 2);
        *(int *)(param_2 + 0xc0) = iVar7 + 1;
      }
      uVar2 = *(undefined4 *)(uVar12 + param_1[0x12]);
      *(uint *)(lVar11 + 0x10) = *(uint *)(lVar11 + 0x10) | 1;
      *(undefined4 *)(lVar11 + 0x18) = uVar2;
      uVar2 = *(undefined4 *)(uVar12 + 4 + param_1[0x12]);
      *(uint *)(lVar11 + 0x10) = *(uint *)(lVar11 + 0x10) | 2;
      *(undefined4 *)(lVar11 + 0x1c) = uVar2;
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      uVar12 = uVar12 + 8;
    } while ((int)uVar8 < (int)param_1[0x11]);
  }
  iStackX_8 = 0;
  if (0 < (int)param_1[0x13]) {
    lStackX_18 = 0;
    do {
      uVar6 = *(undefined8 *)(lStackX_18 + param_1[0x14]);
      piVar3 = *(int **)(param_2 + 0xe0);
      if (piVar3 == (int *)0x0) {
code_r0x0001806ceca8:
        func_0x0001806f5760((longlong *)(param_2 + 0xd0),*(int *)(param_2 + 0xdc) + 1);
code_r0x0001806cecb5:
        **(int **)(param_2 + 0xe0) = **(int **)(param_2 + 0xe0) + 1;
        lVar11 = *(longlong *)(param_2 + 0xd0);
        if (lVar11 == 0) {
          puVar4 = (undefined1 *)func_0x000180745d1e(0x20);
          if (puVar4 == (undefined1 *)0x0) {
            puVar4 = (undefined1 *)0x0;
          }
          else {
            *(undefined8 *)(puVar4 + 0x18) = 0xf;
            *(undefined8 *)(puVar4 + 0x10) = 0;
            *puVar4 = 0;
          }
        }
        else {
          puVar4 = (undefined1 *)FUN_1806f62a0(lVar11,0x18085abe0,0x20);
          if (puVar4 == (undefined1 *)0x0) {
            puVar4 = (undefined1 *)0x0;
          }
          else {
            *(undefined8 *)(puVar4 + 0x18) = 0xf;
            *(undefined8 *)(puVar4 + 0x10) = 0;
            *puVar4 = 0;
          }
          FUN_1806f6240(lVar11,puVar4,FUN_180577d70);
        }
        *(undefined1 **)(*(longlong *)(param_2 + 0xe0) + 8 + (longlong)*(int *)(param_2 + 0xd8) * 8)
             = puVar4;
        *(int *)(param_2 + 0xd8) = *(int *)(param_2 + 0xd8) + 1;
      }
      else {
        iVar7 = *(int *)(param_2 + 0xd8);
        if (*piVar3 <= iVar7) {
          if (*piVar3 == *(int *)(param_2 + 0xdc)) goto code_r0x0001806ceca8;
          goto code_r0x0001806cecb5;
        }
        puVar4 = *(undefined1 **)(piVar3 + (longlong)iVar7 * 2 + 2);
        *(int *)(param_2 + 0xd8) = iVar7 + 1;
      }
      FUN_180577f30(puVar4,uVar6,0,0xffffffffffffffff);
      iStackX_8 = iStackX_8 + 1;
      lStackX_18 = lStackX_18 + 8;
    } while (iStackX_8 < (int)param_1[0x13]);
  }
  uVar6 = 0;
  lVar11 = param_1[4];
  lVar5 = FUN_180718aa0();
  if (lVar11 != lVar5) {
    lVar11 = param_1[4];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x80;
    if (*(longlong *)(param_2 + 0xb0) == 0) {
      lVar5 = func_0x000180745d1e(0x50);
      if (lVar5 != 0) {
        uVar6 = FUN_180706d60(lVar5);
      }
      *(undefined8 *)(param_2 + 0xb0) = uVar6;
    }
    FUN_18070ade0(*(undefined8 *)(param_2 + 0xb0),lVar11);
  }
  return;
}

