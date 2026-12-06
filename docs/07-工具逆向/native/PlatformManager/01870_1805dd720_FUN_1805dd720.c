
void FUN_1805dd720(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  
  lVar1 = param_1 + 0x7d3c0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  FUN_18058c540(param_2);
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  if (plVar7 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (plVar7[5] != 0) {
        lVar3 = *param_2;
        lVar6 = FUN_1805a39d0();
        if (param_2[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar6;
        **(longlong **)(lVar6 + 8) = lVar6;
      }
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar7 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar7 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar7[1] + 0x19);
          plVar5 = (longlong *)plVar7[1];
          plVar4 = plVar7;
          while ((plVar7 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar7[2]))) {
            cVar2 = *(char *)(plVar7[1] + 0x19);
            plVar5 = (longlong *)plVar7[1];
            plVar4 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

