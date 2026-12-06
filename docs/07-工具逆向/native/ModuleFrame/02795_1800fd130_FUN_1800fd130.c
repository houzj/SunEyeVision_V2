
void FUN_1800fd130(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  
  puVar4 = (undefined8 *)*param_1;
  puVar5 = (undefined8 *)*puVar4;
  while (puVar5 != puVar4) {
    FUN_1800fbe10(puVar5[5]);
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar6 = (undefined8 *)puVar5[2];
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar6 + 0x19);
        puVar5 = puVar6;
        puVar6 = (undefined8 *)*puVar6;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar6 + 0x19);
          puVar5 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar10 = (undefined8 *)puVar5[1];
        puVar6 = puVar5;
        while ((puVar5 = puVar10, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar10 = (undefined8 *)puVar5[1];
          puVar6 = puVar5;
        }
      }
    }
  }
  cVar3 = *(char *)((longlong)*(longlong **)(*param_1 + 8) + 0x19);
  plVar9 = *(longlong **)(*param_1 + 8);
  while (cVar3 == '\0') {
    FUN_18006e930(param_1,plVar9[2]);
    plVar7 = (longlong *)plVar9[6];
    plVar8 = (longlong *)*plVar9;
    if (plVar7 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar7 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar7)(plVar7);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar7 + 8))(plVar7);
        }
      }
    }
    operator_delete(plVar9);
    plVar9 = plVar8;
    cVar3 = *(char *)((longlong)plVar8 + 0x19);
  }
  *(longlong *)(*param_1 + 8) = *param_1;
  *(longlong *)*param_1 = *param_1;
  *(longlong *)(*param_1 + 0x10) = *param_1;
  param_1[1] = 0;
  return;
}

