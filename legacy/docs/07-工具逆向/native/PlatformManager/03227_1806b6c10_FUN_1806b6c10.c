
void FUN_1806b6c10(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  
  uVar9 = 0xfffffffffffffffe;
  if (param_1 != 0) {
    *(undefined1 *)(param_1 + 0x48) = 1;
    EnterCriticalSection(param_1 + 0x20);
  }
  if (*(longlong **)(param_1 + 8) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_1 + 8) + 0x30))();
    puVar4 = *(undefined8 **)(param_1 + 8);
    if (puVar4 != (undefined8 *)0x0) {
      (**(code **)*puVar4)(puVar4,1);
    }
    *(undefined8 *)(param_1 + 8) = 0;
  }
  puVar4 = *(undefined8 **)(param_1 + 0x10);
  puVar5 = (undefined8 *)*puVar4;
  while (puVar5 != puVar4) {
    plVar6 = (longlong *)puVar5[9];
    puVar5[9] = 0;
    puVar5[8] = 0;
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
          (**(code **)(*plVar6 + 8))();
        }
      }
    }
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar7 = (undefined8 *)puVar5[2];
      if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar7 + 0x19);
        puVar5 = puVar7;
        puVar7 = (undefined8 *)*puVar7;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar7 + 0x19);
          puVar5 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar8 = (undefined8 *)puVar5[1];
        puVar7 = puVar5;
        while ((puVar5 = puVar8, cVar3 == '\0' && (puVar7 == (undefined8 *)puVar5[2]))) {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar8 = (undefined8 *)puVar5[1];
          puVar7 = puVar5;
        }
      }
    }
  }
  FUN_1806b8a70(param_1 + 0x10,*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 8),param_3,param_4,
                uVar9);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 8) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x10) = *(longlong *)(param_1 + 0x10);
  *(undefined8 *)(param_1 + 0x18) = 0;
  LeaveCriticalSection(param_1 + 0x20);
  *(undefined1 *)(param_1 + 0x48) = 0;
  return;
}

