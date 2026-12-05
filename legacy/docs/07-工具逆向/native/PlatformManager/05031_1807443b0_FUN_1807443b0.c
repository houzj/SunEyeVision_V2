
ulonglong FUN_1807443b0(undefined8 *param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  uint *puVar1;
  int *piVar2;
  int iVar3;
  int *piVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  uint uVar8;
  int iVar9;
  longlong *plVar10;
  ulonglong uVar11;
  uint *puVar12;
  int iVar13;
  int iStack_30;
  undefined1 auStack_28 [16];
  undefined1 auStack_18 [16];
  
  if ((param_1 == (undefined8 *)0x0) || (piVar4 = (int *)*param_1, piVar4 == (int *)0x0)) {
    return 0x16;
  }
  if (piVar4 == (int *)0xffffffffffffffff) {
    return 0;
  }
  piVar2 = piVar4 + 8;
  uVar11 = FUN_180742200(piVar2);
  if ((int)uVar11 != 0) {
    return uVar11;
  }
  iVar9 = piVar4[2];
  if (iVar9 == 0) {
    if (piVar4[1] < *piVar4) {
      iVar9 = FUN_180744f50(piVar4 + 6);
      if (iVar9 != 0) {
        puVar12 = (uint *)_errno();
        uVar8 = *puVar12;
        FUN_1807427e0(piVar2);
        return (ulonglong)uVar8;
      }
      if (piVar4[1] != 0) {
        *piVar4 = *piVar4 - piVar4[1];
        piVar4[1] = 0;
      }
      if (param_2 == 0) {
        *piVar4 = *piVar4 + -1;
        iVar13 = 1;
      }
      else {
        iVar13 = *piVar4;
        *piVar4 = 0;
      }
      piVar4[2] = iVar13;
      goto code_r0x000180744488;
    }
  }
  else {
    iVar3 = *piVar4;
    if (iVar3 != 0) {
      if (param_2 == 0) {
        iVar13 = 1;
        piVar4[2] = iVar9 + 1;
        *piVar4 = iVar3 + -1;
      }
      else {
        piVar4[2] = iVar9 + iVar3;
        *piVar4 = 0;
        iVar13 = iVar3;
      }
code_r0x000180744488:
      uVar8 = FUN_1807427e0(piVar2);
      uVar11 = (ulonglong)uVar8;
      if ((uVar8 == 0) && (iVar9 = FUN_1807457e0(piVar4 + 4,iVar13), iVar9 != 0)) {
        puVar12 = (uint *)_errno();
        uVar11 = (ulonglong)*puVar12;
      }
      return uVar11;
    }
  }
  puVar12 = *(uint **)piVar2;
  uVar11 = 0;
  if ((uint *)0xfffffffffffffffc < puVar12) {
    if (puVar12 != (uint *)0xffffffffffffffff) {
      return 0x16;
    }
    return 0;
  }
  uVar8 = puVar12[2];
  if ((int)uVar8 < 0) {
    plVar10 = (longlong *)FUN_180742fb0(auStack_18);
    lVar5 = *(longlong *)(puVar12 + 4);
    uVar6 = *(undefined8 *)(puVar12 + 6);
    lVar7 = *plVar10;
    if ((lVar5 != lVar7) || (iStack_30 = (int)plVar10[1], (int)uVar6 != iStack_30)) {
      return 1;
    }
    LOCK();
    if (*(int *)(*(longlong *)(puVar12 + 10) + 8) == 1) {
      *(int *)(*(longlong *)(puVar12 + 10) + 8) = 2;
    }
    UNLOCK();
    if ((uVar8 != 0xffffffff) && (uVar8 == 0xfffffffe)) {
      puVar1 = puVar12 + 1;
      *puVar1 = *puVar1 - 1;
      if (*puVar1 != 0) {
        return 0;
      }
    }
    func_0x000180744cf0(piVar2,0,2,param_4,lVar5,uVar6,lVar7);
  }
  else {
    if (uVar8 == 0) {
      LOCK();
      uVar8 = *puVar12;
      *puVar12 = 0;
      UNLOCK();
      if (uVar8 < 0x80000000) {
        return 0;
      }
      goto code_r0x0001807428e0;
    }
    plVar10 = (longlong *)FUN_180742fb0(auStack_28);
    if (*(longlong *)(puVar12 + 4) != *plVar10) {
      return 1;
    }
    iStack_30 = (int)*(undefined8 *)(puVar12 + 6);
    if (iStack_30 != (int)plVar10[1]) {
      return 1;
    }
    if (uVar8 == 1) {
      puVar1 = puVar12 + 1;
      *puVar1 = *puVar1 - 1;
      if (*puVar1 != 0) {
        return 0;
      }
    }
    puVar12[4] = 0;
    puVar12[5] = 0;
  }
  LOCK();
  uVar8 = *puVar12;
  *puVar12 = 0;
  UNLOCK();
  if (-1 < (int)uVar8) {
    return 0;
  }
code_r0x0001807428e0:
  iVar9 = SetEvent(*(undefined8 *)(puVar12 + 8));
  if (iVar9 == 0) {
    uVar11 = 0x16;
  }
  return uVar11;
}

