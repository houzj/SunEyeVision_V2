
void FUN_180699f60(longlong param_1,char param_2,char param_3,undefined8 param_4)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar5 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar5 != *(longlong **)(param_1 + 0x30)) {
    do {
      plVar3 = (longlong *)plVar5[5];
      if (plVar3 != (longlong *)0x0) {
        (**(code **)(*plVar3 + 0x108))(plVar3,param_2 != '\0',param_3 != '\0',param_4,uVar6);
      }
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar3 + 0x19);
          plVar5 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar3 + 0x19);
            plVar5 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar2 = *(char *)(plVar5[1] + 0x19);
          plVar4 = (longlong *)plVar5[1];
          plVar3 = plVar5;
          while ((plVar5 = plVar4, cVar2 == '\0' && (plVar3 == (longlong *)plVar5[2]))) {
            cVar2 = *(char *)(plVar5[1] + 0x19);
            plVar4 = (longlong *)plVar5[1];
            plVar3 = plVar5;
          }
        }
      }
    } while (plVar5 != *(longlong **)(param_1 + 0x30));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

