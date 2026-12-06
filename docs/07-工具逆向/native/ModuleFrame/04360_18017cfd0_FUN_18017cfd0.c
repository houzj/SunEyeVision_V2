
void FUN_18017cfd0(longlong *param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  longlong lVar6;
  void *pvVar7;
  ulonglong uVar8;
  uint uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  undefined8 uVar12;
  
  uVar12 = 0xfffffffffffffffe;
  lVar3 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar6 = *(longlong *)(param_2 + 0x18);
  if (lVar6 == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x18);
  }
  else if (lVar6 != lVar3) {
    FUN_180006470(lVar6,lVar3,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  lVar3 = param_1[1];
  if (*(longlong *)(lVar3 + 0x10) != 0) {
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
    lVar6 = *(longlong *)(param_2 + 0x20);
    if (lVar6 == DAT_1802b15e8) {
      FUN_180001ac0(param_2 + 0x20);
    }
    else if (lVar6 != lVar3) {
      FUN_180006470(lVar6,lVar3,0,0xffffffffffffffff,uVar12);
    }
  }
  if (*(int *)((longlong)param_1 + 0x7c) == 3) {
    uVar12 = FUN_180189e90();
    FUN_180193970(param_2,uVar12);
  }
  uVar8 = 0;
  uVar10 = uVar8;
  uVar11 = uVar8;
  if (0 < (int)param_1[3]) {
    do {
      uVar12 = **(undefined8 **)(uVar11 + param_1[4]);
      piVar4 = *(int **)(param_2 + 0x38);
      if (piVar4 == (int *)0x0) {
LAB_18017d0c2:
        FUN_1801a3ee0(param_2 + 0x28,*(int *)(param_2 + 0x34) + 1);
LAB_18017d0d1:
        **(int **)(param_2 + 0x38) = **(int **)(param_2 + 0x38) + 1;
        uVar5 = FUN_18000ddc0(*(undefined8 *)(param_2 + 0x28));
        *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)*(int *)(param_2 + 0x30) * 8)
             = uVar5;
        *(int *)(param_2 + 0x30) = *(int *)(param_2 + 0x30) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x30);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x34)) goto LAB_18017d0c2;
          goto LAB_18017d0d1;
        }
        uVar5 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x30) = iVar1 + 1;
      }
      FUN_180006470(uVar5,uVar12,0,0xffffffffffffffff);
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
      uVar11 = uVar11 + 8;
    } while ((int)uVar9 < (int)param_1[3]);
  }
  uVar10 = uVar8;
  uVar11 = uVar8;
  if (0 < (int)param_1[5]) {
    do {
      uVar2 = *(undefined4 *)(uVar11 + param_1[6]);
      if (*(int *)(param_2 + 0x40) == *(int *)(param_2 + 0x44)) {
        FUN_18000ee00(param_2 + 0x40,*(int *)(param_2 + 0x44) + 1);
      }
      *(undefined4 *)(*(longlong *)(param_2 + 0x48) + 8 + (longlong)*(int *)(param_2 + 0x40) * 4) =
           uVar2;
      *(int *)(param_2 + 0x40) = *(int *)(param_2 + 0x40) + 1;
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
      uVar11 = uVar11 + 4;
    } while ((int)uVar9 < (int)param_1[5]);
  }
  uVar10 = uVar8;
  uVar11 = uVar8;
  if (0 < (int)param_1[7]) {
    do {
      uVar2 = *(undefined4 *)(uVar11 + param_1[8]);
      if (*(int *)(param_2 + 0x50) == *(int *)(param_2 + 0x54)) {
        FUN_18000ee00(param_2 + 0x50,*(int *)(param_2 + 0x54) + 1);
      }
      *(undefined4 *)(*(longlong *)(param_2 + 0x58) + 8 + (longlong)*(int *)(param_2 + 0x50) * 4) =
           uVar2;
      *(int *)(param_2 + 0x50) = *(int *)(param_2 + 0x50) + 1;
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
      uVar11 = uVar11 + 4;
    } while ((int)uVar9 < (int)param_1[7]);
  }
  uVar10 = uVar8;
  if (0 < (int)param_1[9]) {
    do {
      piVar4 = *(int **)(param_2 + 0x70);
      if (piVar4 == (int *)0x0) {
LAB_18017d1d9:
        FUN_1801a3ee0(param_2 + 0x60,*(int *)(param_2 + 0x6c) + 1);
LAB_18017d1e8:
        **(int **)(param_2 + 0x70) = **(int **)(param_2 + 0x70) + 1;
        uVar12 = FUN_1801876c0(0,*(undefined8 *)(param_2 + 0x60));
        *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8 + (longlong)*(int *)(param_2 + 0x68) * 8)
             = uVar12;
        *(int *)(param_2 + 0x68) = *(int *)(param_2 + 0x68) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x68);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x6c)) goto LAB_18017d1d9;
          goto LAB_18017d1e8;
        }
        uVar12 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x68) = iVar1 + 1;
      }
      FUN_18017c560((longlong)(int)uVar10 * 0xa8 + param_1[10],uVar12);
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
    } while ((int)uVar9 < (int)param_1[9]);
  }
  uVar10 = uVar8;
  if (0 < (int)param_1[0xb]) {
    do {
      piVar4 = *(int **)(param_2 + 0x88);
      if (piVar4 == (int *)0x0) {
LAB_18017d273:
        FUN_1801a3ee0(param_2 + 0x78,*(int *)(param_2 + 0x84) + 1);
LAB_18017d285:
        **(int **)(param_2 + 0x88) = **(int **)(param_2 + 0x88) + 1;
        uVar12 = FUN_1801876f0(0,*(undefined8 *)(param_2 + 0x78));
        *(undefined8 *)(*(longlong *)(param_2 + 0x88) + 8 + (longlong)*(int *)(param_2 + 0x80) * 8)
             = uVar12;
        *(int *)(param_2 + 0x80) = *(int *)(param_2 + 0x80) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x80);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x84)) goto LAB_18017d273;
          goto LAB_18017d285;
        }
        uVar12 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x80) = iVar1 + 1;
      }
      FUN_18017cb20((longlong)(int)uVar10 * 0x38 + param_1[0xc],uVar12);
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
    } while ((int)uVar9 < (int)param_1[0xb]);
  }
  if (0 < (int)param_1[0xd]) {
    uVar10 = uVar8;
    do {
      piVar4 = *(int **)(param_2 + 0xa0);
      if (piVar4 == (int *)0x0) {
LAB_18017d309:
        FUN_1801a3ee0((undefined8 *)(param_2 + 0x90),*(int *)(param_2 + 0x9c) + 1);
LAB_18017d316:
        **(int **)(param_2 + 0xa0) = **(int **)(param_2 + 0xa0) + 1;
        uVar12 = FUN_180187740(0,*(undefined8 *)(param_2 + 0x90));
        *(undefined8 *)(*(longlong *)(param_2 + 0xa0) + 8 + (longlong)*(int *)(param_2 + 0x98) * 8)
             = uVar12;
        *(int *)(param_2 + 0x98) = *(int *)(param_2 + 0x98) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x98);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0x9c)) goto LAB_18017d309;
          goto LAB_18017d316;
        }
        uVar12 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x98) = iVar1 + 1;
      }
      FUN_18017d680((longlong)(int)uVar10 * 0x30 + param_1[0xe],uVar12);
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
    } while ((int)uVar9 < (int)param_1[0xd]);
  }
  if (0 < (int)param_1[0xf]) {
    uVar10 = uVar8;
    do {
      piVar4 = *(int **)(param_2 + 0xb8);
      if (piVar4 == (int *)0x0) {
LAB_18017d38c:
        FUN_1801a3ee0((undefined8 *)(param_2 + 0xa8),*(int *)(param_2 + 0xb4) + 1);
LAB_18017d399:
        **(int **)(param_2 + 0xb8) = **(int **)(param_2 + 0xb8) + 1;
        uVar12 = FUN_180187710(0,*(undefined8 *)(param_2 + 0xa8));
        *(undefined8 *)(*(longlong *)(param_2 + 0xb8) + 8 + (longlong)*(int *)(param_2 + 0xb0) * 8)
             = uVar12;
        *(int *)(param_2 + 0xb0) = *(int *)(param_2 + 0xb0) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0xb0);
        if (*piVar4 <= iVar1) {
          if (*piVar4 == *(int *)(param_2 + 0xb4)) goto LAB_18017d38c;
          goto LAB_18017d399;
        }
        uVar12 = *(undefined8 *)(piVar4 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0xb0) = iVar1 + 1;
      }
      FUN_18017cd20((longlong)(int)uVar10 * 0x90 + param_1[0x11],uVar12);
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
    } while ((int)uVar9 < (int)param_1[0xf]);
  }
  lVar3 = param_1[0x12];
  lVar6 = FUN_1801c6f00();
  if (lVar3 != lVar6) {
    lVar3 = param_1[0x12];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x200;
    if (*(longlong *)(param_2 + 0xc0) == 0) {
      pvVar7 = operator_new(0x80);
      if (pvVar7 != (void *)0x0) {
        uVar8 = FUN_1801b52e0(pvVar7);
      }
      *(ulonglong *)(param_2 + 0xc0) = uVar8;
    }
    FUN_1801b92f0(*(undefined8 *)(param_2 + 0xc0),lVar3);
  }
  return;
}

