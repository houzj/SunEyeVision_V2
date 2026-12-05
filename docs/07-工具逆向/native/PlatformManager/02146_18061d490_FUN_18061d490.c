
void FUN_18061d490(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  
  plVar7 = (longlong *)*param_2;
  plVar6 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  *(longlong *)(*param_2 + 8) = *param_2;
  param_2[1] = 0;
  if (plVar6 != (longlong *)*param_2) {
    do {
      plVar6 = (longlong *)*plVar6;
      __3_YAXPEAX_Z();
    } while (plVar6 != (longlong *)*param_2);
  }
  lVar1 = param_1 + 0x1b0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x1d8);
  if (plVar7 != *(longlong **)(param_1 + 0x1d8)) {
    do {
      if ((int)plVar7[8] == 1) {
        lVar3 = *param_2;
        lVar5 = FUN_1806399d0();
        if (param_2[1] == 0x124924924924923) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar5;
        **(longlong **)(lVar5 + 8) = lVar5;
      }
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar6 + 0x19);
          plVar7 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar6 + 0x19);
            plVar7 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar2 = *(char *)(plVar7[1] + 0x19);
          plVar4 = (longlong *)plVar7[1];
          plVar6 = plVar7;
          while ((plVar7 = plVar4, cVar2 == '\0' && (plVar6 == (longlong *)plVar7[2]))) {
            cVar2 = *(char *)(plVar7[1] + 0x19);
            plVar4 = (longlong *)plVar7[1];
            plVar6 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x1d8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

