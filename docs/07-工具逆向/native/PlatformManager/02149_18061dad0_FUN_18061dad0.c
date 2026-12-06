
void FUN_18061dad0(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x1b0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  cVar7 = '\0';
  plVar6 = (longlong *)**(longlong **)(param_1 + 0x1d8);
  if (plVar6 != *(longlong **)(param_1 + 0x1d8)) {
    do {
      lVar5 = FUN_1805820d0(plVar6 + 4,&UNK_1807d55a8,0,9,uVar8);
      if (lVar5 == -1) {
        cVar7 = '\x01';
        break;
      }
      if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar6[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar3 + 0x19);
          plVar6 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar3 + 0x19);
            plVar6 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar2 = *(char *)(plVar6[1] + 0x19);
          plVar4 = (longlong *)plVar6[1];
          plVar3 = plVar6;
          while ((plVar6 = plVar4, cVar2 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
            cVar2 = *(char *)(plVar6[1] + 0x19);
            plVar4 = (longlong *)plVar6[1];
            plVar3 = plVar6;
          }
        }
      }
    } while (plVar6 != *(longlong **)(param_1 + 0x1d8));
  }
  if (cVar7 != *(char *)(param_1 + 500)) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805e98f0(0x180879580,cVar7);
  }
  *(char *)(param_1 + 500) = cVar7;
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

