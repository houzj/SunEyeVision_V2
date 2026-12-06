
undefined8 FUN_1800d99b0(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  void *pvVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined4 *puVar15;
  undefined4 *local_30;
  longlong *plStack_28;
  longlong *local_18;
  
  pvVar10 = operator_new(0x110);
  local_30 = (undefined4 *)0x0;
  plStack_28 = (longlong *)0x0;
  FUN_18007ea80(&local_30,pvVar10);
  puVar15 = local_30;
  *local_30 = *param_3;
  lVar11 = 2;
  puVar12 = (undefined8 *)(local_30 + 1);
  puVar9 = (undefined8 *)(param_3 + 1);
  do {
    puVar14 = puVar9;
    puVar13 = puVar12;
    uVar8 = puVar14[1];
    *puVar13 = *puVar14;
    puVar13[1] = uVar8;
    uVar8 = puVar14[3];
    puVar13[2] = puVar14[2];
    puVar13[3] = uVar8;
    uVar8 = puVar14[5];
    puVar13[4] = puVar14[4];
    puVar13[5] = uVar8;
    uVar8 = puVar14[7];
    puVar13[6] = puVar14[6];
    puVar13[7] = uVar8;
    uVar8 = puVar14[9];
    puVar13[8] = puVar14[8];
    puVar13[9] = uVar8;
    uVar8 = puVar14[0xb];
    puVar13[10] = puVar14[10];
    puVar13[0xb] = uVar8;
    uVar5 = *(undefined4 *)((longlong)puVar14 + 100);
    uVar6 = *(undefined4 *)(puVar14 + 0xd);
    uVar7 = *(undefined4 *)((longlong)puVar14 + 0x6c);
    *(undefined4 *)(puVar13 + 0xc) = *(undefined4 *)(puVar14 + 0xc);
    *(undefined4 *)((longlong)puVar13 + 100) = uVar5;
    *(undefined4 *)(puVar13 + 0xd) = uVar6;
    *(undefined4 *)((longlong)puVar13 + 0x6c) = uVar7;
    uVar5 = *(undefined4 *)((longlong)puVar14 + 0x74);
    uVar6 = *(undefined4 *)(puVar14 + 0xf);
    uVar7 = *(undefined4 *)((longlong)puVar14 + 0x7c);
    *(undefined4 *)(puVar13 + 0xe) = *(undefined4 *)(puVar14 + 0xe);
    *(undefined4 *)((longlong)puVar13 + 0x74) = uVar5;
    *(undefined4 *)(puVar13 + 0xf) = uVar6;
    *(undefined4 *)((longlong)puVar13 + 0x7c) = uVar7;
    lVar11 = lVar11 + -1;
    puVar12 = puVar13 + 0x10;
    puVar9 = puVar14 + 0x10;
  } while (lVar11 != 0);
  puVar13[0x10] = puVar14[0x10];
  *(undefined4 *)(puVar13 + 0x11) = *(undefined4 *)(puVar14 + 0x11);
  puVar12 = (undefined8 *)FUN_1800d9cb0(param_1,param_2);
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_28 + 1) = (int)plStack_28[1] + 1;
    UNLOCK();
    puVar15 = local_30;
  }
  plVar4 = (longlong *)puVar12[1];
  puVar12[1] = plStack_28;
  *puVar12 = puVar15;
  local_18 = plVar4;
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))();
      }
    }
  }
  plVar4 = plStack_28;
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_28 + 1;
    lVar11 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar11 == 1) {
      (**(code **)*plStack_28)(plStack_28);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar3 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*plStack_28 + 8))();
      }
    }
  }
  return 0;
}

