
void FUN_1805e85c0(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plStack_40;
  longlong lStack_38;
  
  FUN_18059fa80(param_2);
  plStack_40 = (longlong *)0x0;
  lStack_38 = 0;
  plStack_40 = (longlong *)FUN_1805a1950(&plStack_40,0,0);
  lVar1 = param_1 + 0x7d3c0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar4 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  plVar6 = plStack_40;
  if (plVar4 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (plVar4[5] != 0) {
        plVar5 = (longlong *)*plVar6;
        *plVar6 = (longlong)plVar6;
        plStack_40[1] = (longlong)plStack_40;
        lStack_38 = 0;
        if (plVar5 != plStack_40) {
          do {
            plVar6 = (longlong *)*plVar5;
            if (0xf < (ulonglong)plVar5[5]) {
              __3_YAXPEAX_Z(plVar5[2]);
            }
            plVar5[5] = 0xf;
            plVar5[4] = 0;
            *(undefined1 *)(plVar5 + 2) = 0;
            __3_YAXPEAX_Z(plVar5);
            plVar5 = plVar6;
          } while (plVar6 != plStack_40);
        }
        (**(code **)(*(longlong *)plVar4[5] + 0x178))((longlong *)plVar4[5],&plStack_40);
        plVar6 = plStack_40;
        if (lStack_38 != 0) {
          FUN_1805a2a90(param_2,*param_2,*plStack_40);
          plVar6 = plStack_40;
        }
      }
      if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar4[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar5 + 0x19);
          plVar4 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar5 + 0x19);
            plVar4 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar2 = *(char *)(plVar4[1] + 0x19);
          plVar3 = (longlong *)plVar4[1];
          plVar5 = plVar4;
          while ((plVar4 = plVar3, cVar2 == '\0' && (plVar5 == (longlong *)plVar4[2]))) {
            cVar2 = *(char *)(plVar4[1] + 0x19);
            plVar3 = (longlong *)plVar4[1];
            plVar5 = plVar4;
          }
        }
      }
    } while (plVar4 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
    plVar6 = plStack_40;
  }
  plVar4 = (longlong *)*plVar6;
  *plVar6 = (longlong)plVar6;
  plStack_40[1] = (longlong)plStack_40;
  lStack_38 = 0;
  if (plVar4 != plStack_40) {
    do {
      plVar6 = (longlong *)*plVar4;
      if (0xf < (ulonglong)plVar4[5]) {
        __3_YAXPEAX_Z(plVar4[2]);
      }
      plVar4[5] = 0xf;
      plVar4[4] = 0;
      *(undefined1 *)(plVar4 + 2) = 0;
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar6;
    } while (plVar6 != plStack_40);
  }
  __3_YAXPEAX_Z();
  return;
}

