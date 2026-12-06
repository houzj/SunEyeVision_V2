
void FUN_1807547f0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  code *pcVar4;
  longlong *plVar5;
  longlong *plVar6;
  
  plVar6 = *(longlong **)(param_2 + 0x20);
  if (plVar6 != *(longlong **)(param_2 + 0x60)) {
    lVar2 = *(longlong *)(param_2 + 0x50);
    do {
      plVar3 = *(longlong **)(*(longlong *)(param_2 + 0x58) + 8);
      *(longlong *)plVar3[1] = *plVar3;
      *(longlong *)(*plVar3 + 8) = plVar3[1];
      __3_YAXPEAX_Z();
      plVar3 = (longlong *)(lVar2 + 8);
      *plVar3 = *plVar3 + -1;
      if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar6[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar6 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar6 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar6[1] + 0x19);
          plVar5 = (longlong *)plVar6[1];
          plVar3 = plVar6;
          while ((plVar6 = plVar5, cVar1 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
            cVar1 = *(char *)(plVar6[1] + 0x19);
            plVar5 = (longlong *)plVar6[1];
            plVar3 = plVar6;
          }
        }
      }
    } while (plVar6 != *(longlong **)(param_2 + 0x60));
  }
  func_0x0001807464e2(0,0);
  pcVar4 = (code *)swi(3);
  (*pcVar4)();
  return;
}

