
void FUN_18069b0f0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  longlong lVar7;
  longlong *plVar8;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar8 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar8 != *(longlong **)(param_1 + 0x30)) {
    do {
      if (((longlong *)plVar8[5] != (longlong *)0x0) &&
         ((iVar6 = (**(code **)(*(longlong *)plVar8[5] + 0xf0))(), iVar6 < 10000 ||
          (iVar6 = (**(code **)(*(longlong *)plVar8[5] + 0xf0))(), 0x2af6 < iVar6)))) {
        lVar3 = *param_2;
        lVar7 = FUN_1805a39d0();
        if (param_2[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar7;
        **(longlong **)(lVar7 + 8) = lVar7;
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
    } while (plVar8 != *(longlong **)(param_1 + 0x30));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

