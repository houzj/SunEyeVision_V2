
void FUN_1805a5f10(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong *plVar9;
  
  (**(code **)(*param_1 + 0x50))();
  if (param_1[0x26] != 0) {
    CloseHandle();
    param_1[0x26] = 0;
  }
  if (param_1[0x28] != 0) {
    CloseHandle();
    param_1[0x28] = 0;
  }
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807e9f00,&UNK_1807e9f20,0x1d0);
  }
  plVar1 = param_1 + 0x2d;
  if (plVar1 != (longlong *)0x0) {
    EnterCriticalSection(plVar1);
  }
  plVar2 = param_1 + 0x32;
  plVar9 = *(longlong **)*plVar2;
  if (plVar9 != (longlong *)*plVar2) {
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
            piVar3 = (int *)((longlong)plVar5 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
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
    } while (plVar9 != (longlong *)*plVar2);
  }
  cVar7 = *(char *)((longlong)*(longlong **)(*plVar2 + 8) + 0x19);
  plVar9 = *(longlong **)(*plVar2 + 8);
  while (cVar7 == '\0') {
    FUN_1805a19a0(plVar2,plVar9[2]);
    plVar5 = (longlong *)*plVar9;
    plVar6 = (longlong *)plVar9[6];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar4 = plVar6 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar3 = (int *)((longlong)plVar6 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    __3_YAXPEAX_Z(plVar9);
    plVar9 = plVar5;
    cVar7 = *(char *)((longlong)plVar5 + 0x19);
  }
  *(longlong *)(*plVar2 + 8) = *plVar2;
  *(longlong *)*plVar2 = *plVar2;
  *(longlong *)(*plVar2 + 0x10) = *plVar2;
  param_1[0x33] = 0;
  if (plVar1 != (longlong *)0x0) {
    LeaveCriticalSection(plVar1);
  }
  return;
}

