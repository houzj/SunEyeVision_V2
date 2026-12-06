
void FUN_1805dd870(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  
  uVar9 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x7d3c0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar8 = (longlong *)*param_2;
  plVar7 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  *(longlong *)(*param_2 + 8) = *param_2;
  param_2[1] = 0;
  if (plVar7 != (longlong *)*param_2) {
    do {
      plVar7 = (longlong *)*plVar7;
      __3_YAXPEAX_Z();
    } while (plVar7 != (longlong *)*param_2);
  }
  plVar8 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  if (plVar8 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (plVar8[5] != 0) {
        lVar3 = *param_2;
        lVar6 = FUN_1805a2b50(plVar7,lVar3,*(undefined8 *)(lVar3 + 8),plVar8 + 4,uVar9);
        if (param_2[1] == 0xaaaaaaaaaaaaaa9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar6;
        plVar7 = *(longlong **)(lVar6 + 8);
        *plVar7 = lVar6;
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar8 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar8 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar8[1] + 0x19);
          plVar5 = (longlong *)plVar8[1];
          plVar4 = plVar8;
          while ((plVar8 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar8[2]))) {
            cVar2 = *(char *)(plVar8[1] + 0x19);
            plVar5 = (longlong *)plVar8[1];
            plVar4 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

