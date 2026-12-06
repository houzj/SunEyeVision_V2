
undefined4
FUN_180744d40(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  uint *puVar1;
  uint uVar2;
  uint *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  int iVar7;
  longlong *plVar8;
  undefined4 uVar9;
  int iStack_30;
  undefined1 auStack_28 [16];
  undefined1 auStack_18 [16];
  
  iVar7 = *(int *)(param_1 + 4);
  *(undefined4 *)(param_1 + 4) = 0;
  *(int *)(param_1 + 3) = -iVar7;
  FUN_1807427e0();
  puVar3 = (uint *)*param_1;
  uVar9 = 0;
  if ((uint *)0xfffffffffffffffc < puVar3) {
    if (puVar3 != (uint *)0xffffffffffffffff) {
      return 0x16;
    }
    return 0;
  }
  uVar2 = puVar3[2];
  if ((int)uVar2 < 0) {
    plVar8 = (longlong *)FUN_180742fb0(auStack_18);
    lVar4 = *(longlong *)(puVar3 + 4);
    uVar5 = *(undefined8 *)(puVar3 + 6);
    lVar6 = *plVar8;
    if ((lVar4 != lVar6) || (iStack_30 = (int)plVar8[1], (int)uVar5 != iStack_30)) {
      return 1;
    }
    LOCK();
    if (*(int *)(*(longlong *)(puVar3 + 10) + 8) == 1) {
      *(int *)(*(longlong *)(puVar3 + 10) + 8) = 2;
    }
    UNLOCK();
    if ((uVar2 != 0xffffffff) && (uVar2 == 0xfffffffe)) {
      puVar1 = puVar3 + 1;
      *puVar1 = *puVar1 - 1;
      if (*puVar1 != 0) {
        return 0;
      }
    }
    func_0x000180744cf0(param_1,0,2,param_4,lVar4,uVar5,lVar6);
  }
  else {
    if (uVar2 == 0) {
      LOCK();
      uVar2 = *puVar3;
      *puVar3 = 0;
      UNLOCK();
      if (uVar2 < 0x80000000) {
        return 0;
      }
      goto code_r0x0001807428e0;
    }
    plVar8 = (longlong *)FUN_180742fb0(auStack_28);
    if (*(longlong *)(puVar3 + 4) != *plVar8) {
      return 1;
    }
    iStack_30 = (int)*(undefined8 *)(puVar3 + 6);
    if (iStack_30 != (int)plVar8[1]) {
      return 1;
    }
    if (uVar2 == 1) {
      puVar1 = puVar3 + 1;
      *puVar1 = *puVar1 - 1;
      if (*puVar1 != 0) {
        return 0;
      }
    }
    puVar3[4] = 0;
    puVar3[5] = 0;
  }
  LOCK();
  uVar2 = *puVar3;
  *puVar3 = 0;
  UNLOCK();
  if (-1 < (int)uVar2) {
    return 0;
  }
code_r0x0001807428e0:
  iVar7 = SetEvent(*(undefined8 *)(puVar3 + 8));
  if (iVar7 == 0) {
    uVar9 = 0x16;
  }
  return uVar9;
}

