
void FUN_1805dd3a0(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong *plVar9;
  
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807d7430,&UNK_1807d7300,0xd67);
  }
  lVar3 = param_1 + 0x7d3c0;
  if (lVar3 != 0) {
    EnterCriticalSection(lVar3);
  }
  plVar4 = (longlong *)(param_1 + 0x7d3e8);
  plVar9 = *(longlong **)*plVar4;
  if (plVar9 != (longlong *)*plVar4) {
    do {
      if ((longlong *)plVar9[5] != (longlong *)0x0) {
        (**(code **)(*(longlong *)plVar9[5] + 0x48))();
        plVar5 = (longlong *)plVar9[6];
        plVar9[6] = 0;
        plVar9[5] = 0;
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar5 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))();
            }
          }
        }
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar7 = *(char *)(*plVar5 + 0x19);
          plVar9 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar7 == '\0') {
            cVar7 = *(char *)(*plVar5 + 0x19);
            plVar9 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar7 = *(char *)(plVar9[1] + 0x19);
          plVar6 = (longlong *)plVar9[1];
          plVar5 = plVar9;
          while ((plVar9 = plVar6, cVar7 == '\0' && (plVar5 == (longlong *)plVar9[2]))) {
            cVar7 = *(char *)(plVar9[1] + 0x19);
            plVar6 = (longlong *)plVar9[1];
            plVar5 = plVar9;
          }
        }
      }
    } while (plVar9 != (longlong *)*plVar4);
  }
  cVar7 = *(char *)((longlong)*(longlong **)(*plVar4 + 8) + 0x19);
  plVar9 = *(longlong **)(*plVar4 + 8);
  while (cVar7 == '\0') {
    FUN_1805a19a0(plVar4,plVar9[2]);
    plVar5 = (longlong *)*plVar9;
    plVar6 = (longlong *)plVar9[6];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar6 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar1 = (int *)((longlong)plVar6 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    __3_YAXPEAX_Z(plVar9);
    plVar9 = plVar5;
    cVar7 = *(char *)((longlong)plVar5 + 0x19);
  }
  *(longlong *)(*plVar4 + 8) = *plVar4;
  *(longlong *)*plVar4 = *plVar4;
  *(longlong *)(*plVar4 + 0x10) = *plVar4;
  *(undefined8 *)(param_1 + 0x7d3f0) = 0;
  if (lVar3 != 0) {
    LeaveCriticalSection(lVar3);
  }
  return;
}

