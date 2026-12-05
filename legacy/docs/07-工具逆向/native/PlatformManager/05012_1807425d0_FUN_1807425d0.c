
ulonglong FUN_1807425d0(ulonglong *param_1)

{
  int *piVar1;
  int iVar2;
  int *piVar3;
  longlong lVar4;
  longlong lVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  uint uVar11;
  int iVar12;
  ulonglong uVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  ulonglong uVar16;
  bool bVar17;
  int iStack_80;
  int iStack_70;
  int iStack_60;
  undefined1 auStack_58 [16];
  undefined1 auStack_48 [32];
  undefined1 auStack_28 [16];
  
  uVar16 = 0;
  if (0xfffffffffffffffc < *param_1) {
    uVar13 = FUN_1807446b0();
    uVar16 = uVar13 & 0xffffffff;
    if ((int)uVar13 != 0) {
      return uVar13;
    }
  }
  piVar3 = (int *)*param_1;
  iVar12 = piVar3[2];
  if (-1 < iVar12) {
    LOCK();
    iVar2 = *piVar3;
    if (iVar2 == 0) {
      *piVar3 = 1;
    }
    UNLOCK();
    if (iVar2 == 0) {
      if (iVar12 == 0) {
        return uVar16;
      }
      piVar3[1] = 1;
      puVar14 = (undefined8 *)FUN_180742fb0(auStack_58);
      uVar8 = puVar14[1];
      *(undefined8 *)(piVar3 + 4) = *puVar14;
      *(undefined8 *)(piVar3 + 6) = uVar8;
      return uVar16;
    }
    if (iVar12 == 1) {
      plVar15 = (longlong *)FUN_180742fb0(auStack_48);
      if (*(longlong *)(piVar3 + 4) == *plVar15) {
        iStack_80 = (int)plVar15[1];
        iStack_70 = (int)*(undefined8 *)(piVar3 + 6);
        if (iStack_70 == iStack_80) {
code_r0x000180742747:
          piVar3[1] = piVar3[1] + 1;
          return uVar16;
        }
      }
    }
    return 0x10;
  }
  LOCK();
  piVar1 = (int *)(*(longlong *)(piVar3 + 10) + 8);
  uVar11 = 0;
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar2 == 2) {
    return 0x7f;
  }
  plVar15 = (longlong *)FUN_180742fb0();
  lVar5 = *plVar15;
  uVar6 = *(undefined4 *)((longlong)plVar15 + 4);
  lVar9 = *plVar15;
  lVar10 = plVar15[1];
  uVar7 = *(undefined4 *)((longlong)plVar15 + 0xc);
  LOCK();
  iVar2 = *piVar3;
  if (iVar2 == 0) {
    *piVar3 = 1;
  }
  UNLOCK();
  if (iVar2 == 0) {
    if (iVar12 == -1) goto code_r0x0001807426db;
  }
  else {
    if (iVar12 == -2) {
      plVar15 = (longlong *)FUN_180742fb0(auStack_28);
      if (*(longlong *)(piVar3 + 4) == *plVar15) {
        iStack_70 = (int)plVar15[1];
        iStack_60 = (int)*(undefined8 *)(piVar3 + 6);
        if (iStack_60 == iStack_70) goto code_r0x000180742747;
      }
    }
    piVar1 = (int *)(*(longlong *)(*param_1 + 0x28) + 8);
    LOCK();
    iVar12 = *piVar1;
    bVar17 = iVar12 == -1;
    if (bVar17) {
      *piVar1 = 1;
      iVar12 = -1;
    }
    UNLOCK();
    if (bVar17) {
      uVar11 = 0x85;
    }
    else if (iVar12 == 2) {
      return 0x7f;
    }
    uVar16 = (ulonglong)uVar11;
    if (uVar11 != 0x85) {
      if (uVar11 == 0) {
        uVar11 = 0x10;
      }
      return (ulonglong)uVar11;
    }
  }
  piVar3[1] = 1;
code_r0x0001807426db:
  uVar13 = *param_1;
  lVar4 = *(longlong *)(uVar13 + 0x28);
  *(int *)(uVar13 + 0x10) = (int)lVar5;
  *(undefined4 *)(uVar13 + 0x14) = uVar6;
  *(int *)(uVar13 + 0x18) = (int)lVar10;
  *(undefined4 *)(uVar13 + 0x1c) = uVar7;
  lVar5 = *(longlong *)(lVar9 + 0x178);
  *(undefined8 *)(lVar4 + 0x10) = 0;
  if (lVar5 == 0) {
    *(undefined8 *)(lVar4 + 0x18) = 0;
    *(longlong *)(lVar9 + 0x178) = lVar4;
  }
  else {
    *(undefined8 *)(lVar4 + 0x18) = *(undefined8 *)(lVar9 + 0x178);
    *(longlong *)(*(longlong *)(lVar9 + 0x178) + 0x10) = lVar4;
    *(longlong *)(lVar9 + 0x178) = lVar4;
  }
  return uVar16;
}

