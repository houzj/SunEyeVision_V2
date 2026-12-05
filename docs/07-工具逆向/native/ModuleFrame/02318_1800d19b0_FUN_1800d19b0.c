
void FUN_1800d19b0(longlong param_1,longlong param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  
  if (param_2 != 0) {
    plVar7 = (longlong *)(param_1 + 8);
    do {
      plVar6 = plVar7 + -1;
      if (plVar6 != (longlong *)0x0) {
        *plVar6 = 0;
        *plVar7 = 0;
        lVar3 = param_3[1];
        lVar4 = *param_3;
        if (lVar3 != 0) {
          LOCK();
          *(int *)(lVar3 + 8) = *(int *)(lVar3 + 8) + 1;
          UNLOCK();
          plVar5 = (longlong *)*plVar7;
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        *plVar7 = lVar3;
        *plVar6 = lVar4;
        *(int *)(plVar7 + 1) = (int)param_3[2];
        *(int *)(plVar7 + 2) = (int)param_3[3];
        plVar7[3] = 0;
        plVar7[4] = 0;
        lVar3 = param_3[5];
        lVar4 = param_3[4];
        if (lVar3 != 0) {
          LOCK();
          *(int *)(lVar3 + 8) = *(int *)(lVar3 + 8) + 1;
          UNLOCK();
        }
        plVar6 = (longlong *)plVar7[4];
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar6 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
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
        plVar7[4] = lVar3;
        plVar7[3] = lVar4;
      }
      plVar7 = plVar7 + 6;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

