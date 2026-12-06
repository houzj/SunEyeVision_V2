
int FUN_1801ddc40(longlong *param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  int iVar4;
  longlong *plVar5;
  int iVar6;
  
  iVar6 = 0;
  plVar5 = *(longlong **)*param_1;
  if (plVar5 != (longlong *)*param_1) {
    do {
      iVar4 = FUN_1801dd330(plVar5 + 5,(int)plVar5[4]);
      iVar6 = iVar6 + iVar4;
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plVar5 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar5 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar1 = *(char *)(plVar5[1] + 0x19);
          plVar3 = (longlong *)plVar5[1];
          plVar2 = plVar5;
          while ((plVar5 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar5[2]))) {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar3 = (longlong *)plVar5[1];
            plVar2 = plVar5;
          }
        }
      }
    } while (plVar5 != (longlong *)*param_1);
  }
  return iVar6;
}

