
void FUN_18074e6d0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  code *pcVar6;
  longlong *plVar7;
  
  plVar7 = *(longlong **)(param_2 + 0x20);
  if (plVar7 != *(longlong **)(param_2 + 0x60)) {
    lVar3 = *(longlong *)(param_2 + 0x50);
    do {
      plVar4 = *(longlong **)(*(longlong *)(param_2 + 0x58) + 8);
      *(longlong *)plVar4[1] = *plVar4;
      *(longlong *)(*plVar4 + 8) = plVar4[1];
      plVar5 = (longlong *)plVar4[3];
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
      __3_YAXPEAX_Z(plVar4);
      plVar4 = (longlong *)(lVar3 + 8);
      *plVar4 = *plVar4 + -1;
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != (longlong *)*(longlong *)(param_2 + 0x60));
  }
  func_0x0001807464e2(0,0);
  pcVar6 = (code *)swi(3);
  (*pcVar6)();
  return;
}

