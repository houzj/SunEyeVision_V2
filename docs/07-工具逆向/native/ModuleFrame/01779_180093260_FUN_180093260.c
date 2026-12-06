
void FUN_180093260(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong lVar8;
  
  cVar3 = *(char *)((longlong)param_2 + 0x19);
  while (cVar3 == '\0') {
    FUN_180093260(param_1,param_2[2]);
    lVar8 = param_2[8];
    plVar4 = (longlong *)*param_2;
    if (lVar8 != 0) {
      lVar5 = param_2[9];
      if (lVar8 != lVar5) {
        plVar7 = (longlong *)(lVar8 + 0x10);
        do {
          plVar6 = (longlong *)*plVar7;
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
          lVar8 = lVar8 + 0x18;
          plVar7 = plVar7 + 3;
        } while (lVar8 != lVar5);
      }
      operator_delete((void *)param_2[8]);
      param_2[8] = 0;
      param_2[9] = 0;
      param_2[10] = 0;
    }
    if (0xf < (ulonglong)param_2[7]) {
      operator_delete((void *)param_2[4]);
    }
    param_2[7] = 0xf;
    param_2[6] = 0;
    *(undefined1 *)(param_2 + 4) = 0;
    operator_delete(param_2);
    param_2 = plVar4;
    cVar3 = *(char *)((longlong)plVar4 + 0x19);
  }
  return;
}

