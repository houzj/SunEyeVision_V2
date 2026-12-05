
void FUN_1800cbd70(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  undefined8 *local_res20;
  longlong *plStack_28;
  
  plStack_28 = (longlong *)0x0;
  local_res10[0] = param_2;
  FUN_18009ac40(param_1 + 8,&local_res8,local_res10,param_4,0xfffffffffffffffe,0);
  if (local_res8 != *(longlong *)(param_1 + 8)) {
    plStack_28 = *(longlong **)(local_res8 + 0x20);
    lVar4 = *(longlong *)(local_res8 + 0x18);
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_28 + 1) = (int)plStack_28[1] + 1;
      UNLOCK();
      param_2 = local_res10[0];
    }
    if (lVar4 != 0) {
      FUN_1800f8250();
    }
  }
  puVar5 = *(undefined8 **)(param_1 + 0x48);
  cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar7 = puVar5;
  puVar10 = (undefined8 *)puVar5[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar9 = (undefined8 *)puVar10[2];
      puVar10 = puVar7;
    }
    else {
      puVar9 = (undefined8 *)*puVar10;
    }
    puVar7 = puVar10;
    puVar10 = puVar9;
    cVar3 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((puVar7 == puVar5) || (param_2 < *(int *)(puVar7 + 4))) {
    local_res20 = puVar5;
    ppuVar8 = &local_res20;
  }
  else {
    local_res18 = puVar7;
    ppuVar8 = &local_res18;
  }
  puVar5 = *ppuVar8;
  if (puVar5 != *(undefined8 **)(param_1 + 0x48)) {
    plVar6 = (longlong *)puVar5[6];
    puVar5 = (undefined8 *)puVar5[5];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
      UNLOCK();
    }
    if (puVar5 != (undefined8 *)0x0) {
      *puVar5 = 0;
      puVar5[1] = 0;
      *(undefined4 *)(puVar5 + 2) = 0;
      puVar5[3] = 0;
      puVar5[4] = 0;
    }
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
  }
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    plVar6 = plStack_28 + 1;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)*plVar6 == 0) {
      (**(code **)*plStack_28)(plStack_28);
      LOCK();
      piVar2 = (int *)((longlong)plStack_28 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_28 + 8))();
      }
    }
  }
  return;
}

